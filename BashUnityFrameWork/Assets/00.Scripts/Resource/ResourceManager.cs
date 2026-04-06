using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace BashUnityFrameWork.Resource
{
    [AddComponentMenu("Framework/Resource/ResourceManager")]
    public class ResourceManager : MonoBehaviour
    {
        private readonly object loadLock = new object();
        // tracks in-flight load tasks so concurrent requests for the same key share a single load
        private readonly Dictionary<string, Task<object>> inflightLoads = new Dictionary<string, Task<object>>(StringComparer.Ordinal);

        private class CacheEntry
        {
            public AsyncOperationHandle Handle;
            public object Asset;
            public int RefCount;
        }

        private readonly Dictionary<string, CacheEntry> cache = new Dictionary<string, CacheEntry>(StringComparer.Ordinal);
        private readonly Dictionary<GameObject, string> instanceKeys = new Dictionary<GameObject, string>();

        private string GetKey(AssetData data)
        {
            if (data == null) throw new ArgumentNullException(nameof(data));
            if (!string.IsNullOrEmpty(data.Key)) return data.Key;
            if (data.Reference != null && data.Reference.RuntimeKeyIsValid())
            {
                return data.Reference.RuntimeKey.ToString();
            }
            throw new ArgumentException("AssetData must provide a Key or a valid AssetReference");
        }

        public async Task<T> LoadAsset<T>(AssetData data)
        {
            string key = GetKey(data);

            // fast-path: already cached
            lock (loadLock)
            {
                if (cache.TryGetValue(key, out CacheEntry existing))
                {
                    existing.RefCount++;
                    return (T)existing.Asset;
                }

                // if there's already an in-flight load for this key, share it
                if (inflightLoads.TryGetValue(key, out Task<object> sharedTask))
                {
                    // release lock while awaiting
                }
            }

            // re-check and/or create in-flight task in a lock
            Task<object> loadTask;
            lock (loadLock)
            {
                if (cache.TryGetValue(key, out CacheEntry existing2))
                {
                    existing2.RefCount++;
                    return (T)existing2.Asset;
                }

                if (!inflightLoads.TryGetValue(key, out loadTask))
                {
                    var tcs = new TaskCompletionSource<object>();
                    loadTask = tcs.Task;
                    inflightLoads[key] = loadTask;

                    // start the actual load on the thread-pool / async context
                    _ = Task.Run(async () =>
                    {
                        try
                        {
                            AsyncOperationHandle<T> handle;
                            if (data.Reference != null && data.Reference.RuntimeKeyIsValid())
                            {
                                handle = data.Reference.LoadAssetAsync<T>();
                            }
                            else
                            {
                                handle = Addressables.LoadAssetAsync<T>(data.Key);
                            }

                            await handle.Task.ConfigureAwait(false);
                            if (handle.Status != AsyncOperationStatus.Succeeded)
                            {
                                tcs.SetException(new Exception($"Failed to load asset {key}"));
                                lock (loadLock) { inflightLoads.Remove(key); }
                                return;
                            }

                            var entry = new CacheEntry { Handle = handle, Asset = handle.Result, RefCount = 1 };
                            lock (loadLock)
                            {
                                cache[key] = entry;
                                inflightLoads.Remove(key);
                            }

                            tcs.SetResult(handle.Result);
                        }
                        catch (Exception ex)
                        {
                            lock (loadLock) { inflightLoads.Remove(key); }
                            tcs.SetException(ex);
                        }
                    });
                }
            }

            // await the shared in-flight task
            var resultObj = await loadTask.ConfigureAwait(false);
            return (T)resultObj;
        }

        public async Task<GameObject> Instantiate(AssetData data, Transform parent = null)
        {
            string key = GetKey(data);

            // ensure asset is loaded/cached first so we have a proper load handle to release later
            await LoadAsset<GameObject>(data);

            AsyncOperationHandle<GameObject> handle;
            if (data.Reference != null && data.Reference.RuntimeKeyIsValid())
            {
                handle = Addressables.InstantiateAsync(data.Reference, parent);
            }
            else
            {
                handle = Addressables.InstantiateAsync(data.Key, parent);
            }

            await handle.Task;
            if (handle.Status != AsyncOperationStatus.Succeeded)
            {
                throw new Exception($"Failed to instantiate asset {key}");
            }

            GameObject go = handle.Result;
            instanceKeys[go] = key;

            // increment refcount for the instance (LoadAsset already incremented once)
            if (cache.TryGetValue(key, out CacheEntry entry))
            {
                entry.RefCount++;
            }

            // Attach AutoReleaseHandle so instance releases automatically when destroyed
            var ar = go.AddComponent<AutoReleaseHandle>();
            ar.Manager = this;
            ar.Key = key;

            return go;
        }

        public void Release(AssetData data)
        {
            if (data == null) return;
            ReleaseByKey(GetKey(data));
        }

        public void ReleaseByKey(string key)
        {
            if (string.IsNullOrEmpty(key)) return;
            if (!cache.TryGetValue(key, out CacheEntry entry)) return;

            entry.RefCount--;
            if (entry.RefCount <= 0)
            {
                Addressables.Release(entry.Handle);
                cache.Remove(key);
            }
        }

        public void ReleaseInstance(GameObject instance)
        {
            if (instance == null) return;
            if (!instanceKeys.TryGetValue(instance, out string key)) return;

            // release the instantiated object via Addressables
            try
            {
                Addressables.ReleaseInstance(instance);
            }
            catch
            {
                // fallback: destroy if release fails
                Destroy(instance);
            }

            instanceKeys.Remove(instance);

            // decrement cache refcount
            if (cache.TryGetValue(key, out CacheEntry entry))
            {
                entry.RefCount--;
                if (entry.RefCount <= 0)
                {
                    Addressables.Release(entry.Handle);
                    cache.Remove(key);
                }
            }
        }

        // Helper to inspect current cache (debugging)
        public int GetRefCount(string key)
        {
            if (cache.TryGetValue(key, out CacheEntry e)) return e.RefCount;
            return 0;
        }
    }
}
