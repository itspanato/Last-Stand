using UnityEngine;

// Chwała na ekranie: licznik w menu, sklep z rasami, nagroda po meczu i wieści z kampanii.
public sealed partial class BattleHud
{
    // Sklep otwiera się z menu albo z wyboru rasy przed meczem.
    public bool Shop;
    Race? offer;
    // Zakładka z bohaterami, rasa, której dotyczy, i bohater czekający na potwierdzenie zakupu.
    bool heroes;
    Race heroRace;
    Champion deal;
    Treasury Vault => game.Treasury;
    static string Sum(int n) => n.ToString("#,0",System.Globalization.CultureInfo.InvariantCulture).Replace(',','\u00a0');
    static int Unlockable(Treasury v) { foreach(var r in Races.All) if(Glory.CanBuy(v.save,r)) return (int)r; foreach(var c in Champions.All) if(Glory.CanBuyHero(v.save,c)) return (int)c.race; return -1; }

    public static Rect GloryKey => Skin.At(Skin.W-212,10,200,62);
    void GloryButton()
    {
        if(Skin.Key(GloryKey,Skin.Violet,out var face,16)) { OpenShop(); return; }
        Skin.Icon(Skin.In(face,6,4,50,50),"Chwala");
        Skin.Bold(Skin.In(face,60,3,130,32),Sum(Vault.Amount),25,Skin.White,TextAnchor.MiddleLeft);
        Skin.Text(Skin.In(face,60,33,130,18),"Chwała  ·  sklep",13.5f,Skin.White,TextAnchor.MiddleLeft);
        if(Unlockable(Vault)>=0) Badge(face,196);
    }
    void OpenShop(bool list=false) { Shop=true; heroes=list; heroRace=b.Choosing ? b.races[0] : game.Race; sheet=SheetOf((int)heroRace); offer=null; deal=null; noteUntil=0; }
    public void CloseShop() { if(Ads.Open) Ads.Cancel(); else if(offer!=null || deal!=null) { offer=null; deal=null; } else Shop=false; }

    public static Rect ShopBack => Skin.At(10,8,118,46);
    public static Rect ShopTab(int i) => Skin.At(140+i*158,8,150,46);
    // Ras jest za dużo na jeden rząd, więc karty mieszczą się po sześć na stronie.
    public const int PerSheet=6;
    static int sheet;
    static bool OnSheet(int i) => i/PerSheet==sheet;
    public static int SheetOf(int i) => i/PerSheet;
    public static Rect SheetKey => Skin.At(456,8,Mathf.Min(120,Skin.W-172-466),46);
    void SheetTurner(Rect r)
    {
        int all=(Races.Count+PerSheet-1)/PerSheet;
        if(all>1 && Skin.Button(r,$"Dalej {sheet+1}/{all}",Skin.Blue,17)) { sheet=(sheet+1)%all; noteUntil=0; }
    }
    public static Rect ShopCard(int i)
    {
        float w=(Skin.W-48-(PerSheet-1)*10)/PerSheet;
        return Skin.At(24+i%PerSheet*(w+10),70,w,Skin.H-126);
    }
    public static Rect ShopBuy(int i) { var r=ShopCard(i); return Skin.In(r,12,r.height/Skin.U-62,r.width/Skin.U-24,50); }
    static Rect OfferBox => Skin.At(Skin.W/2-190,Skin.H/2-125,380,250);
    public static Rect OfferKey(int i) => Skin.In(OfferBox,24+i*170,176,162,56);

    void ShopScreen()
    {
        if(Ads.Open) { AdScreen(); return; }
        Dim(.62f);
        Skin.Cover=offer!=null || deal!=null ? new Rect(0,0,Screen.width,Screen.height) : default;
        if(Skin.Button(ShopBack,"Wróć",Skin.Sand)) { Shop=false; return; }
        for(int i=0;i<2;i++)
            if(Skin.Button(ShopTab(i),i==0?"Rasy":"Bohaterowie",heroes==(i==1)?Skin.Gold:Skin.Sand,18)) { heroes=i==1; noteUntil=0; }
        var purse=Skin.At(W-172,8,162,46);
        Skin.Pill(purse,14);
        Skin.Icon(Skin.In(purse,5,3,40,40),"Chwala");
        Skin.Text(Skin.In(purse,50,0,106,46),Sum(Vault.Amount),21,Skin.Gold,TextAnchor.MiddleLeft);
        if(heroes) HeroOffers(); else { SheetTurner(SheetKey); for(int i=0;i<Races.Count;i++) if(OnSheet(i)) RaceOffer(i); }
        // Komunikat pokazuje się w miejscu tych dwóch linii.
        if(Time.unscaledTime>=noteUntil) Earning();
        Skin.Cover=default;
        if(offer!=null) Confirm(offer.Value);
        else if(deal!=null) ConfirmHero(deal);
        else Notice();
    }
    void Earning()
    {
        int waiting=Vault.save.bonuses;
        Skin.Bold(Skin.At(20,H-50,W-40,22),$"Mecz Last Stand: {Glory.Places[0]} Chwały za wygraną, {Glory.Places[1]}, {Glory.Places[2]} i {Glory.Places[3]} za kolejne miejsca",14.5f,Skin.White);
        Skin.Bold(Skin.At(20,H-28,W-40,22),waiting==0?$"Premia +{Glory.DailyWin} za wygraną wróci jutro":waiting==1?$"Czeka premia: +{Glory.DailyWin} za najbliższą wygraną":$"Czekają {waiting} premie: +{Glory.DailyWin} za każdą z {waiting} najbliższych wygranych",14.5f,waiting>0?Skin.Mint:Skin.Sand);
    }
    void RaceOffer(int i)
    {
        var race=(Race)i;
        var folk=Folk.Of(race);
        bool mine=Vault.Owns(race);
        int price=Glory.Price(race);
        var r=ShopCard(i);
        float w=r.width/Skin.U, h=r.height/Skin.U, big=Mathf.Min(w-28,h*.3f);
        Skin.Sheet(r);
        Skin.Card(Skin.In(r,10,10,w-20,big+8),mine?new Color32(190,218,250,255):new Color32(214,196,240,255),12);
        Skin.Icon(Skin.In(r,(w-big)/2,13,big,big),folk.Castle(3)+"-0");
        if(!mine) Skin.Icon(Skin.In(r,w-44,14,32,32),"Klodka");
        float y=big+22;
        Skin.Text(Skin.In(r,8,y,w-16,24),folk.name,18.5f,Skin.Ink);
        Skin.Text(Skin.In(r,12,y+25,w-24,54),folk.motto,12.5f,Soft,TextAnchor.UpperCenter,true);
        if(mine)
        {
            Skin.Text(ShopBuy(i),"Odblokowana",16,new Color32(62,128,34,255));
            return;
        }
        Skin.Text(Skin.In(r,10,h-126,w-20,32),Kin.New(race) ? Campaign.Condition(race) : "Za darmo w kampanii: "+Campaign.Condition(race).ToLower(),11.5f,Soft,TextAnchor.LowerCenter,true);
        if(!Glory.Sold(race)) { Skin.Text(ShopBuy(i),"Nagroda z kampanii",14.5f,Plum); return; }
        Skin.Bar(Skin.In(r,14,h-88,w-28,18),Vault.Amount/(float)price,Skin.Violet);
        Skin.Text(Skin.In(r,14,h-89,w-28,18),Sum(Mathf.Min(Vault.Amount,price))+" / "+Sum(price),12,Skin.White);
        bool can=Glory.CanBuy(Vault.save,race);
        if(Skin.Key(ShopBuy(i),can?Skin.Green:Skin.Sand,out var face,12,can))
        {
            if(can) offer=race;
            else Say($"Brakuje {Sum(price-Vault.Amount)} Chwały",Skin.Gold);
        }
        Skin.Icon(Skin.In(face,8,6,34,34),"Chwala");
        Skin.Text(Skin.In(face,42,0,w-76,46),Sum(price),20,can?Skin.White:Skin.Ink);
    }
    void Confirm(Race race)
    {
        Skin.Fill(new Rect(0,0,Screen.width,Screen.height),new Color(.09f,.05f,.03f,.5f));
        var r=OfferBox;
        Skin.Sheet(r,20);
        var folk=Folk.Of(race);
        Skin.Icon(Skin.In(r,20,14,88,88),folk.heroFace+"-0");
        Skin.Text(Skin.In(r,118,18,246,36),"Odblokować rasę?",23,Skin.Ink,TextAnchor.MiddleLeft);
        Skin.Text(Skin.In(r,118,54,246,30),folk.name,19,new Color32(108,62,190,255),TextAnchor.MiddleLeft);
        Skin.Text(Skin.In(r,24,112,332,24),$"Cena: {Sum(Glory.Price(race))} Chwały. Zostanie {Sum(Vault.Amount-Glory.Price(race))}.",16,Skin.Ink);
        Skin.Text(Skin.In(r,24,138,332,22),"Chwała wróci, jeśli zdobędziesz tę rasę w kampanii.",13,Soft);
        if(Skin.Button(OfferKey(0),"Odblokuj",Skin.Green,20))
        {
            offer=null;
            if(Vault.Buy(race)) { Sound.Touch("zakup"); Say("Nowa rasa: "+folk.name,Skin.Gold); }
            return;
        }
        if(Skin.Button(OfferKey(1),"Anuluj",Skin.Sand,18)) offer=null;
    }

    // Pasek nagrody w wynikach meczu.
    void GloryRow(Rect r)
    {
        var res=Vault.result;
        Skin.Card(r,new Color32(214,196,240,255));
        Skin.Icon(Skin.In(r,6,2,38,38),"Chwala");
        Skin.Text(Skin.In(r,54,0,112,42),"+"+res.Total,24,new Color32(108,62,190,255),TextAnchor.MiddleLeft);
        Skin.Text(Skin.In(r,150,0,300,42),$"{res.place}. miejsce: {res.prize}"+(res.bonus>0?$"  ·  premia za wygraną: {res.bonus}":""),15,Skin.Ink,TextAnchor.MiddleLeft);
        Skin.Text(Skin.In(r,460,0,156,42),"Razem: "+Sum(Vault.Amount),15,Skin.Ink,TextAnchor.MiddleRight);
    }

    // Wieści z kampanii pokazują się po powrocie do menu.
    public static Rect NewsKey => Skin.At(Skin.W/2-120,Skin.H/2+66,240,56);
    void GloryNews()
    {
        Dim(.55f);
        var n=Vault.news[0];
        var r=Skin.At(W/2-190,H/2-140,380,280);
        Skin.Sheet(r,20);
        var folk=n.race.HasValue ? Folk.Of(n.race.Value) : null;
        Skin.Icon(Skin.In(r,140,16,100,100),folk==null?"Chwala":folk.heroFace+"-0");
        Skin.Text(Skin.In(r,16,120,348,34),folk==null?"Rozdział ukończony!":folk.name,25,Skin.Ink);
        Skin.Text(Skin.In(r,24,154,332,46),folk==null?$"Zdobywasz {Sum(n.glory)} Chwały":n.glory>0?$"Masz tę rasę także z kampanii, więc wraca {Sum(n.glory)} Chwały":"Rasa zdobyta w kampanii działa też w Last\u00a0Stand",15.5f,Soft,TextAnchor.MiddleCenter,true);
        if(Skin.Button(NewsKey,"Świetnie",Skin.Green,20)) Vault.news.RemoveAt(0);
    }
}
