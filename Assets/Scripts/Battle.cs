using System;
using System.Collections.Generic;

public class Fighter
{
    public int id, team, hp = 100, kind, targetId = -1, bonus;
    public float x, z, hit, attack, buff;
    public int armorBonus;
    public int Armor => stats.armor + armorBonus;
    public UnitStats stats;
    public string state = "Marsz";
    public int Damage { get { return Math.Max(0, stats.damage + bonus + (buff > 0 ? 5 : 0)); } }
    internal float cooldown, moveX, moveZ;
    internal int incoming;
}

public class Shot
{
    public int team, kind;
    public float x, z, progress;
    internal Fighter target;
    internal float speed, splash;
    internal int damage;
    internal DamageType type;
}

public class Impact
{
    public float x, z, radius, life = 1;
    public bool death;
    public int kind, team;
}

public class Battle
{
    public UnitStats[] stats;
    public int[,] counts = { { 3, 2, 1, 1 }, { 3, 2, 1, 1 } };
    public int[] kills = new int[2], dealt = new int[2], bonus = new int[2];
    public bool autoWaves = true, immortal;
    public Fighter selected;
    public int collision = 1;
    public float interval = 6, elapsed;
    public int[] hp = { 1200, 1200 };
    public List<Fighter> units = new List<Fighter>();
    public List<Shot> shots = new List<Shot>();
    public List<Impact> impacts = new List<Impact>();

    const int TeamLimit = 100;
    const float Dt = 1f / 30f, Diameter = 0.72f;
    static readonly int[] SpawnOrder = { 2, 0, 1, 3 };
    int nextId, ticks, waveTicks;
    double pending;
    Random random;

    public readonly Economy[] economies;
    public readonly Opening? opponent;
    public int Wave { get; private set; }
    public float UntilWave => interval - waveTicks / 30f;

    public Battle(UnitStats[] stats = null, Opening? opponent = null)
    {
        this.stats = stats ?? UnitStats.Defaults();
        this.opponent = opponent;
        if (opponent.HasValue) economies = new[] { new Economy(), new Economy() };
        Reset();
    }

    public void ClearUnits()
    {
        units.Clear();
        shots.Clear();
        impacts.Clear();
        selected = null;
    }

    public void Reset()
    {
        ClearUnits();
        hp[0] = hp[1] = 1200;
        kills[0] = kills[1] = dealt[0] = dealt[1] = 0;
        elapsed = 0;
        pending = 0;
        ticks = waveTicks = nextId = 0;
        random = new Random(17);
        Wave = 1;
        if (economies != null)
            for (int t = 0; t < 2; t++)
            {
                economies[t].Reset();
                ApplyUpgrades(t);
            }
        Spawn(0);
        Spawn(1);
        economies?[1].FollowPlan(this, 1, opponent.Value);
    }

    public bool Buy(int team, Upgrade item)
    {
        if (economies == null || hp[0] <= 0 || hp[1] <= 0 || !economies[team].Buy(item)) return false;
        ApplyUpgrades(team);
        return true;
    }

    void ApplyUpgrades(int team)
    {
        var e = economies[team];
        counts[team, 0] = 3;
        counts[team, 1] = 2;
        counts[team, 2] = e.Barracks >= 2 ? 1 : 0;
        counts[team, 3] = e.Barracks >= 3 ? 1 : 0;
        bonus[team] = e.Attack;
        foreach (var u in units)
            if (u.team == team)
            {
                u.bonus = e.Attack;
                u.armorBonus = e.Armor;
            }
    }

    public void Spawn(int team)
    {
        if (team < 0 || team > 1 || hp[0] <= 0 || hp[1] <= 0) return;
        int free = TeamLimit;
        foreach (var u in units)
            if (u.team == team) free--;

        int total = 0;
        for (int k = 0; k < 4; k++)
            total += Math.Max(0, Math.Min(50, counts[team, k]));
        total = Math.Min(total, free);
        int i = 0;
        // Przy przekroczeniu limitu dobieraj typy na zmianę.
        for (int round = 0; i < total; round++)
        foreach (int kind in SpawnOrder)
        {
            if (round >= counts[team, kind] || i >= total) continue;
            int columns = Math.Min(7, total - i / 7 * 7);
            units.Add(new Fighter {
                id = ++nextId, team = team, kind = kind, stats = stats[kind],
                hp = stats[kind].maxHp, bonus = bonus[team],
                armorBonus = economies?[team].Armor ?? 0,
                x = (team == 0 ? -1 : 1) * (12f - i / 7 * 0.74f),
                z = (i % 7 - (columns - 1) * 0.5f) * 0.79f
                    + (float)random.NextDouble() * 0.16f - 0.08f
            });
            i++;
        }
    }

    public void Step(float dt)
    {
        if (!(dt > 0) || float.IsInfinity(dt)) return;
        pending += (double)dt * 30;
        while (pending >= 1 && hp[0] > 0 && hp[1] > 0)
        {
            pending--;
            Tick();
        }
    }

    void Tick()
    {
        elapsed = ++ticks / 30f;
        if (autoWaves && ++waveTicks / 30f >= interval)
        {
            waveTicks = 0;
            Wave++;
            Spawn(0);
            Spawn(1);
        }
        if (economies != null && ticks % 30 == 0)
            foreach (var e in economies) e.PayIncome();
        for (int i = impacts.Count - 1; i >= 0; i--)
        {
            var e = impacts[i];
            e.life -= Dt * (e.death ? 2 : 4);
            if (e.life <= 0) impacts.RemoveAt(i);
        }
        foreach (var u in units)
            if (u.stats == null) u.stats = stats[u.kind];
        for (int i = shots.Count - 1; i >= 0; i--)
            if (Fly(shots[i])) shots.RemoveAt(i);

        // Jednoczesne ataki: najpierw decyzje, potem straty i ruch.
        foreach (var u in units) Plan(u);
        for (int i = units.Count - 1; i >= 0; i--)
        {
            var u = units[i];
            if (u.incoming > 0) u.hit = 1;
            int loss = Math.Min(u.hp, u.incoming);
            u.hp -= loss;
            dealt[1 - u.team] += loss;
            u.incoming = 0;
            u.buff = u.buff <= Dt + .0001f ? 0 : u.buff - Dt;
            if (u.hp <= 0)
            {
                kills[1 - u.team]++;
                economies?[1 - u.team].Reward(u.kind);
                impacts.Add(new Impact { x = u.x, z = u.z, radius = 0.55f,
                    team = u.team, kind = u.kind, death = true });
                if (selected == u) selected = null;
                units.RemoveAt(i);
            }
            else Move(u, u.moveX, u.moveZ);
        }
        economies?[1].FollowPlan(this, 1, opponent.Value);
        if (collision == 1) Separate(0.18f);
        if (collision == 2)
            for (int pass = 0; pass < 4; pass++) Separate(1f);
    }

    static float BaseX(int attacker) { return attacker == 0 ? 14f : -14f; }

    void Plan(Fighter u)
    {
        var s = u.stats;
        u.bonus = bonus[u.team];
        u.hit = Math.Max(0, u.hit - Dt * 5);
        u.attack = Math.Max(0, u.attack - Dt * 4);
        u.cooldown = Math.Max(0, u.cooldown - Dt);
        u.moveX = u.moveZ = 0;
        Fighter target = null;
        float best = s.detection * s.detection;
        foreach (var v in units)
        {
            if (v.team == u.team) continue;
            float dx = v.x - u.x, dz = v.z - u.z;
            float d = dx * dx + dz * dz;
            if (d > best) continue;
            best = d;
            target = v;
        }

        float tx = target == null ? BaseX(u.team) : target.x;
        float tz = target == null ? 0 : target.z;
        float x = tx - u.x, z = tz - u.z;
        float distance = (float)Math.Sqrt(x * x + z * z);
        float reach = s.range + (target == null ? 1.4f : 0);
        u.targetId = target == null ? -1 : target.id;
        if (distance > reach)
        {
            u.state = target == null ? "Marsz" : "Pościg";
            float scale = Math.Min(s.moveSpeed * Dt, distance - reach + 0.001f) / distance;
            u.moveX = x * scale;
            u.moveZ = z * scale;
            return;
        }

        u.targetId = target == null ? 0 : target.id;
        u.state = target == null ? "Atak bazy" : "Atak";
        if (u.cooldown > 0.00001f) return;
        u.cooldown = s.attackInterval;
        u.attack = 1;
        if (s.projectileSpeed > 0)
            shots.Add(new Shot { x = u.x, z = u.z, team = u.team, kind = u.kind,
                target = target, damage = u.Damage, type = s.damageType,
                speed = s.projectileSpeed, splash = s.splash });
        else Strike(u.team, u.kind, target, tx, tz, u.Damage, s.damageType, s.splash);
    }

    bool Fly(Shot shot)
    {
        Fighter target = shot.target;
        float tx = target == null ? BaseX(shot.team) : target.x;
        float tz = target == null ? 0 : target.z;
        float dx = tx - shot.x, dz = tz - shot.z;
        float distance = (float)Math.Sqrt(dx * dx + dz * dz);
        float step = shot.speed * Dt;
        if (distance > step + 0.00001f)
        {
            float fraction = step / distance;
            shot.x += dx * fraction;
            shot.z += dz * fraction;
            shot.progress += (1 - shot.progress) * fraction;
            return false;
        }
        shot.progress = 1;
        shot.x = tx;
        shot.z = tz;
        Strike(shot.team, shot.kind, target, tx, tz, shot.damage, shot.type, shot.splash);
        return true;
    }

    void Strike(int team, int kind, Fighter target, float x, float z,
                int damage, DamageType type, float splash)
    {
        impacts.Add(new Impact { x = x, z = z, radius = Math.Max(0.28f, splash),
            kind = kind, team = team });
        if (target == null)
        {
            int enemy = 1 - team;
            int loss = Math.Min(hp[enemy], damage);
            dealt[team] += immortal ? damage : loss;
            if (!immortal) hp[enemy] -= loss;
        }
        if (target != null && target.hp > 0) Hurt(target, damage, type);
        if (splash <= 0) return;
        foreach (var v in units)
        {
            if (v.team == team || v == target) continue;
            float dx = v.x - x, dz = v.z - z;
            if (dx * dx + dz * dz <= splash * splash) Hurt(v, damage, type);
        }
    }

    static void Hurt(Fighter v, int damage, DamageType type)
    {
        if (damage > 0)
            v.incoming += Math.Max(0, type.Resolve(damage, v.stats.armorType, v.Armor));
    }

    static void Move(Fighter u, float dx, float dz)
    {
        u.x = Math.Max(-12.6f, Math.Min(12.6f, u.x + dx));
        u.z = Math.Max(-2.6f, Math.Min(2.6f, u.z + dz));
    }

    void Separate(float strength)
    {
        for (int i = 0; i < units.Count; i++)
        {
            var a = units[i];
            for (int j = i + 1; j < units.Count; j++)
            {
                var b = units[j];
                float x = b.x - a.x;
                if (Math.Abs(x) >= Diameter) continue;
                float z = b.z - a.z;
                float d2 = x * x + z * z;
                if (d2 >= Diameter * Diameter) continue;
                if (d2 < 0.000001f) { x = 0.001f; z = 0; d2 = x * x; }
                float scale = 0.5f * strength * (Diameter / (float)Math.Sqrt(d2) - 1);
                Move(a, -x * scale, -z * scale);
                Move(b, x * scale, z * scale);
            }
        }
    }
}
