using System;

[Serializable]
public abstract class ArmorType
{
    public abstract string Label { get; }
    public virtual int Reduce(int raw, int armor) => Math.Max(1, raw - Math.Max(0, armor));
}

[Serializable]
public sealed class MediumArmor : ArmorType
{
    public override string Label => "Średni";
}

[Serializable]
public abstract class DamageType
{
    public abstract string Label { get; }
    public virtual int Resolve(int raw, ArmorType armorType, int armor)
        => raw <= 0 ? 0 : armorType.Reduce(raw, armor);
}

[Serializable]
public sealed class MediumDamage : DamageType
{
    public override string Label => "Średnie";
}

[Serializable]
public class UnitStats
{
    public UnitStats Copy() => (UnitStats)MemberwiseClone();
    // Learned abilities that numbers alone cannot express.
    public enum Trait { None, Shield, Ram, Frost, Twin, Slime, Thorns, Leech, Numb, Shade, Repair, Rivets, Steam, Sermon, Crash, Pierce }
    [NonSerialized] public Trait trait;
    public string label;
    public int maxHp, damage, armor;
    public float moveSpeed, attackInterval, range, detection, projectileSpeed, splash;
    public bool flying;
    // Poison per second, and bark that weakens projectiles.
    public int venom;
    public bool bark;
    // Additional layers and reach of the carried rune.
    [NonSerialized] public int auraExtra;
    [NonSerialized] public float auraReach;
    public bool HitsAir => flying || projectileSpeed > 0;
    [UnityEngine.SerializeReference] public DamageType damageType = new MediumDamage();
    [UnityEngine.SerializeReference] public ArmorType armorType = new MediumArmor();

    // Separate copy for one squad. Each step adds 10% health and damage, rounded half up.
    public UnitStats Strengthened(int steps)
    {
        var s = (UnitStats)MemberwiseClone();
        s.maxHp = (maxHp*(10+steps)+5)/10;
        s.damage = (damage*(10+steps)+5)/10;
        return s;
    }

    // Bonuses of an arena side in percent. A separate copy, so the other side keeps its own numbers.
    public UnitStats Scaled(int health,int attack)
    {
        var s = (UnitStats)MemberwiseClone();
        s.maxHp = Math.Max(1,(maxHp*health+50)/100);
        s.damage = (damage*attack+50)/100;
        return s;
    }

    // Applies the chosen ability of a unit kind. Extra footmen are counted when a wave is sent.
    public UnitStats Trained(int kind,int choice,Race race=Race.Humans)
    {
        var s = (UnitStats)MemberwiseClone();
        bool first = choice==1;
        if(Kin.New(race))
        {
            Kin.Teach(s,Kin.ArtOf(race,kind,choice));
            return s;
        }
        if(race==Race.Fungi)
        {
            switch(kind)
            {
                case 0: s.trait=first ? Trait.Twin : Trait.Slime; break;
                case 1: if(first) s.splash+=.9f; else s.venom+=4; break;
                case 2: s.trait=first ? Trait.Thorns : Trait.Leech; break;
                case 3: if(first) s.splash+=.7f; else s.trait=Trait.Numb; break;
                case Battle.Griffin: if(first) s.splash+=.7f; else s.trait=Trait.Shade; break;
            }
            return s;
        }
        if(race==Race.Demons)
        {
            // The second ability of the imps, one more in every wave, is counted when a wave is sent.
            switch(kind)
            {
                case 0: if(first) s.attackInterval*=.75f; break;
                case 1: if(first) s.splash+=.9f; else s.venom+=5; break;
                case 2: s.trait=first ? Trait.Ram : Trait.Leech; break;
                case 3: if(first) s.splash+=.7f; else s.trait=Trait.Numb; break;
                case Battle.Griffin: if(first) s.splash=1.3f; else s.trait=Trait.Thorns; break;
            }
            return s;
        }
        if(race==Race.Undead)
        {
            // The second ability of the ghouls, one more in every wave, is counted when a wave is sent.
            switch(kind)
            {
                case 0: if(first) s.trait=Trait.Leech; break;
                case 1: if(first) s.trait=Trait.Frost; else { s.range+=1.2f; s.detection+=1.2f; } break;
                case 2: if(first) s.trait=Trait.Slime; else s.maxHp=maxHp*135/100; break;
                case 3: if(first) s.splash+=.7f; else s.trait=Trait.Numb; break;
                case Battle.Griffin: if(first) s.splash=1.3f; else s.trait=Trait.Shield; break;
            }
            return s;
        }
        if(race==Race.Makers)
        {
            // The second ability of the helpers, one more in every wave, is counted when a wave is sent.
            switch(kind)
            {
                case 0: if(first) { s.trait=Trait.Repair; s.maxHp=maxHp*115/100; } break;
                case 1: if(first) s.trait=Trait.Rivets; else s.damage+=5; break;
                case 2: if(first) s.trait=Trait.Steam; else s.maxHp=maxHp*135/100; break;
                case 3: s.trait=first ? Trait.Sermon : Trait.Numb; break;
                case Battle.Griffin: if(first) s.splash+=.6f; else s.trait=Trait.Crash; break;
            }
            return s;
        }
        if(race==Race.Stones)
        {
            // Bit 1 and bit 2: both abilities can work together.
            bool a=(choice&1)!=0, b=(choice&2)!=0;
            switch(kind)
            {
                case 0: if(a) s.maxHp=maxHp*130/100; if(b) s.damage=damage*125/100; break;
                case 1: if(a) s.splash+=.9f; if(b) { s.range+=1.2f; s.detection+=1; } break;
                case 2: if(a) s.auraExtra++; if(b) s.trait=Trait.Ram; break;
                case 3: if(a) { s.auraExtra++; s.auraReach+=1; } if(b) s.trait=Trait.Frost; break;
                case Battle.Griffin: if(a) s.splash=1.2f; if(b) s.maxHp=maxHp*140/100; break;
            }
            return s;
        }
        switch(kind)
        {
            case 0: if(first) s.trait=Trait.Shield; break;
            case 1:
                if(first) s.damage+=5;
                else { s.range+=1.5f; s.detection+=1.5f; }
                break;
            case 2:
                if(first) s.trait=Trait.Ram;
                else s.maxHp=maxHp*135/100;
                break;
            case 3:
                if(first) s.splash+=.7f;
                else s.trait=Trait.Frost;
                break;
            case Battle.Griffin:
                if(first) s.splash=1.3f;
                else s.maxHp=maxHp*140/100;
                break;
        }
        return s;
    }

    public static UnitStats[] Defaults() => Kin.Extend(new[]
    {
        new UnitStats { label="Piechur", maxHp=150, damage=15, moveSpeed=2, attackInterval=.85f, range=1, detection=5 },
        new UnitStats { label="Łucznik", maxHp=75, damage=12, moveSpeed=1.9f, attackInterval=1.1f, range=6, detection=7, projectileSpeed=12 },
        new UnitStats { label="Ciężka piechota", maxHp=350, damage=25, moveSpeed=1.6f, attackInterval=1.4f, range=1.1f, detection=5 },
        new UnitStats { label="Mag", maxHp=60, damage=30, moveSpeed=1.8f, attackInterval=2.2f, range=5, detection=6, projectileSpeed=7, splash=1.6f },
        new UnitStats { label="Jeździec gryfa", maxHp=260, damage=32, moveSpeed=2.6f, attackInterval=1.3f, range=1.4f, detection=6, flying=true },
        // Replaces the footman when the side picks the Royal Guard.
        new UnitStats { label="Włócznik", maxHp=190, damage=21, moveSpeed=1.9f, attackInterval=1.1f, range=1.6f, detection=5 },
        // The Knightly Order, the Crossbowmen and the Priests, in the order of Fighter.Model.
        new UnitStats { label="Rycerz", maxHp=380, damage=36, moveSpeed=2.6f, attackInterval=1.4f, range=1.1f, detection=5 },
        new UnitStats { label="Kusznik", maxHp=80, damage=14, moveSpeed=1.9f, attackInterval=2.1f, range=6, detection=7, projectileSpeed=14 },
        new UnitStats { label="Kapłan", maxHp=75, damage=15, moveSpeed=1.8f, attackInterval=2.2f, range=5, detection=6, projectileSpeed=7, splash=1.6f },
        // The mushroom folk, from Battle.FungiStats. The same five kinds, then four perk troops and the sprout.
        new UnitStats { label="Opieńka", maxHp=85, damage=11, moveSpeed=2.1f, attackInterval=.85f, range=.95f, detection=5 },
        new UnitStats { label="Kurka", maxHp=66, damage=11, moveSpeed=1.9f, attackInterval=1.1f, range=5.6f, detection=7, projectileSpeed=11 },
        new UnitStats { label="Huba", maxHp=285, damage=23, moveSpeed=1.5f, attackInterval=1.4f, range=1.1f, detection=5, bark=true },
        new UnitStats { label="Muchomor", maxHp=57, damage=14, moveSpeed=1.8f, attackInterval=2.2f, range=5, detection=6, projectileSpeed=7, splash=1.6f, venom=6 },
        new UnitStats { label="Kania", maxHp=190, damage=20, moveSpeed=2.4f, attackInterval=1.4f, range=2.6f, detection=6, projectileSpeed=8, splash=.9f, flying=true },
        new UnitStats { label="Purchawka", maxHp=128, damage=13, moveSpeed=2.1f, attackInterval=.95f, range=.95f, detection=5 },
        new UnitStats { label="Pniak", maxHp=456, damage=32, moveSpeed=1.4f, attackInterval=1.6f, range=1.2f, detection=5, bark=true },
        new UnitStats { label="Smardz", maxHp=71, damage=17, moveSpeed=1.8f, attackInterval=2.1f, range=6.5f, detection=7.9f, projectileSpeed=16 },
        new UnitStats { label="Sromotnik", maxHp=62, damage=12, moveSpeed=1.8f, attackInterval=2.2f, range=5, detection=6, projectileSpeed=7, splash=1.6f, venom=11 },
        new UnitStats { label="Grzybek", maxHp=46, damage=8, moveSpeed=2.2f, attackInterval=.85f, range=.9f, detection=5 },
        // The stone circle, from Battle.StoneStats, in the same order.
        new UnitStats { label="Okruch", maxHp=119, damage=13, moveSpeed=1.9f, attackInterval=.95f, range=1, detection=5 },
        new UnitStats { label="Miotacz", maxHp=65, damage=12, moveSpeed=1.8f, attackInterval=1.3f, range=5.6f, detection=7, projectileSpeed=10 },
        new UnitStats { label="Głaz", maxHp=301, damage=23, moveSpeed=1.6f, attackInterval=1.6f, range=1.2f, detection=5 },
        new UnitStats { label="Runiarz", maxHp=61, damage=22, moveSpeed=1.8f, attackInterval=2.2f, range=5, detection=6, projectileSpeed=7, splash=1.5f },
        new UnitStats { label="Kometa", maxHp=214, damage=24, moveSpeed=2.4f, attackInterval=1.4f, range=1.4f, detection=6, flying=true },
        new UnitStats { label="Magnetyt", maxHp=170, damage=18, moveSpeed=1.8f, attackInterval=1.05f, range=1.1f, detection=5 },
        new UnitStats { label="Dolmen", maxHp=338, damage=24, moveSpeed=1.5f, attackInterval=1.7f, range=1.2f, detection=5, auraExtra=1, auraReach=1 },
        new UnitStats { label="Rezonator", maxHp=74, damage=10, moveSpeed=1.8f, attackInterval=1.5f, range=6, detection=7, projectileSpeed=13 },
        new UnitStats { label="Gasiciel", maxHp=100, damage=25, moveSpeed=1.8f, attackInterval=2.2f, range=4.5f, detection=6, projectileSpeed=7, splash=1.5f },
        // Demons, from Battle.DemonStats: the same five kinds, the summoner and the guest from the portal.
        new UnitStats { label="Chochlik", maxHp=115, damage=18, moveSpeed=2.2f, attackInterval=.85f, range=1, detection=5 },
        new UnitStats { label="Podpalacz", maxHp=65, damage=15, moveSpeed=1.9f, attackInterval=1.1f, range=5.6f, detection=7, projectileSpeed=11 },
        new UnitStats { label="Rogacz", maxHp=274, damage=33, moveSpeed=1.7f, attackInterval=1.4f, range=1.1f, detection=5 },
        new UnitStats { label="Czarnoksiężnik", maxHp=55, damage=34, moveSpeed=1.8f, attackInterval=2.2f, range=5, detection=6, projectileSpeed=7, splash=1.6f },
        new UnitStats { label="Gargulec", maxHp=205, damage=38, moveSpeed=2.6f, attackInterval=1.3f, range=1.4f, detection=6, flying=true },
        new UnitStats { label="Przywoływacz", maxHp=80, damage=31, moveSpeed=1.8f, attackInterval=2.2f, range=5, detection=6, projectileSpeed=7, splash=1.6f },
        new UnitStats { label="Demon z portalu", maxHp=360, damage=44, moveSpeed=1.8f, attackInterval=1.5f, range=1.4f, detection=6, splash=.9f },
        // The monster that wakes up in the middle of the map, Battle.BeastStats.
        new UnitStats { label="Prastary", maxHp=1500, damage=42, armor=3, moveSpeed=1.6f, attackInterval=1.6f, range=1.9f, detection=6, splash=1.6f },
        // The undead, from Battle.UndeadStats: the same five kinds, the warden, the lich and two kinds of the raised.
        new UnitStats { label="Ghul", maxHp=96, damage=12, moveSpeed=2.2f, attackInterval=.85f, range=.95f, detection=5 },
        new UnitStats { label="Kościany łucznik", maxHp=62, damage=11, moveSpeed=1.8f, attackInterval=1.15f, range=5.8f, detection=7, projectileSpeed=12 },
        new UnitStats { label="Plugawiec", maxHp=330, damage=22, moveSpeed=1.4f, attackInterval=1.5f, range=1.2f, detection=5 },
        new UnitStats { label="Nekromanta", maxHp=60, damage=22, moveSpeed=1.8f, attackInterval=2.2f, range=5, detection=6, projectileSpeed=7, splash=1.5f },
        new UnitStats { label="Zjawa", maxHp=200, damage=26, moveSpeed=2.5f, attackInterval=1.3f, range=1.4f, detection=6, flying=true },
        new UnitStats { label="Wieczny strażnik", maxHp=165, damage=19, moveSpeed=1.8f, attackInterval=1.05f, range=1.2f, detection=5 },
        new UnitStats { label="Lisz", maxHp=78, damage=22, moveSpeed=1.8f, attackInterval=2.2f, range=5, detection=6, projectileSpeed=7, splash=1.5f },
        new UnitStats { label="Kościotrup", maxHp=42, damage=8, moveSpeed=1.9f, attackInterval=.95f, range=.95f, detection=5 },
        new UnitStats { label="Kościany olbrzym", maxHp=400, damage=32, moveSpeed=1.6f, attackInterval=1.6f, range=1.5f, detection=5, splash=1 },
        // The Godmakers, from Battle.MakerStats: the same five kinds, the fanatic and the frame of the prototype.
        new UnitStats { label="Pomagier", maxHp=106, damage=12, moveSpeed=2, attackInterval=.9f, range=.95f, detection=5 },
        new UnitStats { label="Nitownik", maxHp=72, damage=12, moveSpeed=1.85f, attackInterval=1.15f, range=5.6f, detection=7, projectileSpeed=13 },
        new UnitStats { label="Kroczący Kocioł", maxHp=325, damage=22, moveSpeed=1.5f, attackInterval=1.5f, range=1.15f, detection=5 },
        new UnitStats { label="Kaznodzieja Planów", maxHp=66, damage=20, moveSpeed=1.8f, attackInterval=2.2f, range=5, detection=6, projectileSpeed=7, splash=1.4f },
        new UnitStats { label="Blaszany Anioł", maxHp=205, damage=26, moveSpeed=2.4f, attackInterval=1.5f, range=2.2f, detection=6, projectileSpeed=8, splash=1, flying=true },
        new UnitStats { label="Fanatyk", maxHp=165, damage=17, moveSpeed=2, attackInterval=1, range=1, detection=5 },
        new UnitStats { label="Prototyp", maxHp=Battle.IdolHealth, damage=Battle.IdolDamage, moveSpeed=1.5f, attackInterval=1.5f, range=1.7f, detection=6, splash=1.2f }
    });
}
