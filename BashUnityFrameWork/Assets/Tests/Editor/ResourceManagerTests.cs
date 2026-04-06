using System;
using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;

namespace BashUnityFrameWork.Tests.Editor
{
    public class ResourceManagerTests
    {
        [Test]
        public void ResourceManager_GetRefCount_And_ReleaseByKey_Decrements()
        {
            var go = new GameObject("rm-tests");
            var rm = go.AddComponent<BashUnityFrameWork.Resource.ResourceManager>();

            // use reflection to populate private cache with a fake entry
            var type = rm.GetType();
            var cacheField = type.GetField("cache", BindingFlags.NonPublic | BindingFlags.Instance);
            Assert.IsNotNull(cacheField, "cache field not found");

            var cache = (IDictionary<string, object>)cacheField.GetValue(rm);
            if (cache == null)
            {
                // cache is a Dictionary<string, CacheEntry>
                var dictType = typeof(Dictionary<string, object>);
                var newDict = Activator.CreateInstance(typeof(Dictionary<,>).MakeGenericType(typeof(string), typeof(object)));
                cacheField.SetValue(rm, newDict);
                cache = (IDictionary<string, object>)cacheField.GetValue(rm);
            }

            // Because CacheEntry is a private nested type, build one via reflection
            var cacheEntryType = type.GetNestedType("CacheEntry", BindingFlags.NonPublic);
            Assert.IsNotNull(cacheEntryType, "CacheEntry nested type not found");
            var entry = Activator.CreateInstance(cacheEntryType);

            // set RefCount = 2
            var refCountField = cacheEntryType.GetField("RefCount", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
            var assetField = cacheEntryType.GetField("Asset", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
            var handleField = cacheEntryType.GetField("Handle", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
            Assert.IsNotNull(refCountField);
            Assert.IsNotNull(assetField);
            Assert.IsNotNull(handleField);

            refCountField.SetValue(entry, 2);
            assetField.SetValue(entry, new object());
            // leave Handle default - we won't reach release path

            // insert into dictionary via reflection
            var addMethod = cache.GetType().GetMethod("Add");
            var key = "__rm_test_key__";
            addMethod.Invoke(cache, new object[] { key, entry });

            // verify refcount
            var getRef = type.GetMethod("GetRefCount", BindingFlags.Public | BindingFlags.Instance);
            Assert.IsNotNull(getRef);
            var refBefore = (int)getRef.Invoke(rm, new object[] { key });
            Assert.AreEqual(2, refBefore);

            // call ReleaseByKey once -> should decrement to 1
            var releaseByKey = type.GetMethod("ReleaseByKey", BindingFlags.Public | BindingFlags.Instance);
            Assert.IsNotNull(releaseByKey);
            releaseByKey.Invoke(rm, new object[] { key });

            var refAfter = (int)getRef.Invoke(rm, new object[] { key });
            Assert.AreEqual(1, refAfter);

            UnityEngine.Object.DestroyImmediate(go);
        }
    }
}
