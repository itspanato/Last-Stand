using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

public static class HomelandChecks
{
    static void Check(bool success,string label)
    {
        if(!success) throw new InvalidOperationException("Krainy: "+label);
    }

    [MenuItem("Last Stand/Mapa/Sprawdź krainy")]
    public static void Validate()
    {
        var art=GameArt.Load();
        Check(Resources.Load<Texture2D>("LandGrain"),"brak tekstury detali");
        foreach(var name in new[]{"LastStand/Ground","LastStand/Toon","LastStand/LandCover"})
        {
            var shader=Shader.Find(name);
            Check(shader && !ShaderUtil.ShaderHasError(shader),name);
        }
        foreach(var key in new[]{"LandMycelium","LandTaint"})
        {
            var mat=Resources.Load<Material>(key);
            Check(mat && mat.enableInstancing && mat.shader.name=="LastStand/LandCover" &&
                  mat.GetTexture("_Palette") && mat.GetTexture("_Grain"),"materiał "+key);
        }
        foreach(var four in new[]{true,false})
        {
            var regions=new Homelands(four);
            var races=new Race[4];
            float Sample(Race race,float x,float z) => regions.Weight(race,x,z);
            float Any(float x,float z) { float sum=0; foreach(var r in Races.All) sum+=Sample(r,x,z); return sum; }
            Check(regions.ground.GetVectorArray("_RealmColor").Length==32,"barwy narożników");
            for(int i=0;i<Races.Count;i++)
            {
                for(int t=0;t<4;t++) races[t]=Races.All[(t+i)%Races.Count];
                regions.Paint(races);
                for(int t=0;t<(four?4:2);t++)
                {
                    float x=four?Battle.X(t):t==0?-14:14,z=four?Battle.Z(t):0;
                    Check(Sample(races[t],x,z)>.99f && Any(x,z)<1.01f,"pod zamkiem "+t);
                    if(four) for(int lane=0;lane<3;lane++)
                        Check(Sample(races[t],Battle.GX(t,lane),Battle.GZ(t,lane))>.95f,"koszary "+t);
                }
                Check(Any(0,0)==0 && Any(0,four?7.55f:4)==0,"środek");
                Check(four?Sample(races[1],-19,7)>.6f:Sample(races[1],2,10)>.5f,"rzeka");
            }
            regions.Paint(new[]{Race.Demons,Race.Demons,Race.Demons,Race.Demons});
            Check(Any(0,0)==0 && Sample(Race.Undead,Battle.X(1),Battle.Z(1))==0,"środek po zmianie obsady");
            regions.Release();
        }
        foreach(var race in Races.All)
        foreach(string name in new[]{"Drzewo-A","Drzewo-B","Drzewo-Jesien","Swierk-A","Swierk-B","Swierk-Maly"})
        {
            var model=Grove.Tree(art,race,name);
            Check((race==Race.Humans)==(model==art[name]),"model "+race);
            Check(model==Grove.Tree(art,race,name) && model.mesh.GetIndexCount(0)>0,"pamięć podręczna "+name);
        }
        Debug.Log("Homeland checks passed");
    }

    // Uruchom z -batchmode -executeMethod HomelandChecks.Pictures -shots <katalog>, bez -quit.
    // Jeden widok w klatce, żeby nie nakładać na siebie wywołań Graphics.RenderMesh.
    public static void Pictures()
    {
        if(!Application.isBatchMode) throw new InvalidOperationException("Tylko w trybie wsadowym");
        Validate();
        BattleChecks.Run();
        Debug.Log("Battle checks passed");
        var pipeline=AssetDatabase.LoadAssetAtPath<RenderPipelineAsset>("Assets/Settings/Mobile_RPAsset.asset");
        GraphicsSettings.defaultRenderPipeline=pipeline;
        QualitySettings.renderPipeline=pipeline;
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        var cam=new GameObject("Kamera krain").AddComponent<Camera>();
        cam.tag="MainCamera";
        cam.orthographic=true;
        cam.nearClipPlane=.1f;
        cam.farClipPlane=220;
        cam.transform.rotation=Quaternion.Euler(58,0,0);
        var board=new Battlefield(true);
        var duel=new Battlefield(false);
        var sides=new[]{Race.Humans,Race.Demons,Race.Fungi,Race.Stones};
        int index=0;
        void Picture()
        {
            try
            {
                bool full=index==0,four=index<=Races.Count;
                var field=four?board:duel;
                if(!full && four) sides[1]=Races.All[index-1];
                if(!four) { sides[0]=Race.Stones; sides[1]=Race.Undead; }
                var sim=new Battle(UnitProfile.Read(),Opening.Army,four,false,sides);
                sim.Choose(0,Races.Pick(sides[0],Perk.Order));
                sim.ClearUnits();
                var aim=full?Vector3.zero:four?new Vector3(-19,0,16):new Vector3(0,0,1);
                int width=full?2048:1600,height=full?1536:1000;
                cam.aspect=width/(float)height;
                cam.orthographicSize=full?28:four?11.8f:13;
                cam.transform.position=aim-cam.transform.forward*105;
                field.Snap();
                field.Sync(sim);
                var name=new[]{"Mapa","Ludzie","Grzybnia","Kamienny-Krag","Demony","Nieumarli","Bogoroby","Roj","Siec","Lowcy","Bezcielesni","Paladyni","Ksiezyc","Pojedynek"}[index];
                Shots.Save(cam,width,height,name);
                Debug.Log($"Zdjęcie {name}, {field.Triangles} trójkątów");
                if(++index==Races.Count+2)
                {
                    EditorApplication.update-=Picture;
                    EditorApplication.Exit(0);
                }
                else EditorApplication.QueuePlayerLoopUpdate();
            }
            catch(Exception e)
            {
                Debug.LogException(e);
                EditorApplication.Exit(1);
            }
        }
        EditorApplication.update+=Picture;
    }
}
