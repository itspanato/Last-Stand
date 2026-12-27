using System;

// What a race may buy: which technologies, how many levels, for how much. Rules and panels read
// only this table, so a race with many cheap upgrades needs no changes elsewhere.
public sealed class RaceTree
{
    public struct Tech
    {
        public Upgrade item;
        public int[] costs;
        // Levels available without a perk. The remaining costs belong to the perk of the branch.
        public int limit;
    }

    // Shown and studied in this order. The market and barracks are common to all races.
    public Tech[] techs;
    public int skillCost=700;
    // Both abilities of a unit kind can be learned, not just one of two.
    public bool bothSkills;
    // Branches lifted by the perks, in the order of Races.Slot. Market means none.
    public Upgrade[] branches;

    static readonly int[] big={ 100, 175, 275, 400, 550, 700, 850, 1000 }, guards={ 150, 250, 400, 550, 700 };
    static readonly int[] wild={ 90, 160, 250, 360, 490, 640, 780 }, small={ 90, 150, 220, 300 };
    static Tech Line(Upgrade item,int limit,params int[] costs) => new Tech { item=item,limit=limit,costs=costs };

    // Six expensive lines and one of two abilities.
    static readonly RaceTree classic=new RaceTree {
        techs=new[]{ Line(Upgrade.Melee,6,big), Line(Upgrade.Ranged,6,big), Line(Upgrade.Magic,6,big),
            Line(Upgrade.Armor,6,big), Line(Upgrade.Walls,6,big), Line(Upgrade.Guards,3,guards) },
        branches=new[]{ Upgrade.Melee, Upgrade.Ranged, Upgrade.Magic, Upgrade.Melee, Upgrade.Guards, Upgrade.Market }
    };
    // The mushroom folk: many cheap lines with fewer levels, and cheaper abilities.
    static readonly RaceTree fungi=new RaceTree {
        techs=new[]{ Line(Upgrade.Melee,5,wild), Line(Upgrade.Ranged,5,wild), Line(Upgrade.Magic,5,wild),
            Line(Upgrade.Armor,4,big), Line(Upgrade.Walls,4,wild), Line(Upgrade.Spores,4,small), Line(Upgrade.Sprouts,4,small),
            Line(Upgrade.Mycelium,4,small), Line(Upgrade.Regrowth,4,small), Line(Upgrade.Guards,3,140,230,360,500,650) },
        skillCost=600, branches=classic.branches
    };
    // Eight cheap runes and both abilities. More to buy than one match allows, but every step costs little.
    static readonly int[] rune={ 90, 150, 220, 300, 390, 480 }, deep={ 150, 275, 425 };
    static readonly RaceTree stones=new RaceTree {
        techs=new[]{ Line(Upgrade.Rage,4,rune), Line(Upgrade.Ward,4,rune), Line(Upgrade.Haste,4,rune), Line(Upgrade.Life,4,rune),
            Line(Upgrade.Depth,3,deep), Line(Upgrade.Reach,3,deep), Line(Upgrade.Armor,4,rune), Line(Upgrade.Walls,4,rune), Line(Upgrade.Guards,3,guards) },
        branches=new[]{ Upgrade.Ward, Upgrade.Haste, Upgrade.Life, Upgrade.Rage, Upgrade.Guards, Upgrade.Market },
        skillCost=400, bothSkills=true
    };
    // One attack line for nearly the whole army, so it costs more. The portal takes the place of ranged weapons.
    static readonly RaceTree demons=new RaceTree {
        techs=new[]{ Line(Upgrade.Melee,6,150,260,410,600,825,1050,1275,1500), Line(Upgrade.Portal,5,120,200,300,425,575,700,850), Line(Upgrade.Magic,6,big),
            Line(Upgrade.Armor,6,big), Line(Upgrade.Walls,6,big), Line(Upgrade.Guards,3,guards) },
        branches=new[]{ Upgrade.Portal, Upgrade.Melee, Upgrade.Magic, Upgrade.Market, Upgrade.Walls, Upgrade.Market }
    };
    // The undead: only five lines, but long ones, no armor at all and cheap abilities. The bell is short and dear.
    static readonly RaceTree undead=new RaceTree {
        techs=new[]{ Line(Upgrade.Melee,7,110,190,290,410,550,700,860,1020,1180), Line(Upgrade.Raise,7,110,190,290,410,550,700,860,1020,1180),
            Line(Upgrade.Bell,4,180,320,500,720,950,1200), Line(Upgrade.Walls,6,big), Line(Upgrade.Guards,3,guards) },
        branches=new[]{ Upgrade.Raise, Upgrade.Bell, Upgrade.Raise, Upgrade.Melee, Upgrade.Guards, Upgrade.Market },
        skillCost=450
    };
    // The Godmakers: one line of tools for the whole army and one for the prototype.
    static readonly RaceTree makers=new RaceTree {
        techs=new[]{ Line(Upgrade.Melee,6,130,225,350,510,700,890,1080,1270), Line(Upgrade.Idol,6,130,225,350,510,700,890,1080,1270), Line(Upgrade.Magic,6,big),
            Line(Upgrade.Armor,6,big), Line(Upgrade.Walls,6,big), Line(Upgrade.Guards,3,guards) },
        branches=new[]{ Upgrade.Idol, Upgrade.Idol, Upgrade.Idol, Upgrade.Melee, Upgrade.Walls, Upgrade.Idol }, skillCost=600
    };
    // The Swarm: few levels, so it is complete early and fades later. No reinforcements at all.
    static readonly RaceTree swarm=new RaceTree {
        techs=new[]{ Line(Upgrade.Melee,5,110,190,300,440,600,760,920), Line(Upgrade.Evolve,4,160,300,480,700,920,1150), Line(Upgrade.Slime,4,80,130,190,260,330,400),
            Line(Upgrade.Armor,4,big), Line(Upgrade.Walls,5,big) },
        branches=new[]{ Upgrade.Melee, Upgrade.Melee, Upgrade.Evolve, Upgrade.Walls, Upgrade.Slime, Upgrade.Evolve }, skillCost=450
    };
    // The Net: everyday weapons and one line for the colossi.
    static readonly RaceTree net=new RaceTree {
        techs=new[]{ Line(Upgrade.Melee,6,big), Line(Upgrade.Ranged,6,big), Line(Upgrade.Link,5,120,200,300,425,575,700,850),
            Line(Upgrade.Armor,6,big), Line(Upgrade.Walls,6,big), Line(Upgrade.Guards,3,guards) },
        branches=new[]{ Upgrade.Melee, Upgrade.Ranged, Upgrade.Link, Upgrade.Link, Upgrade.Armor, Upgrade.Link }, skillCost=650
    };
    static readonly RaceTree hunters=new RaceTree {
        techs=new[]{ Line(Upgrade.Melee,6,big), Line(Upgrade.Ranged,6,big), Line(Upgrade.Magic,6,big), Line(Upgrade.Tracks,4,90,150,220,300,380,460),
            Line(Upgrade.Armor,4,big), Line(Upgrade.Walls,6,big), Line(Upgrade.Guards,3,guards) },
        branches=new[]{ Upgrade.Tracks, Upgrade.Ranged, Upgrade.Melee, Upgrade.Walls, Upgrade.Melee, Upgrade.Tracks }, skillCost=600
    };
    // The Bodiless: three dear steps to a full body, and long walls that wait for them.
    static readonly RaceTree bodiless=new RaceTree {
        techs=new[]{ Line(Upgrade.Manifest,3,260,560,950), Line(Upgrade.Melee,6,big), Line(Upgrade.Magic,6,big), Line(Upgrade.Souls,4,100,170,250,350,450,550),
            Line(Upgrade.Walls,7,100,175,275,400,550,700,850,1000,1150), Line(Upgrade.Guards,3,guards) },
        branches=new[]{ Upgrade.Magic, Upgrade.Souls, Upgrade.Souls, Upgrade.Souls, Upgrade.Walls, Upgrade.Melee }, skillCost=600
    };
    static readonly RaceTree paladins=new RaceTree {
        techs=new[]{ Line(Upgrade.Melee,6,big), Line(Upgrade.Ranged,6,big), Line(Upgrade.Magic,6,big), Line(Upgrade.Glare,5,100,175,260,360,470,580,700),
            Line(Upgrade.Armor,6,big), Line(Upgrade.Walls,6,big), Line(Upgrade.Guards,3,guards) },
        branches=new[]{ Upgrade.Glare, Upgrade.Melee, Upgrade.Glare, Upgrade.Melee, Upgrade.Ranged, Upgrade.Melee }, skillCost=650
    };
    // The well and the meditation have two levels each, exactly as in the description of the race.
    static readonly RaceTree moon=new RaceTree {
        techs=new[]{ Line(Upgrade.Melee,6,big), Line(Upgrade.Ranged,6,big), Line(Upgrade.Magic,6,big), Line(Upgrade.Well,2,220,420), Line(Upgrade.Rest,2,200,400),
            Line(Upgrade.Armor,6,big), Line(Upgrade.Walls,6,big), Line(Upgrade.Guards,3,guards) },
        branches=new[]{ Upgrade.Magic, Upgrade.Melee, Upgrade.Ranged, Upgrade.Armor, Upgrade.Magic, Upgrade.Ranged }, skillCost=650
    };
    // In the order of Race.
    static readonly RaceTree[] trees={ classic, fungi, stones, demons, undead, makers, swarm, net, hunters, bodiless, paladins, moon };
    public const int Upgrades=(int)Upgrade.Rest+1;
    public static RaceTree Of(Race race) => trees[(int)race];

    int[] places;
    // Position of the technology in the table, -1 when the race does not know it.
    public int Find(Upgrade item)
    {
        if(places==null)
        {
            // The simulator plays many matches at once, so the table appears only when it is complete.
            var all=new int[Upgrades];
            for(int i=0;i<all.Length;i++) all[i]=-1;
            for(int i=0;i<techs.Length;i++) all[(int)techs[i].item]=i;
            places=all;
        }
        return places[(int)item];
    }
    public bool Has(Upgrade item) => Find(item)>=0;
    public Upgrade Branch(Perk perk) => perk==Perk.None ? Upgrade.Market : branches[(int)Races.Slot(perk)-1];
}
