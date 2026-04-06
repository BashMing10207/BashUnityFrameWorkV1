#if UNITY_EDITOR
using System.Threading.Tasks;
using UnityEditor;
using UnityEngine;
using BashUnityFrameWork.Utils;

public class DamageLoggerWindow : EditorWindow
{
    private DamageLoggerSettings settings;
    private string status = "Idle";

    [MenuItem("Window/Tools/Damage Logger", priority = 2000)]
    public static void ShowWindow()
    {
        GetWindow<DamageLoggerWindow>("Damage Logger");
    }

    private void OnEnable()
    {
        settings = Resources.Load<DamageLoggerSettings>("DamageLoggerSettings");
    }

    private void OnGUI()
    {
        GUILayout.Label("Damage Logger Settings", EditorStyles.boldLabel);

        if (settings == null)
        {
            EditorGUILayout.HelpBox("No DamageLoggerSettings asset found in Resources. Create one via Assets -> Create -> Framework/Utils/DamageLoggerSettings.", MessageType.Info);
            if (GUILayout.Button("Create Default Settings in Resources"))
            {
                CreateDefaultSettingsAsset();
            }
        }
        else
        {
            EditorGUILayout.LabelField("Log File Path", settings.LogFilePath);
            EditorGUILayout.LabelField("Flush Interval (ms)", settings.FlushIntervalMs.ToString());
            EditorGUILayout.LabelField("Batch Size", settings.BatchSize.ToString());
            EditorGUILayout.LabelField("Max Queue Size", settings.MaxQueueSize.ToString());

            if (GUILayout.Button("Open Settings Asset"))
            {
                var path = AssetDatabase.GetAssetPath(settings);
                if (!string.IsNullOrEmpty(path))
                {
                    var obj = AssetDatabase.LoadMainAssetAtPath(path);
                    Selection.activeObject = obj;
                }
            }
        }

        GUILayout.Space(8);
        GUILayout.Label($"Status: {status}");

        GUILayout.BeginHorizontal();
        if (GUILayout.Button("Flush Now"))
        {
            status = "Flushing...";
            // fire-and-forget flush on background thread to avoid blocking UI
            Task.Run(async () =>
            {
                await DamageLogger.FlushAsync().ConfigureAwait(false);
                // marshal back to editor thread to update UI
                EditorApplication.delayCall += () => { status = "Idle (flushed)"; Repaint(); };
            });
        }

        if (GUILayout.Button("Reload Settings"))
        {
            settings = Resources.Load<DamageLoggerSettings>("DamageLoggerSettings");
            Repaint();
        }
        GUILayout.EndHorizontal();
    }

    private void CreateDefaultSettingsAsset()
    {
        var asset = ScriptableObject.CreateInstance<DamageLoggerSettings>();
        asset.FlushIntervalMs = 500;
        asset.BatchSize = 64;
        asset.MaxQueueSize = 0;

        string dir = "Assets/Resources";
        if (!AssetDatabase.IsValidFolder(dir)) AssetDatabase.CreateFolder("Assets", "Resources");
        string path = AssetDatabase.GenerateUniqueAssetPath($"{dir}/DamageLoggerSettings.asset");
        AssetDatabase.CreateAsset(asset, path);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        settings = asset;
    }
}
#endif
