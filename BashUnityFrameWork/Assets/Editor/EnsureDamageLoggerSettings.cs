#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

[InitializeOnLoad]
public static class EnsureDamageLoggerSettings
{
    static EnsureDamageLoggerSettings()
    {
        EditorApplication.delayCall += EnsureAssetExists;
    }

    private static void EnsureAssetExists()
    {
        var existing = Resources.Load<BashUnityFrameWork.Utils.DamageLoggerSettings>("DamageLoggerSettings");
        if (existing != null) return;

        // create folder if necessary
        string dir = "Assets/Resources";
        if (!AssetDatabase.IsValidFolder(dir)) AssetDatabase.CreateFolder("Assets", "Resources");

        var asset = ScriptableObject.CreateInstance<BashUnityFrameWork.Utils.DamageLoggerSettings>();
        asset.FlushIntervalMs = 500;
        asset.BatchSize = 64;
        asset.MaxQueueSize = 0;

        string path = AssetDatabase.GenerateUniqueAssetPath($"{dir}/DamageLoggerSettings.asset");
        AssetDatabase.CreateAsset(asset, path);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log("Created default DamageLoggerSettings at " + path);
    }
}
#endif
