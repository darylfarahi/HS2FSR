using System.IO;
using UnityEditor;

public static class BuildFsrBundle
{
    [MenuItem("Tools/Build FSR Bundle")]
    public static void Build()
    {
        Directory.CreateDirectory("Bundle");
        var map = new AssetBundleBuild
        {
            assetBundleName = "fsr1.unity3d",
            assetNames = new[] { "Assets/AiShoujoFSR1.shader" }
        };
        BuildPipeline.BuildAssetBundles("Bundle", new[] { map },
            BuildAssetBundleOptions.None, BuildTarget.StandaloneWindows64);
        EditorUtility.RevealInFinder("Bundle/fsr1.unity3d");
    }
}
