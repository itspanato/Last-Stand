using System;

// Testy bitwy szkoleniowej. Uruchamia je BattleChecks razem z resztą.
public static class LessonChecks
{
    static void Need(bool ok,string what) { if(!ok) throw new InvalidOperationException("Samouczek: "+what); }

    // Gracz robi tylko to, o co prosi samouczek, i nic więcej. Zwraca rozegraną bitwę.
    public static Battle Play(int slot,bool idle=false)
    {
        var b=Lesson.Start(UnitStats.Defaults());
        Need(b.Choose(0,Races.Pick(Race.Humans,(Perk)slot)),"wybór perku");
        if(!idle) Need(b.Buy(0,Upgrade.Market) && b.Buy(0,Upgrade.Barracks,b.lane),"złota starcza na Targ i koszary");
        for(int t=0;t<900 && !b.Ended;t++)
        {
            b.Step(1);
            if(idle) continue;
            if(t==20) { b.Lend(0,40); Need(b.Cast(0,b.lane,Spell.Rally),"okrzyk po 20 s"); }
            if(t==45) { b.Lend(120,0); Need(b.Summon(0,b.lane),"bohater"); }
            if(t==80)
            {
                b.Raid(b.lane,Lesson.Raiders);
                Need(b.WardTargets(0)>=Lesson.Raiders && b.Ward(0),"zaklęcie zamku ma cele");
            }
            if(b.CanChooseSecond(0)) b.ChooseSecond(0,Races.Pick(Race.Humans,(Perk)(slot==4 ? 6 : slot%6+1)));
        }
        return b;
    }

    public static void Run()
    {
        foreach(int slot in new[]{ 1,2,3,4,6 })
        {
            var b=Play(slot);
            Need(b.Ended && b.hp[0]>0,"uczeń wygrywa z perkiem "+slot);
            Need(b.elapsed>110 && b.elapsed<270,"długość bitwy "+b.elapsed);
            Need(b.magic[0].Second!=Perk.None,"drugi perk przychodzi przed końcem");
            Need(b.economies[1].Market==0 && b.economies[1].Barracks==1 && b.heroes[1].Body==null && b.magic[1].Casts==0,"spokojny wróg niczego nie kupuje");
        }
        // Kto tylko patrzy, ma czas na naukę.
        var still=Play(1,true);
        Need(still.hp[0]>0 || still.elapsed>300,"bezczynny gracz nie przegrywa od razu");
        Need(still.elapsed>=Battle.LessonHold || still.hp[1]>0,"zamek wroga czeka na koniec lekcji");
        // Spokojny wróg istnieje tylko w samouczku.
        Need(!Campaign.Field(Race.Humans,new Campaign.Save(),Campaign.Missions[0]).calm,"kampania ma zwykłych wrogów");
    }
}
