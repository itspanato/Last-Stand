using System.IO;
using UnityEditor;
using UnityEngine;

// Przykładowe układy krain kampanii. Pokazują zestawy w użyciu i służą jako początek nowej mapy.
public static partial class MapBuilder
{
    const string Campaign="Assets/Kampania";

    [MenuItem("Last Stand/Kampania/Ułóż przykłady od nowa")]
    public static void CampaignSamples()
    {
        foreach(string land in CampaignKit.Lands)
        {
            var map=land=="Gory"?Mountains():land=="Bagno"?Marsh():Fields();
            PrefabUtility.SaveAsPrefabAsset(map.gameObject,Campaign+"/Przyklad-"+land+".prefab");
            Object.DestroyImmediate(map.gameObject);
        }
        CampaignBake();
    }
    [MenuItem("Last Stand/Kampania/Wypiecz teren przykładów")]
    public static void CampaignBake()
    {
        Directory.CreateDirectory(Campaign+"/Baked");
        foreach(string land in CampaignKit.Lands)
        {
            var map=AssetDatabase.LoadAssetAtPath<GameObject>(Campaign+"/Przyklad-"+land+".prefab").GetComponent<MapLayout>();
            string mat=Campaign+"/Baked/Teren-"+land+".mat";
            bool fresh=!File.Exists(mat);
            var m=Bake(map,"Teren-"+land,Campaign+"/Baked","LastStand/CampaignGround");
            // Barwy dobrane ręcznie w materiale nie są nadpisywane przy kolejnym wypieku.
            if(fresh) CampaignKit.Dress(m,land);
        }
        AssetDatabase.SaveAssets();
    }
    public static Vector3 CampaignFocus(string land) => land=="Gory"?new Vector3(-7,0,4):land=="Bagno"?new Vector3(-3,0,-2):new Vector3(-6,0,3);

    static void Row(Pen p,string group,string asset,float x,float z,float dx,int count,float jitter=.2f)
    {
        for(int i=0;i<count;i++) p.Put(group,asset,x+i*dx,z+p.R(-jitter,jitter),p.R(-4,4),p.R(.94f,1.08f),-1,1.8f);
    }
    static void Woods(Pen p,int count,float range,float depth,float room,float height,float lo,float hi,float edge,params string[] trees)
    {
        for(int i=0,made=0;i<count*30 && made<count;i++)
        {
            float x=p.R(-range,range),z=p.R(-depth,depth);
            if(Noise(x*.13f+40,z*.13f+7)<edge || !p.Clear(x,z,room,height)) continue;
            p.Put("Las",trees[p.random.Next(trees.Length)],x,z,p.R(0,360),p.R(lo,hi),-1,room);
            made++;
        }
    }

    static MapLayout Mountains()
    {
        var p=new Pen("Przykład · góry",false,311);
        p.Path("Trakt",MapPath.Kind.Road,5.5f,.3f,true,-64,-9,-40,-8,-24,-3,-8,-4,8,1,24,-1,40,5,64,6);
        p.Path("Ścieżka do kopalni",MapPath.Kind.Road,2.6f,.35f,true,-13,-3.5f,-14,2,-13,6.5f);
        p.Path("Plac przed kopalnią",MapPath.Kind.Road,6.4f,.6f,false,-13,6.2f);
        p.Path("Hala",MapPath.Kind.Road,6.5f,.6f,false,15,-8); p.Path("Droga na halę",MapPath.Kind.Road,2.4f,.35f,true,14,.5f,15,-4,15,-8);
        p.Path("Droga w dolinę",MapPath.Kind.Road,4.4f,.35f,true,-15,-4,-16,-9,-15,-15,-17,-24,-16,-50);
        p.Path("Potok",MapPath.Kind.Water,3.0f,.4f,true,1.5f,11,1,7,-1,3,1,-3,-1,-9,3,-16,1,-26,4,-50);
        p.lines=Lines(p.map);
        p.Put("Przeprawy","Gory-Most-Kamienny",.4f,-1.9f,-19,1,-1,3.6f);
        p.Put("Szlak","Gory-Wodospad",1.5f,12.6f,0,1.15f,-1,3.2f); p.Put("Szlak","Gory-Kopalnia",-13,10.6f,0,1.15f,-1,3.3f);
        for(int i=0;i<2;i++) p.Put("Szlak","Gory-Tory",-13,8.0f-i*2,90,1,-1,.6f);
        p.Put("Szlak","Gory-Wozek",-13,6.3f,90,1.1f,-1,.8f,.12f);
        p.Put("Szlak","Gory-Brama-Skalna",-15.8f,-11.2f,0,1,-1,0); p.Reserve(-19.8f,-11.2f,2); p.Reserve(-11.8f,-11.2f,2);
        p.Put("Szlak","Gory-Schronisko",15,-6.9f,0,1.1f,-1,2.4f); p.Put("Szlak","Gory-Straznica",21,5.2f,0,1.15f,-1,1.9f);
        p.Put("Szlak","Gory-Kopczyk",-9.2f,.6f,0,1.2f,-1,.7f); p.Put("Szlak","Gory-Kopczyk",9,-2.8f,0,1.2f,-1,.7f);
        // Ściana gór za mapą, niższe urwiska przed nią.
        for(int i=0;i<9;i++) p.Put("Góry",i%2==0?"Gory-Szczyt-A":"Gory-Szczyt-B",-46+i*11.5f+p.R(-1,1),23+p.R(-1,2),0,p.R(1.25f,1.5f),-1,5);
        for(int i=0;i<5;i++) p.Put("Góry","Gory-Szczyt-B",-50+i*25+p.R(-2,2),32,0,1.6f,-1,5);
        p.Put("Góry","Gory-Grzbiet",-23.5f,14.5f,3,1.15f,-1,4.6f); p.Put("Góry","Gory-Grzbiet",12.5f,15,-3,1.15f,-1,4.6f); p.Put("Góry","Gory-Szczyt-A",27,14,0,1.1f,-1,4);
        p.Put("Góry","Gory-Grzbiet",-25,-19,0,1.1f,-1,4.6f); p.Put("Góry","Gory-Pagor",20,-18,0,1.2f,-1,3);
        Row(p,"Urwiska","Gory-Urwisko-Snieg",-34,8.2f,3.9f,3); Row(p,"Urwiska","Gory-Urwisko",-30.4f,-11.4f,3.9f,3); Row(p,"Urwiska","Gory-Urwisko-Snieg",8.4f,9.6f,3.9f,2);
        p.Put("Urwiska","Gory-Urwisko",-8.4f,-11.4f,0,1,-1,2); p.Put("Urwiska","Gory-Urwisko-Rog-Snieg",-6.6f,9.6f,0,1,-1,2);
        Row(p,"Urwiska","Gory-Urwisko",22,-12.5f,3.9f,3);
        p.Scatter("Skały",7,28,16,1.1f,1.6f,.9f,1.2f,"Gory-Iglica");
        p.Scatter("Skały",26,30,20,1,.7f,.8f,1.25f,"Gory-Glazy","Gory-Glaz-Snieg");
        Woods(p,130,34,24,.95f,2.4f,.95f,1.35f,.42f,"Gory-Swierk-A","Gory-Swierk-B","Gory-Swierk-Hala","Gory-Swierk-Maly");
        p.Scatter("Drzewa",9,28,16,1.1f,1.6f,.95f,1.2f,"Gory-Sosna-Wiatr");
        p.Scatter("Runo",34,30,20,.7f,.6f,.8f,1.2f,"Gory-Kosodrzewina","Gory-Zaspa");
        p.Scatter("Runo",44,30,20,.35f,.2f,1,1.4f,"Gory-Szarotki","Gory-Szarotki","Trawa-A");
        return p.map;
    }

    static MapLayout Marsh()
    {
        var p=new Pen("Przykład · bagna",false,427);
        p.Path("Grobla",MapPath.Kind.Road,5.5f,.55f,true,-64,4,-40,1,-24,5,-10,0,6,-1,20,4,40,0,64,3);
        p.Path("Wyspa rybaków",MapPath.Kind.Road,6.6f,.8f,false,-6,-10.5f); p.Path("Dojście",MapPath.Kind.Road,2.3f,.45f,true,-6,0,-7,-5,-6,-10);
        p.Path("Święte miejsce",MapPath.Kind.Road,5.6f,.7f,false,13,-9); p.Path("Dojście do ruin",MapPath.Kind.Road,2.2f,.45f,true,13,1,12,-4,13,-9);
        p.Path("Rozlewisko",MapPath.Kind.Water,5.0f,.9f,true,-3,50,-2,24,1,14,0,6,.4f,0,3,-6,3,-14,-2,-22,1,-50);
        p.Path("Jezioro",MapPath.Kind.Water,8.5f,1.4f,false,-15,-14,-13,-17,-6,-18); p.Path("Odnoga",MapPath.Kind.Water,3.4f,.8f,true,1,12,-10,12.5f,-22,16,-40,13,-64,16);
        p.Path("Staw",MapPath.Kind.Water,6.5f,1.3f,false,20,14,24,15.5f); p.Path("Staw południowy",MapPath.Kind.Water,6,1.2f,false,24,-14,28,-13);
        p.lines=Lines(p.map);
        p.Put("Przeprawy","Bagno-Most",.3f,-.9f,-2,1.42f,-1,4);
        p.Put("Rybacy","Bagno-Chata",-6.2f,-9.3f,0,1.2f,-1,2.5f); p.Put("Rybacy","Bagno-Chata",-16.5f,-8.6f,8,1.05f,-1,2.4f);
        p.Put("Rybacy","Bagno-Pomost-Koniec",-9.6f,-13.4f,115,1,-1,1.4f); p.Put("Rybacy","Bagno-Lodka",-13.2f,-14.6f,25,1.05f,-1,1.2f,.02f); p.Put("Rybacy","Bagno-Lodka",2.6f,-9.4f,75,1,-1,1.2f,.02f);
        p.Put("Rybacy","Bagno-Sieci",-3,-10.4f,-12,1.1f,-1,1); p.Put("Rybacy","Beczki",-8.9f,-10.2f,0,1,-1,.7f);
        p.Put("Miejsca","Bagno-Ruina",13,-7.8f,0,1.25f,-1,2); p.Put("Miejsca","Bagno-Totem",10.6f,-10.2f,0,1.2f,-1,.6f); p.Put("Miejsca","Bagno-Totem",15.4f,-10.2f,0,1.2f,-1,.6f);
        p.Put("Miejsca","Bagno-Menhir",-13.4f,6.6f,0,1.3f,-1,1); p.Put("Miejsca","Bagno-Menhir",9.6f,5.8f,60,1.1f,-1,1); p.Put("Miejsca","Bagno-Menhir",24,8.6f,200,1.2f,-1,1);
        foreach(var q in new[]{ new Vector2(-4.4f,3.6f),new Vector2(4.8f,-4.6f),new Vector2(-19,7.2f),new Vector2(-8.9f,-5),new Vector2(15.4f,-3.4f),new Vector2(22,-.6f)}) p.Put("Latarnie","Bagno-Latarnia",q.x,q.y,0,1.25f,-1,.5f);
        p.Scatter("Woda",10,30,18,2.1f,.1f,.9f,1.25f,"Bagno-Oczko"); p.Scatter("Woda",16,30,20,1.2f,.1f,.9f,1.3f,"Bagno-Oczko-Male");
        Woods(p,88,34,24,1.35f,3.0f,1,1.4f,.4f,"Bagno-Cyprys-A","Bagno-Cyprys-B","Bagno-Cyprys-A","Bagno-Wierzba");
        p.Scatter("Drzewa",15,30,20,1.1f,2,.95f,1.25f,"Bagno-Martwe-Drzewo");
        p.Scatter("Runo",22,30,20,1.1f,.5f,.9f,1.2f,"Bagno-Kloda","Bagno-Korzenie");
        p.Scatter("Runo",60,32,21,.6f,.5f,.9f,1.35f,"Bagno-Kepa-A","Bagno-Kepa-B","Bagno-Kepa-A","Bagno-Grzyby");
        // Tatarak przy brzegu, lilie i bąble na wodzie.
        for(int i=0,a=0,c=0;i<14000 && (a<46 || c<30);i++)
        {
            float x=p.R(-34,34),z=p.R(-23,23),w=p.Water(x,z);
            if(p.Road(x,z)<1.4f || !p.Free(x,z,.6f)) continue;
            if(a<46 && w>-.25f && w<.35f) { p.Put("Brzeg","Bagno-Tatarak",x,z,p.R(-20,20),p.R(.85f,1.25f),-1,.6f); a++; }
            else if(c<30 && w<-.75f) { p.Put("Brzeg",p.random.Next(5)==0?"Bagno-Bable":"Bagno-Lilie",x,z,p.R(0,360),p.R(.9f,1.35f),-1,.7f); c++; }
        }
        return p.map;
    }

    static MapLayout Fields()
    {
        var p=new Pen("Przykład · pola",false,533);
        p.Path("Trakt",MapPath.Kind.Road,5.5f,.28f,true,-64,-5,-40,-6,-22,-3,-6,-5,10,-3,26,-6,44,-3,64,-5);
        p.Path("Droga polna",MapPath.Kind.Road,2.4f,.3f,true,-3,-4,-4,3,-3,10,-5,18,-3,46); p.Path("Podwórze",MapPath.Kind.Road,10,.7f,false,-9,3.2f,-6,3.4f); p.Path("Wjazd",MapPath.Kind.Road,7,.4f,false,-9,-1,-6,-1);
        p.Path("Droga do sadu",MapPath.Kind.Road,2.2f,.3f,true,12,-3,13,-8,12,-14,14,-46);
        p.Path("Rzeczka",MapPath.Kind.Water,2.8f,.35f,true,26,50,24,24,20,12,19,3,17.5f,-4.5f,20,-12,19,-22,23,-50);
        p.lines=Lines(p.map);
        p.Put("Przeprawy","Most",17.8f,-3.9f,8,1,-1,3.4f);
        p.Put("Gospodarstwo","Pola-Stodola",-12.2f,5.2f,0,1.15f,-1,2.6f); p.Put("Gospodarstwo","Pola-Chalupa",-6.9f,6.4f,0,1.15f,-1,2.1f); p.Put("Gospodarstwo","Pola-Spichlerz",-15.6f,1.6f,0,1,-1,1.3f);
        p.Put("Gospodarstwo","Pola-Woz-Siano",-9.4f,1.6f,18,1.05f,-1,1.3f); p.Put("Gospodarstwo","Pola-Kosze",-5.2f,3.3f,0,1.15f,-1,.8f); p.Put("Gospodarstwo","Pola-Plug",-12.8f,1.2f,30,1.1f,-1,.9f); p.Put("Gospodarstwo","Studnia",-6.6f,1.2f,0,1,-1,.8f);
        p.Put("Gospodarstwo","Pola-Bele",-15.8f,4.8f,0,1.05f,-1,1.1f); p.Put("Gospodarstwo","Pola-Kapliczka",-.2f,-.3f,0,1.2f,-1,.8f); p.Put("Gospodarstwo","Pola-Ule",3,10.9f,0,1.15f,-1,1.2f);
        void Block(float x,float z,int w,int h,params string[] beds)
        {
            for(int i=0;i<w;i++) for(int j=0;j<h;j++) p.Put("Zagony",beds[(i+j*w)%beds.Length],x+i*4.3f,z+j*3.4f,0,1,-1,2.5f);
        }
        Block(2.2f,2.6f,3,2,"Pola-Zboze","Pola-Zboze","Pola-Slonecznik"); Block(-27,9.6f,2,2,"Pola-Zniwa"); Block(-27,1.6f,2,2,"Pola-Kapusta","Pola-Dynie");
        Block(-24,-11.6f,3,1,"Pola-Zboze"); Block(-24,-15,3,1,"Pola-Zniwa","Pola-Zboze","Pola-Zniwa"); Block(-6.4f,-13.6f,3,2,"Pola-Winnica"); Block(24.5f,3,2,2,"Pola-Zaorane","Pola-Slonecznik"); Block(24,-12.6f,2,2,"Pola-Zboze"); Block(2,14.6f,3,2,"Pola-Zaorane","Pola-Kapusta");
        p.Put("Zagony","Pola-Strach",4.4f,4.3f,0,1.2f,-1,0); p.Put("Zagony","Pola-Strach",-17.6f,-13.3f,0,1.2f,-1,0);
        for(int i=0;i<4;i++) for(int j=0;j<3;j++)   // sad w rzędach
            if(p.Free(-15.6f+i*2.9f,12.6f+j*3,1)) p.Put("Sad",(i+j)%3==0?"Pola-Grusza":"Pola-Jablon",-15.6f+i*2.9f+p.R(-.15f,.15f),12.6f+j*3,p.R(0,360),1.1f,-1,1.1f);
        for(int i=0;i<15;i++) { float x=-32+i*4.4f; if(p.Free(x,-.9f,.7f) && p.Water(x,-.9f)>1 && p.Road(x,-.9f)>.5f) p.Put("Aleja","Pola-Topola",x,-.9f,p.R(0,360),p.R(1,1.2f),-1,.7f); }
        for(int i=0;i<2;i++) p.Put("Miedze","Pola-Zywoplot",6.6f+i*2.9f,-7.3f,p.R(-3,3),1,-1,1); for(int i=0;i<5;i++) p.Put("Miedze","Pola-Murek",-31+i*2.9f,-8.6f,p.R(-3,3),1,-1,1);
        p.Put("Miedze","Pola-Brama",-3.6f,12.4f,0,1.1f,-1,0);
        foreach(var q in new[]{ new Vector2(-30,6.6f),new Vector2(22.4f,9),new Vector2(9.6f,-9.6f),new Vector2(-1.4f,-19)}) if(p.Free(q.x,q.y,1)) p.Put("Gospodarstwo","Pola-Stog",q.x,q.y,p.R(0,360),1.1f,-1,1.1f);
        for(int i=0,a=0;i<9000 && a<13;i++) { float x=p.R(14,30),z=p.R(-22,22),w=p.Water(x,z); if(w>.6f && w<1.6f && p.Road(x,z)>1.4f && p.Free(x,z,1)) { p.Put("Brzeg",a%3==0?"Trzciny":"Pola-Wierzba",x,z,p.R(0,360),p.R(1,1.25f),-1,1); a++; } }
        Woods(p,55,34,24,1.1f,2.3f,1,1.35f,.55f,"Drzewo-A","Drzewo-B","Pola-Topola","Pola-Jablon");
        p.Scatter("Runo",14,30,20,.8f,.6f,.95f,1.2f,"Pola-Snopy","Krzak","Skala-B");
        p.Scatter("Runo",70,32,22,.5f,.2f,.9f,1.4f,"Pola-Maki","Pola-Trawa","Pola-Maki","Kwiaty");
        return p.map;
    }
}
