using UnityEngine;

public sealed class UnitProfile : ScriptableObject
{
    public UnitStats values;

    public static UnitStats[] Read()
    {
        var result = UnitStats.Defaults();
        for (int i=0; i<result.Length; i++)
        {
            var profile = Resources.Load<UnitProfile>("Units/Type" + i);
            if (profile && profile.values != null) result[i] = profile.values;
        }
        return result;
    }

    void OnValidate()
    {
        var v = values;
        if (v == null) return;
        v.maxHp = Mathf.Max(1,v.maxHp);
        v.damage = Mathf.Max(1,v.damage);
        v.armor = Mathf.Max(0,v.armor);
        v.attackInterval = Mathf.Max(.1f,v.attackInterval);
        v.moveSpeed = Mathf.Max(.1f,v.moveSpeed);
        v.range = Mathf.Max(.8f,v.range);
        v.detection = Mathf.Max(v.range,v.detection);
        v.projectileSpeed = Mathf.Max(0,v.projectileSpeed);
        v.splash = Mathf.Max(0,v.splash);
        v.damageType ??= new MediumDamage();
        v.armorType ??= new MediumArmor();
    }
}
