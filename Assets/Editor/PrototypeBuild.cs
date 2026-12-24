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
        PlayerSettings.SetApplicationIdentifier(android,"com.laststand.game");
        PlayerSettings.productName = "Last Stand";
        PlayerSettings.companyName = "Last Stand";
        PlayerSettings.bundleVersion = "0.3.0";
        PlayerSettings.Android.bundleVersionCode = 30;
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
        PlayerSettings.SetIcons(NamedBuildTarget.Unknown,new[]{AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/UI/Znak-Gry.png")},IconKind.Any);
        var pipeline = AssetDatabase.LoadAssetAtPath<RenderPipelineAsset>("Assets/Settings/Mobile_RPAsset.asset");
        if (!pipeline) throw new Exception("Mobile URP asset missing");
        GraphicsSettings.defaultRenderPipeline = pipeline;
        QualitySettings.renderPipeline = pipeline;
        if (!AssetDatabase.IsValidFolder("Assets/Resources"))
            AssetDatabase.CreateFolder("Assets", "Resources");
        if (!AssetDatabase.IsValidFolder("Assets/Resources/Units"))
            AssetDatabase.CreateFolder("Assets/Resources", "Units");
        var defaults = UnitStats.Defaults();
        // Liczby grzybów czytamy wprost z UnitStats, żeby gra i symulator zawsze miały te same.
        for(int i=0;i<Battle.FungiStats;i++)
        {
            string file = "Assets/Resources/Units/Type"+i+".asset";
            if (File.Exists(file)) continue;
            var profile = ScriptableObject.CreateInstance<UnitProfile>();
            profile.values = defaults[i];
            AssetDatabase.CreateAsset(profile,file);
        }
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
        if (Application.isBatchMode) CheckScene();
        Directory.CreateDirectory("../Builds");
        var report = BuildPipeline.BuildPlayer(new[]{path},Path.GetFullPath("../Builds/LastStand-0.3.0.apk"),BuildTarget.Android, BuildOptions.None);
        if (report.summary.result != BuildResult.Succeeded) throw new Exception(report.summary.result.ToString());
    }

    static void CheckScene()
    {
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        try
        {
            var camera = new GameObject("Test camera", typeof(Camera));
            camera.tag = "MainCamera";
            var field = new Battlefield();
            var battle = new Battle(UnitProfile.Read(), Opening.Research);
            battle.selected = battle.units[0];
            battle.selected.buff = 10;
            for (int i=0; i<360; i++)
            {
                battle.Step(1f/30);
                field.Sync(battle);
            }
            battle.ClearUnits();
            field.Sync(battle);
            field.ShowMap(false);
            var board = new Battlefield(true);
            var match = new Battle(UnitProfile.Read(),four:true);
            match.Choose(0,Perk.Banner);
            match.Summon(0,1);
            match.Cast(0,1,Spell.Rally);
            for (int i=0;i<60;i++)
            {
                match.Step(.25f);
                board.Sync(match);
            }
            Battle.CheckFullMatches(UnitProfile.Read());
            Debug.Log("Scene checks passed");
        }
        finally
        {
            EditorSceneManager.OpenScene("Assets/Prototype.unity", OpenSceneMode.Single);
        }
    }
}
