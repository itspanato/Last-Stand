using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;

public static class PrototypeBuild
{
    [MenuItem("Last Stand/Build test APK")]
    public static void Build()
    {
        BattleChecks.Run();
        Debug.Log("Battle checks passed");
        var android = NamedBuildTarget.Android;
        PlayerSettings.SetApplicationIdentifier(android,"com.laststand.laneprototype");
        PlayerSettings.productName = "Last Stand Lab";
        PlayerSettings.companyName = "Last Stand";
        PlayerSettings.bundleVersion = "0.0.1";
        PlayerSettings.Android.bundleVersionCode = 1;
        PlayerSettings.Android.targetSdkVersion = (AndroidSdkVersions)36;
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26;
        PlayerSettings.SetScriptingBackend(android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        PlayerSettings.SetIl2CppCompilerConfiguration(android,Il2CppCompilerConfiguration.Debug);
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
        PlayerSettings.allowedAutorotateToPortrait = false;
        PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
        PlayerSettings.allowedAutorotateToLandscapeLeft = true;
        PlayerSettings.allowedAutorotateToLandscapeRight = true;
        EditorUserBuildSettings.buildAppBundle = false;
        var pipeline = AssetDatabase.LoadAssetAtPath<RenderPipelineAsset>("Assets/Settings/Mobile_RPAsset.asset");
        if (!pipeline) throw new Exception("Mobile URP asset missing");
        GraphicsSettings.defaultRenderPipeline = pipeline;
        QualitySettings.renderPipeline = pipeline;
        if (!AssetDatabase.IsValidFolder("Assets/Resources"))
            AssetDatabase.CreateFolder("Assets", "Resources");
        if (!File.Exists("Assets/Resources/Valley.mat"))
            AssetDatabase.CreateAsset(new Material(Shader.Find("Universal Render Pipeline/Lit")), "Assets/Resources/Valley.mat");
        const string path = "Assets/Prototype.unity";
        if (!File.Exists(path))
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var camera = new GameObject("Battle Camera", typeof(Camera), typeof(Prototype));
            camera.tag = "MainCamera";
            if (!EditorSceneManager.SaveScene(scene, path)) throw new Exception("Scene save failed");
        }
        EditorBuildSettings.scenes = new[]{new EditorBuildSettingsScene(path,true)};
        AssetDatabase.SaveAssets();
        var report = BuildPipeline.BuildPlayer(new[]{path},Path.GetFullPath("../Builds/LastStand-0.0.1.apk"),BuildTarget.Android, BuildOptions.None);
        if (report.summary.result != BuildResult.Succeeded) throw new Exception(report.summary.result.ToString());
    }
}
