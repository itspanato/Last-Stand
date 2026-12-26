using System;
using System.Collections.Generic;

// Testy zasad kampanii. Uruchamia je BattleChecks razem z resztą.
public static class CampaignChecks
{
    static void Need(bool ok,string what) { if(!ok) throw new InvalidOperationException("Kampania: "+what); }

    public static void Run()
    {
        Shapes(); Battles(); Villain(); Progress(); Deadline(); Rebirth(); Unlocks(); Texts();
    }

    static void Shapes()
    {
        var ids=new HashSet<string>();
        foreach(var m in Campaign.Missions)
        {
            Need(ids.Add(m.id) && m.bends.Length==m.roads && m.roads>=Roads.Least && m.roads<=Roads.Most,"opis misji "+m.id);
            for(int l=0;l<m.roads;l++)
            {
                var line=Roads.Line(m.roads,l,m.bends);
                for(int i=2;i<line.Length;i+=2) Need(line[i]>line[i-2],"droga cofa się: "+m.id);
                if(l==0) continue;
                var above=Roads.Line(m.roads,l-1,m.bends);
                // Między koszarami drogi nie mogą się zlewać.
                for(int i=0;i<line.Length;i+=2) if(Math.Abs(line[i])<6) Need(above[i+1]-line[i+1]>4.2f,"drogi za blisko: "+m.id);
            }
        }
        Need(Campaign.Missions[Campaign.Missions.Length-1].villain,"złoczyńca czeka na końcu");
    }
    static void Clear(Battle b) { b.ClearUnits(); }
    static void Battles()
    {
        var stats=UnitStats.Defaults();
        foreach(int k in new[]{ 0,3,6 }) foreach(var race in Races.All)
        {
            var m=Campaign.Missions[k]; var s=new Campaign.Save();
            Battle Play()
            {
                var b=Campaign.Start(stats,race,s,m,Level.Medium);
                Need(b.Open && !b.four && b.Sides==2 && b.Lanes==m.roads && b.races[0]==race && b.races[1]!=race,"ustawienie bitwy");
                Need(b.Choose(0,Races.Pick(race,Perk.Order)),"wybór perku");
                var p=new Commander(0,Opening.Army,Level.Medium);
                bool far=false; var used=new bool[m.roads];
                for(int t=0;t<240 && !b.Ended;t++)
                {
                    p.Decide(b); b.Step(1);
                    foreach(var u in b.units)
                    {
                        Need(!float.IsNaN(u.x+u.z) && Math.Abs(u.x)<30 && Math.Abs(u.z)<25,"żołnierz wyszedł z mapy");
                        if(u.team==0) { used[u.lane]=true; if(u.x>5) far=true; }
                    }
                }
                Need(far && Array.TrueForAll(used,q=>q),$"wojsko dochodzi do wroga każdą drogą: {race} {k} far {far} {string.Join(",",used)} {b.elapsed} hp {b.hp[0]} {b.hp[1]} wrog {b.races[1]}");
                return b;
            }
            var one=Play(); var two=Play();
            Need(one.elapsed==two.elapsed && one.hp[0]==two.hp[0] && one.hp[1]==two.hp[1] && one.units.Count==two.units.Count,"ta sama bitwa daje ten sam wynik");
        }
        // Ulepszenia i talenty trafiają do bitwy.
        var rich=new Campaign.Save { gold=100000 };
        for(int u=0;u<Campaign.Upgrades.Length;u++) while(Campaign.Buy(rich,u)) { }
        rich.talents.AddRange(new[]{ "weterani","chorazy","garnizon" });
        var plain=Campaign.Start(stats,Race.Humans,new Campaign.Save(),Campaign.Missions[3],Level.Medium);
        var strong=Campaign.Start(stats,Race.Humans,rich,Campaign.Missions[3],Level.Medium);
        plain.Choose(0,Perk.Order); strong.Choose(0,Perk.Order);
        Need(strong.CastleMax(0)>plain.CastleMax(0) && strong.CastleMax(1)==plain.CastleMax(1),"mury");
        Need(strong.economies[0].Gold==plain.economies[0].Gold+150 && strong.economies[0].Income==plain.economies[0].Income+3,"skarbiec i handel");
        for(int l=0;l<3;l++) Need(strong.economies[0].Level(l)==2 && plain.economies[0].Level(l)==1,"garnizon");
        Need(strong.heroes[0].Body!=null && plain.heroes[0].Body==null,"chorąży");
        Need(strong.heroes[0].Stats.maxHp>plain.heroes[0].Stats.maxHp,"trening bohatera");
    }
    static void Villain()
    {
        var m=Campaign.Missions[Campaign.Missions.Length-1];
        var b=Campaign.Start(UnitStats.Defaults(),Race.Humans,new Campaign.Save(),m,Level.Medium);
        b.Choose(0,Perk.Order);
        b.Step(1); b.hp[1]=0; b.Step(1);
        Need(!b.Ended && b.VillainLeft && b.VillainWait>0,"upadek zamku nie kończy misji ze złoczyńcą");
        for(int i=0;i<Battle.VillainDelay+1;i++) b.Step(1);
        Need(b.villain!=null && b.villain.team==1 && !b.Ended,"złoczyńca wychodzi z ruin");
        float x=b.villain.x; for(int i=0;i<12;i++) { Clear2(b); b.Step(1); }
        Need(b.villain.x<x-3,"złoczyńca idzie na gracza");
        b.villain.attacker=0; b.villain.incoming=9999999; b.Step(1); b.Step(1);
        Need(b.Ended && b.hp[0]>0 && !b.VillainLeft,"śmierć złoczyńcy kończy misję");
        var other=Campaign.Start(UnitStats.Defaults(),Race.Humans,new Campaign.Save(),Campaign.Missions[0],Level.Medium);
        other.Choose(0,Perk.Order); other.Step(1); other.hp[1]=0; other.Step(1);
        Need(other.Ended,"zwykła misja kończy się na zamku");
    }
    static void Clear2(Battle b) => b.units.RemoveAll(u=>u!=b.villain);
    static void Progress()
    {
        var book=new Campaign.Book(); var s=book.Of(Race.Humans); var path=Campaign.Path(Race.Humans);
        Need(Campaign.IsOpen(Race.Humans,s,0) && !Campaign.IsOpen(Race.Humans,s,1),"na początku otwarta jest pierwsza misja");
        var r=Campaign.Finish(book,Race.Humans,path[0],false);
        Need(!r.won && s.gold==path[0].gold*Campaign.LossShare/100 && !s.Done(path[0]),"przegrana daje część złota i nie otwiera drogi");
        s.gold=0; r=Campaign.Finish(book,Race.Humans,path[0],true);
        Need(r.first && s.gold==path[0].gold && Campaign.IsOpen(Race.Humans,s,1) && !Campaign.IsOpen(Race.Humans,s,2) && Campaign.Next(Race.Humans,s)==1,"wygrana");
        r=Campaign.Finish(book,Race.Humans,path[0],true);
        Need(!r.first && r.gold==path[0].gold*Campaign.RepeatShare/100 && s.done.Count==1,"powtórka");
        Need(book.Of(Race.Fungi).done.Count==0 && book.Of(Race.Fungi).gold==0,"każda rasa ma własny zapis");
        s.gold=39; Need(!Campaign.Buy(s,0) && s.gold==39,"za mało złota");
        s.gold=40; Need(Campaign.Buy(s,0) && s.gold==0 && s.Level("ostrza")==1,"zakup ulepszenia");
    }
    static void Deadline()
    {
        var s=new Campaign.Save(); var m=Campaign.Missions[1];
        var b=Campaign.Start(UnitStats.Defaults(),Race.Humans,s,m,Level.Medium); b.Choose(0,Perk.Order);
        int power=b.arena.sides[1].attack;
        Campaign.Pass(Race.Humans,s,m,b,10); Need(s.clock==10 && b.arena.sides[1].attack==power && !s.CanPrestige,"zegar przed terminem");
        s.clock=s.Limit+60; Campaign.Pass(Race.Humans,s,m,b,60);
        Need(s.Late && s.Growth==2*Campaign.GrowthPerMinute && b.arena.sides[1].attack==power+s.Growth && b.arena.sides[0].attack==100,"po terminie rośnie tylko wróg");
        Need(s.CanPrestige && Campaign.IsOpen(Race.Humans,s,0),"po terminie można grać dalej albo się odrodzić");
    }
    static void Rebirth()
    {
        var book=new Campaign.Book(); var s=book.Of(Race.Humans);
        Need(Campaign.Prestige(book,Race.Humans).Count==0 && s.prestige==0,"odrodzenie wymaga terminu albo złoczyńcy");
        foreach(var m in Campaign.Path(Race.Humans)) Campaign.Finish(book,Race.Humans,m,true);
        Campaign.Buy(s,0); int gold=s.gold;
        Need(s.slain && s.wins==1 && s.Reward==Campaign.PointsBase+3+Campaign.PointsForVillain,"nagroda za złoczyńcę");
        int points=s.Reward; Campaign.Prestige(book,Race.Humans);
        Need(s.prestige==1 && s.points==points && s.done.Count==0 && s.clock==0 && !s.slain && !s.CanPrestige,"nowe podejście");
        Need(!Campaign.KeepUpgrades || s.gold==gold && s.Level("ostrza")==1,"złoto i ulepszenia zostają");
        Need(!Campaign.Learn(Race.Humans,s,2,1),"talent wymaga poprzedniego");
        Need(Campaign.Learn(Race.Humans,s,2,0) && s.done.Count==1 && Campaign.Next(Race.Humans,s)==1,"znany szlak");
        float limit=s.Limit; Need(Campaign.Learn(Race.Humans,s,2,1) && s.Limit>limit,"zapas czasu");
        Need(Campaign.Learn(Race.Humans,s,2,2) && s.done.Count==3 && s.points==points-6,"skrót przez pola");
        s.clock=s.Limit; Campaign.Prestige(book,Race.Humans); Need(s.done.Count==3,"talenty działają od razu po odrodzeniu");
        Need(Campaign.Power(Race.Humans,s,Campaign.Missions[0])==Campaign.Power(Race.Humans,new Campaign.Save(),Campaign.Missions[0])+2*Campaign.GrowthPerPrestige,"wróg rośnie po odrodzeniu");
    }
    static void Unlocks()
    {
        var book=new Campaign.Book(); Campaign.Unlock(book);
        foreach(var r in Races.All) Need(book.Of(r).unlocked==(r==Race.Humans),"na początku tylko ludzie");
        var path=Campaign.Path(Race.Humans);
        for(int i=0;i<path.Length;i++)
        {
            var fresh=Campaign.Finish(book,Race.Humans,path[i],true).unlocked;
            Need(i==2 ? fresh.Contains(Race.Fungi) && fresh.Count==1 : i==path.Length-1 ? fresh.Contains(Race.Demons) && fresh.Contains(Race.Bodiless) && fresh.Count==2 : fresh.Count==0,"odblokowanie po misji "+(i+1));
        }
        Need(Campaign.Prestige(book,Race.Humans).Contains(Race.Stones),"kamienie po odrodzeniu");
        Need(!book.Of(Race.Undead).unlocked && Campaign.Finish(book,Race.Fungi,path[path.Length-1],true).unlocked.Contains(Race.Undead),"nieumarli po dwóch rasach");
        // Zapis ze starszej wersji z mniejszą liczbą ras.
        var old=new Campaign.Book { saves=new[]{ new Campaign.Save { gold=7 } } };
        Need(old.Of(Race.Undead)!=null && old.Of(Race.Humans).gold==7 && old.Of(Race.Humans).unlocked,"stary zapis");
    }
    static void Texts()
    {
        var all=Scene.Read("// uwaga\n== a\npostać: Jan | bohater | gracz | lewo\npostać: Ewa | Mag | wróg | prawo\nJan: Cześć: to ja\nEwa: (wychodzi)\nJan: Koniec\n");
        var s=all["a"]; Need(s.actors.Count==2 && s.lines.Count==3 && s.lines[0].text=="Cześć: to ja" && s.lines[1].leaves,"odczyt scenki");
        var p=new Scene.Player(s);
        for(int i=0;i<300 && p.line<0;i++) p.Step(.033f);
        Need(p.line==0 && p.x[0]<0 && p.x[1]>0,"postaci dochodzą i zaczynają rozmowę");
        p.Tap(); Need(p.line==0 && p.Letters==p.Now.text.Length,"pierwsze dotknięcie dopisuje kwestię");
        p.Tap(); Need(p.line==1,"drugie przechodzi dalej");
        for(int i=0;i<300 && p.line==1;i++) p.Step(.033f);
        Need(p.line==2 && p.x[1]>Scene.Away,"wyjście ze sceny");
        p.Tap(); p.Tap(); Need(p.Over,"koniec scenki");
        foreach(string bad in new[]{ "Jan: bez scenki","== a\npostać: Jan | x\nJan: a","== a\npostać: Jan | Mag | gracz | lewo\nOla: kto to","== a" })
        {
            bool caught=false; try { Scene.Read(bad); } catch(FormatException) { caught=true; }
            Need(caught,"błąd w pliku scenek jest wykrywany");
        }
    }
}
