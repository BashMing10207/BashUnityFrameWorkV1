using System;
using System.Collections.Generic;
using System.Reflection;
using System.Threading.Tasks;
using NUnit.Framework;
using UnityEngine;

namespace BashUnityFrameWork.Tests.Editor
{
    public class ResourceManagerConcurrencyTests
    {
        [Test]
        public async Task LoadAsset_Dedupe_SharedInflightTask()
        {
            var go = new GameObject("rm-concurrency");
            var rm = go.AddComponent<BashUnityFrameWork.Resource.ResourceManager>();

            // Create a fake AssetData
            var assetData = ScriptableObject.CreateInstance<BashUnityFrameWork.Resource.AssetData>();
            assetData.Key = "__fake_key__";

            // Use reflection to access private inflightLoads dictionary
            var type = rm.GetType();
            var inflightField = type.GetField("inflightLoads", BindingFlags.NonPublic | BindingFlags.Instance);
            Assert.IsNotNull(inflightField, "inflightLoads field not found");
            var inflight = (IDictionary<string, Task<object>>)inflightField.GetValue(rm);

            // Put a TCS task into inflightLoads for the key to simulate an in-flight load
            var tcs = new TaskCompletionSource<object>();
            inflight[assetData.Key] = tcs.Task;

            // Start multiple concurrent LoadAsset calls which should await the same task
            var tasks = new List<Task<GameObject>>();
            for (int i = 0; i < 5; i++)
            {
                tasks.Add(rm.LoadAsset<GameObject>(assetData));
            }

            // allow microtask scheduling
            await Task.Yield();

            // Now complete the TCS with a concrete GameObject
            var fakeAsset = new GameObject("fake-asset");
            tcs.SetResult(fakeAsset);

            // Wait for all LoadAsset tasks to complete
            await Task.WhenAll(tasks);

            foreach (var t in tasks)
            {
                Assert.AreSame(fakeAsset, t.Result);
            }

            // check that cache now contains the entry and refcount is 1 (the inflight setter should have allowed LoadAsset to add cache once)
            var getRef = type.GetMethod("GetRefCount", BindingFlags.Public | BindingFlags.Instance);
            Assert.IsNotNull(getRef);
            int refCount = (int)getRef.Invoke(rm, new object[] { assetData.Key });
            Assert.AreEqual(1, refCount);

            // cleanup
            UnityEngine.Object.DestroyImmediate(fakeAsset);
            UnityEngine.Object.DestroyImmediate(go);
        }
    }
}
