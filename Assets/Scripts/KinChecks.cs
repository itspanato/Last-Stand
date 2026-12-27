using System;
using System.Collections.Generic;

// Zasady sześciu nowszych ras: Rój, Sieć, Łowcy Głów, Bezcieleśni, Paladyni Świtu i Księżycowe Elfy.
public static partial class BattleChecks
{
    // Pusta plansza z jedną rasą gracza, wybranym perkiem i trzema rywalami, którzy nic nie kupują.
    static Battle Field(Race race,int slot,int gold=0,Champion hero=null)
    {
        var b=new Battle(four:true,races:new[]{ race,Race.Humans,Race.Humans,Race.Humans },champion:hero) { autoWaves=false,immortal=true };
        Require(b,b.Choose(0,Races.Pick(race,(Perk)slot)),"Wybór perku "+race);
        b.ClearUnits();
        b.economies[0].Refund(gold);
        return b;
    }
    static Fighter Kind(Battle b,int team,int form,int kind,float x,float z)
    {
        var s=b.stats[Battle.Stat(b.races[team],form)];
        var f=new Fighter { id=800000+b.units.Count,team=team,race=b.races[team],kind=kind,form=form,stats=s,hp=s.maxHp,x=x,z=z,attacker=team,dest=1,lane=0,
            perk=b.magic[team].Choice,extra=b.magic[team].Second };
        b.units.Add(f);
        return f;
    }
    // Kroki, w których na planszy zostają tylko wybrani.
    static void Only(Battle b,float seconds,params Fighter[] keep)
    {
        for(int i=0;i<seconds*30;i++) { b.units.RemoveAll(u=>Array.IndexOf(keep,u)<0 && u.team!=0); b.Step(Dt); }
    }
    static void CheckKin()
    {
        foreach(var race in Races.All)
        {
            if(!Kin.New(race)) continue;
            for(int slot=1;slot<=6;slot++)
            {
                var perk=Races.Pick(race,(Perk)slot);
                Require(null,Races.Of(perk)==race && !Races.WarCamps(perk) && !Races.Heroic(perk),"Perk "+perk+" należy do "+race);
            }
            var b=new Battle(four:true,races:new[]{ race,Race.Humans,Race.Fungi,Race.Undead });
            Require(b,b.Choose(0,Races.Pick(race,Perk.Order)),"Perk "+race);
            foreach(var u in b.units) if(u.team==0) Require(b,u.Model>=Fighter.NewModels && u.form>=0 && u.stats.maxHp>1,"Ciało jednostki "+race);
            for(int k=0;k<=Battle.Griffin;k++) for(int c=1;c<=2;c++)
            {
                var art=Kin.ArtOf(race,k,c);
                Require(b,art!=Kin.Art.None && (art!=Kin.Art.More || k==0),"Umiejętność "+race+" "+k);
            }
            b.economies[0].Refund(500);
            Require(b,b.Summon(0,1) && b.heroes[0].Body.Model==Fighter.NewModels+Kin.Offset(race)+Kin.HeroForm,"Bohater "+race);
            for(int i=0;i<90;i++) b.Step(1);
            b.Reset();
            Require(b,b.races[0]==race && b.elapsed==0 && b.magic[0].Choice==Perk.None,"Reset "+race);
        }
    }

    static void CheckSwarm()
    {
        var b=Field(Race.Swarm,1,2000);
        Require(b,!b.CanAid(0,Aid.Guards) && !b.Support(0,Aid.Guards) && !b.economies[0].tree.Has(Upgrade.Guards),"Rój bez zwykłego wsparcia");
        int gold=b.economies[0].Gold, price=b.BreedPrice(0,0);
        Require(b,b.Breed(0,0,2) && b.economies[0].Gold==gold-price && b.units.Count==1 && b.units[0].lane==2,"Kupiony potwór idzie wybraną drogą");
        Require(b,b.BreedPrice(0,0)>price && b.BreedPrice(0,1)==new Battle(four:true,races:new[]{Race.Swarm,Race.Humans,Race.Humans,Race.Humans}).BreedPrice(0,1),"Drożeje tylko ten sam potwór");
        Require(b,!b.CanBreed(0,3,2) && !b.CanBreed(1,0,0),"Większe potwory wymagają koszar");
        for(int i=0;i<Battle.BreedCalm+1;i++) { b.ClearUnits(); b.Step(1); }
        Require(b,b.BreedPrice(0,0)==price,"Cena wraca");
        // Perk zastępujący jednostkę daje jeden stopień ewolucji od razu.
        Require(b,b.Stage(0,6)==1 && b.Stage(0,0)==0,"Stopień wyżej za perk");
        b.ClearUnits(); b.Breed(0,0,0);
        var plain=b.stats[Battle.Stat(Race.Swarm,6)];
        Require(b,b.units[0].form==6 && b.units[0].stats.maxHp==(plain.maxHp*110+50)/100,"Skoczek ma wyższy stopień");
        // Mutacja po zabitych wrogach.
        Require(b,!b.Mutate(0,Gene.Fangs),"Mutacja za wcześnie");
        for(int i=0;i<b.GeneGoal(0);i++) { b.ClearUnits(); var foe=Put(b,1,0,0,1); foe.attacker=0; foe.incoming=9; b.Step(Dt); }
        Require(b,b.CanMutate(0) && b.Mutate(0,Gene.Shell) && !b.CanMutate(0) && b.hives[0].genes[1]==1,"Jedna mutacja do wyboru");
        // Śluz leczy i przyspiesza tylko na swojej drodze.
        b.ClearUnits();
        var near=Kind(b,0,0,0,b.HomeX(0)+3,b.HomeZ(0)); near.stun=9; near.hp=20;
        var away=Kind(b,0,0,0,0,0); away.stun=9; away.hp=20;
        Only(b,2.1f,near,away);
        Require(b,near.hp>20 && near.quick>0 && away.hp==20,"Śluz leczy przy bazie");
        float reach=b.SlimeReach(0,0);
        near.x=b.HomeX(0); near.z=b.HomeZ(0)+reach-1; away.hp=0;
        for(int i=0;i<150;i++) { near.stun=9; b.units.RemoveAll(u=>u!=near); b.Step(Dt); }
        Require(b,b.SlimeReach(0,0)>reach,"Śluz rośnie na kontrolowanej drodze");
    }

    static void CheckNet()
    {
        var b=Field(Race.Net,4);
        float x=b.HomeX(0)+14, z=b.HomeZ(0);
        var tank=Kind(b,0,2,2,x,z); var gun=Kind(b,0,3,3,x+.8f,z); var eye=Kind(b,0,4,4,x,z+.8f); var man=Kind(b,0,0,0,x,z-.8f);
        foreach(var u in b.units) { u.stun=99; u.hp/=2; }
        int half=tank.hp, weak=man.hp;
        Only(b,3.1f,tank,gun,eye,man);
        Require(b,man.hp>weak && tank.hp==half && !man.Machine && tank.Machine && eye.Machine,"Ludzie się leczą, maszyny nie");
        Require(b,b.Mergers(0,x,z).Count==3 && b.CanMerge(0,x,z) && !b.CanMerge(0,0,0),"Trzy maszyny w obszarze");
        int sum=tank.hp+gun.hp+eye.hp, most=tank.stats.maxHp+gun.stats.maxHp+eye.stats.maxHp;
        Require(b,b.Merge(0,x,z) && b.units.Count==2,"Złączenie trzech w jedną");
        var c=b.units.Find(u=>u.cores!=null);
        Require(b,c.cores[0]==1 && c.cores[1]==1 && c.cores[2]==1 && c.hp>sum && c.hp<c.stats.maxHp && c.stats.maxHp>=most && c.stats.range>5,"Kolos ma cechy składników i jest częściowo naprawiony");
        Require(b,c.stats.moveSpeed<tank.stats.moveSpeed+.3f && b.Mergers(0,c.x,c.z).Count==0 && b.MergeWait(0)>0,"Kolos nie łączy się dalej");
        // Zapasowy rdzeń zostawia Tłocznika.
        c.attacker=1; c.incoming=99999; b.units.Remove(man); b.Step(Dt);
        Require(b,b.units.Exists(u=>u.team==0 && u.form==2 && u.cores==null),"Zapasowy rdzeń");
        // Postęp jest nieunikniony.
        b=Field(Race.Net,3);
        tank=Kind(b,0,2,2,x,z); man=Kind(b,0,0,0,x+1,z); tank.stun=man.stun=99; man.hp=man.stats.maxHp/4;
        int before=tank.stats.maxHp;
        Only(b,1.1f,tank,man);
        Require(b,!b.units.Contains(man) && tank.fused==1 && tank.stats.maxHp>before && b.stats[Battle.Stat(Race.Net,2)].maxHp==before,"Przymusowe połączenie");
        half=tank.hp; Only(b,3.1f,tank);
        Require(b,tank.hp<half,"Połączona maszyna traci życie");
    }

    static void CheckHunters()
    {
        var b=Field(Race.Hunters,5);
        Require(b,b.lodges[0].Points==Battle.TrophyStart && b.CanTrade(0,Trade.Bows),"Pierwsza wymiana od razu");
        b.lodges[0].Points=0;
        float x=b.HomeX(0), z=b.HomeZ(0);
        b.Step(Dt);
        var keeper=b.lodges[0].Keeper;
        Require(b,keeper!=null && b.lodges[1]==null,"Strażnik bazy od początku");
        // Na posterunku stoi spokojnie, także potrącony przez swoich.
        var calm=Field(Race.Hunters,5); calm.Step(Dt);
        var still=calm.lodges[0].Keeper;
        for(int i=0;i<90;i++) { calm.units.RemoveAll(u=>u!=still); calm.Step(Dt); }
        float faced=still.yaw, stood=still.x;
        for(int i=0;i<90;i++)
        {
            calm.units.RemoveAll(u=>u!=still);
            if(i==30) still.x=stood+=.5f;
            calm.Step(Dt);
            Require(calm,still.yaw==faced && still.x==stood,"Strażnik nie obraca się na posterunku");
        }
        // Bohater wroga zawsze zostawia trofeum za dziesięć punktów.
        var hunter=Kind(b,0,0,0,x+16,z); hunter.stats=hunter.stats.Copy(); hunter.stats.detection=.5f;
        var foe=Put(b,1,x+16.5f,z,1); foe.kind=Hero.Kind; foe.attacker=0; foe.incoming=9;
        for(int i=0;i<2;i++) b.Step(Dt);
        Require(b,b.trophies.Count==1 && b.trophies[0].worth==10,"Trofeum bohatera");
        for(int i=0;i<30*20 && b.lodges[0].Points==0;i++) { b.units.RemoveAll(u=>u.team!=0); b.Step(Dt); }
        Require(b,b.lodges[0].Points==10 && b.trophies.Count==0 && hunter.load==0,"Trofeum doniesione do bazy");
        Require(b,b.CanTrade(0,Trade.Bows) && b.Exchange(0,Trade.Bows) && b.lodges[0].Points==2 && b.TradePrice(0,Trade.Bows)>8 && !b.Exchange(0,Trade.Bows),"Wymiana na lepsze łuki");
        var archer=Kind(b,0,1,1,x,z); b.Exchange(0,Trade.Cloaks);
        // Zabity po drodze upuszcza trofeum.
        hunter.load=4; hunter.attacker=1; hunter.incoming=9999; b.Step(Dt);
        Require(b,b.trophies.Exists(s=>s.worth==4),"Upuszczone trofeum");
        // Strażnik nie wychodzi z bazy, a punkty go wskrzeszają.
        var bait=Put(b,1,x+18,z); bait.stun=999;
        for(int i=0;i<150;i++) { bait.stun=9; b.Step(Dt); }
        Require(b,(keeper.x-x)*(keeper.x-x)+(keeper.z-z)*(keeper.z-z)<Battle.KeeperReach*Battle.KeeperReach,"Strażnik pilnuje bazy");
        keeper.attacker=1; keeper.incoming=99999; b.Step(Dt); b.Step(Dt);
        Require(b,b.lodges[0].Keeper==null && b.KeeperWait(0)>0 && !b.Wake(0),"Strażnik poległ");
        b.lodges[0].Points=Battle.KeeperPrice;
        Require(b,b.Wake(0) && b.lodges[0].Points==0 && b.lodges[0].Keeper!=null,"Wskrzeszenie za punkty");
        // Zwierzyna: nagroda albo wstyd.
        b=Field(Race.Hunters,5); b.lodges[0].Points=0;
        var prey=Put(b,1,0,0); prey.stun=99;
        Require(b,b.MarkPrey(0,prey) && !b.CanMark(0,prey),"Wyznaczenie zwierzyny");
        prey.attacker=0; prey.incoming=9999; b.Step(Dt);
        Require(b,b.lodges[0].Points==b.MarkValue(0,prey) && b.lodges[0].Hunted==1 && b.MarkWait(0)>0,"Nagroda za zwierzynę");
        b=Field(Race.Hunters,5); b.lodges[0].Points=0;
        prey=Put(b,1,0,0); prey.stun=999; b.MarkPrey(0,prey); hunter=Kind(b,0,1,1,x,z);
        for(int i=0;i<30*(Battle.MarkTime+1) && b.lodges[0].Escaped==0;i++) { prey.stun=9; hunter.stun=9; b.units.RemoveAll(u=>u!=prey && u!=hunter); b.Step(Dt); }
        Require(b,b.lodges[0].Escaped==1 && hunter.numb>0,"Ucieczka zwierzyny osłabia łowców");
        // Kat dobija rannych, a kruk sam zbiera trofea.
        int Blow(int hp) { var d=Field(Race.Hunters,2); var kat=Kind(d,0,2,2,0,0); var v=Put(d,1,1,0); v.stats=v.stats.Copy(); v.stats.maxHp=1000; v.hp=hp; v.stun=9; int was=v.hp; d.Step(Dt); return was-v.hp; }
        Require(b,Blow(300)>Blow(900)*3/2-1,"Kat dobija rannych");
        b=Field(Race.Hunters,1); b.lodges[0].Points=0;
        b.trophies.Add(new Trophy { team=0,x=x+10,z=z,worth=3 });
        for(int i=0;i<30*8 && b.lodges[0].Points==0;i++) { b.units.RemoveAll(u=>u.team!=0 || !u.keeper); b.Step(Dt); }
        Require(b,b.lodges[0].Points==3 && b.lodges[0].Raven.Alive,"Kruk przynosi trofeum");
    }

    static void CheckBodiless()
    {
        var b=Field(Race.Bodiless,2,9000);
        b.Spawn(0);
        var soul=b.units.Find(u=>u.team==0 && u.kind==0);
        int hp=soul.stats.maxHp, blow=soul.Damage;
        Require(b,b.Manifest(0)==0 && soul.evade>0,"Szept na początku");
        for(int i=1;i<=3;i++)
        {
            Require(b,b.Buy(0,Upgrade.Manifest) && b.Manifest(0)==i && soul.stats.maxHp>hp && soul.Damage>blow,"Stopień "+i);
            hp=soul.stats.maxHp; blow=soul.Damage;
        }
        Require(b,soul.evade==0,"Zgroza przyjmuje każdy cios");
        // Prastary stoi w bazie i wysysa życie na całej mapie.
        Require(b,b.Summon(0,1) && b.heroes[0].Body.rooted && !b.CanOrder(0,2),"Prastary zostaje w bazie");
        var old=b.heroes[0].Body; float px=old.x, pz=old.z;
        Require(b,px*px+pz*pz>b.HomeX(0)*b.HomeX(0)+b.HomeZ(0)*b.HomeZ(0)+25,"Prastary stoi za zamkiem");
        Require(b,b.Might(0)==0,"Prastary zaczyna mały");
        b.units.RemoveAll(u=>u!=old);
        var foe=Put(b,1,19,19); foe.stun=999;
        for(int i=0;i<30*(Battle.DrainPeriod+1);i++) { foe.stun=9; b.units.RemoveAll(u=>u!=old && u!=foe); b.Step(Dt); }
        Require(b,foe.hp<5000 && Math.Abs(old.x-px)<.6f && Math.Abs(old.z-pz)<.6f,"Wysysanie z daleka");
        // Dusze płacą za bestie i dominację.
        b.abysses[0].urns[0]=b.abysses[0].urns[1]=b.abysses[0].urns[2]=Battle.UrnLimit;
        int souls=b.abysses[0].Souls;
        Require(b,b.DreamOf(0,Nightmare.Beast,1) && b.abysses[0].Souls==souls-b.DreamPrice(0,Nightmare.Beast) && b.units.Exists(u=>u.team==0 && u.form==7),"Bestia na drodze");
        foe.dest=0; foe.entry=2; foe.lane=0; foe.team=1;
        Require(b,!b.CanDream(0,Nightmare.Dominion,1) && b.DreamOf(0,Nightmare.Dominion,2) && foe.team==0 && foe.thrall,"Dominacja przejmuje falę");
        // Pęknięta Urna: jednorazowy napływ i same Szepty.
        b=Field(Race.Bodiless,2,9000); b.immortal=false;
        b.Buy(0,Upgrade.Manifest); b.Buy(0,Upgrade.Manifest);
        b.abysses[0].urns[2]=20; b.HitGate(1,b.Slot(0,2),99999); b.Step(Dt);
        Require(b,b.abysses[0].urns[2]==0 && b.units.FindAll(u=>u.team==0 && u.faint).Count==7+Battle.LevyWaves*b.Footmen(0),"Napływ dusz z Urny");
        b.units.Clear(); b.autoWaves=true;
        for(int i=0;i<30*18;i++) b.Step(Dt);
        var torn=b.units.FindAll(u=>u.team==0 && u.lane==2);
        Require(b,b.Torn(0,2) && torn.Count>0 && torn.TrueForAll(u=>u.faint && u.kind==0 && u.evade>0) && b.units.Exists(u=>u.team==0 && u.lane!=2 && !u.faint),"Z Wyrwy wychodzą tylko Szepty");
        // Marionetkarz trzyma żołnierza, a jego śmierć go uwalnia.
        b=Field(Race.Bodiless,1);
        var master=Kind(b,0,6,3,0,0); foe=Put(b,1,3,0,5000);
        for(int i=0;i<30*6 && foe.team==1;i++) { master.stun=0; foe.stun=9; b.units.RemoveAll(u=>u!=master && u!=foe); b.Step(Dt); }
        Require(b,foe.team==0 && foe.master==master,"Marionetka");
        master.attacker=1; master.incoming=9999; b.Step(Dt);
        Require(b,foe.team==1 && !foe.thrall,"Uwolniona marionetka");
    }

    static void CheckPaladins()
    {
        int Strike(Battle b,Fighter u,Fighter foe) { int was=foe.hp; u.cooldown=0; u.stun=0; foe.stun=9; b.Step(Dt); return was-foe.hp; }
        // Około jednej czwartej ciosów błyszczy, dodaje połowę obrażeń i leczy.
        var b=Field(Race.Paladins,6);
        var squire=Kind(b,0,0,0,0,0); var foe=Put(b,1,.9f,0,900000);
        int shone=0, most=0, least=9999;
        for(int i=0;i<400;i++)
        {
            squire.hp=50; b.units.RemoveAll(u=>u!=squire && u!=foe);
            int d=Strike(b,squire,foe);
            if(squire.hp==50+Battle.FlareHeal) { shone++; most=d; } else least=Math.Min(least,d);
        }
        Require(b,shone>70 && shone<130 && most==least*3/2,"Rozbłysk: "+shone+" z 400, "+most+" i "+least);
        // Ulepszenie w zamku i pierwszy cios.
        b=Field(Race.Paladins,2,5000);
        b.Buy(0,Upgrade.Glare);
        squire=Kind(b,0,0,0,0,0); foe=Put(b,1,.9f,0); foe.stun=9; squire.hp=50; b.Step(Dt);
        Require(b,squire.hp==50+Battle.FlareHeal+Battle.FlareStep && squire.glare>0,"Sąd o świcie i mocniejsze leczenie");
        // Wspólna modlitwa leczy sąsiada, gdy bijący jest zdrowy.
        b=Field(Race.Paladins,1);
        squire=Kind(b,0,0,0,0,0); var mate=Kind(b,0,0,0,0,1); mate.hp=20; foe=Put(b,1,.9f,0,900000);
        for(int i=0;i<60 && mate.hp==20;i++) { mate.stun=9; squire.hp=squire.stats.maxHp; b.units.RemoveAll(u=>u!=squire && u!=foe && u!=mate); Strike(b,squire,foe); }
        Require(b,mate.hp==20+Battle.FlareHeal,"Wspólna modlitwa");
        // Długi szereg.
        b=Field(Race.Paladins,4); b.Spawn(0);
        var row=b.units.FindAll(u=>u.team==0 && u.kind==0 && u.lane==0);
        Require(b,row.Count==4 && row[0].stats.maxHp<b.stats[Battle.Stat(Race.Paladins,0)].maxHp,"Długi szereg");
        // Seweryn: trzy pewne Rozbłyski po pierwszym spadku poniżej połowy zdrowia.
        b=Field(Race.Paladins,4,900); b.Summon(0,1);
        var hero=b.heroes[0].Body; hero.x=0; hero.z=0; foe=Put(b,1,1,0,900000); hero.hp=hero.stats.maxHp/2-100;
        for(int i=0;i<3;i++) { b.units.RemoveAll(u=>u!=hero && u!=foe); int was=hero.hp; hero.cooldown=0; foe.stun=9; b.Step(Dt); Require(b,hero.hp==was+Battle.FlareHeal,"Przysięga Seweryna "+i); }
        // Mira leczy najbardziej rannego, a nie siebie.
        b=Field(Race.Paladins,4,900,Champions.Find("mira")); b.Summon(0,1);
        hero=b.heroes[0].Body; hero.x=0; hero.z=0; hero.hp=100; foe=Put(b,1,3,0,900000);
        mate=Kind(b,0,0,0,-2,0); mate.hp=20;
        for(int i=0;i<60 && mate.hp==20;i++) { mate.stun=9; b.units.RemoveAll(u=>u!=hero && u!=foe && u!=mate); hero.cooldown=0; foe.stun=9; b.Step(Dt); }
        Require(b,hero.patron && mate.hp==20+Battle.MiraHeal && hero.hp==100,"Siostra Mira");
        // Budynki nie wywołują Rozbłysku, chyba że bije Młotnik z perkiem.
        int Shines(int slot,int form)
        {
            var d=Field(Race.Paladins,slot); var u=Kind(d,0,form,form,d.GateAtX(1,2),d.GateAtZ(1,2)); u.entry=2; u.hp=30; int n=0;
            for(int i=0;i<80;i++) { d.units.RemoveAll(v=>v!=u); u.x=d.GateAtX(1,2); u.z=d.GateAtZ(1,2); int was=u.hp=30; u.cooldown=0; d.Step(Dt); if(u.hp>was) n++; }
            return n;
        }
        Require(b,Shines(5,2)==0 && Shines(6,2)>5 && Shines(6,0)==0,"Rozbłysk na budynkach");
    }

    static void CheckMoon()
    {
        var b=Field(Race.Moon,4,9000);
        b.Spawn(0);
        var guard=b.units.Find(u=>u.team==0 && u.kind==0); var archer=b.units.Find(u=>u.team==0 && u.kind==1);
        Require(b,guard.moon==30 && guard.moonMax==30 && archer.moon==30 && archer.mana==0,"Osobista mana");
        b.units.RemoveAll(u=>u!=guard);
        int hp=guard.hp; guard.stun=99; guard.x=0; guard.z=0;
        var foe=Put(b,1,.9f,0); foe.stats=foe.stats.Copy(); foe.stats.damage=20; foe.stats.attackInterval=50;
        b.Step(Dt);
        Require(b,guard.hp==hp && guard.moon==10 && guard.Glow<.5f,"Bariera pochłania obrażenia za manę");
        foe.cooldown=0; b.Step(Dt);
        Require(b,guard.hp==hp-10 && guard.moon==0 && guard.Glow==0,"Bariera pęka");
        b.Step(Dt);
        Require(b,guard.waned && guard.hard==Battle.NewMoonArmor && guard.Armor==Battle.NewMoonArmor,"Nów daje pancerz");
        // Studnia i Medytacja.
        Require(b,b.Buy(0,Upgrade.Well) && b.MoonMost(0)==40 && b.Buy(0,Upgrade.Well) && b.MoonMost(0)==50 && !b.Buy(0,Upgrade.Well),"Studnia Księżyca");
        b.Buy(0,Upgrade.Rest);
        guard.moon=0; Only(b,10,guard); Require(b,guard.moon==5,"Medytacja co dwie sekundy: "+guard.moon);
        b.Buy(0,Upgrade.Rest);
        guard.moon=0; Only(b,10,guard); Require(b,guard.moon==10,"Medytacja co sekundę: "+guard.moon);
        // Trzy astralne strzały, potem zwykłe.
        int[] Volley(int slot,int kind,int n)
        {
            var d=Field(Race.Moon,slot); var u=Kind(d,0,kind,kind,0,0); u.moon=u.moonMax=30; var v=Put(d,1,3,0); var w=Put(d,1,3,1.4f); var y=Put(d,1,3,2.8f);
            var r=new int[n+2]; int was;
            for(int i=0;i<n;i++) { was=v.hp; u.cooldown=0; for(int k=0;k<20;k++) { v.stun=w.stun=y.stun=9; if(k>0) u.cooldown=9; d.units.RemoveAll(q=>q!=u && q!=v && q!=w && q!=y); d.Step(Dt); } r[i]=was-v.hp; }
            r[n]=5000-w.hp; r[n+1]=5000-y.hp;
            return r;
        }
        var shots=Volley(1,1,4);
        Require(b,shots[0]==shots[3]+Battle.AstralDamage && shots[2]==shots[0] && shots[4]==0,"Astralne strzały: "+string.Join(" ",shots));
        Require(b,Volley(3,1,1)[1]>0,"Bliźniacze gwiazdy");
        var chain=Volley(1,3,1);
        Require(b,chain[1]>0 && chain[2]>0,"Tkaczka trafia trzech");
        Require(b,Volley(1,4,0).Length==2,"Sowa");
        // Lustra ranią, a polegli oddają manę.
        b=Field(Race.Moon,2);
        guard=Kind(b,0,0,0,0,0); guard.moon=5; guard.moonMax=30; guard.stun=9; foe=Put(b,1,1,0); foe.stun=9; guard.incoming=0;
        var hit=Put(b,1,.9f,.2f); hit.stats=hit.stats.Copy(); hit.stats.damage=20; for(int i=0;i<3;i++) b.Step(Dt);
        Require(b,foe.hp<=5000-Battle.MirrorDamage,"Srebrne lustra");
        b=Field(Race.Moon,6);
        guard=Kind(b,0,0,0,0,0); guard.moon=guard.moonMax=30; archer=Kind(b,0,1,1,1,0); archer.moonMax=30; archer.stun=9;
        guard.attacker=1; guard.incoming=9999; b.Step(Dt);
        Require(b,archer.moon>0,"Spadające gwiazdy");
        // Przypływ.
        b=Field(Race.Moon,5);
        archer=Kind(b,0,1,1,b.HomeX(0),b.HomeZ(0)); archer.moonMax=30; archer.stun=9;
        Require(b,b.Cast(0,0,Spell.Heal) && archer.moon==Battle.TideMana,"Przypływ oddaje manę");
        // Nalia oddaje manę trzem, a Irian przeszywa czterech od razu.
        b=Field(Race.Moon,2,900); b.Summon(0,1);
        var hero=b.heroes[0].Body; hero.x=0; hero.z=0; foe=Put(b,1,3,0,900000);
        var four=new Fighter[4]; for(int i=0;i<4;i++) { four[i]=Kind(b,0,1,1,-1,i*.8f-1); four[i].moonMax=30; four[i].moon=i*3; }
        for(int i=0;i<30*(Battle.MoonClock+1);i++) { foreach(var u in four) u.stun=9; foe.stun=9; b.units.RemoveAll(u=>u.team!=0 && u!=foe); b.Step(Dt); }
        Require(b,four[0].moon==10 && four[1].moon==13 && four[2].moon==16 && four[3].moon==9,"Nalia oddaje manę trzem najbardziej potrzebującym");
        b=Field(Race.Moon,2,900,Champions.Find("irian")); b.Summon(0,1);
        hero=b.heroes[0].Body; hero.x=0; hero.z=0;
        var wall=new Fighter[5]; for(int i=0;i<5;i++) { wall[i]=Put(b,1,2+i,0); wall[i].stun=9; }
        b.Step(Dt); b.Step(Dt);
        Require(b,Array.FindAll(wall,u=>u.hp<5000).Length==4 && wall[4].hp==5000,"Promień Iriana przeszywa czterech");
    }
}
