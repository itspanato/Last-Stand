using UnityEditor;
using UnityEngine;

// Stara kopalnia, pustynia i wulkan. Układ dróg, osad i obozów jest wspólny ze wszystkimi mapami Last Stand.
public static partial class MapBuilder
{
    [MenuItem("Last Stand/Mapa/Ułóż kopalnię, pustynię i wulkan od nowa")]
    public static void ThreeMaps() => MakeLands(Land.Mine,Land.Desert,Land.Volcano);
    public static void ThreeAndPlayer() { ImportThree(); Shots.Player(); }
    // -executeMethod MapBuilder.ImportThree -shots <katalog> -quit
    public static void ImportThree() { CampaignKit.Import(); ThreeMaps(); }

    // Duże elementy w losowych wolnych miejscach, zawsze przodem do kamery.
    static void Strew(Pen p,string group,int count,float scale,float room,float height,float range,float depth,params string[] assets)
    {
        for(int i=0,made=0;i<900*count && made<count;i++)
        {
            float x=p.R(-range,range),z=p.R(-depth,depth);
            if(!p.Clear(x,z,room,height)) continue;
            p.Put(group,assets[made%assets.Length],x,z,0,scale*p.R(.95f,1.08f),-1,room);
            made++;
        }
    }
    static void Cliffs(Pen p,int count,float range,params string[] assets)
    {
        for(int k=0,made=0;k<600 && made<count;k++)
        {
            float x=p.R(-range,range-8),z=p.R(-38,34);
            if(!p.Free(x+3.9f,z,5.8f)) continue;
            bool clear=true;
            for(int i=0;i<3;i++) clear&=p.Road(x+i*3.9f,z)>2.8f && p.Road(x+i*3.9f,z+2)>1.4f && p.Water(x+i*3.9f,z)>2.4f;
            if(clear) Row(p,"Urwiska",assets[made++%assets.Length],x,z,3.9f,3);
        }
    }

    static MapLayout MineLand()
    {
        var p=new Pen("Mapa · stara kopalnia",true,1423);
        Roadwork(p,.4f);
        // Plac przed szybem i droga na hałdy.
        p.Path("Plac kopalni",MapPath.Kind.Road,7.4f,.5f,false,0,8.4f);
        foreach(int s in new[]{ -1,1 })
        {
            p.Path("Zalane wyrobisko",MapPath.Kind.Water,6.4f,1.1f,false,s*36,-7*s,s*41,-8*s);
            p.Path("Zalane wyrobisko",MapPath.Kind.Water,5.2f,1,false,s*10,s*33);
        }
        p.lines=Lines(p.map);
        Settle(p);
        p.Put("Kopalnia","Kopalnia-Szyb",0,8.3f,0,1.02f,-1,4.4f);
        for(int i=0;i<4;i++) p.Put("Kopalnia","Gory-Tory",0,6.1f-i*.98f,90,1,-1,.4f);
        p.Put("Kopalnia","Kopalnia-Skrzynie",3.9f,6.5f,0,1,-1,.8f); p.Put("Kopalnia","Kopalnia-Stemple",-4,6.5f,0,1.1f,-1,.8f);
        foreach(int s in new[]{ -1,1 }) p.Put("Kopalnia","Kopalnia-Zyla",s*7.7f,-.1f,s*20,1.05f,-1,1);
        // Zachodnie i wschodnie pole między placem a drogą: hałdy, żuraw i boczny tor.
        p.Put("Hałdy","Kopalnia-Zuraw",-11.8f,1.7f,0,1.15f,-1,1.6f); p.Put("Hałdy","Kopalnia-Halda",-13.4f,-1.2f,0,1,-1,1.5f); p.Put("Hałdy","Kopalnia-Wozek",-10.6f,-1.2f,20,1.1f,-1,.7f);
        p.Put("Hałdy","Kopalnia-Dom",12.6f,1.5f,0,1.15f,-1,1.9f); p.Put("Hałdy","Kopalnia-Skrzynie",10.4f,-.7f,0,1.05f,-1,.8f); p.Put("Hałdy","Kopalnia-Stemple",13,-1.6f,0,1.1f,-1,.9f);
        // Południe jest niskie, żeby nie zasłaniać placu.
        p.Put("Hałdy","Kopalnia-Halda",-1.8f,-12,0,1.05f,-1,1.6f); p.Put("Hałdy","Kopalnia-Wozek",1.3f,-11.4f,-15,1.1f,-1,.7f); p.Put("Hałdy","Kopalnia-Zyla",3.4f,-13,0,1,-1,1.1f);
        // Wyrobisko schodzi tarasami za północną drogą.
        for(int i=0;i<5;i++) { p.Put("Wyrobisko",i%2==0?"Kopalnia-Skarpa":"Kopalnia-Skarpa-B",-9.4f+i*4.7f,29,0,1.05f,-1,2.4f); p.Put("Wyrobisko",i%2==1?"Kopalnia-Skarpa":"Kopalnia-Skarpa-B",-9.4f+i*4.7f+p.R(-.4f,.4f),33.4f,0,1.15f,-1,2.4f); }
        foreach(int s in new[]{ -1,1 }) { p.Put("Wyrobisko","Kopalnia-Zuraw",s*13.4f,30,0,1.25f,-1,1.6f); p.Put("Osiedle","Kopalnia-Dom",s*32,3.5f*s,0,1.2f,-1,2); p.Put("Osiedle","Kopalnia-Dom",s*35.5f,7.4f*s,0,1.2f,-1,2); }
        Strew(p,"Osiedle",6,1.15f,2,3,48,34,"Kopalnia-Dom","Kopalnia-Halda","Kopalnia-Zuraw");
        Cliffs(p,9,52,"Kopalnia-Skarpa","Kopalnia-Skarpa-B");
        for(int i=0;i<11;i++) p.Put("Góry",i%2==0?"Gory-Pagor":"Gory-Grzbiet",-57+i*11.5f+p.R(-1,1),41+p.R(-1,1),0,p.R(1.5f,1.8f),-1,4);
        p.Scatter("Ruda",14,26,26,1.2f,1,.85f,1.1f,"Kopalnia-Zyla"); p.Scatter("Ruda",30,60,40,1.2f,1,1,1.4f,"Kopalnia-Zyla","Kopalnia-Halda");
        p.Scatter("Skały",40,27,27,1,.7f,.8f,1.2f,"Kopalnia-Glazy"); p.Scatter("Skały",60,60,40,1.1f,.8f,1,1.6f,"Kopalnia-Glazy");
        string[] trees={ "Drzewo-Jesien","Swierk-A","Drzewo-Jesien","Swierk-B","Drzewo-Jesien","Swierk-Maly" };
        Woods(p,90,26,26,1,2.4f,.95f,1.25f,.46f,trees); Woods(p,430,62,41.5f,1.1f,2.6f,1.15f,1.7f,.32f,trees);
        p.Scatter("Runo",60,27,27,.7f,.5f,.9f,1.3f,"Kopalnia-Krzak","Pniak"); p.Scatter("Runo",90,60,40,.7f,.5f,1,1.5f,"Kopalnia-Krzak","Kopalnia-Krzak","Pniak");
        p.Scatter("Runo",150,30,30,.35f,.2f,1,1.5f,"Kopalnia-Trawa"); p.Scatter("Runo",120,60,40,.4f,.2f,1.2f,1.8f,"Kopalnia-Trawa");
        return p.map;
    }

    static MapLayout DesertLand()
    {
        var p=new Pen("Mapa · pustynia",true,1877);
        Roadwork(p,.6f);
        // Oazy: mała po zachodniej i wschodniej stronie placu, duże za obozami.
        foreach(int s in new[]{ -1,1 })
        {
            p.Path("Oaza",MapPath.Kind.Water,3.6f,.6f,false,s*11.2f,-.2f*s,s*12.6f,.5f*s);
            p.Path("Oaza",MapPath.Kind.Water,8,1.2f,false,s*36,7*s,s*41,8*s);
            p.Path("Oaza",MapPath.Kind.Water,5,1,false,-s*12,s*33);
        }
        p.lines=Lines(p.map);
        Settle(p);
        foreach(int s in new[]{ -1,1 })
        {
            p.Put("Plac","Pustynia-Obelisk",s*7.7f,1.9f,0,1,-1,.8f); p.Put("Plac","Pustynia-Rekaw",s*7.5f,-2.7f,0,1.1f,-1,.5f);
            p.Put("Oaza","Pustynia-Palma-A",s*11-1.2f,2.5f,0,1.1f,-1,.9f); p.Put("Oaza","Pustynia-Palma-B",s*13.6f,2.4f,0,1.1f,-1,.9f); p.Put("Oaza","Pustynia-Palma-Mala",s*9.6f,-2.2f,0,1.1f,-1,.6f); p.Put("Oaza","Pustynia-Palma-Mala",s*13.8f,-2.4f,80,1.15f,-1,.6f);
            p.Put("Karawana","Pustynia-Namiot",s*31.5f,-1.5f*s,0,1.2f,-1,1.9f); p.Put("Karawana","Pustynia-Namiot",s*34.5f,-5*s,0,1.2f,-1,1.9f);
        }
        p.Put("Ruiny","Pustynia-Ruina",0,10.4f,0,1.2f,-1,2.4f); p.Put("Ruiny","Pustynia-Szkielet",-.6f,-12.2f,0,1.2f,-1,2.2f);
        p.Put("Ruiny","Pustynia-Piramida",-4.5f,31,0,1.6f,-1,4.8f); p.Put("Ruiny","Pustynia-Piramida",4.8f,33,0,1.2f,-1,3.6f); p.Put("Ruiny","Pustynia-Obelisk",.8f,28.2f,0,1.15f,-1,.8f);
        // Rękawy pokazują wiatr przy każdym obozie, więc burzę widać w całej mapie.
        for(int t=0;t<4;t++)
        {
            var c=new Camp(t); bool side=c.x!=0;
            p.Put("Wiatr","Pustynia-Rekaw",side?c.x-Mathf.Sign(c.x)*3.7f:-5.2f,side?5.2f:c.z-Mathf.Sign(c.z)*3.7f,0,1.15f,-1,.5f);
        }
        for(int i=0;i<11;i++) p.Put("Góry",i%2==0?"Pustynia-Mesa-A":"Pustynia-Mesa-B",-57+i*11.5f+p.R(-1.5f,1.5f),40.5f+p.R(-1,1),0,p.R(1.5f,1.9f),-1,4.6f);
        Strew(p,"Skały",2,1,2.4f,3,25,25,"Pustynia-Luk"); Strew(p,"Skały",5,1.35f,2.9f,3.4f,54,36,"Pustynia-Luk","Pustynia-Ruina");
        Strew(p,"Skały",16,1.4f,3.8f,4,58,38,"Pustynia-Mesa-A","Pustynia-Mesa-B");
        p.Scatter("Skały",8,26,26,1.1f,2,.85f,1.05f,"Pustynia-Iglica"); p.Scatter("Skały",26,60,40,1.2f,2,1,1.5f,"Pustynia-Iglica");
        Strew(p,"Wydmy",18,1,2.2f,.6f,27,27,"Pustynia-Wydma-B","Pustynia-Wydma-A"); Strew(p,"Wydmy",60,1.35f,2.6f,.6f,60,40,"Pustynia-Wydma-A","Pustynia-Wydma-B");
        for(int i=0,a=0;i<30000 && a<70;i++)
        {
            // Zieleń trzyma się brzegów wody.
            float x=p.R(-50,50),z=p.R(-38,38),w=p.Water(x,z);
            if(w<.5f || w>2.6f || !p.Clear(x,z,.75f,2)) continue;
            string[] palms={ "Pustynia-Palma-A","Pustynia-Palma-B","Pustynia-Palma-Mala","Pustynia-Agawa","Pustynia-Trawa" };
            p.Put("Oaza",palms[a++%palms.Length],x,z,p.R(0,360),p.R(1,1.35f),-1,.75f);
        }
        p.Scatter("Kaktusy",40,27,27,.8f,1.6f,.85f,1.15f,"Pustynia-Kaktus-A","Pustynia-Kaktus-B","Pustynia-Kaktus-C"); p.Scatter("Kaktusy",80,60,40,.9f,1.7f,1.1f,1.6f,"Pustynia-Kaktus-A","Pustynia-Kaktus-B","Pustynia-Kaktus-C");
        p.Scatter("Skały",30,27,27,1,.6f,.8f,1.2f,"Pustynia-Glazy"); p.Scatter("Skały",50,60,40,1.1f,.6f,1,1.6f,"Pustynia-Glazy");
        p.Scatter("Runo",50,28,28,.6f,.5f,.9f,1.3f,"Pustynia-Agawa","Pustynia-Krzew"); p.Scatter("Runo",70,60,40,.6f,.5f,1,1.5f,"Pustynia-Agawa","Pustynia-Krzew","Pustynia-Krzew");
        p.Scatter("Runo",90,30,30,.35f,.2f,1,1.5f,"Pustynia-Trawa"); p.Scatter("Runo",80,60,40,.4f,.2f,1.2f,1.7f,"Pustynia-Trawa");
        return p.map;
    }

    static MapLayout VolcanoLand()
    {
        var p=new Pen("Mapa · wulkan",true,2311);
        Roadwork(p,.3f);
        // Stałe rzeki lawy płyną tylko poza drogami. Lawę na drogach rysuje gra.
        foreach(int s in new[]{ -1,1 })
        {
            p.Path("Rzeka lawy",MapPath.Kind.Water,2.6f,.8f,true,s*9,44,s*10,35,s*20,31,s*32,29,s*37,18,s*34,8,s*38,-4,s*48,-12,s*70,-14);
            p.Path("Jezioro lawy",MapPath.Kind.Water,6,1.2f,false,s*38,-3,s*41,-7);
            p.Path("Jezioro lawy",MapPath.Kind.Water,5,1,false,s*11,-33);
        }
        p.lines=Lines(p.map);
        Settle(p);
        for(int t=0;t<4;t++) { var c=new Camp(t); p.Reserve(c.x,c.z,Battle.LavaRadius-.2f); }
        // Wielki wulkan za północną drogą i dwa mniejsze po bokach.
        p.Put("Wulkany","Wulkan-Stozek-A",0,33,0,1.75f,-1,7.5f); p.Put("Wulkany","Wulkan-Stozek-B",-7.6f,29.4f,0,1.05f,-1,2.8f); p.Put("Wulkany","Wulkan-Stozek-B",7.8f,30,0,1.1f,-1,2.8f);
        foreach(int s in new[]{ -1,1 })
        {
            p.Put("Wulkany","Wulkan-Stozek-A",s*46,8,0,1.3f,-1,5.4f);
            p.Put("Plac","Wulkan-Oltarz",s*8.1f,.1f,0,1,-1,1.3f);
            p.Put("Pola","Wulkan-Slupy",s*11.3f,2.5f,0,1.1f,-1,1.3f); p.Put("Pola","Wulkan-Komin",s*10.8f,-2.2f,0,1.05f,-1,1); p.Put("Pola","Wulkan-Szczelina-A",s*11.4f,.1f,s*30,1,-1,1.1f);
        }
        p.Put("Pola","Wulkan-Komin",-1.6f,11.3f,0,1.15f,-1,1.1f); p.Put("Pola","Wulkan-Slupy",1.5f,11.8f,0,1.15f,-1,1.2f); p.Put("Pola","Wulkan-Szczelina-A",.2f,9.3f,0,1.1f,-1,1.2f);
        p.Put("Pola","Wulkan-Glaz-Zar",-1.8f,-11.8f,0,1.15f,-1,1.2f); p.Put("Pola","Wulkan-Szczelina-A",1.4f,-11.2f,70,1.15f,-1,1.3f);
        foreach(int i in new[]{ 0,2 }) { var c=new Camp(i); p.Put("Lawa na drogach","Wulkan-Lawa",c.x,c.z,i*90,Battle.LavaRadius,-1,0,.012f); }
        for(int i=0;i<11;i++) { float x=-57+i*11.5f+p.R(-1,1); if(Mathf.Abs(x)>9 && p.Water(x,41)>3) p.Put("Góry",i%3==0?"Wulkan-Stozek-B":"Wulkan-Grzbiet",x,41+p.R(-1,1),0,p.R(1.4f,1.7f),-1,5); }
        for(int i=0;i<6;i++) foreach(int s in new[]{ -1,1 }) { float z=-34+i*12+p.R(-1,1); if(p.Road(s*55,z)>4 && p.Water(s*55,z)>3.5f && p.Free(s*55,z,4.4f)) p.Put("Góry","Wulkan-Grzbiet",s*55,z,0,p.R(1.15f,1.4f),-1,4.4f); }
        Cliffs(p,11,54,"Wulkan-Urwisko","Wulkan-Urwisko-B");
        p.Scatter("Skały",14,26,26,1.2f,1.7f,.9f,1.15f,"Wulkan-Slupy","Wulkan-Obsydian"); p.Scatter("Skały",44,60,40,1.2f,1.7f,1.1f,1.6f,"Wulkan-Slupy","Wulkan-Obsydian");
        p.Scatter("Skały",12,26,26,1.2f,.8f,.9f,1.1f,"Wulkan-Glaz-Zar"); p.Scatter("Skały",26,60,40,1.2f,.8f,1,1.5f,"Wulkan-Glaz-Zar","Wulkan-Komin");
        p.Scatter("Skały",34,27,27,1,.7f,.8f,1.2f,"Wulkan-Glazy"); p.Scatter("Skały",60,60,40,1.1f,.8f,1,1.6f,"Wulkan-Glazy");
        p.Scatter("Szczeliny",16,26,26,1.1f,.1f,.9f,1.2f,"Wulkan-Szczelina-A","Wulkan-Szczelina-B"); p.Scatter("Szczeliny",44,60,40,1.4f,.1f,1.1f,1.8f,"Wulkan-Szczelina-A","Wulkan-Szczelina-B");
        string[] trees={ "Wulkan-Drzewo-A","Wulkan-Drzewo-B","Wulkan-Kikut" };
        Woods(p,60,26,26,.95f,2.3f,.95f,1.2f,.46f,trees); Woods(p,240,62,41.5f,1.1f,2.5f,1.1f,1.6f,.36f,trees);
        p.Scatter("Runo",120,29,29,.45f,.2f,1,1.5f,"Wulkan-Paproc"); p.Scatter("Runo",150,60,40,.5f,.2f,1.2f,1.8f,"Wulkan-Paproc");
        return p.map;
    }
}
