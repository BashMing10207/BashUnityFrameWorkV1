using UnityEditor;
using UnityEngine;

namespace BashUnityFrameWork.Editor.DevHelpers
{
    public static class ForceRefreshAndRecompile
    {
        [MenuItem("Tools/Dev/Force Refresh & Recompile")]
        public static void RefreshAndRecompile()
        {
            Debug.Log("Force refresh: starting AssetDatabase.Refresh()");
            AssetDatabase.Refresh(ImportAssetOptions.ForceUpdate);
            Debug.Log("AssetDatabase.Refresh completed. Requesting script reload.");
#if UNITY_2021_2_OR_NEWER
            UnityEditor.Compilation.CompilationPipeline.RequestScriptCompilation();
#else
            // Older versions will pick up changes after AssetDatabase.Refresh
#endif
            Debug.Log("Requested script compilation.");
        }
    }
}
