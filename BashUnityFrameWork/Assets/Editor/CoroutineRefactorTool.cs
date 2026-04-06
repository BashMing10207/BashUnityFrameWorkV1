using System.IO;
using UnityEditor;
using UnityEngine;

public static class CoroutineRefactorTool
{
    [MenuItem("Tools/Scaffold/Generate Coroutine->Async Refactor Report")]
    public static void GenerateReport()
    {
        string assets = Application.dataPath;
        var files = Directory.GetFiles(assets, "*.cs", SearchOption.AllDirectories);
        string reportPath = Path.Combine(assets, "CoroutineRefactorReport.txt");
        using (var sw = new StreamWriter(reportPath, false))
        {
            sw.WriteLine("Coroutine -> Async Refactor Report");
            sw.WriteLine($"Generated: {System.DateTime.UtcNow:O}");
            sw.WriteLine("\nFiles containing StartCoroutine( or IEnumerator return types:");

            foreach (var f in files)
            {
                var text = File.ReadAllText(f);
                if (text.Contains("StartCoroutine(") || text.Contains("IEnumerator "))
                {
                    sw.WriteLine(f.Replace(assets, "Assets"));
                }
            }
        }

        AssetDatabase.Refresh();
        Debug.Log($"Coroutine refactor report written to {reportPath}");
    }
}
