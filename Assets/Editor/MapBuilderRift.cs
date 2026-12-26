using UnityEditor;
using UnityEngine;

// Rozdarcie: kraina, która sama walczy ze wszystkimi. Drogi, osady i obozy leżą tam, gdzie na każdej mapie.
public static partial class MapBuilder
{
    [MenuItem("Last Stand/Mapa/Ułóż Rozdarcie od nowa")]
    public static void RiftMap() => MakeLands(Land.Rift);
    // -executeMethod MapBuilder.RiftAndPlayer -shots <katalog> -quit
    public static void RiftAndPlayer() { CampaignKit.Import(); RiftMap(); Shots.Player(); }

    static MapLayout RiftLand()
    {
        var p=new Pen("Mapa · rozdarcie",true,3167);
        Roadwork(p,.7f);
        // Przepaście biegną tylko poza drogami. Dno na skrzyżowaniu rysuje gra, bo rośnie z każdym trzęsieniem.
        foreach(int s in new[]{ -1,1 })
        {
            p.Path("Przepaść",MapPath.Kind.Water,2.8f,1.1f,false,s*8,44,s*11,36,s*7,31,s*15,28,s*24,31.5f,s*33,27,s*36,18,s*33,11);
            p.Path("Przepaść",MapPath.Kind.Water,3.4f,1.2f,false,s*31,-9,s*36,-5,s*40,-9,s*48,-7,s*58,-13,s*72,-11);
            p.Path("Przepaść",MapPath.Kind.Water,2.4f,1,false,s*5,-29,s*11,-32,s*18,-29.5f,s*27,-33,s*33,-31,s*40,-37);
            p.Path("Pęknięcie",MapPath.Kind.Water,1.5f,.6f,false,s*10,1.6f*s,s*12.2f,-.4f*s,s*14.2f,.8f*s);
            p.Path("Pęknięcie",MapPath.Kind.Water,1.4f,.6f,false,-1.6f*s,s*10.2f,.6f*s,s*11.8f,-.4f*s,s*14);
        }
        p.lines=Lines(p.map);
        Settle(p);
        p.Put("Dno","Rozdarcie-Otchlan",0,0,0,4.6f,-1,0,.012f);
        foreach(int s in new[]{ -1,1 })
        {
            p.Put("Plac","Rozdarcie-Luk",s*8.6f,2.6f,0,.95f,-1,1.5f); p.Put("Plac","Rozdarcie-Krysztal-B",s*9.4f,-2.3f,0,1,-1,.8f);
            p.Put("Plac","Rozdarcie-Krysztal-Maly",s*2.3f,8.7f,0,1.2f,-1,.5f); p.Put("Plac","Rozdarcie-Krysztal-Maly",s*2.2f,-9,0,1.2f,-1,.5f);
            // Skały wiszące nad przepaściami.
            p.Put("Wyspy","Rozdarcie-Wyspa-A",s*36.5f,-6.5f,0,1.5f,-1,2.6f); p.Put("Wyspy","Rozdarcie-Wyspa-B",s*43,-10.5f,0,1.6f,-1,2);
            p.Put("Wyspy","Rozdarcie-Wyspa-A",s*13,31.5f,0,1.35f,-1,2.4f); p.Put("Wyspy","Rozdarcie-Wyspa-B",s*34.5f,20.5f,0,1.6f,-1,2);
            p.Put("Ruiny","Rozdarcie-Ruina",s*31.5f,1.5f*s,0,1.25f,-1,2.2f); p.Put("Ruiny","Rozdarcie-Kolumna",s*30.5f,5.4f,0,1.2f,-1,1.3f);
        }
        p.Put("Ruiny","Rozdarcie-Luk",0,31.5f,0,1.6f,-1,2.6f); p.Put("Ruiny","Rozdarcie-Krysztal-A",-4.2f,33.4f,0,1.5f,-1,1.6f); p.Put("Ruiny","Rozdarcie-Krysztal-A",4.4f,33,0,1.35f,-1,1.6f);
        for(int i=0;i<11;i++) { float x=-57+i*11.5f+p.R(-1,1); if(p.Water(x,41)>3) p.Put("Góry","Rozdarcie-Grzbiet",x,41+p.R(-1,1),0,p.R(1.4f,1.7f),-1,5); }
        for(int i=0;i<6;i++) foreach(int s in new[]{ -1,1 }) { float z=-34+i*12+p.R(-1,1); if(p.Road(s*55,z)>4 && p.Water(s*55,z)>3.5f && p.Free(s*55,z,4.4f)) p.Put("Góry","Rozdarcie-Grzbiet",s*55,z,0,p.R(1.1f,1.35f),-1,4.4f); }
        Cliffs(p,9,52,"Rozdarcie-Urwisko","Rozdarcie-Urwisko-B");
        Strew(p,"Ruiny",2,1,2.1f,2.2f,26,26,"Rozdarcie-Ruina"); Strew(p,"Ruiny",8,1.3f,2.3f,2.8f,54,36,"Rozdarcie-Ruina","Rozdarcie-Luk","Rozdarcie-Kolumna");
        p.Scatter("Płyty",12,26,26,1.7f,1.1f,.85f,1.05f,"Rozdarcie-Plyta"); p.Scatter("Płyty",34,60,40,1.8f,1.2f,1,1.5f,"Rozdarcie-Plyta");
        p.Scatter("Kryształy",12,26,26,1.1f,2,.75f,1,"Rozdarcie-Krysztal-A","Rozdarcie-Krysztal-B"); p.Scatter("Kryształy",40,60,40,1.2f,2.2f,1,1.5f,"Rozdarcie-Krysztal-A","Rozdarcie-Krysztal-B");
        p.Scatter("Skały",12,26,26,1,2.2f,.8f,1,"Rozdarcie-Iglica","Rozdarcie-Kolumna"); p.Scatter("Skały",30,60,40,1.1f,2.4f,1,1.5f,"Rozdarcie-Iglica");
        p.Scatter("Skały",34,27,27,1,.7f,.8f,1.2f,"Rozdarcie-Glazy"); p.Scatter("Skały",56,60,40,1.1f,.8f,1,1.6f,"Rozdarcie-Glazy");
        p.Scatter("Szczeliny",18,26,26,1.2f,.1f,.9f,1.2f,"Rozdarcie-Szczelina-A","Rozdarcie-Szczelina-B"); p.Scatter("Szczeliny",50,60,40,1.5f,.1f,1.1f,1.9f,"Rozdarcie-Szczelina-A","Rozdarcie-Szczelina-B");
        string[] trees={ "Rozdarcie-Drzewo-A","Rozdarcie-Kikut","Rozdarcie-Drzewo-B" };
        Woods(p,70,26,26,.95f,2.4f,.95f,1.2f,.46f,trees); Woods(p,260,62,41.5f,1.1f,2.6f,1.15f,1.6f,.35f,trees);
        p.Scatter("Runo",40,28,28,.5f,.6f,.9f,1.3f,"Rozdarcie-Krysztal-Maly"); p.Scatter("Runo",130,30,30,.4f,.2f,1,1.5f,"Rozdarcie-Trawa"); p.Scatter("Runo",150,60,40,.5f,.2f,1.2f,1.8f,"Rozdarcie-Trawa");
        return p.map;
    }
}
