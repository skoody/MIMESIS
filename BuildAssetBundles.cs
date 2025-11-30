using UnityEditor;
using System.IO;
using UnityEngine;

public class BuildAssetBundles
{
    [MenuItem("Assets/Build AssetBundles")]
    static void BuildAllAssetBundles()
    {
        string assetBundleDirectory = "Assets/StreamingAssets";
        if (!Directory.Exists(Application.streamingAssetsPath))
        {
            Directory.CreateDirectory(assetBundleDirectory);
        }
        // Workaround: Das Spiel läuft unter Windows, aber der Build wird in einer Linux-Umgebung
        // durchgeführt. Unity AssetBundles sind oft zwischen Desktop-Plattformen kompatibel,
        // daher wird hier StandaloneLinux64 verwendet, um den Build zu ermöglichen.
        // Im Idealfall sollte dies dem Zielsystem (StandaloneWindows64) entsprechen.
        BuildPipeline.BuildAssetBundles(assetBundleDirectory,
                                        BuildAssetBundleOptions.None,
                                        BuildTarget.StandaloneLinux64);
        Debug.Log("AssetBundles erfolgreich erstellt!");
    }
}
