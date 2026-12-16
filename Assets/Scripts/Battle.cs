using System;
using System.Collections.Generic;

public class Fighter
{
    public int id, team, hp = 100;
    public float x, z, hit;
    internal float cooldown, moveX, moveZ;
    internal int incoming;
}

public class Battle
{
    public int waveSize = 5, damage = 20, collision = 1;
    public float interval = 6, elapsed;
    public int[] hp = { 1200, 1200 };
    public List<Fighter> units = new List<Fighter>();

    const int TeamLimit = 100;
    const float Reach = 0.95f, Diameter = 0.72f;
    int nextId;
    float waveClock;
    Random random;

    public Battle() { Reset(); }

    public void Reset()
    {
        units.Clear();
        hp[0] = hp[1] = 1200;
        elapsed = waveClock = 0;
        random = new Random(17);
        Spawn(0);
        Spawn(1);
    }

    public void Spawn(int team)
    {
        if (team < 0 || team > 1 || hp[0] <= 0 || hp[1] <= 0) return;
        int free = TeamLimit;
        foreach (var u in units)
            if (u.team == team) free--;

        int count = Math.Min(free, waveSize);
        for (int i = 0; i < count; i++)
        {
            int columns = Math.Min(7, count - i / 7 * 7);
            units.Add(new Fighter {
                id = ++nextId, team = team,
                x = (team == 0 ? -1 : 1) * (12f - i / 7 * 0.74f),
                z = (i % 7 - (columns - 1) * 0.5f) * 0.79f
                    + (float)random.NextDouble() * 0.16f - 0.08f
            });
        }
    }

    public void Step(float dt)
    {
        if (float.IsInfinity(dt)) return;
        while (dt > 0 && hp[0] > 0 && hp[1] > 0)
        {
            float t = Math.Min(dt, 1f / 30f);
            dt -= t;
            elapsed += t;
            waveClock += t;
            float period = Math.Max(0.1f, interval);
            if (waveClock >= period)
            {
                waveClock %= period;
                Spawn(0);
                Spawn(1);
            }

            // Wszystkie jednostki wybierają cel przed rozliczeniem strat.
            foreach (var u in units) Plan(u, t);
            for (int i = units.Count - 1; i >= 0; i--)
            {
                var u = units[i];
                if (u.incoming > 0) u.hit = 1;
                u.hp -= u.incoming;
                u.incoming = 0;
                if (u.hp <= 0) units.RemoveAt(i);
                else Move(u, u.moveX, u.moveZ);
            }
            if (collision == 1) Separate(0.18f);
            if (collision == 2)
                for (int pass = 0; pass < 4; pass++) Separate(1f);
        }
    }

    void Plan(Fighter u, float t)
    {
        u.hit = Math.Max(0, u.hit - t * 5);
        u.cooldown = Math.Max(0, u.cooldown - t);
        u.moveX = u.moveZ = 0;
        Fighter target = null;
        float best = 5f * 5f;
        foreach (var v in units)
        {
            if (v.team == u.team) continue;
            float dx = v.x - u.x, dz = v.z - u.z;
            float d = dx * dx + dz * dz;
            if (d >= best) continue;
            best = d;
            target = v;
        }

        int enemy = 1 - u.team;
        float x = (target == null ? (enemy == 1 ? 14f : -14f) : target.x) - u.x;
        float z = target == null ? -u.z : target.z - u.z;
        float distance = (float)Math.Sqrt(x * x + z * z);
        float reach = target == null ? 2f : Reach;
        if (distance > reach)
        {
            float scale = Math.Min(2f * t, distance - reach + 0.001f) / distance;
            u.moveX = x * scale;
            u.moveZ = z * scale;
        }
        else if (u.cooldown <= 0)
        {
            // Niewielki rozrzut rytmu ataków zapobiega ciągłym remisom równych fal.
            u.cooldown = 0.72f + 0.16f * (float)random.NextDouble();
            int amount = Math.Max(0, damage);
            if (target == null) hp[enemy] = Math.Max(0, hp[enemy] - amount);
            else target.incoming += amount;
        }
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
