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
    public string label;
    public int maxHp, damage, armor;
    public float moveSpeed, attackInterval, range, detection, projectileSpeed, splash;
    public bool flying;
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

    public static UnitStats[] Defaults() => new[]
    {
        new UnitStats { label="Piechur", maxHp=150, damage=15, moveSpeed=2, attackInterval=.85f, range=1, detection=5 },
        new UnitStats { label="Łucznik", maxHp=75, damage=12, moveSpeed=1.9f, attackInterval=1.1f, range=6, detection=7, projectileSpeed=12 },
        new UnitStats { label="Ciężka piechota", maxHp=350, damage=25, moveSpeed=1.6f, attackInterval=1.4f, range=1.1f, detection=5 },
        new UnitStats { label="Mag", maxHp=60, damage=30, moveSpeed=1.8f, attackInterval=2.2f, range=5, detection=6, projectileSpeed=7, splash=1.6f },
        new UnitStats { label="Jeździec gryfa", maxHp=260, damage=32, moveSpeed=2.6f, attackInterval=1.3f, range=1.4f, detection=6, flying=true },
        // Replaces the footman when the side picks the Royal Guard.
        new UnitStats { label="Włócznik", maxHp=180, damage=20, moveSpeed=1.9f, attackInterval=1.1f, range=1.6f, detection=5 },
        // The Knightly Order, the Crossbowmen and the Priests, in the order of Fighter.Model.
        new UnitStats { label="Rycerz", maxHp=260, damage=25, moveSpeed=2.6f, attackInterval=1.4f, range=1.1f, detection=5 },
        new UnitStats { label="Kusznik", maxHp=75, damage=16, moveSpeed=1.9f, attackInterval=2.1f, range=6, detection=7, projectileSpeed=14 },
        new UnitStats { label="Kapłan", maxHp=80, damage=18, moveSpeed=1.8f, attackInterval=2.2f, range=5, detection=6, projectileSpeed=7, splash=1.6f }
    };
}
