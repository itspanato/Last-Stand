using System;
using System.Collections.Generic;

// Scenki przed misjami. Treść leży w Resources/Kampania/Scenki.txt i można ją zmieniać bez dotykania kodu.
public sealed class Scene
{
    public sealed class Actor
    {
        // Imię pokazywane w dymku i nazwa modelu z Folk.Troops albo „bohater”, „wrog”, „zloczynca”.
        public string name, model;
        // Barwa strony: 0 gracz, 1 wróg, 4 nikt.
        public int side;
        // Skąd wchodzi: -1 z lewej, 1 z prawej, 0 stoi od początku. Miejsce w metrach od środka kadru.
        public int from;
        public float x, z;
    }
    public sealed class Line { public int actor; public string text; public bool leaves; }
    public string id;
    public readonly List<Actor> actors=new List<Actor>();
    public readonly List<Line> lines=new List<Line>();

    // Format opisuje początek pliku Scenki.txt. Błąd podaje numer wiersza, żeby łatwo go znaleźć.
    public static Dictionary<string,Scene> Read(string text)
    {
        var all=new Dictionary<string,Scene>();
        Scene now=null;
        var rows=text.Replace("\r","").Split('\n');
        for(int n=0;n<rows.Length;n++)
        {
            string row=rows[n].Trim().TrimStart('\uFEFF');
            Exception Wrong(string why) => new FormatException("Scenki.txt, wiersz "+(n+1)+": "+why);
            if(row=="" || row.StartsWith("//")) continue;
            if(row.StartsWith("=="))
            {
                now=new Scene { id=row.Trim('=',' ') };
                if(now.id=="" || all.ContainsKey(now.id)) throw Wrong("pusta albo powtórzona nazwa scenki");
                all[now.id]=now;
                continue;
            }
            if(now==null) throw Wrong("tekst przed pierwszą scenką");
            int colon=row.IndexOf(':');
            if(colon<0) throw Wrong("brak dwukropka");
            string head=row.Substring(0,colon).Trim(), rest=row.Substring(colon+1).Trim();
            if(head=="postać")
            {
                var p=rest.Split('|');
                if(p.Length!=4) throw Wrong("postać potrzebuje czterech pól: imię | model | strona | miejsce");
                string side=p[2].Trim(), place=p[3].Trim();
                if(now.actors.Exists(q=>q.name==p[0].Trim())) throw Wrong("dwie postaci o tym samym imieniu");
                int count=now.actors.FindAll(q=>q.x<0==(place!="prawo")).Count;
                var a=new Actor { name=p[0].Trim(),model=p[1].Trim(),side=side=="gracz" ? 0 : side=="wróg" ? 1 : side=="nikt" ? 4 : throw Wrong("strona to gracz, wróg albo nikt"),
                    from=place=="lewo" ? -1 : place=="prawo" ? 1 : place=="stoi" ? 0 : throw Wrong("miejsce to lewo, prawo albo stoi") };
                // Kolejne osoby po tej samej stronie stają obok siebie, trochę z tyłu.
                a.x=(place=="prawo" ? 1 : -1)*(1.5f+1.5f*count);
                a.z=.9f*(count%2);
                now.actors.Add(a);
                continue;
            }
            int who=now.actors.FindIndex(q=>q.name==head);
            if(who<0) throw Wrong("nieznana postać „"+head+"”");
            if(rest=="") throw Wrong("pusta kwestia");
            now.lines.Add(new Line { actor=who,text=rest,leaves=rest=="(wychodzi)" });
        }
        foreach(var s in all.Values) if(s.actors.Count==0 || s.lines.Count==0) throw new FormatException("Scenki.txt: scenka „"+s.id+"” nie ma postaci albo kwestii");
        return all;
    }

    // ── Odtwarzanie ─────────────────────────────────────────────────────
    public const float Walk=2.4f, Away=9;
    // Stan jednej odtwarzanej scenki. Czas jest rzeczywisty, dotknięcie przeskakuje dalej.
    public sealed class Player
    {
        public readonly Scene scene;
        public readonly float[] x;
        public readonly bool[] walking;
        public int line { get; private set; }=-1;
        public float time { get; private set; }
        public bool Over { get; private set; }
        public Player(Scene s)
        {
            scene=s;
            x=new float[s.actors.Count];
            walking=new bool[x.Length];
            for(int i=0;i<x.Length;i++) x[i]=s.actors[i].from==0 ? s.actors[i].x : s.actors[i].from*Away;
        }
        public Line Now => line>=0 && line<scene.lines.Count ? scene.lines[line] : null;
        // Litery pojawiają się stopniowo.
        public int Letters => Now==null ? 0 : Math.Min(Now.text.Length,(int)(time*38));
        bool Left(int i) { for(int k=0;k<=line && k<scene.lines.Count;k++) if(scene.lines[k].actor==i && scene.lines[k].leaves) return true; return false; }
        float Goal(int i) => Left(i) ? (scene.actors[i].x<0 ? -1 : 1)*(Away+1) : scene.actors[i].x;
        public int Facing(int i) => walking[i] ? Math.Sign(Goal(i)-x[i]) : scene.actors[i].x<0 ? 1 : -1;
        public void Step(float dt)
        {
            if(Over) return;
            time+=dt;
            bool moving=false;
            for(int i=0;i<x.Length;i++)
            {
                float way=Goal(i)-x[i];
                walking[i]=Math.Abs(way)>.01f;
                if(!walking[i]) continue;
                moving=true;
                x[i]+=Math.Sign(way)*Math.Min(Math.Abs(way),Walk*dt);
            }
            // Rozmowa zaczyna się, gdy wszyscy dojdą. Wyjście nie czeka na dotknięcie.
            if(line<0 ? !moving : Now.leaves && !moving) Advance();
        }
        void Advance() { line++; time=0; if(line>=scene.lines.Count) Over=true; }
        // Pierwsze dotknięcie kończy pisanie kwestii, drugie przechodzi do następnej.
        public void Tap()
        {
            if(Over) return;
            if(line<0 || Now.leaves) { for(int i=0;i<x.Length;i++) x[i]=Goal(i); return; }
            if(Letters<Now.text.Length) { time=1000; return; }
            Advance();
        }
        public void Skip() => Over=true;
    }
}
