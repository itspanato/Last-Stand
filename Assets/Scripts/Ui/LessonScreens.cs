using System;
using UnityEngine;

// Samouczek na ekranie: propozycja przy pierwszej grze, kolejne podpowiedzi i wynik. Zasady tej bitwy są w Lesson.cs.
public sealed partial class BattleHud
{
    // Krok lekcji. Czeka na ready, potem pokazuje dymek aż do done. Zatrzymany krok wstrzymuje bitwę
    // i przyjmuje dotyk tylko w ramce. Krok bez ramki ma przycisk Dalej.
    sealed class Step
    {
        public string text;
        public Func<bool> ready, done;
        public Func<Rect> at;
        public Action enter;
        public bool free;
    }
    Step[] steps;
    int step;
    bool told, next, offered;
    float toldAt;

    public int LessonStep => step;
    public bool LessonOver => steps!=null && step>=steps.Length;
    // Co wolno teraz dotknąć. Dla testu klikania.
    public Rect LessonTarget => steps==null || step>=steps.Length || !told ? default : steps[step].at!=null ? steps[step].at() : steps[step].free ? default : LessonNext;
    bool Locked => game.Teaching && told && steps!=null && step<steps.Length && !steps[step].free;

    Step[] Script()
    {
        var e=b.economies[0];
        var m=b.magic[0];
        int Fighting(int l) { int n=0; foreach(var f in b.units) if(f.team==0 && f.lane==l && f.targetId>0) n++; return n; }
        int Wounded(int l) { int n=0; foreach(var f in b.units) if(f.team==0 && f.lane==l && f.hp*10<f.stats.maxHp*8) n++; return n; }
        // Czar uczymy tam, gdzie się przyda: na drodze, na której najwięcej się dzieje.
        bool Busiest(Func<int,int> of,int least)
        {
            int best=0;
            for(int l=1;l<b.Lanes;l++) if(of(l)>of(best)) best=l;
            if(of(best)<least) return false;
            b.lane=best;
            return true;
        }
        void Watch() { Close(); game.Front(b.lane); }
        bool healed=false;
        return new[]{
            new Step { text="Po lewej stoi twój zamek, po prawej zamek wroga. Wygrywa ten, kto zburzy zamek przeciwnika.",enter=()=>{ if(!game.Wide) game.Overview(); } },
            new Step { text="Wojsko walczy samo. Z każdych koszar co 10 sekund rusza nowa fala." },
            new Step { text="Złoto wpada co sekundę i za pokonanych wrogów. Wydajesz je na ulepszenia. Otwórz je teraz.",at=()=>Skin.At(W-84,H-84,76,75),done=()=>page==Page.Army },
            new Step { text="Targ zwiększa dochód do końca bitwy, dlatego warto go kupić na początku.",at=()=>D(10,109,DW-20,58),done=()=>e.Market>0,enter=()=>b.Lend(e.Cost(Upgrade.Market),0) },
            new Step { text="Teraz wzmocnij fale. Otwórz zakładkę Koszary.",at=()=>D(10+2*70.6f,54,68,50),done=()=>page==Page.Gate },
            new Step { text="Koszary II dodają do każdej fali mocniejszego żołnierza. Każda droga ma własne koszary.",at=()=>D(10,366,DW-20,66),done=()=>e.Level(0)+e.Level(1)>2,enter=()=>b.Lend(e.Cost(Upgrade.Barracks,b.lane),0) },
            new Step { text="Świetnie! Popatrz na bitwę. Mapę przesuwasz palcem, a dwoma palcami przybliżasz.",free=true,enter=()=>{ Close(); game.Base(); },
                done=()=>Time.unscaledTime-toldAt>5 && b.SpellWait(0,Spell.Rally)==0 && Busiest(Fighting,3) || m.Casts>0 },
            new Step { text="Czas na czary. Okrzyk daje +5 ataku wojsku na wybranej drodze. Czary kosztują manę, a mana sama wraca.",
                at=()=>Skin.At(W-150,H-140,69,59),done=()=>m.Casts>0,enter=()=>{ Watch(); b.Lend(0,Magic.Cost(Spell.Rally)); } },
            new Step { text="Wojsko bije teraz mocniej. Dotknij karty na dole, żeby wybrać drogę dla czarów.",free=true,
                done=()=>healed || b.elapsed-m.LastTime>6 && b.SpellWait(0,Spell.Heal)==0 && Busiest(Wounded,2) },
            new Step { text="Masz rannych. Leczenie przywraca po 40 zdrowia każdemu na tej drodze.",at=()=>Skin.At(W-77,H-140,69,59),
                done=()=>healed|=m.Casts>0 && m.LastSpell==Spell.Heal,enter=()=>{ Watch(); b.Lend(0,Magic.Cost(Spell.Heal)); } },
            new Step { text="Przyda się bohater. Dotknij jego portretu.",at=()=>Skin.At(W-150,H-76,62,67),ready=()=>b.elapsed-m.LastTime>6,
                done=()=>page==Page.Hero || b.heroes[0].Recruited,enter=()=>Close() },
            new Step { text="Bohater walczy obok wojska i rośnie w siłę. Gdy padnie, możesz go przywrócić.",at=()=>D(12,364,DW-24,62),
                done=()=>b.heroes[0].Recruited,enter=()=>b.Lend(b.heroes[0].Price,0) },
            new Step { text="Bohater już idzie. Złoto rośnie, więc możesz kupować kolejne ulepszenia.",free=true,enter=()=>Close(),
                done=()=>b.wards[0]>0 || b.WardWait(0)==0 },
            new Step { text="Wróg pod zamkiem! Zaklęcie zamku jest darmowe i razi wszystkich wokół murów, ale wraca dopiero po 150 sekundach.",
                at=()=>Skin.At(W-150,H-220,69,59),done=()=>b.wards[0]>0,enter=()=>{ Close(); b.Raid(b.lane,Lesson.Raiders); game.Base(); } },
            new Step { text="Obrona się udała! Zaraz dostaniesz drugi perk.",free=true,done=()=>b.CanChooseSecond(0) || offered },
            new Step { text="W połowie bitwy wybierasz drugi perk. Połącz go z pierwszym.",at=()=>Skin.At(8,104,164,50),done=()=>offered,enter=()=>Close() },
            new Step { text="Umiesz już wszystko, co ważne. Ulepszaj wojsko i zburz zamek wroga!",free=true,done=()=>Time.unscaledTime-toldAt>9 },
        };
    }

    // Przed rysowaniem przycisków: przejście do następnego kroku i blokada dotyku poza ramką.
    void Teach()
    {
        steps ??= Script();
        if(b.Ended) step=steps.Length;
        if(Event.current.type==EventType.Repaint)
            while(step<steps.Length)
            {
                var s=steps[step];
                if(!told)
                {
                    if(s.done!=null && !s.free && s.done()) { step++; continue; }
                    if(s.ready!=null && !s.ready()) break;
                    told=true; next=false; toldAt=Time.unscaledTime;
                    b.selected=null;
                    s.enter?.Invoke();
                    if(!s.free) game.Paused=true;
                }
                if(!(s.done!=null ? s.done() : next)) break;
                step++;
                told=false;
                if(!s.free) game.Paused=false;
            }
        Lock();
    }
    void Lock() { if(Locked) Skin.Only=steps[step].at!=null ? steps[step].at() : new Rect(-1,-1,0,0); }

    Rect Bubble(bool button)
    {
        float mid=page!=Page.None ? (W-376)/2 : W/2, w=Mathf.Min(440,page!=Page.None ? W-376-20 : W-20);
        return Skin.At(mid-w/2,112+Drop,w,button?142:92);
    }
    public Rect LessonNext { get { var r=Bubble(true); return Skin.In(r,r.width/Skin.U-142,90,128,42); } }
    public static Rect LessonSkip => Skin.At(8,60,164,38);
    // Po narysowaniu wszystkiego innego: przyciemnienie, ramka, strzałka i dymek.
    void Guide()
    {
        Skin.Only=null;
        if(b.Ended || results) return;
        if(step<steps.Length && told)
        {
            var s=steps[step];
            // Dymek, który niczego nie wymaga, znika sam.
            bool bubble=!s.free || Time.unscaledTime-toldAt<9 && page==Page.None;
            if(s.at!=null)
            {
                var r=s.at();
                Shade(r);
                float pulse=.5f+.5f*Mathf.Sin(Time.unscaledTime*6);
                Skin.Frame(Skin.Grow(r,3+3*pulse),Skin.Gold,4,16);
                Arrow(r,pulse);
            }
            if(bubble)
            {
                bool button=!s.free && s.at==null;
                var r=Bubble(button);
                Skin.Zone(r); Skin.Sheet(r,16);
                Skin.Icon(Skin.In(r,8,8,74,74),"Straznik-0");
                Skin.Text(Skin.In(r,90,8,r.width/Skin.U-104,76),s.text,16.5f,Skin.Ink,TextAnchor.MiddleLeft,true);
                if(button && Skin.Button(LessonNext,"Dalej",Skin.Green,19)) next=true;
            }
        }
        if(step<steps.Length && (page==Page.None || Locked)) { if(Skin.Button(LessonSkip,"Pomiń samouczek",Skin.Sand,14)) { game.Graduate(false); return; } }
        // Między klatkami blokada zostaje, bo mapa pyta o nią w Update.
        Lock();
    }
    // Ciemniej wszędzie poza ramką.
    static void Shade(Rect r)
    {
        var c=new Color(.06f,.03f,.02f,.5f);
        Skin.Fill(new Rect(0,0,Screen.width,r.y),c); Skin.Fill(new Rect(0,r.yMax,Screen.width,Screen.height-r.yMax),c);
        Skin.Fill(new Rect(0,r.y,r.x,r.height),c); Skin.Fill(new Rect(r.xMax,r.y,Screen.width-r.xMax,r.height),c);
    }
    // Strzałka z lewej albo, przy lewej krawędzi, z prawej strony ramki.
    static void Arrow(Rect r,float pulse)
    {
        bool left=r.x>Screen.width*.3f;
        float u=Skin.U, x=left ? r.x-(16+10*pulse)*u : r.xMax+(16+10*pulse)*u, y=r.center.y;
        for(int k=0;k<2;k++)
            for(int i=0;i<14;i++)
            {
                float h=(k==0?6:0)+(14-i)*2.2f, at=x+(left?-1:1)*(14-i)*1.6f*u;
                Skin.Fill(new Rect(at-1.6f*u-(k==0?2*u:0),y-h*u/2,(k==0?7.2f:3.2f)*u,h*u),k==0?Skin.Ink:Skin.Gold);
            }
    }

    // ── Pierwsza gra ────────────────────────────────────────────────────
    public static Rect LessonYes => Skin.At(Skin.W/2-190,Skin.H/2+54,232,64);
    public static Rect LessonNo => Skin.At(Skin.W/2+52,Skin.H/2+54,138,64);
    void Invite()
    {
        Dim(.45f);
        var r=Skin.At(W/2-214,H/2-138,428,276);
        Skin.Sheet(r,20);
        Skin.Icon(Skin.In(r,16,18,112,112),"Straznik-0");
        Skin.Text(Skin.In(r,134,20,280,38),"Pierwszy raz?",28,Skin.Ink,TextAnchor.MiddleLeft);
        Skin.Text(Skin.In(r,134,60,278,72),"Krótka bitwa pokaże ci perki, ulepszenia i czary. Trwa około 4 minut.",17,Soft,TextAnchor.UpperLeft,true);
        Skin.Text(Skin.In(r,20,146,388,32),"Zawsze znajdziesz ją w menu pod przyciskiem Samouczek.",13.5f,Soft);
        if(Skin.Button(LessonYes,"Zaczynamy",Skin.Green,23)) { game.Learn(); return; }
        if(Skin.Button(LessonNo,"Pomiń",Skin.Sand,18)) game.Decline();
    }
    public static Rect LessonKey => Skin.At(Mathf.Max(24,Skin.W*.06f)+346,308,250,52);
    void LessonButton()
    {
        if(Skin.Key(LessonKey,Skin.Sand,out var face,16)) { game.Learn(); return; }
        Skin.Icon(Skin.In(face,8,2,42,42),"Gwiazda");
        Skin.Text(Skin.In(face,54,0,186,46),"Samouczek",19,Skin.Ink,TextAnchor.MiddleLeft);
    }

    // ── Wynik ───────────────────────────────────────────────────────────
    public static Rect LessonEnd(int i) => Skin.At(Skin.W/2-190+i*244,Skin.H/2+70,i==0?236:136,60);
    void LessonResults()
    {
        Dim(.5f);
        bool won=b.hp[0]>0;
        var r=Skin.At(W/2-210,H/2-160,420,312);
        Skin.Sheet(r,20);
        Skin.Icon(Skin.In(r,170,8,80,72),won?"Korona":"Czaszka");
        Skin.Text(Skin.In(r,14,82,392,38),won?"Wygrana! Umiesz już grać":"Tym razem się nie udało",27,won?new Color32(196,112,16,255):Skin.Red);
        Skin.Text(Skin.In(r,24,124,372,92),won?"W pełnej bitwie walczą cztery strony naraz. Wybierz rasę, zdobywaj obozy po drodze i zburz trzy zamki.":"Spróbuj jeszcze raz. Podpowiedzi zaczną się od początku.",16.5f,Soft,TextAnchor.MiddleCenter,true);
        if(Skin.Button(LessonEnd(0),won?"Zagraj pełną bitwę":"Jeszcze raz",Skin.Green,19)) { if(won) game.Graduate(true); else game.Restart(); return; }
        if(Skin.Button(LessonEnd(1),"Menu",Skin.Sand,19)) game.Graduate(false);
    }
}
