using UnityEngine;

namespace BashUnityFrameWork.Utils
{
    [CreateAssetMenu(fileName = "DamageLoggerSettings", menuName = "Framework/Utils/DamageLoggerSettings")]
    public class DamageLoggerSettings : ScriptableObject
    {
        [Tooltip("Path to the log file. If empty uses Application.persistentDataPath/damage_log.txt")]
        public string LogFilePath = string.Empty;

        [Tooltip("Flush interval in milliseconds for the background writer")]
        public int FlushIntervalMs = 500;

        [Tooltip("Maximum number of log lines to write per flush batch")]
        public int BatchSize = 64;

        [Tooltip("Optional maximum queued entries. 0 = unlimited.")]
        public int MaxQueueSize = 0;
    }
}
