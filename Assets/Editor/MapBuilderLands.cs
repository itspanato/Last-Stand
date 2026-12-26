using System.IO;
using UnityEditor;
using UnityEngine;

// Nowe mapy Last Stand. Drogi, osady i obozy leżą tam, gdzie na rozdrożu, bo zasady marszu są wspólne.
// Wynik trafia do Resources/Mapy: prefab, podłoże, minimapa i podgląd na ekranie wyboru.
public static partial class MapBuilder
{
    const string LandFolder="Assets/Resources/Mapy";
    static readonly Land[] AllLands=(Land[])System.Enum.GetValues(typeof(Land));
    static Land[] pictured=AllLands;

    [MenuItem("Last Stand/Mapa/Ułóż bagna i góry od nowa")]
    public static void LandMaps() => MakeLands(Land.Marsh,Land.Mountains);
    static void MakeLands(params Land[] lands)
    {
        Directory.CreateDirectory(LandFolder);
        AssetDatabase.Refresh();
        foreach(var land in lands)
        {
            var map=land switch { Land.Marsh=>MarshLand(),Land.Mountains=>MountainLand(),Land.Mine=>MineLand(),Land.Desert=>DesertLand(),Land.Rift=>RiftLand(),_=>VolcanoLand() };
            PrefabUtility.SaveAsPrefabAsset(map.gameObject,LandFolder+"/Mapa-"+land+".prefab");
            var ground=Bake(map,"Teren-"+land,LandFolder,"LastStand/CampaignGround",8);
            CampaignKit.Dress(ground,land switch { Land.Marsh=>"Bagno",Land.Mountains=>"Gory",Land.Mine=>"Kopalnia",Land.Desert=>"Pustynia",Land.Rift=>"Rozdarcie",_=>"Wulkan" });
            Object.DestroyImmediate(map.gameObject);
        }
        AssetDatabase.SaveAssets();
        pictured=lands;
        try { LandPictures(); } finally { pictured=AllLands; }
    }
    [MenuItem("Last Stand/Mapa/Zrób obrazki map Last Stand")]
    public static void LandPictures() => Pictures(false,true);

    static void Roadwork(Pen p,float rough)
    {
        for(int t=0;t<4;t++)
        {
            float x=Battle.X(t),z=Battle.Z(t),u=Battle.X((t+1)%4),v=Battle.Z((t+1)%4);
            int sx=x<0?-1:1,sz=z<0?-1:1;
            p.Path("Trakt "+t,MapPath.Kind.Road,5.5f,rough,false,x,z,u,v);
            if(t<2) p.Path("Przekątna "+t,MapPath.Kind.Road,5.5f,rough,false,x,z,-x,-z);
            p.Path("Osada "+t,MapPath.Kind.Road,14.6f,.7f,false,x+sx*.6f,z+sz*.4f);
            p.Path("Podwórze "+t,MapPath.Kind.Road,6,.6f,false,x+sx*5,z+sz*3.5f);
            p.Path("Gościniec "+t,MapPath.Kind.Road,2.1f,.3f,true,x+sx*6,z,x+sx*13,z+sz*2.5f,x+sx*24,z+sz*1,x+sx*48,z+sz*4);
            var c=new Camp(t);
            p.Path("Obóz "+t,MapPath.Kind.Road,5.2f,.4f,false,c.TentX,c.TentZ,c.TentX*.9f,c.TentZ*.9f);
        }
        p.Path("Plac",MapPath.Kind.Road,13.4f,.4f,false,0,0);
        p.Path("Bruk",MapPath.Kind.Paving,10.6f,.12f,false,0,0);
    }
    static void Settle(Pen p)
    {
        for(int t=0;t<4;t++)
        {
            float x=Battle.X(t),z=Battle.Z(t);
            int sx=x<0?-1:1,sz=z<0?-1:1;
            string g="Osada "+(t+1);
            p.Reserve(x,z,4.6f);
            for(int l=0;l<3;l++) p.Reserve(Battle.GX(t,l),Battle.GZ(t,l),2.6f);
            p.Put(g,"Wieza",x+sx*5.1f,z+sz*1.2f,0,.92f,t,1.4f);
            p.Put(g,"Studnia",x+sx*2.6f,z+sz*5.2f,0,1,t,.9f);
            p.Put(g,"Chata-A",x+sx*6.2f,z+sz*5.3f,0,1.05f,t,1.5f);
            p.Put(g,"Beczki",x+sx*3.7f,z-sz*3.6f,0,1,t,.7f);
            p.Put(g,"Drewno",x-sx*3.7f,z+sz*4.6f,60*sx,1,t,.8f);
            p.Put(g,"Woz",x+sx*4.4f,z-sz*5.3f,25*sx,1,t,1.1f);
            for(int i=0;i<3;i++) p.Put(g,"Plot",x+sx*(1+i*2.0f),z+sz*(8.2f-.12f*i),sx*sz*3*i,1,t,.5f);
            var c=new Camp(t);
            p.Reserve(c.TentX,c.TentZ,3);
        }
    }

    static MapLayout MarshLand()
    {
        var p=new Pen("Mapa · zalane bagna",true,733);
        Roadwork(p,.5f);
        // Rozlewiska między placem a bocznymi drogami: stąd przychodzi przypływ.
        foreach(int s in new[]{ -1,1 })
        {
            p.Path("Rozlewisko",MapPath.Kind.Water,4.6f,.8f,false,s*10.8f,0,s*13.6f,.4f*s);
            p.Path("Rozlewisko",MapPath.Kind.Water,4.6f,.8f,false,.4f*s,s*10.8f,0,s*13.6f);
            p.Path("Jezioro",MapPath.Kind.Water,9,1.4f,false,s*37,-6*s,s*42,-9*s);
            p.Path("Staw",MapPath.Kind.Water,7,1.3f,false,s*34,10*s);
            p.Path("Odnoga",MapPath.Kind.Water,4,.9f,true,s*42,-9*s,s*52,-14*s,s*70,-12*s);
            p.Path("Staw",MapPath.Kind.Water,7,1.3f,false,s*9,s*33,s*12,s*34);
        }
        p.lines=Lines(p.map);
        Settle(p);
        foreach(int s in new[]{ -1,1 }) foreach(int q in new[]{ -1,1 }) p.Put("Plac","Bagno-Totem",s*7.6f,q*2.9f,0,1.25f,-1,.7f);
        // Latarnie stoją przy brodach, żeby miejsce przypływu było widać także na sucho.
        for(int t=0;t<4;t++)
        {
            var c=new Camp(t);
            bool side=c.x!=0;
            foreach(int s in new[]{ -1,1 }) p.Put("Latarnie","Bagno-Latarnia",side?c.x-Mathf.Sign(c.x)*3.6f:s*5.4f,side?s*5.4f:c.z-Mathf.Sign(c.z)*3.6f,0,1.25f,-1,.5f);
        }
        void Many(string group,int count,float scale,float room,float height,float range,float depth,params string[] assets)
        {
            for(int i=0,made=0;i<900*count && made<count;i++)
            {
                float x=p.R(-range,range),z=p.R(-depth,depth);
                if(!p.Clear(x,z,room,height)) continue;
                p.Put(group,assets[made%assets.Length],x,z,0,scale,-1,room);
                made++;
            }
        }
        Many("Miejsca",4,1.2f,2,3.2f,38,26,"Bagno-Ruina","Bagno-Chata"); Many("Miejsca",6,1.2f,1,2.4f,26,26,"Bagno-Menhir");
        p.Scatter("Woda",16,26,26,1.9f,.1f,.9f,1.25f,"Bagno-Oczko"); p.Scatter("Woda",46,60,40,1.9f,.1f,1,1.5f,"Bagno-Oczko","Bagno-Oczko-Male");
        string[] trees={ "Bagno-Cyprys-A","Bagno-Cyprys-B","Bagno-Cyprys-A","Bagno-Wierzba" };
        Woods(p,90,26,26,1.3f,3,.95f,1.25f,.45f,trees); Woods(p,420,62,41.5f,1.4f,3,1.15f,1.7f,.3f,trees);
        p.Scatter("Drzewa",12,26,26,1.1f,2,.95f,1.2f,"Bagno-Martwe-Drzewo"); p.Scatter("Drzewa",36,60,40,1.1f,2,1,1.4f,"Bagno-Martwe-Drzewo");
        p.Scatter("Runo",60,58,38,1.1f,.5f,.9f,1.3f,"Bagno-Kloda","Bagno-Korzenie");
        p.Scatter("Runo",90,27,27,.6f,.5f,.9f,1.35f,"Bagno-Kepa-A","Bagno-Kepa-B","Bagno-Kepa-A","Bagno-Grzyby"); p.Scatter("Runo",150,60,40,.6f,.5f,1,1.5f,"Bagno-Kepa-A","Bagno-Kepa-B");
        for(int i=0,a=0,c=0;i<30000 && (a<80 || c<44);i++)
        {
            float x=p.R(-56,56),z=p.R(-38,38),w=p.Water(x,z);
            if(p.Road(x,z)<.9f || !p.Free(x,z,.6f)) continue;
            if(a<80 && w>-.25f && w<.35f) { p.Put("Brzeg","Bagno-Tatarak",x,z,p.R(-20,20),p.R(.85f,1.25f),-1,.6f); a++; }
            else if(c<44 && w<-.75f) { p.Put("Brzeg",p.random.Next(5)==0?"Bagno-Bable":"Bagno-Lilie",x,z,p.R(0,360),p.R(.9f,1.35f),-1,.7f); c++; }
        }
        return p.map;
    }

    static MapLayout MountainLand()
    {
        var p=new Pen("Mapa · przełęcz lawin",true,911);
        Roadwork(p,.3f);
        p.lines=Lines(p.map);
        Settle(p);
        // Nad każdym obozem wisi ośnieżony stok, z którego schodzi lawina.
        p.Put("Stoki","Gory-Szczyt-A",0,30.5f,0,1.35f,-1,5); p.Put("Stoki","Gory-Szczyt-B",-7.4f,31.5f,0,1.15f,-1,4); p.Put("Stoki","Gory-Szczyt-B",7.6f,31.5f,0,1.15f,-1,4);
        foreach(int s in new[]{ -1,1 })
        {
            p.Put("Stoki","Gory-Szczyt-A",s*31,1.5f,0,1.25f,-1,5); p.Put("Stoki","Gory-Szczyt-B",s*32.5f,-6.5f,0,1.05f,-1,4); p.Put("Stoki","Gory-Szczyt-B",s*33,8.6f,0,1.1f,-1,4);
            // Od strony kamery stok jest niski, żeby nie zasłaniał obozu.
            p.Put("Stoki","Gory-Grzbiet",s*6,-31,0,1.1f,-1,4.6f);
        }
        for(int t=0;t<4;t++)
        {
            var c=new Camp(t);
            foreach(int s in new[]{ -1,1 }) p.Put("Stoki","Gory-Zaspa",c.TentX+(c.x==0?s*4.2f:0),c.TentZ+(c.z==0?s*4.2f:0),0,1.4f,-1,1);
        }
        foreach(int s in new[]{ -1,1 }) { p.Put("Plac","Gory-Kopczyk",s*7.6f,.2f,0,1.3f,-1,.9f); p.Put("Plac","Gory-Iglica",.1f,s*8.4f,0,.95f,-1,1.1f); }
        for(int i=0;i<11;i++) p.Put("Góry",i%2==0?"Gory-Szczyt-A":"Gory-Szczyt-B",-57+i*11.5f+p.R(-1,1),40+p.R(-1,1),0,p.R(1.4f,1.7f),-1,5);
        for(int i=0;i<6;i++) foreach(int s in new[]{ -1,1 }) { float z=-34+i*12+p.R(-1,1); if(p.Road(s*54,z)>4) p.Put("Góry",i%2==0?"Gory-Grzbiet":"Gory-Szczyt-B",s*54+p.R(-1.5f,1.5f),z,0,p.R(1.15f,1.45f),-1,4.6f); }
        foreach(int s in new[]{ -1,1 }) { p.Put("Szlak","Gory-Schronisko",s*41,s*17,0,1.1f,-1,2.4f); p.Put("Szlak","Gory-Straznica",s*42,-s*13,0,1.15f,-1,1.9f); }
        for(int k=0,made=0;k<400 && made<10;k++)
        {
            float x=p.R(-50,42),z=p.R(-38,34);
            if(!p.Free(x+3.9f,z,5.8f) || p.Road(x,z)<3 || p.Road(x+3.9f,z)<3 || p.Road(x+7.8f,z)<3 || p.Road(x+3.9f,z+2.5f)<2) continue;
            Row(p,"Urwiska",made++%2==0?"Gory-Urwisko-Snieg":"Gory-Urwisko",x,z,3.9f,3);
        }
        p.Scatter("Skały",10,26,26,1.1f,1.6f,.85f,1.1f,"Gory-Iglica"); p.Scatter("Skały",26,60,40,1.2f,1.8f,1,1.5f,"Gory-Iglica");
        p.Scatter("Skały",36,27,27,1,.7f,.8f,1.2f,"Gory-Glazy","Gory-Glaz-Snieg"); p.Scatter("Skały",60,60,40,1.1f,.8f,1,1.6f,"Gory-Glazy","Gory-Glaz-Snieg");
        string[] trees={ "Gory-Swierk-A","Gory-Swierk-B","Gory-Swierk-Hala","Gory-Swierk-Maly" };
        Woods(p,110,26,26,.95f,2.4f,.95f,1.25f,.48f,trees); Woods(p,520,62,41.5f,1.05f,2.6f,1.15f,1.7f,.34f,trees);
        p.Scatter("Drzewa",20,40,30,1.1f,1.6f,.95f,1.2f,"Gory-Sosna-Wiatr");
        p.Scatter("Runo",44,27,27,.7f,.6f,.8f,1.2f,"Gory-Kosodrzewina","Gory-Zaspa"); p.Scatter("Runo",90,60,40,.7f,.6f,1,1.5f,"Gory-Kosodrzewina","Gory-Zaspa");
        p.Scatter("Runo",120,30,30,.35f,.2f,1,1.4f,"Gory-Szarotki","Gory-Szarotki","Trawa-A");
        return p.map;
    }
}
