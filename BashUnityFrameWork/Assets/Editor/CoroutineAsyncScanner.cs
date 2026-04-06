#if UNITY_EDITOR
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using UnityEditor;

// Simple scanner that finds methods returning IEnumerator (coroutines) and writes a report
[InitializeOnLoad]
public static class CoroutineAsyncScanner
{
    static CoroutineAsyncScanner()
    {
        // do not run automatically for every load to avoid noise; provide menu command instead
    }

    [MenuItem("Tools/Coroutine->Async/Scan Project")] 
    public static void ScanProject()
    {
        var root = "Assets";
        var files = Directory.GetFiles(root, "*.cs", SearchOption.AllDirectories);
        var sb = new StringBuilder();
        sb.AppendLine("Coroutine->Async Scan Report");
        sb.AppendLine("Files scanned: " + files.Length);
        sb.AppendLine("");

        var pattern = new Regex(@"\bIEnumerator\b\s+([A-Za-z0-9_]+)\s*\(", RegexOptions.Compiled);

        int total = 0;
        foreach (var f in files)
        {
            var text = File.ReadAllText(f);
            var matches = pattern.Matches(text);
            if (matches.Count > 0)
            {
                sb.AppendLine($"File: {f}");
                foreach (Match m in matches)
                {
                    sb.AppendLine("  Coroutine: " + m.Groups[1].Value);
                    total++;
                }
                sb.AppendLine("");
            }
        }

        sb.AppendLine("Total coroutines found: " + total);

        var outDir = "Assets/Reports";
        if (!AssetDatabase.IsValidFolder(outDir)) AssetDatabase.CreateFolder("Assets", "Reports");
        var outPath = AssetDatabase.GenerateUniqueAssetPath(outDir + "/coroutine_scan_report.txt");
        File.WriteAllText(outPath.Replace("Assets/", ""), sb.ToString());

        // safer: write to project root Reports folder
        var fullPath = Path.Combine(Directory.GetCurrentDirectory(), outPath);
        File.WriteAllText(fullPath, sb.ToString());
        AssetDatabase.Refresh();
        EditorUtility.DisplayDialog("Coroutine->Async Scan", $"Scan complete. Found {total} coroutines. Report saved to {outPath}", "OK");
    }
}
#endif
