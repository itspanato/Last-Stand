public static partial class BattleChecks
{
    const float Dt = 1f / 30f;

    public static void Run()
    {
        CheckEconomy();
        LandChecks.Run();
        LessonChecks.Run();
        GloryChecks.Run();
        ScoreChecks.Run();
        CheckDefense();
        CheckFronts();
        CheckCommanders();
        CheckLevels();
        CheckHeroes();
        CheckMagic();
        CheckCamps();
        CheckWarCamps();
        CheckBanner();
        CheckHalberds();
        CheckOrder();
        CheckCrossbows();
        CheckPriests();
        CheckFungi();
        CheckDemons();
        CheckUndead();
        CheckMakers();
        CheckKin();
        CheckSwarm();
        CheckNet();
        CheckHunters();
        CheckBodiless();
        CheckPaladins();
        CheckMoon();
        CheckStones();
        CheckWards();
        CheckWeapon();
        CheckMonster();
        CheckSecondPerk();
        CheckOrders();
        CheckTechnologies();
        CheckLimits();
        CheckAbilities();
        CheckReinforcements();
        CheckLeader();
        CheckZeal();
        CheckRelief();
        CheckLevy();
        CheckTowers();
        CheckGriffins();
        CheckLastStandFinish();
        CheckGrid();
        CheckWavesAndReset();
        CheckCollisions();
        CheckBuff();
        CheckProjectile(1);
        CheckProjectile(3);
        CheckRepeatability();
        CheckBase(0);
        CheckBase(1);
        CheckImmortalBases();
#if !LASTSTAND_TESTY
        var setup = new Battle { collision=2, interval=4.5f, immortal=true, autoWaves=false };
        setup.counts[0,2]=14;
        setup.counts[1,3]=8;
        setup.bonus[0]=7;
        var restored = new Battle();
        float speed = Scenario.Restore(restored,Scenario.Encode(setup,2));
        Require(restored, speed==2 && restored.counts[0,2]==14 && restored.counts[1,3]==8 &&
            restored.bonus[0]==7 && restored.immortal && !restored.autoWaves &&
            restored.interval==4.5f && restored.collision==2 && restored.elapsed==0 &&
            restored.units.Count==34, "Błąd odtworzenia ustawień bitwy");
#endif
    }

    // An empty four-sided board with the clock moved forward and every side alive.
    static Battle Board(int seconds,params Race[] races) => Board(Land.Crossroads,seconds,races);
    static Battle Board(Land land,int seconds,params Race[] races)
    {
        var b=new Battle(four:true,races:races,land:land) { autoWaves=false };
        b.Choose(0,Races.Pick(races[0],Perk.Order));
        for(int i=0;i<seconds;i++) { b.ClearUnits(); for(int t=0;t<4;t++) b.hp[t]=b.CastleMax(t); b.Step(1); }
        for(int t=0;t<4;t++) b.hp[t]=b.CastleMax(t);
        for(int i=0;i<12;i++) b.gateHp[i]=b.BarracksMax(i%4);
        b.ClearUnits();
        return b;
    }
    static Fighter Put(Battle b,int team,float x,float z,int hp=5000)
    {
        var f=new Fighter { id=900000+b.units.Count,team=team,race=b.races[team],stats=b.stats[0],hp=hp,x=x,z=z,attacker=team,dest=0 };
        b.units.Add(f);
        return f;
    }

    static void CheckWards()
    {
        foreach(var race in Races.All)
        {
            var b=Board(20,race,Race.Humans,Race.Humans,Race.Humans);
            float x=Battle.X(0), z=Battle.Z(0);
            Put(b,1,x+3,z);
            Require(b,b.WardWait(0)>0 && !b.Ward(0),"Zaklęcie gotowe za wcześnie");
            b=Board(Battle.WardFirst+1,race,Race.Humans,Race.Humans,Race.Humans);
            // The Spark works also without enemies, as long as a part can be finished.
            if(race==Race.Makers) foreach(var w in b.forges[0].shops) while(w.Count<Battle.PartsLimit) w.parts.Add(Part.Arms);
            Require(b,b.WardWait(0)==0 && !b.Ward(0),"Zaklęcie bez celu");
            // One enemy on the road to the left, one far away and one own soldier.
            var near=Put(b,1,x+Battle.DX(0,0)*6,z+Battle.DZ(0,0)*6);
            var far=Put(b,1,x+Battle.DX(0,0)*18,z+Battle.DZ(0,0)*18);
            var own=Put(b,0,x+Battle.DX(0,0)*5,z+Battle.DZ(0,0)*5);
            near.stun=far.stun=own.stun=99;
            int gold=b.economies[0].Gold, mana=b.magic[0].Mana, power=b.WardPower(0), a=near.hp, c=far.hp, d=own.hp;
            Require(b,b.WardTargets(0)==1 && b.Ward(0) && b.wards[0]==1 && !b.Ward(0),"Rzucenie zaklęcia");
            Require(b,b.economies[0].Gold==gold && b.magic[0].Mana==mana && b.WardWait(0)==Battle.WardRest,"Zaklęcie jest darmowe i odpoczywa");
            for(int i=0;i<30*7;i++) { near.stun=far.stun=own.stun=99; near.x=x+Battle.DX(0,0)*6; near.z=z+Battle.DZ(0,0)*6; b.Step(Dt); }
            Require(b,a-near.hp>=power*9/10 && c==far.hp && b.storms.Count==0,"Obrażenia zaklęcia "+race+": "+(a-near.hp)+" z "+power);
            // The body of the Bodiless shrinks to its stage, so its numbers change on their own.
            Require(b,own.hp==d || own.hp>d-200 || race==Race.Bodiless,"Zaklęcie rani swoich");
            if(race==Race.Fungi) Require(b,b.units.Exists(u=>u.team==0 && u.sprout),"Chmura daje grzybki");
        }
        var demon=Board(Battle.WardFirst+1,Race.Demons,Race.Humans,Race.Humans,Race.Humans);
        var other=Put(demon,1,Battle.X(0)+Battle.DX(0,2)*7,Battle.Z(0)+Battle.DZ(0,2)*7);
        var line=new Storm { race=Race.Demons,x=Battle.X(0),z=Battle.Z(0),dx=Battle.DX(0,0),dz=Battle.DZ(0,0) };
        Require(demon,!Battle.Covers(line,other.x,other.z),"Szczelina obejmuje jedną linię");
        demon.Reset();
        Require(demon,demon.wards[0]==0 && demon.WardWait(0)==Battle.WardFirst,"Reset zaklęcia");
    }

    static void CheckWeapon()
    {
        var early=Board(30,Race.Humans,Race.Humans,Race.Humans,Race.Humans);
        early.economies[0].Prize(5000);
        Require(early,!early.Armed(0) && !early.Fire(0,1),"Superbroń przed czasem");
        foreach(var race in Races.All)
        {
            // The god of the Godmakers walks instead of falling from the sky, see CheckMakers.
            if(race==Race.Makers) continue;
            var b=Board(Battle.WeaponStart+1,race,Race.Humans,Race.Humans,Race.Humans);
            foreach(var e in b.economies) e.Spend(e.Gold);
            b.dooms.Clear();
            Require(b,!b.Fire(0,1),"Superbroń bez złota");
            b.economies[0].Prize(Battle.WeaponCost+5);
            Require(b,!b.Fire(0,0) && b.Fire(0,1) && b.economies[0].Gold==5 && b.dooms.Count==1 && b.dooms[0].target==1,"Strzał z superbroni");
            Require(b,!b.CanFire(0,2) && b.WeaponWait(0)==Battle.WeaponRest && !b.CanFire(2,1) && b.CanFire(2,3),"Przerwa superbroni i jeden pocisk na zamek");
            int hp=b.hp[1], gate=b.gateHp[b.Slot(1,0)], safe=b.hp[2];
            for(int i=0;i<30*(Battle.WeaponFlight-1);i++) { b.ClearUnits(); b.Step(Dt); }
            Require(b,b.hp[1]>=hp && b.dooms.Count==1,"Pocisk leci pełny czas");
            var guard=Put(b,1,Battle.X(1)+2,Battle.Z(1));
            int blow=0;
            for(int i=0;i<45 && b.dooms.Count>0;i++) { int was=b.hp[1]; b.economies[1].Spend(b.economies[1].Gold); b.Step(Dt); blow=System.Math.Max(blow,was-b.hp[1]); }
            b.Step(Dt);
            int power=b.CastleMax(1)*Battle.WeaponCastle/100;
            Require(b,blow>=power*9/10 && blow<=power*11/10 && b.gateHp[b.Slot(1,0)]<=gate*(race==Race.Humans?30:60)/100 && b.hp[2]>=safe,"Trafienie superbroni "+race+": zamek "+blow+" z "+power+", koszary "+b.gateHp[b.Slot(1,0)]+" z "+gate+", sąsiad "+b.hp[2]+" z "+safe);
            Require(b,b.TargetWait(1)>Battle.WeaponLock-3 && b.TargetWait(1)<=Battle.WeaponLock,"Osłona po trafieniu");
            Require(b,guard.hp<=5000-Battle.WeaponDamage,"Superbroń rani obrońców");
            Require(b,race!=Race.Fungi || b.units.FindAll(u=>u.team==0 && u.sprout).Count==Battle.DoomSprouts,"Grzybki po superbroni");
            Require(b,race!=Race.Demons || b.units.FindAll(u=>u.team==0 && u.fiend).Count==Battle.DoomFiends,"Demon po superbroni");
        }
        // The gold comes back when somebody else destroys the target first.
        var late=Board(Battle.WeaponStart+1,Race.Humans,Race.Humans,Race.Humans,Race.Humans);
        late.dooms.Clear();
        late.economies[0].Spend(late.economies[0].Gold);
        late.economies[0].Prize(Battle.WeaponCost);
        Require(late,late.Fire(0,1),"Strzał przed upadkiem");
        late.hp[1]=0;
        late.Step(Dt);
        Require(late,late.dooms.Count==0 && late.economies[0].Gold>=Battle.WeaponCost && late.CanFire(0,2),"Zwrot złota za upadły cel");
    }

    static void CheckMonster()
    {
        Battle Awake()
        {
            var m=Board(Land.Desert,Battle.BeastStart-2,Race.Humans,Race.Fungi,Race.Stones,Race.Demons);
            Require(m,m.beast==null && m.BeastWait>0,"Potwór wstał za wcześnie");
            for(int i=0;i<30*5 && m.beast==null;i++) m.Step(Dt);
            Require(m,m.beast!=null && m.beast.team==Battle.Wild && m.units.Contains(m.beast),"Przebudzenie potwora");
            return m;
        }
        foreach(bool monster in new[]{ false,true })
        {
            var b=Awake();
            var beast=b.beast;
            b.units.RemoveAll(u=>u!=beast);
            // The second side deals more damage, the first one only strikes last.
            beast.stun=9; beast.attacker=0; beast.incoming=beast.hp-1000; b.Step(Dt);
            beast.attacker=2; beast.incoming=999; b.Step(Dt);
            Require(b,b.beast!=null && b.claws[0]+b.claws[2]>0,"Rany potwora");
            beast.attacker=2; beast.incoming=9999; b.Step(Dt);
            int best=b.claws[0]>=b.claws[2]?0:2;
            Require(b,b.beast==null && b.PrizeTeam==best && b.BeastWinner==best && b.BeastWait==Battle.BeastRest,"Nagroda dla najsilniejszego");
            Require(b,!b.Claim(best==0?2:0,true),"Cudza nagroda");
            int gold=b.economies[best].Gold;
            Require(b,b.Claim(best,monster) && b.PrizeTeam<0 && !b.Claim(best,monster),"Jedna nagroda");
            Require(b,monster ? b.units.Exists(u=>u.beast && u.team==best && u.hp<u.stats.maxHp) : b.economies[best].Gold==gold+b.PrizeValue,"Wypłata nagrody");
        }
        var idle=Awake();
        idle.beast.attacker=0; idle.beast.incoming=99999; idle.Step(Dt);
        Require(idle,idle.PrizeTeam==0,"Nagroda gracza");
        int purse=idle.economies[0].Earned;
        for(int i=0;i<30*(Battle.PrizeTime+1);i++) { idle.ClearUnits(); idle.Step(Dt); }
        Require(idle,idle.PrizeTeam<0 && idle.economies[0].Earned>=purse,"Złoto po czasie");
        var duel=new Battle(null,Opening.Army);
        duel.Choose(0,Perk.Order);
        for(int i=0;i<Battle.BeastStart+5 && !duel.Ended;i++) { duel.ClearUnits(); duel.Step(1); }
        Require(duel,duel.beast==null,"Potwór w pojedynku");
        // Rozdroże to klasyczna mapa, a na każdej innej potwór się budzi.
        foreach(Land land in System.Enum.GetValues(typeof(Land)))
        {
            var m=Board(land,Battle.BeastStart+5,Race.Humans,Race.Fungi,Race.Stones,Race.Demons);
            bool woke=m.BeastTime>0;
            Require(m,m.Haunted==(land!=Land.Crossroads) && woke==m.Haunted && (woke || m.beast==null && m.BeastWait==0),"Potwór na mapie "+land);
        }
    }

    static void CheckSecondPerk()
    {
        foreach(var race in Races.All)
        {
            var b=Board(30,race,Race.Humans,Race.Humans,Race.Humans);
            var first=b.magic[0].Choice; var next=Races.Pick(race,Perk.Banner);
            Require(b,!b.CanChooseSecond(0) && !b.ChooseSecond(0,next),"Drugi perk przed czasem");
            for(int i=0;i<Battle.SecondPerkTime;i++) { b.ClearUnits(); for(int t=0;t<4;t++) b.hp[t]=b.CastleMax(t); b.Step(1); }
            var alien=Races.Pick(race==Race.Humans?Race.Fungi:Race.Humans,Perk.Camps);
            Require(b,b.CanChooseSecond(0) && !b.ChooseSecond(0,first) && !b.ChooseSecond(0,alien),"Niedozwolony drugi perk");
            Require(b,b.ChooseSecond(0,next) && b.magic[0].Has(first) && b.magic[0].Has(next) && !b.ChooseSecond(0,Races.Pick(race,Perk.Camps)),"Drugi perk "+race);
            Require(b,b.heroes[0].Limit==(race>=Race.Makers?Hero.MaxLevel:Hero.BannerLevel),"Drugi perk zmienia bohatera");
            for(int t=1;t<4;t++) Require(b,b.magic[t].Second!=Perk.None && b.magic[t].Second!=b.magic[t].Choice,"Rywal bez drugiego perku");
            b.Reset();
            Require(b,b.magic[0].Second==Perk.None && b.heroes[0].Limit==Hero.MaxLevel,"Reset drugiego perku");
        }
    }

    static void CheckOrders()
    {
        var b=Board(30,Race.Demons,Race.Humans,Race.Humans,Race.Humans);
        b.economies[0].Prize(500);
        Require(b,!b.Order(0,1) && b.Summon(0,0) && b.Summon(0,0,true),"Rozkaz bez bohatera");
        var f=b.heroes[0].Body; var twin=b.heroes[4].Body;
        for(int i=0;i<30*9;i++) { b.units.RemoveAll(u=>u!=f && u!=twin); f.hp=f.stats.maxHp; twin.hp=twin.stats.maxHp; b.Step(Dt); }
        Require(b,!b.Order(0,0) && b.Order(0,2) && f.lane==2 && twin.lane==0 && f.recall,"Rozkaz zmiany linii");
        for(int i=0;i<30*40 && f.recall;i++) { b.units.RemoveAll(u=>u!=f && u!=twin); f.hp=f.stats.maxHp; twin.hp=twin.stats.maxHp; b.Step(Dt); }
        Require(b,!f.recall && f.hp>0,"Bohater wraca pod zamek");
        for(int i=0;i<30*8;i++) { b.units.RemoveAll(u=>u!=f && u!=twin); f.hp=f.stats.maxHp; twin.hp=twin.stats.maxHp; b.Step(Dt); }
        float along=(f.x-Battle.X(0))*Battle.DX(0,2)+(f.z-Battle.Z(0))*Battle.DZ(0,2), side=(f.x-Battle.X(0))*Battle.DX(0,0)+(f.z-Battle.Z(0))*Battle.DZ(0,0);
        Require(b,along>side && along>4,"Bohater idzie nową linią");
    }

    static Battle Mushrooms(Perk perk)
    {
        var b=new Battle(four:true,races:new[]{Race.Fungi,Race.Humans,Race.Fungi,Race.Humans}) { autoWaves=false };
        Require(b,!b.Choose(0,Perk.Order) && b.Choose(0,perk),"Rasa wybiera tylko swoje perki");
        b.ClearUnits();
        b.spores.Clear();
        return b;
    }
    static Fighter Recruit(Battle b,int team,int kind,float x,float z)
    {
        var f=new Fighter { id=9000+b.units.Count,team=team,race=b.races[team],kind=kind,perk=b.magic[team].Choice,
            stats=b.stats[b.races[team]==Race.Stones?Battle.StoneStats+kind:b.races[team]==Race.Fungi?Battle.FungiStats+kind:kind],hp=1,attacker=team,dest=(team+1)%4,x=x,z=z };
        b.units.Add(f);
        return f;
    }
    static Battle Circle(Perk perk)
    {
        var b=new Battle(four:true,races:new[]{Race.Stones,Race.Humans,Race.Fungi,Race.Humans}) { autoWaves=false };
        Require(b,!b.Choose(0,Perk.Order) && !b.Choose(0,Perk.Morels) && b.Choose(0,perk),"Krąg wybiera tylko swoje perki");
        b.ClearUnits();
        return b;
    }
    static void CheckStones()
    {
        // Środek mapy leży poza zasięgiem bram. Żołnierz nie wzmacnia sam siebie.
        var b=Circle(Perk.Resonators);
        var alone=Recruit(b,0,2,0,0); alone.hp=200;
        b.Step(.4f);
        Require(b,alone.Runes==0 && alone.fury==0 && alone.shell==0,"Samotny głaz nie ma aury");
        // Sześć okruchów daje najwyżej trzy warstwy, a Runa Głębi podnosi limit.
        for(int i=0;i<6;i++) Recruit(b,0,0,.3f*i,.5f).hp=140;
        b.Step(.4f);
        Require(b,alone.rage==Battle.LayerLimit && alone.haste==0 && alone.fury==10,"Limit warstw aury");
        for(int i=0;i<600 && b.economies[0].Gold<150;i++) b.economies[0].PayIncome();
        Require(b,b.Buy(0,Upgrade.Depth),"Zakup Runy Głębi");
        b.Step(.4f);
        Require(b,alone.rage==Battle.LayerLimit+1,"Runa Głębi podnosi limit");
        Require(b,!b.Buy(0,Upgrade.Melee) && !b.Buy(1,Upgrade.Rage),"Każda rasa ma swoje ulepszenia");
        // Aura życia leczy rannych w marszu, a daleki sąsiad już nic nie daje.
        b=Circle(Perk.Dimmers);
        var hurt=Recruit(b,0,2,0,0); hurt.hp=100;
        Recruit(b,0,3,1,0).hp=70;
        Recruit(b,0,3,20,0).hp=70;
        b.Step(1.5f);
        Require(b,hurt.life==1 && hurt.mend==1 && hurt.hp>100,"Aura życia leczy, a daleki sąsiad nie dokłada warstwy");
        // Gasiciel osłabia tylko wrogów.
        b=Circle(Perk.Dimmers);
        var dimmer=Recruit(b,0,3,0,0); dimmer.hp=80;
        var foe=Recruit(b,1,2,1.5f,0); foe.hp=350;
        int strong=foe.Damage;
        b.Step(.4f);
        Require(b,foe.gloom==1 && foe.Damage<strong && dimmer.gloom==0,"Gasiciel osłabia wroga");
        // Magnetyt zostawia echo, które gaśnie po ośmiu sekundach.
        b=Circle(Perk.Lodestones);
        Require(b,b.Footmen(0)==2,"Dwa magnetyty w fali");
        Recruit(b,0,0,0,0).incoming=999;
        b.Step(.1f);
        Require(b,b.echoes.Count==1,"Magnetyt zostawia echo");
        b.Step(Battle.EchoTime+.5f);
        Require(b,b.echoes.Count==0,"Echo gaśnie");
        // Podwójna fala wychodzi dwa razy rzadziej.
        b=Circle(Perk.Dolmens);
        Require(b,b.WaveTimes(0)==2 && b.WaveTimes(1)==1 && b.Period(b.Slot(0,1))==2*b.Period(b.Slot(1,1)) && b.RidesEarly(0,1),"Fale kręgu");
        // Obie umiejętności jednego oddziału, każda taniej niż u ludzi.
        for(int i=0;i<900 && b.economies[0].Gold<2*b.economies[0].SkillPrice;i++) b.economies[0].PayIncome();
        Require(b,b.Train(0,2,1) && b.Train(0,2,2) && !b.Train(0,2,1) && b.economies[0].Skill(2)==3,"Obie umiejętności");
        // Zamek bez łuczników: fala rani wszystkich wokół naraz.
        b=Circle(Perk.Heart);
        var near=Recruit(b,1,2,Battle.X(0)+4,Battle.Z(0)+4); near.hp=350;
        var other=Recruit(b,2,2,Battle.X(0)+5,Battle.Z(0)+3); other.hp=350;
        b.Step(Battle.WavePeriod+.1f);
        Require(b,near.hp<350 && other.hp<350,"Fala zamku");
        // Serce Kręgu daje warstwy ponad limit.
        for(int i=0;i<200 && b.economies[0].Gold<b.heroes[0].Price;i++) b.economies[0].PayIncome();
        b.ClearUnits();
        Require(b,b.Summon(0,1),"Serce wchodzi na pole");
        var body=b.heroes[0].Body;
        var guard=Recruit(b,0,0,body.x+.5f,body.z); guard.hp=140;
        b.Step(.4f);
        Require(b,guard.Runes>=b.HeartLayers(0),"Serce dzieli warstwy");
        b.Reset();
        Require(b,b.races[0]==Race.Stones && b.echoes.Count==0,"Reset kręgu");
    }
    static void CheckFungi()
    {
        var b=Mushrooms(Perk.Deathcaps);
        Require(b,Races.Of(b.magic[1].Choice)==Race.Humans && Races.Of(b.magic[2].Choice)==Race.Fungi,"Rywale biorą perki swojej rasy");
        Require(b,b.stats.Length==Battle.NewStats+Kin.Offset(Race.Moon)+Kin.Block && b.stats[Battle.SproutStats].label=="Grzybek" && b.Footmen(0)==4,"Profile grzybów");
        // Zarodnik wyrasta po czterech sekundach w miejscu śmierci, a grzybek nie zostawia kolejnego.
        void Slay(Fighter f) { f.incoming=999; b.Step(Dt); }
        Slay(Recruit(b,0,0,0,0));
        Require(b,b.spores.Count==1 && b.spores[0].team==0 && b.units.Count==0,"Poległy zostawia zarodnik");
        b.Step(3.8f);
        Require(b,b.spores.Count==1 && b.sprouted[0]==0,"Zarodnik jeszcze rośnie");
        b.Step(.4f);
        Require(b,b.spores.Count==0 && b.sprouted[0]==1 && b.units.Count==1 && b.units[0].sprout && b.units[0].Model==20,"Wyrasta grzybek");
        Slay(b.units[0]);
        Require(b,b.spores.Count==0,"Grzybek nie zostawia zarodnika");
        // Ludzie nie zostawiają zarodników, a wróg depcze te, na których stoi.
        b.ClearUnits();
        Slay(Recruit(b,1,0,0,0));
        Require(b,b.spores.Count==0,"Człowiek nie zostawia zarodnika");
        b.ClearUnits();
        Slay(Recruit(b,0,0,0,0));
        Recruit(b,1,0,.1f,0);
        b.Step(.2f);
        Require(b,b.spores.Count==0 && b.sprouted[0]==1,"Wróg depcze zarodnik");
        // Leczenie dojrzewa zarodniki od razu.
        b=Mushrooms(Perk.Deathcaps);
        var dead=Recruit(b,0,0,0,0); dead.lane=1;
        Slay(dead);
        for(int i=0;i<200 && b.magic[0].Mana<Magic.Cost(Spell.Heal);i++) { b.spores[0].age=0; b.Step(.5f); }
        Require(b,b.spores.Count==1 && b.Cast(0,1,Spell.Heal),"Leczenie działa na zarodniki");
        b.Step(.1f);
        Require(b,b.sprouted[0]==1,"Leczenie dojrzewa zarodniki");
        // Purchawka rani po śmierci wszystkich obok.
        b=Mushrooms(Perk.Puffballs);
        Require(b,b.Footmen(0)==3,"Trzy purchawki w fali");
        var puff=Recruit(b,0,0,0,0);
        var near=Recruit(b,1,2,1,0); near.hp=350;
        puff.incoming=999;
        b.Step(.1f);
        Require(b,near.hp<350,"Wybuch purchawki");
        // Dwór: przy królu zarodnik rośnie dwa razy szybciej i wyrasta jeden grzybek więcej.
        b=Mushrooms(Perk.Court);
        for(int i=0;i<200 && b.economies[0].Gold<b.heroes[0].Price;i++) b.economies[0].PayIncome();
        Require(b,b.Summon(0,1),"Król wchodzi na pole");
        b.Step(Dt);
        var king=b.heroes[0].Body;
        Slay(Recruit(b,0,0,king.x,king.z));
        b.Step(2.2f);
        Require(b,b.sprouted[0]==2,"Dwór Borowika");
        // Czarcie Kręgi: obóz sam wypuszcza grzybki.
        b=Mushrooms(Perk.Rings);
        var scout=Recruit(b,0,2,b.camps[0].x,b.camps[0].z); scout.hp=320;
        for(int i=0;i<Camp.CaptureTicks;i++) b.camps[0].Update(b);
        b.ClearUnits();
        Require(b,b.camps[0].Owner==0 && b.CampPay(0)==4,"Obóz z kręgiem daje cztery złota");
        b.Step(Battle.RingPeriod+.5f);
        Require(b,b.sprouted[0]==Battle.RingSprouts,"Krąg wypuszcza grzybki");
        b.Reset();
        Require(b,b.spores.Count==0 && b.sprouted[0]==0 && b.races[0]==Race.Fungi,"Reset zachowuje rasy");
        // Żywe budynki: cieńsze mury, gojenie, grzybnia, pęknięcie i jedno odrośnięcie.
        b=Mushrooms(Perk.Deathcaps);
        Require(b,b.CastleMax(0)==2800*Battle.LivingWalls/100 && b.CastleMax(1)==2800 && b.BarracksMax(0)==1300*Battle.LivingWalls/100,"Zdrowie żywych budynków");
        b.hp[0]-=100; b.hp[1]-=100;
        b.Step(2.1f);
        Require(b,b.hp[0]==b.CastleMax(0)-100+2*Battle.CastleMend && b.hp[1]==2700,"Tylko żywy zamek się goi");
        float gx=Battle.GX(0,1), gz=Battle.GZ(0,1);
        Require(b,b.OnMycelium(0,gx+3,gz) && !b.OnMycelium(0,0,0) && !b.OnMycelium(1,Battle.X(1),Battle.Z(1)),"Zasięg grzybni");
        b.ClearUnits();
        Slay(Recruit(b,0,0,gx,gz));
        int grown=b.sprouted[0];
        b.Step(2.2f);
        Require(b,b.sprouted[0]==grown+1,"Zarodnik na grzybni rośnie dwa razy szybciej");
        // Własne ulepszenia: dziesięć tańszych zamiast sześciu, a skutki liczą się od razu.
        var purse=b.economies[0];
        Require(b,purse.tree.techs.Length==10 && b.economies[1].tree.techs.Length==6 && purse.Cost(Upgrade.Melee)==90 &&
            b.economies[1].Cost(Upgrade.Spores)==0 && !b.Buy(1,Upgrade.Spores),"Ulepszenia rasy");
        for(int i=0;i<400 && purse.Gold<900;i++) purse.PayIncome();
        Require(b,!b.OnMycelium(0,gx+3.7f,gz) && b.Buy(0,Upgrade.Mycelium) && b.OnMycelium(0,gx+3.7f,gz) && b.MyceliumPower(0)==Battle.MyceliumHeal+1,"Ulepszona grzybnia");
        b.ClearUnits();
        Require(b,b.Buy(0,Upgrade.Regrowth) && b.Buy(0,Upgrade.Spores) && b.Buy(0,Upgrade.Sprouts),"Zakup ulepszeń grzybów");
        var healed=Recruit(b,0,0,0,0); healed.hp=20;
        b.Buy(0,Upgrade.Melee);
        b.Step(1.05f);
        Require(b,healed.hp==20+Battle.RegrowHp,"Odrastanie leczy poza grzybnią");
        Slay(healed);
        b.Step(3.75f);
        Require(b,b.units.Count==1 && b.units[0].sprout && b.units[0].stats.maxHp==(b.stats[Battle.SproutStats].maxHp*11+5)/10,"Szybszy i silniejszy grzybek");
        grown=b.sprouted[0];
        int nest=b.Slot(0,1);
        b.ClearUnits();
        b.gateHp[nest]=1;
        var raider=Recruit(b,1,0,gx+.8f,gz+.8f); raider.dest=0; raider.entry=1; raider.hp=9999;
        for(int i=0;i<90 && b.gateHp[nest]>0;i++) b.Step(Dt);
        b.Step(Dt);
        Require(b,b.gateHp[nest]==0 && b.sprouted[0]>=grown+Battle.NestSprouts && b.RegrowLeft(nest)>0,"Pęknięcie koszar");
        b.ClearUnits();
        for(int i=0;i<Battle.RegrowSeconds+2 && b.gateHp[nest]==0;i++) { b.Step(1); b.ClearUnits(); }
        Require(b,b.gateHp[nest]==b.BarracksMax(0)*Battle.RegrowShare/100,"Koszary odrastają");
        b.gateHp[nest]=0;
        Require(b,b.RegrowLeft(nest)==-1,"Koszary odrastają tylko raz");
    }

    static Battle Hell(Perk perk)
    {
        var b=new Battle(four:true,races:new[]{Race.Demons,Race.Humans,Race.Fungi,Race.Humans}) { autoWaves=false };
        Require(b,!b.Choose(0,Perk.Order) && !b.Choose(0,Perk.Stumps) && b.Choose(0,perk),"Demony wybierają tylko swoje perki");
        b.ClearUnits();
        return b;
    }
    static Fighter Imp(Battle b,int team,int kind,float x,float z)
    {
        var f=new Fighter { id=9000+b.units.Count,team=team,race=b.races[team],kind=kind,perk=b.magic[team].Choice,
            stats=b.stats[team==0?Battle.DemonStats+kind:kind],hp=100,attacker=team,dest=(team+1)%4,x=x,z=z };
        b.units.Add(f);
        return f;
    }
    static void CheckDemons()
    {
        foreach(Race r in Races.All)
            for(var slot=Perk.Order;slot<=Perk.Banner;slot++)
                Require(new Battle(),Races.Of(Races.Pick(r,slot))==r && Races.Slot(Races.Pick(r,slot))==slot,"Numery perków");
        // Portal: demon wychodzi regularnie, a przywoływacz nigdy nie puszcza pęt.
        var b=Hell(Perk.Summoner);
        Require(b,b.portals[0]!=null && b.portals[1]==null && b.heroes[4]!=null && b.heroes[5]==null,"Portal i para tylko u demonów");
        b.immortal=true;
        for(int i=0;i<200;i++) { b.Step(1); b.units.RemoveAll(u=>!u.fiend); }
        Require(b,b.portals[0].Summoned>=8 && b.portals[0].Escaped==0 && b.PortalRisk(0)==0,"Przywoływacz pęta demony");
        // Dzikie Wrota: częściej, mocniej i niebezpieczniej. Niespętany demon wypala się sam.
        b=Hell(Perk.Gates);
        b.immortal=true;
        Require(b,b.PortalRisk(0)==Battle.RiskBase+Battle.GatesRisk && b.PortalEvery(0)<Battle.PortalPeriod && b.PortalPower(0)==8,"Dzikie Wrota");
        Fighter wild=null; bool warned=false;
        for(int i=0;i<900 && wild==null;i++)
        {
            bool alarm=b.portals[0].Breaking;
            b.Step(1);
            wild=b.units.Find(u=>u.wild);
            if(wild!=null) warned=alarm;
            else b.ClearUnits();
        }
        Require(b,wild!=null && warned && wild.owner==0 && wild.team==Battle.Wild && b.portals[0].Escaped==1,"Zerwane pęta po ostrzeżeniu");
        b.units.RemoveAll(u=>u!=wild);
        b.Step(Battle.WildLife+1);
        Require(b,!b.units.Contains(wild),"Niespętany demon się wypala");
        // Żniwa: dusze wrogów wypuszczają dodatkowego demona.
        b=Hell(Perk.Harvest);
        for(int i=0;i<Battle.SoulPrice;i++) { var f=Imp(b,1,0,10,10); f.hp=0; f.attacker=0; }
        b.Step(Dt);
        Require(b,b.portals[0].Souls+b.portals[0].Summoned*Battle.SoulPrice==Battle.SoulPrice,"Dusze zabitych");
        b.Step(1.1f);
        Require(b,b.portals[0].Summoned==1 && b.portals[0].Souls==0,"Demon za dusze");
        // Krwawy Pakt: taniej, ale zamek krwawi.
        b=Hell(Perk.Pact);
        for(int i=0;i<200;i++) b.economies[0].PayIncome();
        int before=b.hp[0], dear=Hell(Perk.Gates).economies[0].Cost(Upgrade.Melee), cheap=b.economies[0].Cost(Upgrade.Melee);
        Require(b,cheap<dear && b.Buy(0,Upgrade.Melee) && b.hp[0]<before,"Krwawy Pakt");
        // Spaczona ziemia parzy piechotę wroga, a nie swoich i nie latających.
        b=Hell(Perk.Creep);
        var foe=Imp(b,1,2,Battle.X(0)+3,Battle.Z(0)+3); var own=Imp(b,0,0,Battle.X(0)+1,Battle.Z(0)-4); var bird=Imp(b,1,Battle.Griffin,Battle.X(0)-3,Battle.Z(0)-3);
        foe.hp=5000; own.hp=5000; bird.hp=5000;
        b.Step(1.1f);
        Require(b,foe.scorched && !own.scorched && !bird.scorched,"Spaczona ziemia");
        Require(b,b.taints.Count==3 && b.taints.TrueForAll(g=>g.team==0),"Pełzające Spaczenie zaczyna od koszar");
        // Para: blisko obrona i atak, daleko leczenie i premia Nergi, a z perkiem wszystko naraz.
        foreach(var perk in new[]{ Perk.Gates,Perk.Twins })
        {
            b=Hell(perk);
            for(int i=0;i<200;i++) b.economies[0].PayIncome();
            Require(b,b.Summon(0,1) && b.Summon(0,1,true) && !b.Summon(0,1,true),"Dwóch bohaterów");
            var a=b.heroes[0].Body; var c=b.heroes[4].Body;
            b.Step(Dt);
            bool both=perk==Perk.Twins;
            Require(b,a.close && c.close && a.guard>0 && a.apart==both && c.apart==both && a.Model==36 && c.Model==37,"Bohaterowie razem");
            c.x=a.x+12;
            b.Step(Dt);
            Require(b,a.apart && c.apart && a.close==both && c.bond>=(both?1:Battle.FarDamage),"Bohaterowie osobno");
        }
        // Jedno ulepszenie ataku dla wszystkich oprócz magów.
        b=Hell(Perk.Gates);
        for(int i=0;i<200;i++) b.economies[0].PayIncome();
        Require(b,b.Buy(0,Upgrade.Melee) && b.economies[0].Bonus(31)>0 && b.economies[0].Bonus(32)>0 && b.economies[0].Bonus(35)>0 && b.economies[0].Bonus(34)==0,"Wspólna furia");
        b.Reset();
        Require(b,b.taints.Count==0 && b.portals[0].Summoned==0 && b.races[0]==Race.Demons,"Reset demonów");
    }

    static Battle Crypt(Perk perk)
    {
        var b=new Battle(four:true,races:new[]{Race.Undead,Race.Humans,Race.Fungi,Race.Humans}) { autoWaves=false, immortal=true };
        Require(b,!b.Choose(0,Perk.Order) && !b.Choose(0,Perk.Gates) && b.Choose(0,perk),"Nieumarli wybierają tylko swoje perki");
        b.ClearUnits();
        return b;
    }
    static Fighter Corpse(Battle b,int team,int kind,float x,float z,int killer)
    {
        var f=new Fighter { id=9000+b.units.Count,team=team,race=b.races[team],kind=kind,perk=b.magic[team].Choice,
            stats=b.stats[team==0?Battle.UndeadStats+kind:kind],hp=0,attacker=killer,dest=(team+1)%4,x=x,z=z };
        b.units.Add(f);
        return f;
    }
    static void Toll(Battle b) { int n=b.bells[0].Tolls; for(int i=0;i<900 && b.bells[0].Tolls==n;i++) { b.Step(Dt); b.units.RemoveAll(u=>u.team!=0); } }
    static Battle Workshop(Perk perk,int seconds=0,Land land=Land.Crossroads)
    {
        var b=new Battle(four:true,races:new[]{Race.Makers,Race.Humans,Race.Fungi,Race.Humans},land:land) { autoWaves=false, immortal=true };
        Require(b,b.Choose(0,perk),"Wybór perku Bogorobów");
        for(int i=0;i<seconds;i++) { b.ClearUnits(); b.Step(1); }
        b.ClearUnits();
        return b;
    }
    // Steps without soldiers sent by the rivals.
    static void Alone(Battle b,float seconds,params Fighter[] keep)
    {
        for(int i=0;i<seconds*30;i++) { b.units.RemoveAll(u=>u.parts==null && System.Array.IndexOf(keep,u)<0); b.Step(Dt); }
        b.units.RemoveAll(u=>u.parts==null && System.Array.IndexOf(keep,u)<0);
    }
    static Fighter Idol(Battle b,params Part[] parts)
    {
        b.forges[0].shops[0].parts.Clear();
        b.forges[0].shops[0].parts.AddRange(parts);
        Require(b,b.Launch(0,1),"Wypuszczenie prototypu");
        return b.forges[0].shops[0].Body;
    }
    static void CheckMakers()
    {
        // Część co 30 sekund, wybrana przez gracza albo podpowiedziana, najwyżej cztery.
        var b=Workshop(Perk.Stolen);
        var shop=b.forges[0].shops[0];
        Require(b,b.forges[1]==null && !b.Order(1,Part.Legs) && !b.CanLaunch(0,1) && b.Draft(0)==0,"Warsztat tylko u Bogorobów");
        Require(b,b.Order(0,Part.Head) && b.NextPart(0)==Part.Head && !b.Order(0,Part.None),"Wybór części");
        Alone(b,Battle.PartTime+.2f);
        Require(b,shop.Count==1 && shop.parts[0]==Part.Head && shop.Choice==Part.None,"Pierwsza część");
        var hint=b.Suggest(0);
        Alone(b,Battle.PartTime);
        Require(b,shop.Count==2 && shop.parts[1]==hint,"Podpowiedziana część");
        Alone(b,Battle.PartTime*4);
        Require(b,shop.Count==Battle.PartsLimit && !b.Order(0,Part.Legs) && b.Draft(0)==2,"Limit części");
        // Pobór: co czwarty, co trzeci i co drugi żołnierz fali.
        int full=0;
        foreach(var expect in new[]{ 0,4,3,2,2 })
        {
            shop.parts.Clear(); for(int i=0;i<System.Math.Min(4,new[]{0,1,2,3,4}[full]);i++) shop.parts.Add(Part.Arms);
            Require(b,b.Draft(0)==expect,"Pobór przy "+full+" częściach");
            b.ClearUnits();
            int was=b.forges[0].Drafted;
            for(int i=0;i<4;i++) b.Spawn(0);
            int came=b.units.FindAll(u=>u.team==0).Count, taken=b.forges[0].Drafted-was;
            Require(b,expect==0 ? taken==0 : System.Math.Abs(taken-(came+taken)/expect)<=4,"Budowniczowie z fali: "+taken+" z "+(came+taken));
            full++;
        }
        b.ClearUnits();
        // Jeden prototyp w polu naraz, następny rośnie od razu.
        var idol=Idol(b,Part.Legs,Part.Arms,Part.Arms);
        Require(b,idol.Model==Fighter.MakerModels+7 && idol.parts[(int)Part.Arms]==2 && shop.Count==0 && idol.hp==b.IdolProfile(0,3).maxHp,"Prototyp w polu");
        shop.parts.Add(Part.Head);
        Require(b,!b.CanLaunch(0,1),"Jeden prototyp naraz");
        Require(b,b.IdolProfile(0,4).maxHp>b.IdolProfile(0,1).maxHp*2,"Części dają zdrowie");
        // Lekcje: każda chroni o 20%, najwyżej trzy jednego rodzaju. Prototyp w polu pamięta tylko te sprzed wyjścia.
        for(int k=1;k<=4;k++)
        {
            idol.hp=1; idol.incoming=0; idol.harm=Harm.Arrows; idol.attacker=1; idol.incoming=5;
            b.units.RemoveAll(u=>u!=idol); b.Step(Dt);
            Require(b,b.forges[0].lessons[(int)Harm.Arrows]==System.Math.Min(k,Battle.LessonLimit) && b.forges[0].Lost==k && shop.Body==null,"Lekcja "+k);
            idol=Idol(b,Part.Arms);
        }
        Require(b,idol.lessons[(int)Harm.Arrows]==3 && idol.lessons[(int)Harm.Blades]==0,"Lekcje w nowym prototypie");
        b.ClearUnits();
        // Ogień i nogi ranią, ręce burzą, głowa pogania.
        idol=Idol(b,Part.Furnace,Part.Legs,Part.Head,Part.Arms);
        var foe=Put(b,1,idol.x+1,idol.z); foe.stun=99;
        var mate=Put(b,0,idol.x-2,idol.z); mate.stun=99;
        for(int i=0;i<31;i++) { b.units.RemoveAll(u=>u!=foe && u!=mate && u!=idol); foe.x=idol.x+1; foe.z=idol.z; mate.x=idol.x-2; mate.z=idol.z; b.Step(Dt); }
        Require(b,foe.hp<5000-Battle.TramplePower && mate.hp==5000 && mate.swift>=Battle.HeadHaste && foe.swift==0,"Piec, nogi i głowa");
        // Pomagier naprawia.
        b.ClearUnits();
        idol=Idol(b,Part.Arms);
        idol.hp=100;
        var help=Put(b,0,idol.x+1,idol.z); help.race=Race.Makers; help.stats=b.stats[Battle.MakerStats];
        for(int i=0;i<61;i++) { b.units.RemoveAll(u=>u!=help && u!=idol); help.x=idol.x+1; help.z=idol.z; b.Step(Dt); }
        Require(b,idol.hp>=100+Battle.HelperRepair,"Pomagier naprawia prototyp");
        // Tarcza kaznodziei pochłania obrażenia, a kocioł wybucha parą.
        b.ClearUnits();
        var shield=Put(b,0,0,-8); shield.screen=30; shield.screenLeft=5; shield.incoming=20;
        b.Step(Dt);
        Require(b,shield.hp==5000 && shield.screen==10,"Tarcza kaznodziei");
        b.ClearUnits();
        var boiler=Put(b,0,0,-8,1); boiler.race=Race.Makers; boiler.kind=2; boiler.stats=b.stats[Battle.MakerStats+2]; boiler.attacker=1; boiler.incoming=50;
        foe=Put(b,1,1.2f,-8); foe.stun=99;
        b.Step(Dt); b.Step(Dt); b.Step(Dt);
        Require(b,foe.hp<=5000-Battle.SteamDamage+20,"Kocioł wybucha parą");
        // Trzy bożki rosną osobno, po jednym na drogę.
        b=Workshop(Perk.Trinity,Battle.PartTime+1);
        Require(b,b.Shops(0)==3 && b.forges[0].shops[2].Count==1 && !b.CanLaunch(0,0,1) && b.Launch(0,0,0) && b.Launch(0,2,2) && b.Draft(0,1)==2 && b.Draft(0,0)==0,"Trzy bożki");
        // Jeszcze drga: pełznie, a potem wybucha.
        b=Workshop(Perk.Twitch);
        idol=Idol(b,Part.Arms,Part.Head);
        idol.hp=1; idol.incoming=9; idol.attacker=1; idol.harm=Harm.Magic; b.Step(Dt);
        Require(b,idol.crawl>0 && b.units.Contains(idol) && b.forges[0].lessons[(int)Harm.Magic]==1,"Prototyp pełznie");
        idol.incoming=9999; b.Step(Dt);
        Require(b,b.units.Contains(idol),"Pełznącego nie da się dobić");
        foe=null;
        for(int i=0;i<30*(Battle.CrawlTime+1) && b.units.Contains(idol);i++) { b.units.RemoveAll(u=>u!=idol); foe=Put(b,1,idol.x+1,idol.z); foe.stun=99; b.Step(Dt); }
        b.Step(Dt); b.Step(Dt);
        Require(b,!b.units.Contains(idol) && foe.hp<=5000-Battle.CrawlDamage && b.forges[0].lessons[(int)Harm.Magic]==1,"Prototyp wybucha");
        // Fanatycy giną zamiast prototypu.
        b=Workshop(Perk.Fanatics);
        idol=Idol(b,Part.Arms);
        var zealot=Put(b,0,idol.x+1,idol.z,165); zealot.race=Race.Makers; zealot.perk=Perk.Fanatics; zealot.stats=b.stats[Battle.FanaticStats];
        int hp=idol.hp;
        idol.incoming=100; b.Step(Dt);
        Require(b,zealot.Model==Fighter.MakerModels+6 && hp-idol.hp==100-Battle.FanaticShare && 165-zealot.hp==Battle.FanaticShare,"Fanatyk przyjmuje cios");
        // Królik doświadczalny buduje nogi dwa razy szybciej i nie czeka na rozkaz.
        b=Workshop(Perk.Guinea);
        b.Order(0,Part.Legs);
        Require(b,b.PartWait(0)==Battle.PartTime/2,"Szybkie nogi");
        Alone(b,Battle.PartTime/2+1);
        Require(b,b.forges[0].Launched==1 && b.forges[0].shops[0].Body.Mad,"Królik rusza sam");
        // Łupy na ołtarz.
        b=Workshop(Perk.Spoils);
        b.immortal=false;
        b.gateHp[b.Slot(1,2)]=1;
        idol=Idol(b,Part.Arms);
        idol.x=b.GateAtX(1,2); idol.z=b.GateAtZ(1,2); idol.relic=false;
        b.forges[0].shops[0].parts.Clear();
        b.HitGate(0,b.Slot(1,2),99);
        Require(b,b.gateHp[b.Slot(1,2)]==0 && b.forges[0].shops[0].Count==1,"Zburzone koszary dają część");
        // Skradziona boskość po Prastarym, a na Rozdrożu po bohaterze wroga.
        b=Workshop(Perk.Stolen,0,Land.Desert);
        idol=Idol(b,Part.Arms);
        var beast=Put(b,1,idol.x+2,idol.z,0); beast.team=Battle.Wild; beast.beast=true; beast.attacker=0;
        b.Step(Dt);
        Require(b,b.forges[0].Relic && idol.relic,"Macka Prastarego");
        foreach(var land in new[]{ Land.Crossroads,Land.Desert })
        {
            b=Workshop(Perk.Stolen,0,land);
            idol=Idol(b,Part.Arms);
            var champion=Put(b,1,idol.x+2,idol.z,0); champion.kind=Hero.Kind; champion.attacker=0;
            b.Step(Dt);
            Require(b,b.forges[0].Relic==(land==Land.Crossroads),"Macka bohatera na mapie "+land);
        }
        // Matka Nit przenosi część do warsztatu.
        b=Workshop(Perk.Stolen);
        for(int i=0;i<200;i++) b.economies[0].PayIncome();
        Require(b,b.Summon(0,1),"Matka Nit wchodzi na pole");
        idol=Idol(b,Part.Arms);
        var mother=b.heroes[0].Body; mother.x=idol.x+2; mother.z=idol.z;
        idol.hp=0; idol.attacker=1; b.Step(Dt);
        Require(b,b.forges[0].shops[0].Count==1,"Matka Nit ratuje część");
        // Iskra kończy część i leczy prototyp.
        b=Workshop(Perk.Stolen,Battle.WardFirst+1);
        idol=Idol(b,Part.Arms); idol.hp=10;
        Require(b,b.CanWard(0) && b.Ward(0) && b.forges[0].shops[0].Count==1 && idol.hp>10 && b.WardWait(0)==Battle.WardRest,"Iskra");
        // Dzień Stworzenia: zapowiedź, 40 sekund marszu, zamek bez obrony, potem znowu tron.
        b=Board(Battle.WeaponStart+1,Race.Makers,Race.Humans,Race.Humans,Race.Humans);
        b.dooms.Clear();
        b.economies[0].Prize(Battle.WeaponCost);
        Require(b,b.Fire(0,2) && b.dooms.Count==1 && !b.Unguarded(0),"Zapowiedź Dnia Stworzenia");
        for(int i=0;i<30*Battle.WeaponFlight+2 && b.forges[0].God==null;i++) { b.ClearUnits(); b.Step(Dt); }
        var god=b.forges[0].God;
        for(int i=0;i<4 && god==null;i++) { b.Step(Dt); god=b.forges[0].God; }
        Require(b,god!=null && god.god && god.dest==2 && b.Unguarded(0) && !b.CanWard(0) && b.TargetWait(2)>Battle.WeaponLock,"Bóg schodzi z tronu");
        int castle=b.hp[2], lost=0;
        for(int i=0;i<30*(Battle.GodTime+1) && b.Unguarded(0);i++)
        {
            b.units.RemoveAll(u=>u!=god);
            for(int t=1;t<4;t++) b.economies[t].Spend(b.economies[t].Gold);
            b.Step(Dt);
            lost=System.Math.Max(lost,castle-b.hp[2]);
        }
        Require(b,!b.Unguarded(0) && !b.units.Contains(god) && b.forges[0].Lost==0,"Bóg wraca na tron");
        int most=b.CastleMax(2)*b.WeaponPower/100;
        Require(b,lost>=most*7/10 && lost<=most*13/10,"Bóg uderza w zamek: "+lost+" z "+most);
        b.Reset();
        Require(b,b.forges[0].Launched==0 && b.forges[0].God==null && b.races[0]==Race.Makers && b.economies[0].tree.techs.Length==6,"Reset Bogorobów");
    }
    static void CheckUndead()
    {
        // Kości zostają po swoich i po wrogach, ale tylko w walce z nieumarłymi. Dzwon podnosi wszystkie naraz.
        var b=Crypt(Perk.Knell);
        Require(b,b.bells[0]!=null && b.bells[1]==null && b.Footmen(0)==4,"Dzwon tylko u nieumarłych");
        Corpse(b,0,0,0,8,1); Corpse(b,1,1,1,8,0); Corpse(b,1,0,2,8,3);
        b.Step(Dt);
        Require(b,b.bones.Count==2 && b.BonesOf(0)==2,"Kości po obu stronach");
        Toll(b);
        Require(b,b.bells[0].LastRaised==2 && b.bones.Count==0 && b.units.TrueForAll(u=>u.raised && u.team==0 && u.Model==Fighter.UndeadModels+8),"Dzwon podnosi kości");
        // Podniesiony nie zostawia kości i nic nie jest wart.
        int gold=b.economies[1].Gold;
        foreach(var u in b.units) { u.hp=0; u.attacker=1; }
        b.Step(Dt);
        Require(b,b.bones.Count==0 && b.units.Count==0 && b.economies[1].Gold==gold,"Podniesieni nic nie dają");
        // Kości znikają, gdy nikt ich nie podniesie.
        Toll(b); Corpse(b,0,0,0,8,1); b.Step(Dt); b.bones[0].age=Battle.BonesTime; b.Step(Dt);
        Require(b,b.bones.Count==0,"Stare kości znikają");
        // Ruina przyspiesza dzwon.
        b.hp[0]=b.CastleMax(0)/2;
        Require(b,b.BellPace(0)>1.3f && b.BellEvery(0)==Battle.BellPeriod,"Dzwon w ruinie bije szybciej");
        // Dzwon Pogrzebowy rani i ogłusza wroga przy kościach.
        Toll(b); Corpse(b,0,0,0,8,1); b.Step(Dt);
        int tolls=b.bells[0].Tolls; Fighter foe=null;
        for(int i=0;i<900 && b.bells[0].Tolls==tolls;i++)
        {
            if(foe!=null) b.units.Remove(foe);
            foe=Corpse(b,1,2,1,8,1); foe.hp=5000;
            b.Step(Dt);
        }
        b.Step(Dt);
        Require(b,foe.hp<5000,"Dzwon Pogrzebowy");
        // Siedem ciał na jednej linii daje olbrzyma.
        b=Crypt(Perk.Colossi);
        for(int i=0;i<Battle.ColossusBones+1;i++) Corpse(b,0,0,i*.3f,8,1);
        b.Step(Dt); Toll(b);
        Require(b,b.units.Count==2 && b.units.Exists(u=>u.colossus && u.Model==Fighter.UndeadModels+9),"Kościany olbrzym");
        // Wieczny strażnik wstaje jako strażnik, ale tylko raz.
        b=Crypt(Perk.Wardens);
        Require(b,b.Footmen(0)==2,"Dwóch strażników w fali");
        var guard=Corpse(b,0,0,0,8,1); guard.stats=b.stats[Battle.WardenStats];
        b.Step(Dt); Toll(b);
        Require(b,b.units.Count==1 && b.units[0].Warden && b.units[0].hp==b.stats[Battle.WardenStats].maxHp*Battle.WardenShare/100,"Wieczny strażnik wstaje");
        b.units[0].hp=0; b.units[0].attacker=1; b.Step(Dt);
        Require(b,b.bones.Count==0,"Strażnik wstaje tylko raz");
        // Nekromanta podnosi jedno ciało, lisz dwa.
        foreach(var perk in new[]{ Perk.Knell,Perk.Liches })
        {
            b=Crypt(perk);
            for(int i=0;i<3;i++) Corpse(b,0,0,i,8,1);
            b.Step(Dt);
            var mage=Corpse(b,0,3,1,7,0); mage.hp=60; mage.mana=Battle.RaiseCost;
            b.Step(.6f);
            Require(b,b.bones.Count==(perk==Perk.Liches?1:2) && mage.mana<Battle.RaiseCost,"Nekromanta podnosi kości");
        }
        // Dzwonnik wstaje z martwych raz, a z perkiem znowu po przerwie.
        foreach(var perk in new[]{ Perk.Knell,Perk.Ringer })
        {
            b=Crypt(perk);
            for(int i=0;i<200;i++) b.economies[0].PayIncome();
            Require(b,b.Summon(0,1),"Dzwonnik wchodzi na pole");
            var body=b.heroes[0].Body;
            body.attacker=1; body.incoming=99999; b.Step(Dt);
            Require(b,b.heroes[0].Body==body && body.hp==body.stats.maxHp*Battle.RiseShare/100 && body.rising>0,"Dzwonnik wstaje");
            for(int i=0;i<Battle.RiseAgain+1;i++) { b.Step(1); b.units.RemoveAll(u=>u!=body); }
            Require(b,b.CanRise(body)==(perk==Perk.Ringer),"Ponowne wstanie");
        }
        // Spadający dzwon zostawia przy zamku wroga kilku kościotrupów.
        Require(b,b.economies[0].tree.techs.Length==5 && b.economies[0].Bonus(Fighter.UndeadModels)==0,"Pięć ulepszeń nieumarłych");
        b.Reset();
        Require(b,b.bones.Count==0 && b.bells[0].Tolls==0 && b.races[0]==Race.Undead,"Reset nieumarłych");
    }

    static void CheckGrid()
    {
        var b=new Battle(four:true);
        var grid=new TargetGrid();
        var sample=new Fighter { stats=b.stats[1],x=-.1f,z=-8.1f };
        var first=new Fighter { x=1,z=-7 };
        var far=new Fighter { x=19,z=19 };
        var last=new Fighter { x=-1.2f,z=-9.2f };
        b.ClearUnits();
        b.units.AddRange(new[]{first,far,last});
        grid.Rebuild(b.units);
        var local=grid.Candidates(sample,b.units);
        Require(b,local.Count==2 && local[0]==first && local[1]==last,"Kolejność celów na granicy pól");
        sample.stats.detection=40;
        Require(b,grid.Candidates(sample,b.units).Count==3,"Długi zasięg poza siatką");
        b.hp[0]=b.hp[1]=b.hp[2]=b.hp[3]=0;
        Require(b,b.Outcome=="Remis","Jednoczesna eliminacja");
    }

    static void CheckCamps()
    {
        var b=new Battle(four:true);
        b.Choose(0,Perk.Banner);
        b.autoWaves=false;
        b.ClearUnits();
        var c=b.camps[0];
        var unit=new Fighter {team=0,kind=0,x=c.x,z=c.z};
        b.units.Add(unit);
        for(int i=0;i<70;i++) c.Update(b);
        Require(b,c.Owner==-1 && c.Progress==0,"Piechur nie zajmuje obozu");
        unit.kind=2;
        for(int i=0;i<59;i++) c.Update(b);
        b.Step(0);
        Require(b,c.Owner==-1 && c.Progress==59,"Pauza przejęcia");
        var rival=new Fighter {team=2,kind=Hero.Kind,x=c.x,z=c.z};
        b.units.Add(rival);
        c.Update(b);
        Require(b,c.Contested && c.Progress==0,"Walka o neutralny obóz");
        b.units.Remove(rival);
        for(int i=0;i<60;i++) c.Update(b);
        Require(b,c.Owner==0 && b.Owned(0)==1 && b.captures[0]==1,"Przejęcie przez ciężką piechotę");
        b.ClearUnits();
        b.Step(5);
        Require(b,b.campGold[0]==10 && b.economies[0].Gold==185,"Dwa złota na sekundę z obozu");
        b.units.Add(unit);
        b.units.Add(rival);
        for(int i=0;i<150;i++) c.Update(b);
        Require(b,c.Owner==0 && b.campGold[0]==10,"Spór wstrzymuje wypłatę");
        b.units.Remove(unit);
        for(int i=0;i<60;i++) c.Update(b);
        Require(b,c.Owner==2 && b.Owned(0)==0 && b.captures[2]==1,"Odbicie przez Strażnika");
        b.hp[2]=0;
        b.ClearUnits();
        b.Step(Dt);
        Require(b,c.Owner==-1 && b.Owned(2)==0,"Neutralizacja po eliminacji");
        b.Reset();
        Require(b,b.campGold[0]==0 && b.captures[2]==0 && b.camps[0].Owner==-1,"Reset obozów");
    }

    static void CheckWarCamps()
    {
        var b=new Battle(four:true);
        for(var perk=Perk.Order;perk<=Perk.Banner;perk++)
            Require(b,b.Available(perk) && new Battle(four:true).Choose(0,perk),"Sześć perków do wyboru");
        Require(b,!b.Choose(0,Perk.None) && !b.Choose(0,Perk.Banner+1) && b.Choosing && b.Choose(0,Perk.Camps),
            "Tylko istniejące perki");
        b.autoWaves=false;
        b.ClearUnits();
        for(int i=0;i<60;i++) b.economies[0].PayIncome();
        var scout=new Fighter {team=0,kind=2};
        void Take(int camp,int team)
        {
            scout.team=team;
            scout.x=b.camps[camp].x; scout.z=b.camps[camp].z;
            b.units.Add(scout);
            for(int i=0;i<Camp.CaptureTicks;i++) b.camps[camp].Update(b);
            b.units.Remove(scout);
        }
        Require(b,b.CampBonus(0)==0 && b.Support(0,Aid.Guards) && b.units.TrueForAll(u=>u.stats==b.stats[u.kind]) &&
            b.Cooldown(0,Aid.Guards)==18,"Brak premii bez obozów");
        b.ClearUnits();
        b.Step(9);
        Require(b,b.Cooldown(0,Aid.Guards)==9,"Zwykłe odliczanie posiłków");
        b.ClearUnits();
        Take(0,0); Take(3,0);
        Require(b,b.CampBonus(0)==2 && b.Cooldown(0,Aid.Guards)==8,"Obóz skraca trwające odliczanie");
        b.Step(7.1f);
        b.ClearUnits();
        Require(b,b.Cooldown(0,Aid.Guards)==1,"Odliczanie z dwoma obozami");
        b.Step(.2f);
        b.ClearUnits();
        Require(b,b.Support(0,Aid.Guards) && b.units.Count==4 && b.units.TrueForAll(u=>u.camps==2 && u.hp==u.stats.maxHp) &&
            b.units.Exists(u=>u.kind==0 && u.hp==180 && u.Damage==18) && b.units.Exists(u=>u.kind==1 && u.hp==90 && u.Damage==14) &&
            b.units.Exists(u=>u.kind==2 && u.hp==420) &&
            b.stats[0].maxHp==150 && b.stats[0].damage==15,"Siła posiłków z dwóch obozów");
        var sent=b.units.Find(u=>u.kind==0);
        Take(0,1);
        Require(b,b.CampBonus(0)==1 && sent.stats.maxHp==180 && b.Cooldown(0,Aid.Guards)==17,"Utrata obozu po wysłaniu");
        Take(0,0); Take(1,0); Take(2,0);
        Require(b,b.Owned(0)==4 && b.CampBonus(0)==3 && b.CampBonus(1)==0 && b.Cooldown(0,Aid.Guards)==13,"Limit trzech obozów");
        b.ClearUnits();
        b.Spawn(0);
        Require(b,b.units.TrueForAll(u=>u.camps==0 && u.hp==b.stats[u.kind].maxHp),"Zwykła fala bez premii");
        b.Reset();
        Require(b,b.Cooldown(0,Aid.Guards)==0 && b.CampBonus(0)==0,"Reset posiłków");
        Require(b,!new Battle(opponent:Opening.Army).Choose(0,Perk.Camps),"Obozy tylko w Last Stand");
    }

    static void CheckBanner()
    {
        var b=new Battle(four:true);
        b.Choose(0,Perk.Banner);
        b.autoWaves=false;
        b.ClearUnits();
        b.Summon(0,1);
        var hero=b.heroes[0].Body;
        Fighter Unit(int team,float away)
        {
            var u=new Fighter {team=team,kind=0,perk=b.magic[team].Choice,stats=b.stats[0],hp=150,lane=1,
                dest=team==0?2:0,x=hero.x+away,z=hero.z};
            b.units.Add(u);
            return u;
        }
        var near=Unit(0,4);
        var far=Unit(0,8);
        b.Step(Dt);
        Require(b,near.banner==1 && near.Damage==16 && near.Armor==0 && far.banner==0 && far.Damage==15 && far.Armor==0 &&
            hero.banner==0 && hero.Damage==28,"Zasięg sztandaru");
        var enemy=Unit(2,3);
        b.Step(Dt);
        Require(b,enemy.banner==0,"Sztandar nie działa na wrogów");
        b.units.Remove(enemy);
        while(b.heroes[0].Level<4) b.heroes[0].Gain();
        b.Step(Dt);
        Require(b,near.Damage==18 && near.Armor==1,"Sztandar rośnie z bohaterem");
        for(int i=0;i<2000;i++) b.heroes[0].Gain();
        b.Step(Dt);
        Require(b,b.heroes[0].Level==11 && near.Damage==21 && near.Armor==1 && b.heroes[1].Limit==8,"Bohater Sztandaru do poziomu 11");
        near.hp=150;
        hero.hp=0;
        hero.attacker=2;
        b.Step(Dt);
        b.Step(Dt);
        Require(b,near.banner==0 && near.Damage==15 && b.ReturnIn(0)==10,"Śmierć bohatera i szybszy powrót");
    }

    static void CheckHalberds()
    {
        var b=new Battle(four:true);
        Require(b,b.magic[3].Choice==Perk.Halberds && b.Choose(0,Perk.Halberds) && b.units.Count==57,"Gwardia od pierwszej fali");
        for(int l=0;l<3;l++)
            Require(b,b.units.FindAll(u=>u.team==0 && u.lane==l && u.Halberdier && u.hp==190 && u.Damage==21).Count==2 &&
                b.units.FindAll(u=>u.team==0 && u.lane==l && u.kind==1).Count==2,"Dwóch włóczników i dwóch łuczników");
        var guard=b.units.Find(u=>u.Halberdier && u.team==0);
        Require(b,b.Buy(0,Upgrade.Melee) && guard.Damage==23,"Walka wręcz u włócznika");
        while(b.economies[0].Gold<175) b.economies[0].PayIncome();
        int gold=b.economies[0].Gold;
        b.ClearUnits();
        Require(b,b.Support(0,Aid.Guards) && b.economies[0].Gold==gold-85 && b.units.FindAll(u=>u.Halberdier).Count==2 &&
            b.units.Count==3 && b.Price(1,Aid.Guards)==75,"Posiłki gwardii");

        b=new Battle(opponent:Opening.Army) { autoWaves=false };
        Require(b,b.Choose(0,Perk.Halberds) && b.units.Count==9,"Gwardia w pojedynku");
        System.Array.Clear(b.counts,0,b.counts.Length);
        foreach(int kind in new[]{0,2})
        {
            b.ClearUnits();
            guard=Add(b,0,0,0);
            var target=Add(b,1,kind,1.5f);
            int before=target.hp;
            b.Step(Dt);
            Require(b,before-target.hp==(kind==2?31:21),"Premia przeciw dużym celom");
        }
    }

    // An empty duel in which the player already holds the given perk.
    static Battle Duel(Perk perk)
    {
        var b=new Battle(opponent:Opening.Army) { autoWaves=false };
        Require(b,b.Choose(0,perk),"Perk w pojedynku");
        System.Array.Clear(b.counts,0,b.counts.Length);
        b.ClearUnits();
        return b;
    }

    static void CheckOrder()
    {
        var b=new Battle(four:true,alternate:true);
        Require(b,b.magic[1].Choice==Perk.Crossbows && b.magic[2].Choice==Perk.Priests && b.magic[3].Choice==Perk.Order &&
            b.Choose(0,Perk.Order) && b.units.Count==69,"Drugi zestaw rywali");
        for(int l=0;l<3;l++)
            Require(b,b.units.FindAll(u=>u.team==0 && u.lane==l && u.Knight && u.hp==380).Count==1,"Rycerz w pierwszej fali");
        b.ClearUnits();
        for(int wave=2;wave<=Battle.KnightWaves+1;wave++)
        {
            Require(b,b.RidesEarly(0,1)==(wave<=Battle.KnightWaves),"Zapowiedź rycerza");
            b.Step(10);
            Require(b,b.units.FindAll(u=>u.team==0 && u.Knight).Count==(wave<=Battle.KnightWaves?3:0),
                "Rycerz bez ulepszania koszar do fali 20");
            b.ClearUnits();
        }

        b=Duel(Perk.Order);
        // An early wave brings one knight even when nothing else is due.
        Fighter Rider(float x)
        {
            b.Spawn(0);
            var u=b.units[b.units.Count-1];
            Require(b,u.Knight && b.units.FindAll(o=>o.team==0).Count==1,"Jeden rycerz w pustej fali");
            u.x=x; u.z=0;
            return u;
        }
        var knight=Rider(-4.5f);
        var target=Add(b,1,2,0);
        target.stats=new UnitStats { label="Cel",maxHp=350,damage=0,attackInterval=1,range=1,detection=5 };
        b.Step(1);
        Require(b,target.hp==350 && !knight.Charging,"Rozbieg do szarży");
        for(int i=0;i<30 && target.hp==350;i++) b.Step(Dt);
        Require(b,target.hp==278 && target.stun>.9f && knight.chargeWait>7.9f,"Podwójny cios i ogłuszenie");
        b.Step(.5f);
        Require(b,target.state=="Ogłuszenie","Ogłuszony nie walczy");
        b.Step(1);
        Require(b,target.hp==242 && target.stun==0 && target.state!="Ogłuszenie","Drugi cios bez szarży");
        knight.hp=100;
        Require(b,!knight.Fortified && knight.Armor==0,"Rycerz bez Hartu");
        b.ClearUnits();
        knight=Rider(0);
        knight.run=5;
        while(b.economies[1].Gold<120) b.economies[1].PayIncome();
        Require(b,b.Summon(1,0),"Bohater celem szarży");
        var hero=b.heroes[1].Body;
        hero.x=1; hero.z=0;
        int before=hero.hp;
        b.Step(Dt);
        Require(b,before-hero.hp==72 && hero.stun==0,"Bohater odporny na ogłuszenie");
    }

    static void CheckCrossbows()
    {
        var b=Duel(Perk.Crossbows);
        var bow=Add(b,0,1,-4);
        var row=new Fighter[5];
        for(int i=0;i<5;i++)
        {
            row[i]=Add(b,1,0,i<4?.7f*i:.7f,i<4?0:1.5f);
            row[i].stats=new UnitStats { label="Cel",maxHp=150,attackInterval=1,range=1,detection=5 };
        }
        b.collision=0;
        for(int i=0;i<45;i++) b.Step(Dt);
        Require(b,bow.Crossbowman && row[0].hp==136 && row[1].hp==142 && row[2].hp==146 && row[3].hp==150 && row[4].hp==150,
            "Bełt przebija trzech wrogów w linii");
        while(b.economies[0].Gold<100) b.economies[0].PayIncome();
        Require(b,b.Buy(0,Upgrade.Ranged) && bow.Damage==17,"Walka dystansowa u kusznika");
    }

    static void CheckPriests()
    {
        var b=Duel(Perk.Priests);
        b.collision=0;
        var priest=Add(b,0,3,-4);
        var worst=Add(b,0,0,-3);
        var near=Add(b,0,1,-2);
        var far=Add(b,0,0,4);
        var other=Add(b,0,3,-3.5f);
        other.mana=-100;
        worst.hp=50; near.hp=50; far.hp=10; other.hp=30;
        b.Step(.6f);
        Require(b,priest.Priest && worst.hp==80 && near.hp==75 && far.hp==10 && other.hp==30 && priest.mana==20,
            "Leczenie najciężej rannego i sąsiadów");
        priest.mana=9;
        b.Step(.3f);
        Require(b,worst.hp==80,"Leczenie wymaga many");
        while(b.economies[0].Gold<100) b.economies[0].PayIncome();
        Require(b,b.Buy(0,Upgrade.Magic) && priest.bonus==4 && priest.Damage==19,"Magia wzmacnia kapłana");

        b.ClearUnits();
        System.Array.Clear(b.counts,0,b.counts.Length);
        priest=Add(b,0,3,-4);
        Add(b,1,0,0);
        b.Step(Dt);
        Require(b,b.shots.Exists(s=>s.damage==19 && !s.empowered) && priest.mana==30,"Zwykły atak nie zużywa many");
        worst=Add(b,0,0,-4);
        worst.hp=1;
        worst.incoming=10;
        worst.mending=30;
        b.Step(Dt);
        Require(b,!b.units.Contains(worst),"Leczenie nie cofa śmiertelnego ciosu");
    }

    static void CheckTechnologies()
    {
        var b=new Battle(four:true);
        b.Choose(0,Perk.Banner);
        b.autoWaves=false;
        var e=b.economies[0];
        while(e.Gold<12000) e.PayIncome();
        int spent=e.Gold;
        for(int i=0;i<3;i++) Require(b,b.Buy(0,Upgrade.Market),"Trzy poziomy targu");
        Require(b,!b.Buy(0,Upgrade.Market) && e.Income==14 && spent-e.Gold==680,"Limit i cena targu");
        b.Summon(0,1);
        var hero=b.heroes[0].Body;
        var foot=b.units.Find(u=>u.team==0 && u.kind==0);
        var archer=b.units.Find(u=>u.team==0 && u.kind==1);
        spent=e.Gold;
        for(int i=1;i<=6;i++) Require(b,b.Buy(0,Upgrade.Ranged) && archer.Damage==(i<6?12+2*i:25),"Walka dystansowa");
        Require(b,!b.Buy(0,Upgrade.Ranged) && spent-e.Gold==2200 && e.Mastery==1 && foot.Damage==16 &&
            hero.Damage==hero.stats.damage && b.TowerPower(0)==79,"Mistrzostwo armii, bohater rośnie tylko z poziomem");
        b.gateHp[b.Slot(0,2)]=0;
        b.hp[0]=1000;
        Require(b,b.Buy(0,Upgrade.Walls) && b.hp[0]==1280 && b.CastleMax(0)==3080 && b.gateHp[0]==1430 &&
            b.gateHp[b.Slot(0,2)]==0 && b.CastleMax(1)==2800,"Zdrowie z pancerza budynków");
        b.Reset();
        Require(b,b.CastleMax(0)==2800 && b.hp[0]==2800 && e.Mastery==0 && e.Tech(Upgrade.Ranged)==0,"Reset technologii");

        // The same blow against plain and reinforced walls, early and after the initial protection.
        int Blow(bool walls,bool late=false)
        {
            var d=new Battle(opponent:Opening.Army) { autoWaves=false };
            if(walls) for(int i=0;i<20;i++) d.economies[0].PayIncome();
            if(walls) d.Buy(0,Upgrade.Walls);
            d.ClearUnits();
            System.Array.Clear(d.counts,0,d.counts.Length);
            for(int i=0;late && i<60;i++) { d.Step(10); d.ClearUnits(); }
            // The second perk of the rival restored the usual wave.
            d.magic[1].Second=Perk.None;
            System.Array.Clear(d.counts,0,d.counts.Length);
            var u=Add(d,1,0,-10);
            u.stats=new UnitStats { label="Cios",maxHp=150,damage=100,attackInterval=1,range=1,detection=5 };
            u.z=Battle.GateZ;
            int before=d.gateHp[0];
            d.Step(Dt);
            return before-d.gateHp[0];
        }
        Require(b,Blow(false)==30 && Blow(true)==27 && Blow(false,true)==99 && Blow(true,true)==91,"Obrażenia budynków");
    }

    // Every perk lifts one limit. Heroes, technologies and reinforcements end where they should.
    static void CheckLimits()
    {
        for(var perk=Perk.Order;perk<=Perk.Banner;perk++)
        {
            var b=new Battle(four:true);
            b.Choose(0,perk);
            var e=b.economies[0];
            for(int i=0;i<12000;i++) e.PayIncome();
            for(var item=Upgrade.Melee;item<=Upgrade.Guards;item++)
            {
                while(b.Buy(0,item)) { }
                bool mine=item==Upgrade.Melee && (perk==Perk.Order || perk==Perk.Halberds) ||
                    item==Upgrade.Ranged && perk==Perk.Crossbows || item==Upgrade.Magic && perk==Perk.Priests ||
                    item==Upgrade.Guards && perk==Perk.Camps;
                Require(b,e.Tech(item)==(item==Upgrade.Guards?3:6)+(mine?2:0) && e.Cost(item)==0,"Limit gałęzi "+item);
            }
            Require(b,e.Mastery==5 && b.heroes[0].Limit==(perk==Perk.Banner?11:8),"Mistrzostwo i limit bohatera");
            b.Reset();
            Require(b,e.Tech(Upgrade.Guards)==0 && e.Limit(Upgrade.Melee)==6 && b.heroes[0].Limit==8,"Reset limitów");
        }
    }

    static void CheckAbilities()
    {
        // A trained soldier for a side with 700 gold.
        Fighter Learn(int kind,int choice,out Battle b)
        {
            b=Duel(Perk.Banner);
            b.collision=0;
            for(int i=0;i<200;i++) { b.economies[0].PayIncome(); b.economies[1].PayIncome(); }
            int gold=b.economies[0].Gold;
            var old=Add(b,0,kind,-4);
            Require(b,!b.Train(0,kind,3) && b.Train(0,kind,choice) && !b.Train(0,kind,3-choice) &&
                b.economies[0].Gold==gold-b.economies[0].SkillPrice && b.economies[0].Skill(kind)==choice && old.stats==b.stats[kind],
                "Jedna umiejętność na jednostkę, od następnej fali");
            b.ClearUnits();
            System.Array.Clear(b.counts,0,b.counts.Length);
            return Add(b,0,kind,-4);
        }
        Fighter Dummy(Battle b,float x)
        {
            var u=Add(b,1,0,x);
            u.stats=new UnitStats { label="Cel",maxHp=150,attackInterval=1,range=1,detection=5,moveSpeed=2 };
            return u;
        }
        var f=Learn(0,1,out var a);
        a.shots.Add(new Shot { team=1,kind=1,target=f,x=-3,z=0,tx=f.x,tz=f.z,damage=20,speed=60,type=new MediumDamage() });
        a.Step(.2f);
        Require(a,f.hp==150-14,"Tarcze osłabiają pociski");
        a=new Battle(opponent:Opening.Army);
        a.Choose(0,Perk.Banner);
        for(int i=0;i<200;i++) a.economies[0].PayIncome();
        a.ClearUnits();
        Require(a,a.Train(0,0,2) && a.Footmen(0)==4 && a.Footmen(1)==3,"Dodatkowy żołnierz w fali");
        a.Spawn(0);
        Require(a,a.units.FindAll(u=>u.kind==0).Count==4,"Czterech piechurów po treningu");
        Require(a,Learn(1,1,out a).Damage==17 && Learn(1,2,out a).stats.range==7.5f,"Umiejętności łucznika");
        Require(a,Learn(2,2,out a).hp==472 && Learn(Battle.Griffin,2,out a).hp==364,"Wytrzymałość po treningu");
        Require(a,Learn(3,1,out a).stats.splash>2.2f && Learn(Battle.Griffin,1,out a).stats.splash==1.3f,"Obszar po treningu");

        int Siege(int choice)
        {
            var u=Learn(2,choice,out var d);
            u.stats.damage=100;
            u.x=10; u.z=Battle.GateZ;
            int before=d.gateHp[1];
            for(int i=0;i<20 && before==d.gateHp[1];i++) d.Step(Dt);
            return before-d.gateHp[1];
        }
        Require(a,Siege(1)==60 && Siege(2)==30,"Tarany niszczą budynki dwa razy szybciej");

        f=Learn(3,2,out a);
        var target=Dummy(a,0);
        for(int i=0;i<60 && target.slow==0;i++) a.Step(Dt);
        Require(a,target.hp<150 && target.slow>1.9f,"Mróz spowalnia trafionego");
        a.ClearUnits();
        target=Dummy(a,0);
        var free=Dummy(a,0);
        free.z=1;
        target.slow=2;
        a.Step(1);
        Require(a,free.x<-1.9f && System.Math.Abs(target.x/free.x-.6f)<.03f,"Tempo po trafieniu mrozem");
    }

    static void CheckReinforcements()
    {
        var b=new Battle(four:true);
        b.Choose(0,Perk.Banner);
        b.autoWaves=false;
        var e=b.economies[0];
        for(int i=0;i<800;i++) e.PayIncome();
        for(int level=0;level<=3;level++)
        {
            b.ClearUnits();
            if(level>0) Require(b,b.Buy(0,Upgrade.Guards),"Poziom posiłków");
            int gold=e.Gold;
            Require(b,b.Price(0,Aid.Guards)==75+45*level && b.Support(0,Aid.Guards) && gold-e.Gold==75+45*level &&
                b.units.Count==3+level && b.GuardCount(0)==3+level &&
                b.units.Exists(u=>u.kind==2)==(level>0) && b.units.Exists(u=>u.kind==3)==(level>1) &&
                b.units.Exists(u=>u.kind==Battle.Griffin)==(level>2),"Skład i cena posiłków");
            b.ClearUnits();
            b.Step(18);
        }
        b=new Battle(four:true);
        b.Choose(0,Perk.Camps);
        Require(b,b.economies[0].Tech(Upgrade.Guards)==1 && b.GuardCount(0)==4 && b.Price(0,Aid.Guards)==75 &&
            b.CampPay(0)==5 && b.CampPay(2)==2,"Wojenne Obozy zaczynają z mocniejszymi posiłkami");
    }

    static void CheckLeader()
    {
        var b=new Battle(four:true);
        b.Choose(0,Perk.Banner);
        b.autoWaves=false;
        void Idle(int seconds) { for(int i=0;i<seconds;i++) { b.ClearUnits(); b.Step(1); } }
        for(int i=0;i<1000;i++) b.economies[0].PayIncome();
        Idle(110);
        Require(b,b.Leader==-1,"Bez nagrody za lidera na początku");
        Idle(11);
        Require(b,b.Leader==0,"Lider po zarobionym złocie");
        int Prize(int team)
        {
            b.ClearUnits();
            int before=b.economies[2].Gold;
            b.units.Add(new Fighter {team=team,kind=0,stats=b.stats[0],hp=0,attacker=2});
            b.Step(Dt);
            return b.economies[2].Gold-before;
        }
        Require(b,Prize(0)==Battle.Bounty && Prize(3)==1,"Potrójne złoto za żołnierza lidera");
        while(b.economies[1].Earned<b.economies[0].Earned) b.economies[1].PayIncome();
        Idle(1);
        Require(b,b.Leader==-1,"Wyrównana stawka nie ma lidera");
        for(int i=0;i<1000;i++) b.economies[1].PayIncome();
        Idle(1);
        Require(b,b.Leader==1,"Zmiana lidera");
        Idle(Battle.BountyEnd-122);
        Require(b,b.Leader==-1,"Koniec nagrody za lidera");
        b.Reset();
        Require(b,b.Leader==-1,"Reset lidera");
    }

    static void CheckZeal()
    {
        var b=new Battle(four:true);
        b.Choose(0,Perk.Banner);
        b.autoWaves=false;
        var scout=new Fighter {team=0,kind=2,x=b.camps[0].x,z=b.camps[0].z};
        b.units.Add(scout);
        for(int i=0;i<Camp.CaptureTicks;i++) b.camps[0].Update(b);
        void Idle(int seconds) { for(int i=0;i<seconds;i++) { b.ClearUnits(); b.Step(1); } }
        int Attack(int team)
        {
            b.ClearUnits();
            b.units.Add(new Fighter {team=team,kind=0,stats=new UnitStats {label="Atak",maxHp=100,damage=100,range=1},hp=100,
                x=Battle.X(team),z=Battle.Z(team)});
            b.Step(1);
            return b.units[0].Damage;
        }
        Idle(Battle.ZealStart-10);
        Require(b,b.CampZeal==0 && Attack(0)==100,"Obozy bez premii do 10. minuty");
        Idle(10);
        Require(b,b.CampZeal==4 && Attack(0)==104 && Attack(2)==100,"Obóz wzmacnia atak właściciela");
        Idle(360);
        Require(b,b.CampZeal==24 && Attack(0)==124 && b.RepairPower==100,"Limit premii i słabsze naprawy");
        b.Reset();
        Require(b,b.CampZeal==0 && b.RepairPower==400,"Reset premii obozów");
    }

    static void CheckRelief()
    {
        var b=new Battle(four:true);
        b.Choose(0,Perk.Banner);
        b.autoWaves=false;
        void Idle(int seconds) { for(int i=0;i<seconds;i++) { b.ClearUnits(); b.Step(1); } }
        while(b.economies[2].Earned<10000) b.economies[2].PayIncome();
        Require(b,b.Relief(0)==0,"Bez pomocy w pierwszej minucie");
        Idle(Battle.ReliefStart);
        int gold=b.economies[0].Gold;
        Require(b,b.Relief(0)==Battle.ReliefMax && b.Relief(2)==0,"Pomoc tylko dla słabszych");
        Idle(1);
        Require(b,b.economies[0].Gold==gold+b.economies[0].Income+Battle.ReliefMax,"Wypłata pomocy");
        while(b.economies[0].Earned*100<b.economies[2].Earned*89) b.economies[0].PayIncome();
        Require(b,b.Relief(0)==2,"Pomoc maleje razem ze stratą");
        while(b.economies[0].Earned*100<b.economies[2].Earned*97) b.economies[0].PayIncome();
        Require(b,b.Relief(0)==0,"Mała strata nie daje pomocy");
        b.hp[1]=0;
        b.Step(Dt);
        Require(b,b.Relief(1)==0,"Pokonany nie dostaje pomocy");
        var duel=Duel(Perk.Banner);
        for(int i=0;i<2000;i++) duel.economies[1].PayIncome();
        for(int i=0;i<70;i++) { duel.ClearUnits(); duel.Step(1); }
        Require(duel,duel.Relief(0)==0,"Pomoc tylko w Last Stand");
    }

    static void CheckLevy()
    {
        var b=new Battle(four:true);
        b.Choose(0,Perk.Banner);
        b.autoWaves=false;
        void Raze(int line)
        {
            b.ClearUnits();
            int slot=b.Slot(0,line);
            b.gateHp[slot]=1;
            var u=new Fighter {team=2,kind=0,id=700+line,stats=new UnitStats {label="Cios",maxHp=100,damage=100,range=1,attackInterval=1,detection=1},
                hp=100,lane=1,dest=0,entry=line,x=Battle.GX(0,line),z=Battle.GZ(0,line)};
            b.units.Add(u);
            for(int i=0;i<30 && b.gateHp[slot]>0;i++) b.Step(Dt);
            Require(b,b.gateHp[slot]==0,"Zburzone koszary");
        }
        int wave=b.Footmen(0)+2;
        Raze(1);
        Require(b,b.units.FindAll(u=>u.team==0).Count==wave*Battle.LevyWaves && b.units.TrueForAll(u=>u.team!=0 || u.lane==1) &&
            b.elapsed-b.LevyTime<.1f,"Dwie fale ruszenia na linii bez koszar");
        Raze(1);
        Require(b,!b.units.Exists(u=>u.team==0),"Ruszenie raz na linię");
        Raze(2);
        Require(b,b.units.FindAll(u=>u.team==0 && u.lane==2).Count==wave*Battle.LevyWaves,"Ruszenie na drugiej linii");
        b.Reset();
        b.Choose(0,Perk.Banner);
        Require(b,b.LevyTime<0,"Reset ruszenia");
        Raze(1);
        Require(b,b.units.FindAll(u=>u.team==0).Count==wave*Battle.LevyWaves,"Ruszenie w nowym meczu");
    }

    static void CheckTowers()
    {
        var b=new Battle(four:true);
        b.Choose(0,Perk.Banner);
        b.autoWaves=false;
        b.ClearUnits();
        var close=new System.Collections.Generic.List<Fighter>();
        for(int i=0;i<5;i++)
        {
            var u=new Fighter {id=900+i,team=2,kind=0,stats=b.stats[0],hp=150,dest=0,entry=1,
                x=Battle.X(0)+(i==4?14:7+.3f*i),z=Battle.Z(0)};
            b.units.Add(u);
            close.Add(u);
        }
        b.Step(1);
        Require(b,b.shots.FindAll(s=>s.team==0 && s.damage==55).Count==3 && !b.shots.Exists(s=>s.target==close[4]),
            "Trzy cele wieży w zasięgu");
        int gold=b.economies[0].Gold;
        b.ClearUnits();
        b.units.Add(new Fighter {team=2,kind=0,stats=b.stats[0],hp=0,attacker=0,x=Battle.X(0)+5,z=Battle.Z(0)});
        b.units.Add(new Fighter {team=2,kind=0,stats=b.stats[0],hp=0,attacker=0});
        b.Step(Dt);
        Require(b,b.economies[0].Gold==gold+3,"Podwójna nagroda przy własnej bazie");
        Require(b,new Battle().hp[0]==1200 && new Battle().interval==6,"Swobodne testy bez zmian");
    }

    static void CheckGriffins()
    {
        var b=new Battle(four:true);
        b.Choose(0,Perk.Banner);
        while(b.economies[0].Gold<950) b.economies[0].PayIncome();
        for(int i=0;i<3;i++) b.Buy(0,Upgrade.Barracks,0);
        Require(b,b.economies[0].Level(0)==4 && b.economies[0].Cost(Upgrade.Barracks,0)==0,"Koszary IV");
        b.ClearUnits();
        b.Step(10);
        Require(b,b.units.FindAll(u=>u.team==0 && u.kind==Battle.Griffin).Count==1 &&
            b.units.FindAll(u=>u.team==0 && u.lane==0).Count==8,"Gryf w fali z lewej");

        b=new Battle(opponent:Opening.Army) { autoWaves=false };
        b.ClearUnits();
        System.Array.Clear(b.counts,0,b.counts.Length);
        var griffin=Add(b,0,Battle.Griffin,0);
        var foot=Add(b,1,0,1);
        b.Step(Dt);
        Require(b,griffin.targetId==foot.id && foot.targetId<=0,"Piechur nie dosięga gryfa");
        foreach(int kind in new[]{1,3,Battle.Griffin})
        {
            b.ClearUnits();
            griffin=Add(b,0,Battle.Griffin,0);
            var u=Add(b,1,kind,1);
            b.Step(Dt);
            Require(b,u.targetId==griffin.id,"Strzelcy, magowie i gryfy trafiają gryfa");
        }
    }

    static void CheckLastStandFinish()
    {
        var b=new Battle(four:true);
        b.Choose(0,Perk.Banner);
        b.autoWaves=false;
        b.ClearUnits();
        for(int t=1;t<=3;t++)
        {
            b.hp[t]=1;
            b.gateHp[b.Slot(t,3-t)]=0;
            b.units.Add(new Fighter {team=0,kind=0,id=100+t,stats=b.stats[0],
                lane=t-1,dest=t,entry=3-t,x=Battle.X(t),z=Battle.Z(t)});
            b.Step(Dt);
            Require(b,b.hp[t]==0 && b.Ended==(t==3),"Koniec dopiero po trzecim zamku");
            Require(b,b.economies[0].Gold==150+Battle.CastleSalvage*t && b.economies[0].Loot==Battle.CastleSalvage,"Nagroda za zamek");
        }
        float end=b.elapsed;
        b.Step(10);
        Require(b,b.elapsed==end && b.hp[0]>0 && !b.Cast(0,0,Spell.Rally),"Zatrzymanie po wygranej");
        b.Reset();
        b.hp[0]=1;
        b.gateHp[0]=0;
        b.units.Add(new Fighter {team=1,kind=0,id=999,stats=b.stats[0],
            dest=0,entry=0,x=Battle.X(0),z=Battle.Z(0)});
        b.Step(Dt);
        Require(b,b.Ended && b.hp[0]==0,"Porażka po upadku własnej bazy");
    }

    static void CheckMagic()
    {
        var b=new Battle(four:true);
        Require(b,b.Choosing && b.Choose(0,Perk.Camps) && !b.Choose(0,Perk.Banner) &&
            !b.Choosing && b.magic[1].Choice==Perk.Camps,"Jeden perk na stronę");
        var m=b.magic[0];
        Require(b,!b.Cast(0,1,Spell.Heal) && m.Mana==60,"Leczenie bez rannych");
        var f=b.units.Find(u=>u.team==0 && u.lane==1);
        var other=b.units.Find(u=>u.team==0 && u.lane==2);
        f.hp-=10; other.hp-=20;
        Require(b,b.Cast(0,1,Spell.Heal) && f.hp==f.stats.maxHp && other.hp==other.stats.maxHp-20 &&
            m.Mana==10 && !b.Cast(0,2,Spell.Heal) && !b.Cast(0,0,Spell.Rally),"Leczenie jednej linii");
        b.Step(0);
        Require(b,m.Mana==10 && b.SpellWait(0,Spell.Heal)==15,"Pauza many");
        b.ClearUnits();
        b.autoWaves=false;
        b.Step(10);
        Require(b,m.Mana==30 && b.SpellWait(0,Spell.Heal)==5,"Regeneracja");
        b.Step(5);
        Require(b,m.Mana==40 && b.SpellWait(0,Spell.Heal)==0 && !b.Cast(0,0,Spell.Rally),"Brak celów okrzyku");
        b.Summon(0,1);
        var h=b.heroes[0].Body;
        Require(b,b.Cast(0,1,Spell.Rally) && h.Damage==h.stats.damage+5 && m.Mana==0,"Okrzyk bohatera");
        b.Spawn(0);
        Require(b,b.units.TrueForAll(u=>u==h || u.buff==0),"Okrzyk nie przechodzi na nową falę");
        b.Step(8);
        Require(b,h.buff==0 && h.Damage==h.stats.damage && m.Mana==16,"Wygaśnięcie okrzyku");
        b.Reset();
        Require(b,b.Choosing && b.magic[0].Mana==60 && b.SpellWait(0,Spell.Rally)==0 &&
            b.Choose(0,Perk.Banner),"Reset i nowy wybór perka");

        b=new Battle(opponent:Opening.Army);
        b.Choose(0,Perk.Banner);
        b.ClearUnits();
        b.autoWaves=false;
        System.Array.Clear(b.counts,0,b.counts.Length);
        var heavy=Add(b,0,2,-4);
        heavy.hp=heavy.stats.maxHp/2;
        Require(b,heavy.Armor==heavy.stats.armor+2,"Hart");
        heavy.hp++;
        Require(b,heavy.Armor==heavy.stats.armor,"Próg hartu");
        var mage=Add(b,0,3,-3);
        Add(b,1,0,0);
        b.Step(Dt);
        Require(b,mage.mana==0 && b.shots.Exists(s=>s.empowered && s.damage==mage.Damage+15) &&
            b.magic[0].Mana==60,"Własna mana maga");
        b.units.RemoveAll(u=>u.team==1);
        // Hold the mage outside the enemy tower range.
        for(int i=0;i<21;i++) { mage.x=-3; b.Step(1); }
        Require(b,mage.mana==30 && b.magic[0].Mana==100,"Limity many");
        b=new Battle(opponent:Opening.Research);
        foreach(var u in b.units) if(u.team==1) u.hp-=35;
        b.Step(1);
        Require(b,b.magic[1].Casts==1 && b.magic[1].LastSpell==Spell.Heal &&
            b.magic[1].Mana==12,"AI płaci za leczenie");
    }

    static void CheckHeroes()
    {
        var b=new Battle(four:true);
        var h=b.heroes[0];
        Require(b,b.Summon(0,2) && !b.Summon(0,0) && b.economies[0].Gold==30 &&
            h.Body.lane==2 && h.Body.dest==3,"Przywołanie na prawej linii");
        var hero=h.Body;
        b.autoWaves=false;
        b.units.RemoveAll(u=>u!=hero);
        for(int i=0;i<22;i++)
            b.units.Add(new Fighter { team=3, hp=0, stats=b.stats[0],attacker=0,
                x=hero.x+(i<21?2:15),z=hero.z });
        b.Step(Dt);
        Require(b,h.Level==2 && h.Xp==1 && hero.Damage==37 && hero.hp==405 &&
            b.stats[1].damage==12 && b.heroes[1].Level==1,"XP lokalne i niezależne statystyki");
        hero.hp=0;
        hero.attacker=3;
        b.Step(Dt);
        b.Step(14);
        Require(b,h.Body==null && b.ReturnIn(0)==1 && !b.Summon(0,1),"Czas powrotu");
        int gold=b.economies[0].Gold;
        b.Step(0);
        Require(b,b.ReturnIn(0)==1 && b.economies[0].Gold==gold,"Pauza bohatera");
        b.Step(1);
        gold=b.economies[0].Gold;
        Require(b,b.Summon(0,1) && h.Body!=hero && h.Body.viaCenter && h.Level==2 &&
            h.Xp==1 && h.Body.hp==405 && b.economies[0].Gold==gold-60,"Powrót na inną linię");
        for(int i=0;i<500;i++) h.Gain();
        Require(b,h.Level==Hero.MaxLevel && h.Xp==0,"Limit poziomów");
        b.Reset();
        Require(b,b.heroes[0].Level==1 && !b.heroes[0].Recruited && b.heroes[0].Body==null,
            "Brak postępu między meczami");
        b=new Battle(opponent:Opening.Army);
        b.autoWaves=false;
        b.ClearUnits();
        b.Summon(0,0);
        hero=b.heroes[0].Body;
        b.units.Add(new Fighter {team=1,id=40,kind=0,stats=b.stats[0],x=-10});
        b.units.Add(new Fighter {team=1,id=41,kind=3,stats=b.stats[3],x=-8});
        b.Step(Dt);
        Require(b,hero.targetId==41,"Priorytet maga w zasięgu");
        b.ClearUnits();
        b.Step(60);
        Require(b,b.heroes[1].Recruited,"Bohater przeciwnika");
    }

    // The easier level: the same purchases as the original computer, only with a rest after each of them.
    static void CheckLevels()
    {
        var hard=new Battle(four:true);
        var b=new Battle(four:true,level:Level.Medium);
        Require(b,hard.level==Level.Advanced && b.level==Level.Medium,"Domyślny poziom zaawansowany");
        for(int t=1;t<4;t++)
            Require(b,b.economies[t].Gold==hard.economies[t].Gold && b.commanders[t].Goal==hard.commanders[t].Goal,"To samo otwarcie na obu poziomach");
        foreach(var m in new[]{ hard,b })
        {
            m.ClearUnits();
            for(int i=0;i<200;i++) m.economies[1].PayIncome();
        }
        int gold=b.economies[1].Gold;
        Require(b,gold==hard.economies[1].Gold,"Ten sam dochód na obu poziomach");
        hard.commanders[1].Decide(hard);
        b.commanders[1].Decide(b);
        Require(b,hard.economies[1].Gold<gold && b.economies[1].Gold==gold,"Średni rywal odpoczywa po zakupie");
        b.autoWaves=false;
        b.Step(Commander.Pause-1);
        Require(b,b.commanders[1].LastTime==0,"Przerwa trwa do końca");
        b.Step(1);
        Require(b,b.commanders[1].LastTime==Commander.Pause,"Po przerwie średni rywal kupuje");
        b.Step(1);
        Require(b,b.commanders[1].LastTime==Commander.Pause,"Kolejna przerwa po kolejnym zakupie");
        b.Reset();
        Require(b,b.level==Level.Medium && b.commanders[1].LastTime==0,"Poziom zostaje po restarcie");
        var duel=new Battle(opponent:Opening.Army,level:Level.Medium);
        gold=duel.economies[1].Gold;
        for(int i=0;i<200;i++) duel.economies[1].PayIncome();
        int rich=duel.economies[1].Gold;
        duel.commanders[1].Decide(duel);
        Require(duel,rich>gold && duel.economies[1].Gold==rich,"Poziom działa w pojedynku");
    }

    static void CheckCommanders()
    {
        var b=new Battle(four:true);
        var e=b.economies[1];
        Require(b,e.Market==1 && b.economies[2].Level(2)==2 && b.economies[3].Tech(Upgrade.Melee)==1,
            "Trzy otwarcia AI");
        b.ClearUnits();
        var c=b.commanders[1];
        for(int i=0;i<20;i++) e.PayIncome();
        b.gateHp[b.Slot(1,2)]=640;
        b.gateHp[b.Slot(1,0)]=780;
        // A single scout on the left and a larger force on the right.
        for(int i=0;i<5;i++)
        {
            var f=new Fighter { id=500+i, team=0, dest=1, entry=i==0?0:2, kind=0,
                hp=b.stats[0].maxHp, stats=b.stats[0],x=Battle.X(1)+(i==0?0:9),z=Battle.Z(1)-4 };
            b.units.Add(f);
        }
        c.Decide(b);
        Require(b,c.Focus==2 && b.gateHp[b.Slot(1,2)]==1040 && e.Gold==130,
            "Naprawa bardziej zagrożonej linii");
        b.Step(1);
        Require(b,b.units.FindAll(f=>f.team==1 && f.lane==2).Count==4 && e.Gold==62 &&
            b.Cooldown(1,Aid.Guards)==18,"Posiłki na właściwym froncie");
        b.Step(0);
        Require(b,e.Gold==62 && c.LastTime==1,"Pauza AI");
        b.hp[1]=0;
        b.Step(2);
        Require(b,e.Gold==62 && c.LastTime==1,"Eliminacja zatrzymuje wydatki i dochód");
        b.Reset();
        Require(b,b.commanders[1]!=c && e.Gold==30 && b.commanders[1].LastTime==0,"Restart AI");

        // A distant wave triggers saving. After it vanishes the same funds can be invested.
        b.ClearUnits();
        for(int i=0;i<18;i++) e.PayIncome();
        for(int i=0;i<4;i++) b.units.Add(new Fighter {team=0,dest=1,entry=2,x=Battle.X(1)+16,
            z=Battle.Z(1),kind=0,hp=b.stats[0].maxHp,stats=b.stats[0]});
        c=b.commanders[1];
        c.Decide(b);
        Require(b,c.Reserve==75 && e.Gold==156 && c.Focus==2,"Rezerwa na obronę");
        b.ClearUnits();
        c.Decide(b);
        Require(b,c.Reserve==0 && e.Level(2)==2 && e.Gold==6 && c.Focus==2,
            "Po ustaniu zagrożenia ciężka piechota na boczną linię");
        for(int i=0;i<12;i++) e.PayIncome();
        b.camps[0].Update(b);
        c.Decide(b);
        Require(b,e.Gold==90 && e.Level(0)==1,"Bez darmowych koszar");
        b.units.Add(new Fighter { team=1,kind=2,x=b.camps[0].x,z=b.camps[0].z });
        for(int i=0;i<Camp.CaptureTicks;i++) b.camps[0].Update(b);
        c.Decide(b);
        Require(b,e.Gold==90 && c.Focus==0,"Wojenne Obozy zachęcają do drugiego obozu");
        b.units[0].x=b.camps[1].x;
        b.units[0].z=b.camps[1].z;
        for(int i=0;i<Camp.CaptureTicks;i++) b.camps[1].Update(b);
        c.Decide(b);
        Require(b,e.Gold==90 && c.Focus==-1 && c.Goal=="Targ","Po przejęciu dwóch obozów wraca rozwój dochodu");
    }

    static void CheckFronts()
    {
        var b=new Battle(four:true);
        Require(b,b.units.Count==60 && b.economies.Length==4,"Cztery armie");
        for(int t=0;t<4;t++)
            for(int l=0;l<3;l++)
                Require(b,b.units.FindAll(u=>u.team==t && u.lane==l && u.dest==(t+l+1)%4).Count==(t==1?6:t==3?4:5),
                    "Trzy niezależne linie");
        Require(b,b.Buy(0,Upgrade.Barracks,2) && b.economies[0].Gold==0,"Koszary prawe");
        b.Step(10);
        Require(b,b.units.FindAll(u=>u.team==0 && u.kind==2).Count==1 &&
            b.units.Exists(u=>u.team==0 && u.lane==2 && u.kind==2),"Lokalne wzmocnienie");
        b.Reset();
        Require(b,b.Buy(0,Upgrade.Melee) && b.units.TrueForAll(u=>u.team!=0 || u.bonus==(u.kind==0?2:0)),
            "Technologia na trzech liniach");
        var mid=b.units.Find(u=>u.team==0 && u.lane==1);
        var left=b.units.Find(u=>u.team==0 && u.lane==0);
        Require(b,b.Route(mid,out float x,out float z,out _) && x==0 && z==0,"Marsz przez centrum");
        mid.x=mid.z=0;
        Require(b,!b.Route(mid,out x,out z,out bool gate) && gate && x>0 && z>0 && mid.dest==2,
            "Wyjście z centrum");
        b.hp[1]=0;
        b.Step(Dt);
        Require(b,!b.Ended && !b.units.Exists(u=>u.team==1) && b.gateHp[b.Slot(1,2)]==0,
            "Eliminacja jednego rywala");
        left.x=Battle.X(1); left.z=Battle.Z(1);
        b.Route(left,out x,out z,out _);
        Require(b,left.dest==2 && left.entry==2,"Przejście przez ruiny sąsiada");
        b.hp[2]=0;
        mid.x=Battle.X(2); mid.z=Battle.Z(2);
        b.Route(mid,out x,out z,out _);
        Require(b,mid.dest==3 && !b.Ended,"Obejście zniszczonego celu środkowego");
        b.hp[3]=0;
        Require(b,b.Ended,"Ostatnia baza");
        b.Reset();
        b.gateHp[b.Slot(0,1)]=0;
        b.Step(10);
        Require(b,b.SecondsLeft(0)==10 && b.UntilWave==7 && b.Support(0,Aid.Guards,1),
            "Licznik ruin i posiłki na wybranej linii");
    }

    static void CheckDefense()
    {
        var b = new Battle(opponent:Opening.Army);
        var e = b.economies[0];
        Require(b,!b.Support(0,Aid.Castle) && e.Gold==150,"Niepotrzebna naprawa");
        b.hp[0]=2700;
        Require(b,b.Support(0,Aid.Castle) && b.hp[0]==2800 && e.Gold==110,"Limit naprawy");
        b.hp[0]=1900;
        Require(b,!b.Support(0,Aid.Castle) && b.Support(0,Aid.Guards) && b.units.Count==13 &&
            b.Cooldown(0,Aid.Guards)==18 && e.Gold==35,"Posiłki i blokada");
        b.ClearUnits();
        b.Step(12);
        Require(b,b.Cooldown(0,Aid.Guards)==6 && b.Support(0,Aid.Castle) && b.hp[0]==2300,"Czas naprawy");
        b.Reset();
        b.ClearUnits();
        b.gateHp[0]=300;
        Require(b,b.Support(0,Aid.Barracks) && b.gateHp[0]==700,"Naprawa koszar");
        b.Step(8);
        b.gateHp[0]=1;
        b.Spawn(1);
        var enemy = b.units[0];
        enemy.x = -10;
        enemy.z=Battle.GateZ;
        int gold=b.economies[1].Gold;
        b.Step(Dt);
        Require(b,b.gateHp[0]==0 && b.hp[0]==2800 && b.economies[1].Gold==gold+Battle.Salvage &&
            !b.Support(0,Aid.Barracks) && b.Threat(0),"Utrata koszar");
        b.ClearUnits();
        b.Step(2);
        Require(b,b.Wave==1 && b.units.Count==6 && b.SecondsLeft(0)>6.9f,"Rozdzielenie fal");
        b.ClearUnits();
        b.Step(7);
        Require(b,b.Wave==2 && b.units.Count==5 && e.Gold>=120 && !b.Buy(0,Upgrade.Barracks),
            "Fala z ruin i blokada ulepszenia");
        b.Reset();
        Require(b,b.gateHp[0]==Battle.BarracksBase && b.Cooldown(0,Aid.Guards)==0 && b.UntilWave==10,
            "Restart obrony");
        var defender=b.units[0];
        var intruder=b.units[5];
        intruder.x=-7.2f;
        b.Step(Dt);
        Require(b,defender.targetId==intruder.id && defender.state=="Obrona","Obrona automatyczna");
    }

    static void CheckEconomy()
    {
        var b = new Battle(opponent: Opening.Army);
        var e = b.economies[0];
        Require(b, b.units.Count==10 && b.economies[1].Gold==0 && e.Gold==150, "Start meczu");
        Require(b, b.Buy(0,Upgrade.Market) && !b.Buy(0,Upgrade.Market) && e.Gold==30, "Cena targu");
        b.ClearUnits();
        b.Step(0);
        Require(b, e.Gold==30, "Dochód podczas pauzy");
        b.Step(10);
        Require(b, e.Gold==100 && b.Wave==2 && b.units.Count==11, "Wypłata i fala");
        b.ClearUnits();
        b.Step(5);
        Require(b, !b.Buy(0,Upgrade.Barracks) && e.Gold==135, "Za mało złota");
        b.Reset();
        Require(b, e.Market==0 && b.Buy(0,Upgrade.Barracks) && b.units.Count==10, "Restart i koszary");
        b.Step(10);
        Require(b,b.units.Exists(u=>u.kind==2 && u.team==0), "Ciężki piechur");
        b.Reset();
        var f=b.units[0];
        Require(b,b.Buy(0,Upgrade.Melee) && f.Damage==f.stats.damage+2, "Premia ataku");
        b.ClearUnits();
        b.Step(12);
        Require(b,!b.Buy(0,Upgrade.Melee) && e.Gold==110 && b.Buy(0,Upgrade.Armor), "Droższy drugi poziom");
        b.ClearUnits();
        b.Step(8);
        Require(b,b.units.Exists(u=>u.team==0), "Fala po badaniach");
        foreach(var u in b.units)
            if(u.team==0) Require(b,u.armorBonus==1 && u.bonus==(u.kind==0?2:0), "Premie technologii");
        b.Reset();
        b.units[0].hp=0;
        b.units[1].kind=3;
        b.units[1].hp=0;
        b.Step(Dt);
        Require(b,b.economies[1].Gold==3 && b.units[0].armorBonus==0 && e.Gold==150, "Nagrody");
    }

    static void CheckImmortalBases()
    {
        var b = Empty();
        b.immortal = true;
        var a = Add(b, 0, 0, 11.9f);
        var d = Add(b, 1, 0, 12.3f);
        d.hp = 1;
        b.selected = d;
        int hp = b.hp[1];
        for (int i=0;i<90;i++) b.Step(Dt);
        Require(b, b.kills[0]==1 && b.selected==null && b.units.Count==1 &&
            b.hp[1]==hp && b.dealt[0]>1, "Niezniszczalność powinna chronić tylko bazy");
        Require(b, a.stats.damageType.Resolve(15,a.stats.armorType,0)==15,
            "Średnie obrażenia przy zerowym pancerzu mają zachować wartość bazową");
    }

    static Battle Empty()
    {
        var b = new Battle { autoWaves = false, collision = 0 };
        b.ClearUnits();
        System.Array.Clear(b.counts, 0, b.counts.Length);
        Require(b, b.units.Count == 0, "ClearUnits pozostawiło jednostki");
        return b;
    }

    static Fighter Add(Battle b, int team, int kind, float x, float z = 0)
    {
        int before = b.units.Count;
        b.counts[team, kind] = 1;
        b.Spawn(team);
        b.counts[team, kind] = 0;
        Require(b, b.units.Count == before + 1, "Niepoprawna liczebność dodatkowej fali: "+(b.units.Count-before)+", ostatni typ "+(b.units.Count>before?b.units[b.units.Count-1].kind:-1)+", HP "+b.hp[0]+"/"+b.hp[1]);
        var u = b.units[before];
        Require(b, u.team == team && u.kind == kind && u.hp == u.stats.maxHp,
            "Niepoprawna drużyna, typ lub zdrowie nowej jednostki");
        u.x = x;
        u.z = z;
        return u;
    }

    static void CheckWavesAndReset()
    {
        var b = Empty();
        int left = b.hp[0], right = b.hp[1];
        b.interval = 3;
        b.collision = 2;
        b.immortal = true;
        b.bonus[1] = 7;
        b.counts[0, 0] = 2;
        b.counts[1, 1] = 1;
        b.Spawn(0);
        b.Spawn(1);
        for (int i = 0; i < 120; i++) b.Step(Dt);
        Require(b, b.units.Count == 3 && b.elapsed > 0, "Fale przy wyłączonym automacie");
        b.selected = b.units[0];
        b.hp[0] = b.hp[1] = 1;
        b.kills[0] = b.kills[1] = 2;
        b.dealt[0] = b.dealt[1] = 10;
        b.Reset();
        Require(b, b.elapsed == 0 && b.hp[0] == left && b.hp[1] == right &&
            b.selected == null && b.shots.Count == 0 && b.impacts.Count == 0,
            "Reset nie przywrócił stanu początkowego");
        for (int t = 0; t < 2; t++)
            Require(b, b.kills[t] == 0 && b.dealt[t] == 0, "Reset pozostawił wyniki walki");
        Require(b, !b.autoWaves && b.immortal && b.interval == 3 && b.collision == 2 &&
            b.bonus[1] == 7 && b.counts[0, 0] == 2 && b.counts[1, 1] == 1,
            "Reset zmienił ustawienia");
        b.ClearUnits();
        b.autoWaves = true;
        for (int i = 0; i < 120 && b.units.Count == 0; i++) b.Step(Dt);
        Require(b, b.units.Count == 3 &&
            b.units.FindAll(u => u.team == 0 && u.kind == 0).Count == 2 &&
            b.units.FindAll(u => u.team == 1 && u.kind == 1).Count == 1,
            "Niepoprawny skład automatycznych fal");
    }

    static void CheckCollisions()
    {
        float previous = 0;
        for (int mode = 0; mode <= 2; mode++)
        {
            var b = Empty();
            b.collision = mode;
            var a = Add(b, 0, 0, 0);
            var other = Add(b, 0, 0, 0.1f);
            b.Step(Dt);
            float gap = System.Math.Abs(a.x - other.x);
            Require(b, mode == 0 ? System.Math.Abs(gap - 0.1f) < 0.001f : gap > previous,
                "Nieprawidłowe rozsuwanie jednostek");
            previous = gap;
        }
    }

    static void CheckBuff()
    {
        var b = Empty();
        var u = Add(b, 0, 0, 0);
        int basic = u.Damage;
        b.bonus[0] = 4;
        b.Step(Dt);
        Require(b, u.bonus == 4 && u.Damage == basic + 4, "Brak aktualizacji bonusu");
        u.buff = 0.5f;
        b.Step(Dt);
        Require(b, u.Damage == basic + 9, "Brak czasowej premii +5");
        for (int i = 0; i < 30; i++) b.Step(Dt);
        Require(b, u.buff <= 0 && u.Damage == basic + 4, "Błąd wygaśnięcia premii");
    }

    static void CheckProjectile(int kind)
    {
        // Nieruchome cele i długa przerwa między strzałami izolują pierwsze trafienie.
        var b = Empty();
        b.stats[0].moveSpeed = 0;
        var weapon = b.stats[kind];
        weapon.range = 5;
        weapon.detection = 6;
        weapon.projectileSpeed = 4;
        weapon.attackInterval = 5;
        if (kind == 3) weapon.splash = 1.5f;
        Add(b, 0, kind, -4);
        var target = Add(b, 1, 0, 0);
        var near = Add(b, 1, 0, 0.5f);
        var far = Add(b, 1, 0, 3);
        int hp = target.hp;
        bool flying = false;
        for (int i = 0; i < 240 && target.hp == hp; i++)
        {
            b.Step(Dt);
            foreach (var shot in b.shots)
            {
                if (shot.team != 0 || shot.kind != kind) continue;
                Require(b, shot.progress >= 0 && shot.progress <= 1, "Błędny postęp lotu");
                if (shot.progress > 0 && shot.progress < 1 && target.hp == hp) flying = true;
            }
        }
        Require(b, flying && target.hp < hp && b.dealt[0] > 0,
            "Brak lotu lub trafienia pocisku typu " + kind);
        Require(b, far.hp == hp && (kind == 3 ? near.hp < hp : near.hp == hp),
            "Nieprawidłowy obszar obrażeń typu " + kind);
        b.ClearUnits();
        Require(b, b.shots.Count == 0 && b.impacts.Count == 0, "Pozostały efekty po ClearUnits");
    }

    static void CheckRepeatability()
    {
        var a = new Battle();
        var b = new Battle();
        var ids = new System.Collections.Generic.HashSet<int>();
        for (int i = 0; i < 900; i++)
        {
            a.Step(Dt);
            b.Step(Dt);
            Require(a, a.units.Count == b.units.Count && a.shots.Count == b.shots.Count &&
                a.impacts.Count == b.impacts.Count, "Rozbieżna liczba jednostek lub efektów");
            for (int t = 0; t < 2; t++)
                Require(a, a.hp[t] == b.hp[t] && a.kills[t] == b.kills[t] &&
                    a.dealt[t] == b.dealt[t], "Rozbieżne wyniki walki");
            ids.Clear();
            for (int j = 0; j < a.units.Count; j++)
            {
                var u = a.units[j];
                var v = b.units[j];
                Require(a, ids.Add(u.id) && u.hp > 0 && u.hp <= u.stats.maxHp &&
                    System.Math.Abs(u.z) < 3 && !float.IsInfinity(u.x) &&
                    u.hit >= 0 && u.hit <= 1 && u.attack >= 0 && u.attack <= 1,
                    "Nieprawidłowy stan jednostki");
                Require(a, u.team == v.team && u.kind == v.kind && u.hp == v.hp &&
                    u.x == v.x && u.z == v.z && u.attack == v.attack,
                    "Rozbieżny przebieg dwóch identycznych bitew");
            }
        }
        Require(a, a.dealt[0] > 0 && a.dealt[1] > 0 && a.kills[0] + a.kills[1] > 0,
            "Brak wymiany obrażeń lub eliminacji w bitwie domyślnej");
    }

    static void CheckBase(int team)
    {
        var b = Empty();
        int enemy = 1 - team;
        int own = b.hp[team];
        b.hp[enemy] = 1;
        Add(b, team, 0, team == 0 ? 12 : -12);
        for (int i = 0; i < 300 && b.hp[enemy] > 0; i++) b.Step(Dt);
        Require(b, b.hp[enemy] <= 0 && b.hp[team] == own,
            "Nieudany atak na pustą bazę drużyny " + enemy);
        float end = b.elapsed;
        b.Step(Dt);
        Require(b, b.elapsed == end, "Symulacja trwa po zniszczeniu bazy");
    }

    static void Require(Battle b, bool ok, string message)
    {
        if (!ok)
            throw new System.InvalidOperationException(message + " (kolizje " + b.collision +
                ", czas " + b.elapsed + " s)");
    }
}
