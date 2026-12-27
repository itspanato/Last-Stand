using UnityEditor;
using UnityEngine;

// Śnieżyca: zamarznięte pustkowie. Zamieć i widoczność rysuje gra, tu są tylko ziemia i to, co na niej stoi.
public static partial class MapBuilder
{
    [MenuItem("Last Stand/Mapa/Ułóż Śnieżycę od nowa")]
    public static void BlizzardMap() => MakeLands(Land.Blizzard);
    // -executeMethod MapBuilder.BlizzardAndPlayer -shots <katalog> -quit
    public static void BlizzardAndPlayer() { CampaignKit.Import(); BlizzardMap(); Shots.Player(); }

    static MapLayout BlizzardLand()
    {
        var p=new Pen("Mapa · śnieżyca",true,4211);
        Roadwork(p,.45f);
        // Zamarznięta rzeka i jeziora leżą poza drogami, więc nikt po nich nie chodzi.
        foreach(int s in new[]{ -1,1 })
        {
            p.Path("Rzeka",MapPath.Kind.Water,4.2f,1,true,s*6,44,s*9,36,s*7.5f,31,s*16,28.5f,s*25,31,s*34,27,s*37,18,s*46,13,s*60,15);
            p.Path("Jezioro",MapPath.Kind.Water,7.5f,1.3f,false,s*36,-6,s*42,-9);
            p.Path("Rzeka",MapPath.Kind.Water,3.6f,.9f,true,s*42,-9,s*52,-14,s*70,-12);
            p.Path("Jezioro",MapPath.Kind.Water,6.5f,1.2f,false,s*10,-32,s*16,-33.5f);
        }
        p.Path("Lód",MapPath.Kind.Water,3.6f,.8f,false,-12.6f,.4f,-10.2f,-.2f);
        p.lines=Lines(p.map);
        Settle(p);
        // Między placem a obozami: statek w lodzie, obóz wędrowców, lodowe iglice i kości.
        p.Put("Plac","Sniezyca-Wrak",-11.2f,.5f,0,.95f,-1,3);
        p.Put("Plac","Sniezyca-Iglo",11.6f,1.3f,0,1.05f,-1,1.5f); p.Put("Plac","Sniezyca-Sanie",10.1f,-1.5f,0,1,-1,1.2f);
        p.Put("Plac","Sniezyca-Lod-A",.9f,11.3f,0,1.15f,-1,1.2f); p.Put("Plac","Sniezyca-Lod-B",-1.4f,10.2f,0,1.1f,-1,.9f);
        p.Put("Plac","Sniezyca-Kosci",.2f,-10.8f,0,1,-1,2);
        foreach(int s in new[]{ -1,1 })
        {
            p.Put("Plac","Sniezyca-Latarnia",s*7.5f,2.7f,0,1.15f,-1,.5f); p.Put("Plac","Sniezyca-Latarnia",s*2.6f,-7.8f,0,1.15f,-1,.5f);
            p.Put("Szlak","Sniezyca-Iglo",s*41,3.5f,0,1.3f,-1,2); p.Put("Szlak","Sniezyca-Sanie",s*38,1.6f,0,1.2f,-1,1.3f);
        }
        p.Put("Szlak","Sniezyca-Wrak",-33,-32,0,1.25f,-1,4); p.Put("Szlak","Sniezyca-Wrak",20,33.5f,0,1.2f,-1,4); p.Put("Szlak","Sniezyca-Kosci",31.5f,-30,0,1.35f,-1,2.6f);
        // Latarnie przy obozach pokazują drogę.
        for(int t=0;t<4;t++)
        {
            var c=new Camp(t);
            bool side=c.x!=0;
            foreach(int s in new[]{ -1,1 }) p.Put("Latarnie","Sniezyca-Latarnia",side?c.x-Mathf.Sign(c.x)*3.6f:s*5.4f,side?s*5.4f:c.z-Mathf.Sign(c.z)*3.6f,0,1.2f,-1,.5f);
        }
        for(int i=0;i<11;i++) { float x=-57+i*11.5f+p.R(-1,1); if(p.Water(x,41)>3) p.Put("Góry","Sniezyca-Grzbiet",x,41+p.R(-1,1),0,p.R(1.4f,1.7f),-1,5); }
        for(int i=0;i<6;i++) foreach(int s in new[]{ -1,1 }) { float z=-34+i*12+p.R(-1,1); if(p.Road(s*55,z)>4 && p.Water(s*55,z)>3.5f && p.Free(s*55,z,4.4f)) p.Put("Góry","Sniezyca-Grzbiet",s*55,z,0,p.R(1.1f,1.35f),-1,4.4f); }
        Cliffs(p,10,52,"Sniezyca-Urwisko-Lod","Sniezyca-Urwisko");
        Strew(p,"Miejsca",4,1.2f,1,2.2f,28,28,"Sniezyca-Kopiec"); Strew(p,"Miejsca",7,1.3f,2.2f,2.4f,54,36,"Sniezyca-Kopiec","Sniezyca-Kosci","Sniezyca-Iglo");
        p.Scatter("Lód",9,26,26,1.1f,2,.75f,1,"Sniezyca-Lod-A","Sniezyca-Lod-B"); p.Scatter("Lód",30,60,40,1.2f,2.4f,1,1.5f,"Sniezyca-Lod-A","Sniezyca-Lod-B");
        p.Scatter("Skały",22,27,27,1,.7f,.8f,1.1f,"Sniezyca-Glaz"); p.Scatter("Skały",44,60,40,1.1f,.8f,1,1.6f,"Sniezyca-Glaz");
        string[] trees={ "Sniezyca-Swierk-A","Sniezyca-Swierk-B","Sniezyca-Swierk-A","Sniezyca-Swierk-Maly" };
        Woods(p,95,26,26,.95f,2.4f,.95f,1.22f,.46f,trees); Woods(p,420,62,41.5f,1.05f,2.6f,1.15f,1.65f,.34f,trees);
        p.Scatter("Drzewa",12,27,27,1,1.8f,.95f,1.15f,"Sniezyca-Martwe-Drzewo"); p.Scatter("Drzewa",34,60,40,1.1f,2,1.1f,1.5f,"Sniezyca-Martwe-Drzewo");
        p.Scatter("Zaspy",50,27,27,.9f,.4f,.8f,1.2f,"Sniezyca-Zaspa-B","Sniezyca-Zaspa-A"); p.Scatter("Zaspy",110,60,40,1.1f,.4f,1,1.7f,"Sniezyca-Zaspa-A","Sniezyca-Zaspa-B");
        p.Scatter("Runo",60,30,30,.4f,.2f,1,1.5f,"Sniezyca-Trawa"); p.Scatter("Runo",90,60,40,.5f,.2f,1.2f,1.8f,"Sniezyca-Trawa");
        // Kry przy brzegach rzeki i jezior.
        for(int i=0,n=0;i<30000 && n<34;i++)
        {
            float x=p.R(-56,56),z=p.R(-38,38),w=p.Water(x,z);
            if(p.Road(x,z)<1.4f || w<-.5f || w>.5f || !p.Free(x,z,1.5f)) continue;
            p.Put("Brzeg","Sniezyca-Kry",x,z,p.R(-20,20),p.R(.75f,1.15f),-1,1.2f); n++;
        }
        return p.map;
    }
}
