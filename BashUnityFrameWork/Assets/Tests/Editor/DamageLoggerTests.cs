using System.IO;
using System.Threading.Tasks;
using NUnit.Framework;
using UnityEngine;

namespace BashUnityFrameWork.Tests.Editor
{
    public class DamageLoggerTests
    {
        [Test]
        public async Task DamageLogger_Enqueue_WritesFile()
        {
            var path = BashUnityFrameWork.Utils.DamageLogger.GetLogPath();
            if (File.Exists(path)) File.Delete(path);

            BashUnityFrameWork.Utils.DamageLogger.LogDamage("editor-test-line");

            // wait up to 2s for background worker to flush
            var waited = 0;
            while (!File.Exists(path) && waited < 2000)
            {
                await Task.Delay(100);
                waited += 100;
            }

            Assert.IsTrue(File.Exists(path), "Log file was not created by DamageLogger");
            var content = File.ReadAllText(path);
            Assert.IsTrue(content.Contains("editor-test-line"));
        }
    }
}
