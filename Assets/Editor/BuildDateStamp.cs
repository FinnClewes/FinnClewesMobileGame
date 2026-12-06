using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;

public class BuildDateStamp : IPreprocessBuildWithReport
{
    public int callbackOrder => 0;

    public void OnPreprocessBuild(BuildReport report)
    {
        File.WriteAllText("Assets/Resources/build_date.txt",
            System.DateTime.Now.ToString("dd MMM yyyy HH:mm"));
        AssetDatabase.Refresh();
    }
}
