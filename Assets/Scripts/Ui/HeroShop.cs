using UnityEngine;

// Bohaterowie za Chwałę: zakładka sklepu, wybór przed meczem, zakup i wypożyczenie za reklamę.
public sealed partial class BattleHud
{
    static readonly Color Lilac=new Color32(214,196,240,255), Sky=new Color32(190,218,250,255), Leaf=new Color32(62,128,34,255), Plum=new Color32(108,62,190,255);
    static string NameOf(Champion c) => c.name ?? (Folk.Of(c.race).second==null ? Folk.Of(c.race).hero : Folk.Of(c.race).hero+" i "+Folk.Of(c.race).second);
    static string FaceOf(Champion c) => c.face ?? Folk.Of(c.race).heroFace;
    // Bohater gracza w trwającym meczu.
    string HeroName => b.champion.name ?? Mine.hero;
    string HeroFace => FaceOf(b.champion);

    // ── Przed meczem ────────────────────────────────────────────────────
    public static Rect HeroPick => Skin.At((Skin.W-836)/2,4,150,48);
    bool HeroTab()
    {
        var c=b.champion;
        if(Skin.Key(HeroPick,Skin.Gold,out var face)) { OpenShop(true); return true; }
        Skin.Icon(Skin.In(face,2,1,42,42),FaceOf(c)+"-0");
        Skin.Text(Skin.In(face,46,3,98,20),NameOf(c),14.5f,Skin.Ink,TextAnchor.MiddleLeft);
        Skin.Text(Skin.In(face,46,22,98,18),Vault.save.rented==c.id?"na ten mecz":"twój bohater",11.5f,Skin.Brown,TextAnchor.MiddleLeft);
        return false;
    }

    // ── Zakładka sklepu ─────────────────────────────────────────────────
    public static Rect HeroRace(int i)
    {
        float w=(Skin.W-48-(Races.Count-1)*4)/Races.Count;
        return Skin.At(24+i*(w+4),62,w,44);
    }
    // n to liczba kart w rzędzie, razem z zapowiedzią.
    public static Rect HeroCard(int i,int n)
    {
        float w=Mathf.Min(290,(Skin.W-48-(n-1)*10)/n);
        return Skin.At((Skin.W-n*w-(n-1)*10)/2+i*(w+10),114,w,Skin.H-170);
    }
    // 0 to zakup albo wybór, 1 to wypożyczenie.
    public static Rect HeroKey(int i,int n,int k,bool single=false)
    {
        var r=HeroCard(i,n);
        float w=(r.width/Skin.U-32)/2;
        return Skin.In(r,12+k*(w+8),r.height/Skin.U-64,single?2*w+8:w,52);
    }
    static int Row(Race race) => Mathf.Max(2,Champions.Of(race).Count);

    void HeroOffers()
    {
        for(int i=0;i<Races.Count;i++)
        {
            var race=(Race)i;
            var tab=HeroRace(i);
            bool on=race==heroRace;
            if(Skin.Key(tab,on?Skin.Green:Vault.Owns(race)?Skin.Sand:Skin.Grey,out var face)) { heroRace=race; noteUntil=0; }
            float side=tab.width/Skin.U-4;
            Skin.Icon(Skin.In(face,side/2-14,-1,28,28),Vault.Owns(race)?Folk.Of(race).heroFace+"-0":"Klodka");
            Skin.Text(Skin.In(face,1,25,side-2,15),Folk.Of(race).name,11,on?Skin.White:Skin.Ink);
        }
        var list=Champions.Of(heroRace);
        int n=Row(heroRace);
        for(int i=0;i<list.Count;i++) HeroOffer(list[i],i,n);
        if(list.Count>1) return;
        // Rasa ma na razie tylko darmowego bohatera.
        var r=HeroCard(1,n);
        float w=r.width/Skin.U, h=r.height/Skin.U;
        Skin.Fill(r,new Color(.2f,.14f,.1f,.72f),16);
        Skin.Frame(r,Skin.Sand,2,16);
        Skin.Icon(Skin.In(r,w/2-34,h/2-92,68,68),"Klodka");
        Skin.Text(Skin.In(r,16,h/2-16,w-32,28),"Nowi bohaterowie wkrótce",18,Skin.White);
        Skin.Text(Skin.In(r,20,h/2+16,w-40,60),$"Kupisz ich za {Sum(Champions.Price)} Chwały albo wypożyczysz na jeden mecz.",14,Skin.Sand,TextAnchor.UpperCenter,true);
    }
    void HeroOffer(Champion c,int i,int n)
    {
        var r=HeroCard(i,n);
        float w=r.width/Skin.U, h=r.height/Skin.U;
        bool race=Vault.Owns(c.race), mine=Glory.HasHero(Vault.save,c), rented=Vault.save.rented==c.id, usable=race && (mine || rented), on=usable && Vault.HeroOf(c.race)==c;
        Skin.Sheet(r);
        if(on) Skin.Frame(r,Skin.Gold,4,16);
        Skin.Card(Skin.In(r,12,12,92,92),usable?Sky:Lilac,12);
        Skin.Icon(Skin.In(r,14,14,88,88),FaceOf(c)+"-0");
        Skin.Text(Skin.In(r,114,14,w-126,50),NameOf(c),19,Skin.Ink,TextAnchor.MiddleLeft,true);
        Skin.Text(Skin.In(r,114,66,w-126,36),rented?"Wypożyczony na jeden mecz":c.Free?"Darmowy":mine?"Kupiony":race?"Do odblokowania":"Rasa zablokowana",13,usable?Leaf:Soft,TextAnchor.UpperLeft,true);
        Skin.Text(Skin.In(r,16,112,w-32,66),c.tip ?? Folk.Of(c.race).heroTip,13.5f,Skin.Ink,TextAnchor.UpperLeft,true);
        if(c.weakness!=null) Skin.Text(Skin.In(r,16,180,w-32,h-250),"Słabość: "+c.weakness,13.5f,new Color32(190,50,36,255),TextAnchor.UpperLeft,true);
        if(!race) { Skin.Text(HeroKey(i,n,0,true),"Najpierw odblokuj rasę",15.5f,Soft); return; }
        if(on) { Skin.Text(HeroKey(i,n,0,true),rented?"Zagra w najbliższym meczu":"Wybrany",16.5f,Leaf); return; }
        if(usable)
        {
            if(Skin.Button(HeroKey(i,n,0,true),"Wybierz",Skin.Green,19)) { Vault.Choose(c); Refresh(c); }
            return;
        }
        bool can=Glory.CanBuyHero(Vault.save,c);
        if(Skin.Key(HeroKey(i,n,0),can?Skin.Green:Skin.Sand,out var face,12,can))
        {
            if(can) deal=c;
            else Say($"Brakuje {Sum(c.price-Vault.Amount)} Chwały",Skin.Gold);
        }
        float k=face.width/Skin.U;
        Skin.Icon(Skin.In(face,6,8,32,32),"Chwala");
        Skin.Text(Skin.In(face,38,0,k-44,48),Sum(c.price),18,can?Skin.White:Skin.Ink);
        if(Skin.Key(HeroKey(i,n,1),Skin.Blue,out face,12,Glory.CanRent(Vault.save,c)))
        {
            if(Glory.CanRent(Vault.save,c)) Ads.Show(Time.unscaledTime,()=>{ if(!Vault.Rent(c)) return; Refresh(c); Say(NameOf(c)+": na najbliższy mecz",Skin.Gold); });
            else Say("Najpierw zagraj wypożyczonym: "+NameOf(Champions.Find(Vault.save.rented)),Skin.Gold);
        }
        Skin.Text(Skin.In(face,4,4,k-8,24),"Wypożycz",16,Skin.White);
        Skin.Text(Skin.In(face,4,26,k-8,18),"reklama, 1 mecz",11.5f,Skin.White);
    }
    // Przed meczem nowy bohater od razu trafia do armii.
    void Refresh(Champion c) { if(b.Choosing && b.races[0]==c.race) game.Pick(c.race); }

    void ConfirmHero(Champion c)
    {
        Skin.Fill(new Rect(0,0,Screen.width,Screen.height),new Color(.09f,.05f,.03f,.5f));
        var r=OfferBox;
        Skin.Sheet(r,20);
        Skin.Icon(Skin.In(r,20,14,88,88),FaceOf(c)+"-0");
        Skin.Text(Skin.In(r,118,18,246,36),"Kupić bohatera?",23,Skin.Ink,TextAnchor.MiddleLeft);
        Skin.Text(Skin.In(r,118,54,246,30),NameOf(c),19,Plum,TextAnchor.MiddleLeft);
        Skin.Text(Skin.In(r,24,112,332,24),$"Cena: {Sum(c.price)} Chwały. Zostanie {Sum(Vault.Amount-c.price)}.",16,Skin.Ink);
        Skin.Text(Skin.In(r,24,138,332,22),"Zostaje na zawsze, w Last Stand i w pojedynku.",13,Soft);
        if(Skin.Button(OfferKey(0),"Kup",Skin.Green,20))
        {
            deal=null;
            if(Vault.Buy(c)) { Sound.Touch("zakup"); Refresh(c); Say("Nowy bohater: "+NameOf(c),Skin.Gold); }
            return;
        }
        if(Skin.Button(OfferKey(1),"Anuluj",Skin.Sand,18)) deal=null;
    }

    // ── Reklama zastępcza ───────────────────────────────────────────────
    public static Rect AdKey(int i) => Skin.At(Skin.W/2-200+i*208,Skin.H/2+60,192,58);
    void AdScreen()
    {
        var full=new Rect(0,0,Screen.width,Screen.height);
        Skin.Zone(full);
        Skin.Fill(full,Color.black);
        float now=Time.unscaledTime, left=Ads.Left(now);
        Skin.Text(Skin.At(20,H/2-90,W-40,44),"Tu będzie reklama",32,Skin.White);
        Skin.Text(Skin.At(20,H/2-38,W-40,28),left>0?$"Nagroda za {Mathf.CeilToInt(left)} s":"Dziękujemy! Nagroda czeka.",18,Skin.Sand);
        if(Skin.Button(AdKey(0),"Odbierz",Skin.Green,20,left<=0)) { Ads.Claim(now); return; }
        if(Skin.Button(AdKey(1),"Zrezygnuj",Skin.Sand,18)) Ads.Cancel();
    }
}
