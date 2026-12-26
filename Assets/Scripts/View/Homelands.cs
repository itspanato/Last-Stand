using UnityEngine;

// Wspólna granica dla gleby, wody i modeli. Narożnik należy do strony,
// ale barwy i roślinność zależą od rasy wybranej w tej bitwie.
public sealed class Homelands
{
    const int Width=(int)GameArt.Width*2, Height=(int)GameArt.Depth*2;
    // Cztery pierwsze rasy mieszczą się w kanałach RGBA, piąta i szósta dzielą drugą maskę.
    readonly Texture2D mask, rest;
    readonly bool four, tight;
    public readonly MaterialPropertyBlock ground=new MaterialPropertyBlock();

    public readonly struct Zone
    {
        public readonly int team;
        public readonly float weight;
        public Zone(int team,float weight) { this.team=team; this.weight=weight; }
    }

    // Na mapach z własnym podłożem (tight) kraina rasy kończy się bliżej zamku, żeby bagno i góry było widać.
    public static Zone At(bool four,float x,float z,bool tight=false)
    {
        int team=four ? (x<0 ? (z<0?0:1) : (z<0?3:2)) : (x<0?0:1);
        float dx=x-(four?Battle.X(team):team==0?-14:14), dz=four?z-Battle.Z(team):z;
        // Zachowaj neutralny plac z posągami, a w pojedynku przeprawę.
        float center=Mathf.Sqrt(x*x+z*z);
        float clear=four?8.5f:5.7f;
        if(center<=clear) return new Zone(team,0);
        float ripple=(Mathf.PerlinNoise(x*.16f+35,z*.16f+48)-.5f)*4.5f
                    +(Mathf.PerlinNoise(x*.54f+73,z*.54f+31)-.5f)*1.6f;
        float belt=Mathf.Sqrt(dx*dx+dz*dz)+ripple;
        float far=1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(tight?9:17,tight?16:26,belt));
        float plaza=Mathf.SmoothStep(0,1,Mathf.InverseLerp(clear,clear+4,center));
        // W pojedynku rzeka jest granicą. Powyżej i poniżej mostu
        // przebarwiają się oba brzegi aż po środek nurtu.
        float seam=four ? Mathf.Min(Mathf.Abs(x),Mathf.Abs(z)) : Mathf.Abs(x);
        float fade=four ? Mathf.SmoothStep(0,1,Mathf.InverseLerp(1.3f,7,seam+.72f*ripple))
                        : Mathf.SmoothStep(0,1,Mathf.InverseLerp(0,2.1f,seam));
        return new Zone(team,far*plaza*fade);
    }

    // Materiały w Resources zachowują wariant instancjonowany również
    // podczas usuwania nieużywanych wariantów shaderów z aplikacji Android.
    public static GameArt.Model Cover(GameArt.Model source,bool fungi) => new GameArt.Model {
        name=source.name, mesh=source.mesh,
        material=Resources.Load<Material>(fungi?"LandMycelium":"LandTaint")
    };

    // Same nagrobki i drzewa, bez płaskich płyt ziemi: podłoże cmentarza rysuje teraz teren krainy.
    public static GameArt.Model Standing(GameArt.Model source)
    {
        var mesh=Object.Instantiate(source.mesh);
        mesh.name=source.name+"-bez-ziemi"; mesh.hideFlags=HideFlags.DontSave;
        var v=mesh.vertices; var all=mesh.triangles;
        var kept=new System.Collections.Generic.List<int>(all.Length);
        for(int i=0;i<all.Length;i+=3)
            if(Mathf.Max(v[all[i]].y,Mathf.Max(v[all[i+1]].y,v[all[i+2]].y))>=.03f)
                for(int k=0;k<3;k++) kept.Add(all[i+k]);
        mesh.SetTriangles(kept,0);
        return new GameArt.Model { name=mesh.name,mesh=mesh,material=source.material };
    }

    public Homelands(bool four,bool tight=false)
    {
        this.four=four;
        this.tight=tight;
        mask=new Texture2D(Width,Height,TextureFormat.RGBA32,false,true) {
            name="Krainy",wrapMode=TextureWrapMode.Clamp,filterMode=FilterMode.Bilinear,hideFlags=HideFlags.DontSave
        };
        rest=new Texture2D(Width,Height,TextureFormat.RG16,false,true) {
            name="Krainy piąta i szósta",wrapMode=TextureWrapMode.Clamp,filterMode=FilterMode.Bilinear,hideFlags=HideFlags.DontSave
        };
        ground.SetFloat("_TerrainOn",1);
        ground.SetTexture("_Realm5",rest);
        ground.SetTexture("_Realms",mask);
        ground.SetTexture("_Grain",Resources.Load<Texture2D>("LandGrain"));
    }

    public void Release()
    {
        foreach(var t in new[]{mask,rest})
            if(Application.isPlaying) Object.Destroy(t);
            else Object.DestroyImmediate(t);
    }

    // Jeden piksel na pół metra. Aktualizacja wyłącznie przy zmianie obsady.
    public void Paint(Race[] races)
    {
        var pixels=mask.GetRawTextureData<Color32>();
        var last=rest.GetRawTextureData<byte>();
        for(int j=0;j<Height;j++)
        for(int i=0;i<Width;i++)
        {
            var zone=At(four,(i+.5f-Width*.5f)*.5f,(j+.5f-Height*.5f)*.5f,tight);
            var pixel=new Color32();
            int race=(int)races[zone.team];
            byte weight=(byte)Mathf.RoundToInt(255*zone.weight);
            if(race<4) pixel[race]=weight;
            pixels[i+j*Width]=pixel;
            for(int k=0;k<2;k++) last[2*(i+j*Width)+k]=race==4+k?weight:(byte)0;
        }
        mask.Apply(false); rest.Apply(false);
    }
    // Siła krainy danej rasy w punkcie mapy, odczytana z tych samych masek co w shaderze.
    public float Weight(Race race,float x,float z)
    {
        float u=.5f+x/GameArt.Width, v=.5f+z/GameArt.Depth;
        return (int)race<4 ? mask.GetPixelBilinear(u,v)[(int)race] : rest.GetPixelBilinear(u,v)[(int)race-4];
    }

    // Postrzępiona granica lasu. Dąb pozostaje w miejscu dębu także po
    // zmianie obsady. Drobne rośliny korzystają z tych samych modeli co mapa.
    public static GameArt.Model Variant(GameArt art,GameArt.Model model,Race race,Zone zone,Vector3 at,out float tint)
    {
        tint=0;
        if(zone.weight<=0) return model;
        float sample=Mathf.Repeat(at.x*13.47f+at.z*3.79f,1);
        string name=model.name;
        if(zone.weight>.16f+.62f*sample && race!=Race.Humans)
        {
            switch(name)
            {
                case "Drzewo-A": case "Drzewo-B": case "Drzewo-Jesien":
                case "Swierk-A": case "Swierk-B": case "Swierk-Maly":
                    if(race==Race.Undead || race==Race.Makers) tint=(int)race+.55f*zone.weight;
                    return Grove.Tree(art,race,name);
                case "Krzak": case "Krzak-Kwiaty":
                    if(race==Race.Demons) model=art[sample<.58f?"Pniak":"Skala-B"];
                    if(race==Race.Stones) model=art["Skala-C"];
                    if(race==Race.Undead) model=art[sample<.5f?"Pniak":"Skala-C"];
                    if(race==Race.Makers && sample<.6f) model=art["Pniak"];
                    break;
                case "Kwiaty": case "Grzyby":
                    if(race==Race.Fungi) return art["Grzyby"];
                    if(race==Race.Demons || race==Race.Undead) model=art["Trawa-B"];
                    break;
            }
        }
        // Część całkowita to numer rasy. Ułamek określa siłę zabarwienia.
        // Chaty i wieże mają już własny materiał i kolor drużyny.
        if(name!="Wieza" && name!="Chata-A" && name!="Chata-B")
            tint=(int)race+zone.weight*(.81f+.17f*sample);
        return model;
    }
}
