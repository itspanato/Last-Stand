using UnityEngine;

// Wygląd ziemi osady jednej frakcji. Nowa frakcja = nowy zasób
// (Assets > Create > Last Stand > Ziemia osady) albo kolejna metoda poniżej.
[CreateAssetMenu(menuName="Last Stand/Ziemia osady",fileName="Ziemia")]
public sealed class GroundStyle : ScriptableObject
{
    [Header("Gleba · cień / półton / światło")]
    public Color soilShadow=Hex(0xDDA552), soilMid=Hex(0xEDBF6C), soilLight=Hex(0xF5CF85);
    [Tooltip("Cienka linia na brzegu piasku")] public Color rim=Hex(0xC58A3D);
    [Tooltip("Pas tuż przy brzegu")] public Color worn=Hex(0xE2AE5D);
    [Range(0,.6f)] public float edgeRoughness=.12f;
    [Range(0,.3f)] public float rimWidth=.07f;
    [Range(0,2)] public float wornWidth=.35f;
    [Tooltip("0 = jeden płaski kolor, 1 = plamy w trzech tonach")] [Range(0,1)] public float soilVariation=0;
    [Range(.05f,1)] public float soilScale=.32f;

    [Header("Drogi z osady")]
    [Range(.3f,3)] public float roadWidth=1.5f;
    [Range(0,.6f)] public float roadWobble=.25f;

    [Header("Kamienie")]
    public Color stoneShadow=Hex(0x908C84), stoneMid=Hex(0xBDB9B0), stoneLight=Hex(0xE6E3DC), stoneLine=Hex(0x5E4E3E);
    [Tooltip("Rozsiane kamyki na całym piasku")] [Range(0,.4f)] public float scatter=.16f;
    [Tooltip("Bruk na środku placu")] [Range(0,1)] public float stoneDensity=0;
    [Tooltip("Kamieni na metr: więcej = drobniejsze")] [Range(.5f,4)] public float stonesPerMeter=1.5f;
    [Tooltip("Promień brukowanego placu względem plamy")] [Range(0,1)] public float plaza=.42f;
    [Tooltip("Ile kamieni przybywa przy fundamentach")] [Range(0,2)] public float nearBuildings=.12f;
    [Tooltip("1 = okrągłe otoczaki, 0 = kanciaste płyty")] [Range(0,1)] public float stoneRoundness=1;
    [Tooltip("Dwa rzędy płyt przed wejściem budynku")] public bool doorSlabs=true;

    [Header("Pęknięcia i grudki")]
    public Color crack=Hex(0x9A7646);
    [Tooltip("Poświata wokół pęknięć, alfa to siła (0 = brak)")] public Color glow=new Color(0,0,0,0);
    [Range(0,1)] public float cracks=0;
    [Range(0,1)] public float grains=0;

    [Header("Trawa wokół brzegu")]
    [Tooltip("Płaskie kępki-kreski na trawie")] public Color flatTuft=Hex(0x4C8A26);
    [Tooltip("Część komórek z kępką")] [Range(0,1)] public float flatTufts=.35f;
    [Tooltip("Szerokość pasa z kępkami (m)")] [Range(0,4)] public float tuftBand=2.2f;
    [Tooltip("Kępki 3D na samym brzegu")] public Color tuftShadow=Hex(0x637E49), tuftLight=Hex(0x8FB05E);
    [Range(0,4)] public float tuftsPerMeter=0;
    [Range(.05f,.6f)] public float tuftHeight=.42f;

    static Color Hex(int c) => new Color32((byte)(c>>16),(byte)(c>>8),(byte)c,255);

    public void Apply(Material m)
    {
        m.SetColor("_SoilShadow",soilShadow); m.SetColor("_SoilMid",soilMid); m.SetColor("_SoilLight",soilLight);
        m.SetColor("_Rim",rim); m.SetColor("_Worn",worn);
        m.SetColor("_StoneShadow",stoneShadow); m.SetColor("_StoneMid",stoneMid); m.SetColor("_StoneLight",stoneLight);
        m.SetColor("_StoneLine",stoneLine); m.SetColor("_Crack",crack); m.SetColor("_Glow",glow); m.SetColor("_Tuft",flatTuft);
        m.SetVector("_Shape",new Vector4(edgeRoughness,rimWidth,wornWidth,soilVariation));
        m.SetVector("_Stones",new Vector4(stoneDensity,stonesPerMeter,plaza,nearBuildings));
        m.SetVector("_Detail",new Vector4(cracks,grains,soilScale,stoneRoundness));
        m.SetVector("_Extra",new Vector4(scatter,flatTufts,tuftBand,doorSlabs?1:0));
        m.SetVector("_Road",new Vector4(roadWidth,roadWobble,0,0));
    }

    // Ludzie: ciepły, ubity piasek z drobnymi otoczakami.
    public static GroundStyle Humans()
    {
        var s=CreateInstance<GroundStyle>(); s.name="Ludzie";
        s.edgeRoughness=.23f; s.rimWidth=.034f; s.wornWidth=.27f;
        s.soilVariation=.83f; s.soilScale=.69f; s.grains=.19f;
        s.stoneLine=Hex(0x926F49); s.stoneMid=Hex(0xCDBB9D);
        s.stoneLight=Hex(0xF5DFB7); s.stoneShadow=Hex(0xAC9071);
        s.scatter=.18f; s.flatTufts=.46f; s.stonesPerMeter=1.8f;
        return s;
    }

    // Nieumarli (próba 01, do przerobienia w stylu ludzi): czarniejsza, martwa ziemia,
    // pęknięcia z bladą poświatą, łupek zamiast bruku, suche kępki.
    public static GroundStyle Undead()
    {
        var s=CreateInstance<GroundStyle>(); s.name="Nieumarli";
        s.soilShadow=Hex(0x221D24); s.soilMid=Hex(0x332C33); s.soilLight=Hex(0x463D43);
        s.rim=Hex(0x17121A); s.worn=Hex(0x3B3536);
        s.edgeRoughness=.34f; s.soilScale=.4f; s.soilVariation=1; s.wornWidth=.75f; s.rimWidth=.08f;
        s.stoneShadow=Hex(0x3F3E4A); s.stoneMid=Hex(0x5F5E6C); s.stoneLight=Hex(0x878598); s.stoneLine=Hex(0x16121A);
        s.scatter=0; s.stoneDensity=.35f; s.stonesPerMeter=1.15f; s.stoneRoundness=0; s.plaza=.3f; s.nearBuildings=.9f; s.doorSlabs=false;
        s.crack=Hex(0x0E0B10); s.glow=new Color(.42f,.86f,.62f,.35f);
        s.cracks=.7f; s.grains=.75f;
        s.flatTufts=0;
        s.tuftShadow=Hex(0x4A4136); s.tuftLight=Hex(0x7A6B55); s.tuftsPerMeter=.6f; s.tuftHeight=.45f;
        return s;
    }
}
