using UnityEngine;

// Wybór rasy na kartach, zawsze przed perkiem. W zwykłym meczu i na pierwszych stopniach drabiny leżą wszystkie rasy,
// a wyżej trzy albo dwie wylosowane karty. Rozdanie trzyma Glory, a liczbę kart na stopniu Ladder.
public sealed partial class BattleHud
{
    // Karty leżą nad ekranem perków. Otwiera je każdy nowy mecz, a zamyka wybór rasy.
    public bool Cards;
    // Rasa podświetlona wśród wszystkich kart. Null oznacza rasę z tego meczu.
    Race? look;
    // Kiedy ręka zaczęła się odkrywać i ile kart już leży twarzą do góry.
    float dealtAt=-1;
    int faceUp;
    const float FirstFlip=.25f, NextFlip=.22f, FlipTime=.34f;

    // Barwa tła na karcie każdej rasy, po jej numerze.
    static readonly Color32[] Skies={
        new Color32(112,176,240,255),new Color32(150,196,98,255),new Color32(126,190,196,255),new Color32(222,98,72,255),new Color32(104,142,120,255),new Color32(226,158,88,255),
        new Color32(196,198,72,255),new Color32(96,150,178,255),new Color32(82,140,86,255),new Color32(126,92,184,255),new Color32(250,206,112,255),new Color32(84,104,190,255) };
    static Color SkyOf(Race race) => Skies[(int)race%Skies.Length];

    // ── Miejsca na ekranie ──────────────────────────────────────────────
    public static Rect CardsBack => Skin.At(10,8,128,46);
    // Dwie albo trzy duże karty na środku.
    public static Rect HandCard(int i,int n)
    {
        float w=Mathf.Min(262,(Skin.W-40-(n-1)*16)/n), h=Mathf.Min(Skin.H-72,430);
        return Skin.At((Skin.W-n*w-(n-1)*16)/2+i*(w+16),62+(Skin.H-66-h)/2,w,h);
    }
    // Wszystkie rasy: dwa rzędy po sześć, a pod nimi opis podświetlonej.
    const int PerRow=6;
    static float Tall => Mathf.Min(150,(Skin.H-68-166)/2);
    public static Rect RaceCard(int i)
    {
        float w=(Skin.W-24-(PerRow-1)*8)/PerRow;
        return Skin.At(12+i%PerRow*(w+8),62+i/PerRow*(Tall+7),w,Tall);
    }
    static Rect RaceSheet => Skin.At(12,Skin.H-164,Skin.W-24,154);
    public static Rect RacePlay { get { var r=RaceSheet; return Skin.In(r,r.width/Skin.U-188,14,174,122); } }
    // Na ekranie perków droga z powrotem do kart.
    public static Rect CardsKey => Skin.At((Skin.W-836)/2+580,6,130,46);

    void CardScreen()
    {
        Dim(.6f);
        bool climb=b.step>0;
        var hand=Glory.Cards(Vault.save,b.step);
        if(Skin.Button(CardsBack,climb?"Drabina":b.four?"Mapy":"Menu",Skin.Sand)) { game.Leave(!climb && b.four); return; }
        float left=146, right=b.four?196:20, wide=W-left-right;
        string title=!climb ? "Wybierz rasę" : hand.Count==0 ? $"Stopień {b.step}: dowolna rasa" : $"Stopień {b.step}: wybierz 1 z {hand.Count} kart";
        Skin.Bold(Skin.At(left,4,wide,34),title,25,Skin.Gold);
        string about=b.four?LandNames[(int)b.land]+": "+LandRules[(int)b.land]:"Pojedynek jeden na jednego";
        Skin.Bold(Skin.At(left,36,wide,20),about,Fit(about,13.5f,wide-14),Skin.White);
        if(b.four) Skin.Frame(View(Skin.At(W-188,6,176,50),b.land),Skin.Ink,2,10);
        if(hand.Count==0) { AllRaces(); return; }

        // Karty odkrywają się po kolei. Dotyk działa, gdy leżą już wszystkie.
        if(dealtAt<0 && Event.current.type==EventType.Repaint) dealtAt=Time.unscaledTime;
        float time=dealtAt<0 ? 0 : Time.unscaledTime-dealtAt;
        int seen=0;
        for(int i=0;i<hand.Count;i++)
        {
            float turn=Mathf.Clamp01((time-FirstFlip-i*NextFlip)/FlipTime);
            if(turn>=.5f) seen++;
            var r=HandCard(i,hand.Count);
            if(turn<1)
            {
                var old=GUI.matrix;
                GUIUtility.ScaleAroundPivot(new Vector2(Mathf.Max(.03f,Mathf.Abs(1-2*turn)),1),r.center);
                if(turn<.5f) CardBack(r); else CardFront(r,hand[i],false);
                GUI.matrix=old;
                continue;
            }
            bool ready=time>FirstFlip+(hand.Count-1)*NextFlip+FlipTime, down=false;
            bool hit=ready && Skin.Tap(r,out down);
            CardFront(down?Skin.Grow(r,-3):r,hand[i],down);
            if(hit) { game.Pick(hand[i]); return; }
        }
        if(seen>faceUp) { faceUp=seen; Sound.Touch("panel"); }
    }
    // Rozmiar liter, przy którym napis mieści się w jednej linii tej szerokości.
    static float Fit(string text,float size,float wide) => size*Mathf.Min(1,wide/Mathf.Max(1,Skin.Width(text,size)));
    static Rect View(Rect r,Land land)
    {
        int i=(int)land;
        if(!views[i]) views[i]=Resources.Load<Texture2D>("Mapy/Podglad-"+land);
        if(views[i] && Event.current.type==EventType.Repaint) GUI.DrawTexture(r,views[i],ScaleMode.ScaleAndCrop,false,0,Color.white,0,10*Skin.U);
        return r;
    }

    // ── Duża karta ──────────────────────────────────────────────────────
    static void CardBack(Rect r)
    {
        float w=r.width/Skin.U, h=r.height/Skin.U;
        Skin.Sheet(r);
        Skin.Card(Skin.In(r,10,10,w-20,h-20),new Color32(86,58,130,255),12);
        Skin.Frame(Skin.In(r,18,18,w-36,h-36),Skin.Gold,2.5f,9);
        Skin.Icon(Skin.In(r,w/2-52,h/2-52,104,104),"Korona");
    }
    void Portrait(Rect r,Race race,int castle,bool grey=false)
    {
        var folk=Folk.Of(race);
        float w=r.width/Skin.U, h=r.height/Skin.U, big=Mathf.Min(w-10,h-6);
        var sky=SkyOf(race);
        Skin.Card(r,grey?Skin.Grey:sky,12);
        Skin.Fill(Skin.In(r,w/2-h*.45f,h*.05f,h*.9f,h*.9f),new Color(1,1,1,.2f),99);
        Skin.Icon(Skin.In(r,(w-big)/2,h-big-2,big,big),folk.Castle(castle)+"-0",1,grey);
    }
    void CardFront(Rect r,Race race,bool down)
    {
        var folk=Folk.Of(race);
        float w=r.width/Skin.U, h=r.height/Skin.U, art=h*.42f;
        int won=Glory.Won(Vault.save,race);
        Skin.Sheet(r);
        Portrait(Skin.In(r,10,10,w-20,art),race,Ladder.Castle(won));
        if(won>0) Medal(Skin.In(r,w-60,14,44,44),won);
        Skin.Icon(Skin.In(r,12,art-54,70,70),folk.heroFace+"-0");
        Skin.Text(Skin.In(r,10,art+14,w-20,30),folk.name,23,Skin.Ink);
        Skin.Text(Skin.In(r,14,art+44,w-28,h-art-160),folk.motto,13.5f,Soft,TextAnchor.UpperCenter,true);
        float face=(w-28)/5;
        for(int i=0;i<5;i++) Skin.Icon(Skin.In(r,14+i*face+1,h-62-face,face-2,face-2),folk.faces[i]+"-0");
        var key=Skin.In(r,14,h-58,w-28,46);
        Skin.Fill(key,Skin.Ink,12);
        Skin.Fill(Skin.Grow(key,-1.8f),Color.Lerp(Skin.Green,Skin.Ink,.42f),10);
        var top=Skin.In(key,1.8f,down?4:1.8f,w-31.6f,39);
        Skin.Fill(top,Skin.Green,10);
        Skin.Text(top,"Wybierz",20,Skin.White);
    }

    // ── Wszystkie rasy ──────────────────────────────────────────────────
    void AllRaces()
    {
        var now=look ?? b.races[0];
        for(int i=0;i<Races.Count;i++)
        {
            var race=(Race)i;
            var folk=Folk.Of(race);
            var r=RaceCard(i);
            bool mine=Vault.Owns(race), hit=Skin.Tap(r,out bool down);
            if(down) r=Skin.Grow(r,-2);
            float w=r.width/Skin.U, h=r.height/Skin.U;
            int won=Glory.Won(Vault.save,race);
            Skin.Sheet(r,12);
            Portrait(Skin.In(r,8,8,w-16,h-36),race,Ladder.Castle(won),!mine);
            if(!mine) Skin.Icon(Skin.In(r,w-42,12,28,28),"Klodka"); else if(won>0) Medal(Skin.In(r,w-44,10,34,34),won);
            Skin.Text(Skin.In(r,8,h-28,w-16,21),folk.name,15,Skin.Ink);
            if(race==now) Skin.Frame(r,Skin.Gold,4,12);
            if(!hit) continue;
            // Zablokowana rasa prowadzi do sklepu, a drugie dotknięcie tej samej karty od razu ją wybiera.
            if(!mine) { OpenShop(); return; }
            if(race==now) { game.Pick(race); return; }
            look=race;
            return;
        }

        var s=RaceSheet;
        var kin=Folk.Of(now);
        float wide=s.width/Skin.U, text=wide-172-206;
        Skin.Sheet(s,14);
        Portrait(Skin.In(s,12,12,150,130),now,3);
        Skin.Text(Skin.In(s,174,10,text,30),kin.name,23,Skin.Ink,TextAnchor.MiddleLeft);
        Skin.Text(Skin.In(s,174,41,text,38),kin.motto,14,Soft,TextAnchor.UpperLeft,true);
        for(int i=0;i<6;i++)
        {
            var face=Skin.In(s,174+i*59,84,55,55);
            Skin.Card(face,i==0?Skin.Gold:Skin.Sand,10);
            Skin.Icon(Skin.Grow(face,-2),(i==0?kin.heroFace:kin.faces[i-1])+"-0");
        }
        if(Skin.Key(RacePlay,Skin.Green,out var play,16)) { game.Pick(now); return; }
        Skin.Bold(Skin.In(play,4,22,166,36),"Wybierz",27,Skin.White);
        Skin.Text(Skin.In(play,4,62,166,22),"dalej perk i bohater",14,Skin.Ink);
    }

    // ── Pasek nad perkami ───────────────────────────────────────────────
    void RaceStrip(float x)
    {
        var r=Skin.At(x+154,6,420,46);
        Skin.Pill(r,12);
        Skin.Icon(Skin.In(r,4,2,42,42),Mine.Castle(3)+"-0");
        Skin.Text(Skin.In(r,52,3,360,24),Mine.name,19,Skin.Gold,TextAnchor.MiddleLeft);
        Skin.Text(Skin.In(r,52,25,360,17),(b.four?LandNames[(int)b.land]:"Pojedynek")+", rywale: "+LevelNames[(int)b.level].ToLower(),13,Skin.White,TextAnchor.MiddleLeft);
    }
}
