#if UNITY_EDITOR
using System;
using UnityEngine;

public partial class Battle
{
    // Use real unit profiles, normal purchases and the same spell rules for the fourth commander.
    public static void CheckFullMatches(UnitStats[] profiles)
    {
        Battle b=null;
        foreach(var perk in new[]{ Perk.Camps, Perk.Banner, Perk.Halberds, Perk.Order, Perk.Crossbows, Perk.Priests })
        {
            // Both casts of rivals play three matches.
            bool other=perk<Perk.Halberds;
            if(b==null || b.alternate!=other) b=new Battle(profiles,four:true,alternate:other);
            int start=other?66:60;
            if(!b.Choosing || b.units.Count!=start || b.elapsed!=0 || b.economies[0].Gold!=Economy.StartGold ||
                b.magic[0].Mana!=60 || b.heroes[0].Recruited || b.Owned(0)!=0 ||
                b.PeakUnits!=start || b.selected!=null || b.shots.Count!=0 || !b.Choose(0,perk))
                throw new InvalidOperationException("Niepełny reset meczu");
            var player=new Commander(0,Opening.Army);
            for(int second=0;second<2400 && !b.Ended;second++)
            {
                b.AutoCast(0);
                player.Decide(b);
                b.Step(1);
                for(int t=0;t<4;t++)
                    if(b.economies[t].Gold<0 || b.magic[t].Mana<0 || b.magic[t].Mana>100 ||
                       (b.hp[t]==0 && b.units.Exists(u=>u.team==t)))
                        throw new InvalidOperationException("Nieprawidłowy stan armii po "+second+" s");
            }
            if(!b.Ended || b.Outcome=="" || b.PeakUnits<=60 || b.magic[0].Casts==0 ||
                !b.heroes[0].Recruited || b.captures[0]+b.captures[1]+b.captures[2]+b.captures[3]==0)
                throw new InvalidOperationException("Niepełny przebieg Last Stand: "+perk);
            Debug.Log($"Last Stand check {perk} | {b.Outcome} | {b.elapsed:F1}s | peak {b.PeakUnits}");
            float end=b.elapsed;
            b.Step(10);
            if(end!=b.elapsed) throw new InvalidOperationException("Mecz trwa po zakończeniu");
            b.Reset();
        }
    }
}
#endif
