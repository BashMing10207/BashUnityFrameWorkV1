using System.Collections;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace BashUnityFrameWork.Tests.PlayMode
{
    public class ResourceManagerPlayModeTests
    {
        [UnityTest]
        public IEnumerator ReleaseInstance_DecrementsCacheRefCount()
        {
            var go = new GameObject("rm-playmode");
            var rm = go.AddComponent<BashUnityFrameWork.Resource.ResourceManager>();

            // Prepare a fake cache entry via reflection
            var type = rm.GetType();
            var cacheField = type.GetField("cache", BindingFlags.NonPublic | BindingFlags.Instance);
            Assert.IsNotNull(cacheField);
            var cache = cacheField.GetValue(rm);
            var cacheType = cache.GetType(); // Dictionary<string, CacheEntry>

            // Create CacheEntry instance via nested type
            var cacheEntryType = type.GetNestedType("CacheEntry", BindingFlags.NonPublic);
            Assert.IsNotNull(cacheEntryType);
            var entry = System.Activator.CreateInstance(cacheEntryType);
            var refCountField = cacheEntryType.GetField("RefCount", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
            var assetField = cacheEntryType.GetField("Asset", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
            var handleField = cacheEntryType.GetField("Handle", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
            refCountField.SetValue(entry, 2);
            assetField.SetValue(entry, new object());

            // add to dictionary
            var addMethod = cacheType.GetMethod("Add");
            string key = "__rm_playmode_key__";
            addMethod.Invoke(cache, new object[] { key, entry });

            // prepare instanceKeys mapping
            var instField = type.GetField("instanceKeys", BindingFlags.NonPublic | BindingFlags.Instance);
            var instDict = instField.GetValue(rm);
            var instAdd = instDict.GetType().GetMethod("Add");

            var fakeInstance = new GameObject("fake-instance");
            instAdd.Invoke(instDict, new object[] { fakeInstance, key });

            // call ReleaseInstance
            rm.ReleaseInstance(fakeInstance);

            // check refcount decremented to 1
            var getRef = type.GetMethod("GetRefCount", BindingFlags.Public | BindingFlags.Instance);
            int refAfter = (int)getRef.Invoke(rm, new object[] { key });
            Assert.AreEqual(1, refAfter);

            Object.Destroy(fakeInstance);
            Object.Destroy(go);

            yield return null;
        }
    }
}
