using UnityEngine;

// Swobodne testy: dowolny skład fal, reguły i zapisany scenariusz.
public sealed partial class BattleHud
{
    static readonly string[] Collisions={ "Brak","Miękka","Twarda" };
    bool tests;
    int tab;
    float savedUntil;
    readonly int[] alive=new int[2];

    void DrawTests()
    {
        alive[0]=alive[1]=0;
        foreach(var f in b.units) if(f.hp>0) alive[f.team]++;
        for(int t=0;t<2;t++)
        {
            var r=Skin.At(t==0?8:W/2+58,8,W/2-(t==0?66:226),46);
            Skin.Pill(r,14); Skin.Zone(r);
            float w=r.width/Skin.U;
            Skin.Text(Skin.In(r,12,3,w-24,22),$"{Mathf.Max(0,b.hp[t])} HP  ·  żywi {alive[t]}  ·  zabójstwa {b.kills[t]}",14,Skin.White);
            Skin.Bar(Skin.In(r,12,27,w-24,11),b.hp[t]/(float)b.CastleMax(t),Skin.Side(t));
        }
        var clock=Skin.At(W/2-54,6,108,50);
        Skin.Pill(clock,14); Skin.Zone(clock);
        Skin.Text(Skin.In(clock,0,3,108,26),Clock(b.elapsed),20,Skin.White);
        Skin.Text(Skin.In(clock,0,28,108,16),fps+" FPS",12,Skin.Gold);
        if(Skin.Key(Skin.At(W-158,8,48,46),game.Paused||b.Ended?Skin.Green:Skin.Sand,out var face))
        {
            if(b.Ended) { b.Reset(); game.Paused=false; }
            else game.Paused=!game.Paused;
        }
        PauseSign(face,game.Paused||b.Ended);
        if(Skin.Button(Skin.At(W-106,8,48,46),game.Speed==.5f?"½×":game.Speed+"×",Skin.Sand,19))
            game.Speed=game.Speed<1?1:game.Speed<2?2:game.Speed<4?4:.5f;
        if(Skin.Key(Skin.At(W-54,8,46,46),Skin.Sand,out face)) { game.Menu(); return; }
        for(int i=-1;i<=1;i++) Skin.Fill(new Rect(face.center.x-10*Skin.U,face.center.y+(i*7-1.6f)*Skin.U,20*Skin.U,3.4f*Skin.U),Skin.Ink,2);
        if(!tests)
        {
            if(Skin.Button(Skin.At(W-138,H-66,130,58),"Ustawienia",Skin.Gold,18)) { tests=true; b.selected=null; }
            UnitCard();
            return;
        }
        box=Skin.At(W-524,60,520,H-64);
        Skin.Zone(box); Skin.Sheet(box);
        string[] names={ "Niebiescy","Czerwoni","Bitwa","Zapis" };
        for(int i=0;i<4;i++) if(Skin.Button(D(10+i*112,10,109,44),names[i],tab==i?(i==0?Skin.Blue:i==1?Skin.Red:Skin.Gold):Skin.Sand,15)) tab=i;
        if(Skin.Key(D(464,10,46,44),Skin.Red,out face)) { tests=false; return; }
        Skin.Text(face,"×",28,Skin.White);
        if(tab<2) Army(tab); else if(tab==2) Rules(); else Scenarios();
    }
    Rect Row(float x,int row,float w) => D(x,62+row*52,w,46);
    int Stepper(int row,string name,int value,int min,int max,int jump,string display)
    {
        Skin.Text(Row(16,row,180),name,16,Skin.Ink,TextAnchor.MiddleLeft);
        Skin.Text(Row(318,row,72),display,19,Skin.Ink);
        if(Skin.Button(Row(202,row,54),"−"+jump,Skin.Sand,16,value>min)) return Mathf.Max(min,value-jump);
        if(Skin.Button(Row(260,row,54),"−",Skin.Sand,20,value>min)) return value-1;
        if(Skin.Button(Row(394,row,54),"+",Skin.Sand,20,value<max)) return value+1;
        if(Skin.Button(Row(452,row,54),"+"+jump,Skin.Sand,16,value<max)) return Mathf.Min(max,value+jump);
        return value;
    }
    void Army(int team)
    {
        int total=0;
        for(int kind=0;kind<4;kind++)
        {
            int n=b.counts[team,kind];
            total+=b.counts[team,kind]=Stepper(kind,b.stats[kind].label,n,0,50,10,n.ToString());
        }
        int bonus=b.bonus[team];
        b.bonus[team]=Stepper(4,"Premia do ataku",bonus,-5,20,5,bonus.ToString("+0;-0;0"));
        if(bonus!=b.bonus[team]) foreach(var u in b.units) if(u.team==team) u.bonus=b.bonus[team];
        if(Skin.Button(Row(12,5,496),$"Wyślij falę ({total})",team==0?Skin.Blue:Skin.Red,18,!b.Ended && total>0)) b.Spawn(team);
    }
    void Rules()
    {
        int half=Mathf.RoundToInt(b.interval*2);
        int next=Stepper(0,"Odstęp fal",half,2,60,10,b.interval.ToString("0.#").Replace('.',',')+" s");
        if(next!=half) b.interval=next*.5f;
        Skin.Text(Row(16,1,180),"Kolizja",16,Skin.Ink,TextAnchor.MiddleLeft);
        for(int i=0;i<3;i++) if(Skin.Button(Row(202+102*i,1,99),Collisions[i],b.collision==i?Skin.Gold:Skin.Sand,15)) b.collision=i;
        if(Skin.Button(Row(12,2,496),"Automatyczne fale: "+(b.autoWaves?"tak":"nie"),b.autoWaves?Skin.Gold:Skin.Sand)) b.autoWaves=!b.autoWaves;
        if(Skin.Button(Row(12,3,496),"Niezniszczalne bazy: "+(b.immortal?"tak":"nie"),b.immortal?Skin.Gold:Skin.Sand)) b.immortal=!b.immortal;
        if(Skin.Button(Row(12,4,496),"Usuń jednostki",Skin.Sand)) { b.selected=null; b.ClearUnits(); }
        if(Skin.Button(Row(12,5,496),"Restart bitwy",Skin.Sand)) { b.Reset(); game.Paused=false; }
    }
    void Scenarios()
    {
        Skin.Text(Row(16,0,488),"Scenariusz zapisuje ustawienia i tempo.\nWczytanie zaczyna bitwę od nowa.",15,Soft);
        bool exists=Scenario.Exists;
        if(Skin.Button(Row(12,1,496),exists?"Nadpisz scenariusz":"Zapisz scenariusz",Skin.Sand)) { Scenario.Save(b,game.Speed); savedUntil=Time.unscaledTime+2; }
        if(Skin.Button(Row(12,2,496),"Wczytaj scenariusz",Skin.Gold,17,exists)) { game.Speed=Scenario.Load(b); game.Paused=false; tests=false; }
        Skin.Text(Row(16,3,488),Time.unscaledTime<savedUntil?"Zapisano":exists?"":"Brak zapisu",15,Skin.Ink);
    }
}
