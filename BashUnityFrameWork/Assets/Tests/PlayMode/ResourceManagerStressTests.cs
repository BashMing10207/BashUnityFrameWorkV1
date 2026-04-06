using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Threading.Tasks;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace BashUnityFrameWork.Tests.PlayMode
{
    public class ResourceManagerStressTests
    {
        [UnityTest]
        public IEnumerator ConcurrentLoad_ShareInflight_ManyCallers()
        {
            var go = new GameObject("rm-stress");
            var rm = go.AddComponent<BashUnityFrameWork.Resource.ResourceManager>();

            var assetData = ScriptableObject.CreateInstance<BashUnityFrameWork.Resource.AssetData>();
            assetData.Key = "__stress_key__";

            // insert TCS into inflightLoads via reflection
            var type = rm.GetType();
            var inflightField = type.GetField("inflightLoads", BindingFlags.NonPublic | BindingFlags.Instance);
            var inflight = (IDictionary<string, Task<object>>)inflightField.GetValue(rm);

            var tcs = new TaskCompletionSource<object>();
            inflight[assetData.Key] = tcs.Task;

            var tasks = new List<Task<GameObject>>();
            for (int i = 0; i < 50; i++)
            {
                tasks.Add(rm.LoadAsset<GameObject>(assetData));
            }

            // let tasks schedule
            yield return null;

            // complete
            var fakeAsset = new GameObject("fake-asset-stress");
            tcs.SetResult(fakeAsset);

            // wait for tasks to finish
            Task.WhenAll(tasks).GetAwaiter().GetResult();

            foreach (var t in tasks)
            {
                Assert.AreSame(fakeAsset, t.Result);
            }

            // verify refcount = 1
            var getRef = type.GetMethod("GetRefCount", BindingFlags.Public | BindingFlags.Instance);
            int refCount = (int)getRef.Invoke(rm, new object[] { assetData.Key });
            Assert.AreEqual(1, refCount);

            Object.DestroyImmediate(fakeAsset);
            Object.DestroyImmediate(go);

            yield return null;
        }
    }
}
