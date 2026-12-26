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
    public static void Build() => BuildPlayer(null);

    [MenuItem("Last Stand/Build APK krain jako osobną grę")]
    public static void BuildRealms() => BuildApart("Krainy");
    [MenuItem("Last Stand/Build APK kampanii jako osobną grę")]
    public static void BuildCampaign() => BuildApart("Fabula");
    [MenuItem("Last Stand/Build APK nowych map jako osobną grę")]
    public static void BuildLands() => BuildApart("Mapy");
    [MenuItem("Last Stand/Build APK samouczka jako osobną grę")]
    public static void BuildLesson() => BuildApart("Samouczek");
    [MenuItem("Last Stand/Build APK z dźwiękiem jako osobną grę")]
    public static void BuildSound() => BuildApart("Dzwiek");
    [MenuItem("Last Stand/Build APK Bogorobów jako osobną grę")]
    public static void BuildMakers() => BuildApart("Bogoroby");
    // Ta sama wersja próbna na Windows. Własna nazwa daje jej własne zapisy, z dala od zwykłej gry.
    [MenuItem("Last Stand/Build Windows Bogorobów jako osobną grę")]
    public static void BuildMakersWindows() => Shots.Windows("Bogoroby",Path.GetFullPath("../Builds/Bogoroby/Windows/LastStand-Bogoroby.exe"),new[]{Trial},BuildOptions.None);
    // Wersja próbna z dwunastoma rasami.
    [MenuItem("Last Stand/Build APK dwunastu ras jako osobną grę")]
    public static void BuildTwelve() => BuildApart("Rasy");
    [MenuItem("Last Stand/Build Windows dwunastu ras jako osobną grę")]
    public static void BuildTwelveWindows() => Shots.Windows("Rasy",Path.GetFullPath("../Builds/Rasy/Windows/LastStand-Rasy.exe"),new[]{Trial},BuildOptions.None);
    // Cała wersja 0.13.0 na komputer: osobne zapisy i wszystkie rasy od razu dostępne.
    public static void BuildWholeWindows() => Shots.Windows("0.13.0 na próbę",Path.GetFullPath("../Builds/0.13.0/Windows/LastStand-0.13.0.exe"),new[]{Trial},BuildOptions.None);
    // Definicja, z którą wszystkie rasy są od razu dostępne.
    const string Trial="LASTSTAND_PROBA";
    // Osobna nazwa i identyfikator: taka gra instaluje się obok zwykłej i jej nie nadpisuje.
    static void BuildApart(string preview)
    {
        var target=NamedBuildTarget.Android;
        string name=PlayerSettings.productName, id=PlayerSettings.GetApplicationIdentifier(target);
        try { BuildPlayer(preview); }
        finally
        {
            PlayerSettings.productName=name;
            PlayerSettings.SetApplicationIdentifier(target,id);
        }
    }

    static void BuildPlayer(string preview)
    {
        BattleChecks.Run();
        HomelandChecks.Validate();
        Debug.Log("Battle checks passed");
        var android = NamedBuildTarget.Android;
        PlayerSettings.SetApplicationIdentifier(android,preview!=null?"com.laststand."+preview.ToLower():"com.laststand.game");
        PlayerSettings.productName = preview!=null?"Last Stand "+preview:"Last Stand";
        PlayerSettings.companyName = "Last Stand";
        PlayerSettings.bundleVersion = "0.13.0";
        PlayerSettings.Android.bundleVersionCode = 130;
        PlayerSettings.Android.targetSdkVersion = (AndroidSdkVersions)36;
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26;
        PlayerSettings.SetScriptingBackend(android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARMv7 | AndroidArchitecture.ARM64;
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
        string folder=preview!=null?"../Builds/"+preview:"../Builds";
        Directory.CreateDirectory(folder);
        string packageName="LastStand-"+PlayerSettings.bundleVersion+(preview!=null?"-"+preview.ToLower():"")+".apk";
        var options = new BuildPlayerOptions { scenes=new[]{path},locationPathName=Path.GetFullPath(Path.Combine(folder,packageName)),target=BuildTarget.Android,targetGroup=BuildTargetGroup.Android,
            extraScriptingDefines=(preview=="Bogoroby" || preview=="Rasy")?new[]{Trial}:new string[0] };
        var report = BuildPipeline.BuildPlayer(options);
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
