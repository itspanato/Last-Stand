using UnityEngine;

// Wspólna granica dla gleby, wody i modeli. Narożnik należy do strony,
// ale barwy i roślinność zależą od rasy wybranej w tej bitwie.
public sealed class Homelands
{
    const int Width=(int)GameArt.Width*2, Height=(int)GameArt.Depth*2;
    // Kanały RGBA to cztery narożniki mapy. Barwy narożnika zależą od rasy i trafiają do shadera jako tablice.
    readonly Texture2D mask;
    readonly Race[] settled=new Race[4];
    readonly Vector4[] colors=new Vector4[32], moods=new Vector4[16];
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
        ground.SetFloat("_TerrainOn",1);
        ground.SetTexture("_Realms",mask);
        ground.SetTexture("_Grain",Resources.Load<Texture2D>("LandGrain"));
        Cut();
        Paint(settled);
    }

    public void Release()
    {
        if(Application.isPlaying) Object.Destroy(mask);
        else Object.DestroyImmediate(mask);
    }

    // Jeden piksel na pół metra. Granice narożników nie zależą od obsady, więc wystarczy raz.
    void Cut()
    {
        var pixels=mask.GetRawTextureData<Color32>();
        for(int j=0;j<Height;j++)
        for(int i=0;i<Width;i++)
        {
            var zone=At(four,(i+.5f-Width*.5f)*.5f,(j+.5f-Height*.5f)*.5f,tight);
            var pixel=new Color32();
            pixel[zone.team]=(byte)Mathf.RoundToInt(255*zone.weight);
            pixels[i+j*Width]=pixel;
        }
        mask.Apply(false);
    }

    // Kraina jednej rasy: gleba ciemna i jasna, droga ciemna i jasna, skarpa, piana, płycizna, głębia,
    // a dalej dwa nastroje (opis w Realm.hlsl), barwa żył i barwa drobnych punktów.
    static readonly string[] Looks={
        "567D33 B3C14E AD7D48 F7CD8D 696433 E6FAE7 57C5B6 20889D", // zioła i spłowiałe kłoski
        "245145 6DA664 715143 CB9F71 2A483D D8F39C 75C06D 1D6D5B", // wilgotny mech i torf
        "3F5B63 899F91 626B7D CFC8B1 465060 D4F8FF 67C9DA 28699A", // zimny łupek
        "312530 7C433C 7B3E36 C4754D 381D27 FE984F B53926 4F142D", // popiół i wypalona glina
        "423C46 9D9570 675B5D BCAE98 322E36 AAE8D0 467A70 1C383E", // zeschła trawa cmentarna
        "706A3A D6B066 8E5C36 ECBE7A 56402A FFEEC4 70B8A2 266C6E", // udeptane trociny
        "4A2A44 94587A 6E4150 C78E8E 3A1C30 F0D27A 9CA83E 4E3A2A", // Rój: śliwkowa narośl i kwaśna woda
        "4C5150 8C918A 5C5E5E B4B2A8 34383A C8FFE6 4E8C82 16343A", // Sieć: popękany beton i olej
        "2C3A44 5E6E5C 4E4450 A08C8C 241E30 E0CCFF 6E62A8 2A2450", // Łowcy: mech o zmierzchu
        "1E1C3A 4A4670 3A3458 8C86AE 141028 FFC8E4 6A4EA4 1C1040", // Bezcieleśni: granatowa pustka
        "8C8A3C E6CE7C C09A62 FBEFD2 8A7A52 FFFBE6 8ADCD8 3C9CB6", // Paladyni: złota łąka i marmurowy szlak
        "24406A 5C86A4 5C6C94 C4D2E8 1E2E54 E0F4FF 5CB4F0 1C4CA0", // Księżyc: łąka w srebrnym świetle
    };
    static readonly Vector4[] Moods={
        new Vector4(1,0,0,0),default, new Vector4(0,1,0,0),default, new Vector4(0,0,1,0),default, new Vector4(0,0,0,1),default,
        default,new Vector4(1,0,0,0), default,new Vector4(0,1,0,0), default,new Vector4(0,0,.2f,0), default,new Vector4(0,0,.45f,0),
        default,new Vector4(0,0,.3f,0), default,new Vector4(0,0,.15f,0), new Vector4(1,0,0,0),default, default,new Vector4(0,0,.12f,0) };
    static readonly string[] Sparks={ "000000 000000","000000 000000","000000 000000","000000 000000","000000 000000","000000 000000",
        "8C4A6E B09A3C","20403A 3C6E5C","4A2E78 7A5AB4","A05A9A 6A62B0","000000 B4A05A","2A5CA0 9CC8F0" };
    static Vector4 Paint(string hex,int part)
    {
        int c=System.Convert.ToInt32(hex.Substring(part*7,6),16);
        return new Vector4(Mathf.Pow((c>>16)/255f,2.2f),Mathf.Pow((c>>8&255)/255f,2.2f),Mathf.Pow((c&255)/255f,2.2f),1);
    }
    // Wyłącznie przy zmianie obsady.
    public void Paint(Race[] races)
    {
        for(int t=0;t<4;t++)
        {
            int r=(int)(settled[t]=races[t]);
            for(int k=0;k<8;k++) colors[8*t+k]=Paint(Looks[r],k);
            for(int k=0;k<2;k++) { moods[4*t+k]=Moods[2*r+k]; moods[4*t+2+k]=Paint(Sparks[r],k); }
        }
        ground.SetVectorArray("_RealmColor",colors);
        ground.SetVectorArray("_RealmMood",moods);
    }
    // Siła krainy danej rasy w punkcie mapy, odczytana z tej samej maski co w shaderze.
    public float Weight(Race race,float x,float z)
    {
        var c=mask.GetPixelBilinear(.5f+x/GameArt.Width,.5f+z/GameArt.Depth);
        float sum=0;
        for(int t=0;t<4;t++) if(settled[t]==race) sum+=c[t];
        return sum;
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
                    if(race>=Race.Undead) tint=(int)race+.55f*zone.weight;
                    return Grove.Tree(art,race,name);
                case "Krzak": case "Krzak-Kwiaty":
                    if(race==Race.Demons) model=art[sample<.58f?"Pniak":"Skala-B"];
                    if(race==Race.Stones) model=art["Skala-C"];
                    if(race==Race.Undead) model=art[sample<.5f?"Pniak":"Skala-C"];
                    if((race==Race.Makers || race==Race.Hunters) && sample<.6f) model=art["Pniak"];
                    if(race==Race.Net) model=art[sample<.5f?"Pniak":"Skala-B"];
                    if(race==Race.Bodiless) model=art["Skala-C"];
                    if(race==Race.Swarm && sample<.5f) model=art["Skala-B"];
                    break;
                case "Kwiaty": case "Grzyby":
                    if(race==Race.Fungi) return art["Grzyby"];
                    if(race==Race.Swarm) return art["Grzyby"];
                    if(race==Race.Demons || race==Race.Undead || race==Race.Net || race==Race.Bodiless) model=art["Trawa-B"];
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
