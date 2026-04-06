#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.AddressableAssets.Settings;
using UnityEditor.AddressableAssets.Build;
using UnityEditor.AddressableAssets;
using UnityEngine;

namespace BashUnityFrameWork.Editor.Addressables
{
    public static class BuildAddressablesEditor
    {
        [MenuItem("Tools/Addressables/Build Player Content (Safe)")]
        public static void BuildPlayerContent()
        {
            var settings = AddressableAssetSettingsDefaultObject.Settings;
            if (settings == null)
            {
                Debug.LogError("AddressableAssetSettings not found. Install and configure Addressables first.");
                return;
            }

            Debug.Log("Starting Addressables build...");
            // BuildPlayerContent historically returned a result object, but newer versions may return void.
            // Use reflection to support both API shapes.
            try
            {
                var settingsType = typeof(AddressableAssetSettings);
                var mi = settingsType.GetMethod("BuildPlayerContent", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static);
                if (mi != null)
                {
                    var res = mi.Invoke(null, null);
                    if (res != null)
                    {
                        var errProp = res.GetType().GetProperty("Error");
                        if (errProp != null)
                        {
                            var err = errProp.GetValue(res) as string;
                            if (!string.IsNullOrEmpty(err))
                            {
                                Debug.LogError($"Addressables build failed: {err}");
                                return;
                            }
                        }
                    }
                }
            }
            catch (System.Exception ex)
            {
                Debug.LogError($"Addressables build threw exception: {ex}");
                return;
            }

            Debug.Log("Addressables build succeeded.");
        }
    }
}
#endif
