using System.IO;
using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace BashUnityFrameWork.Tests.PlayMode
{
    public class DamageLoggerPlayModeTests
    {
        [UnityTest]
        public IEnumerator DamageLogger_Enqueue_FlushesToDisk()
        {
            var path = BashUnityFrameWork.Utils.DamageLogger.GetLogPath();
            if (File.Exists(path)) File.Delete(path);

            BashUnityFrameWork.Utils.DamageLogger.LogDamage("playmode-test-line");

            // wait up to 3 seconds for background worker to flush
            float waited = 0f;
            while (!File.Exists(path) && waited < 3f)
            {
                waited += 0.25f;
                yield return new WaitForSeconds(0.25f);
            }

            Assert.IsTrue(File.Exists(path), "Log file was not created by DamageLogger in PlayMode");

            var content = File.ReadAllText(path);
            Assert.IsTrue(content.Contains("playmode-test-line"));
        }
    }
}
