public static class BattleChecks
{
    const float Dt = 1f / 30f;

    public static void Run()
    {
        float previousGap = 0;
        for (int mode = 0; mode <= 2; mode++)
        {
            var b = new Battle { collision = mode, waveSize = 3 + mode, damage = 25, interval = 5f };
            b.Reset();
            CheckSpawn(b, 0);
            CheckSpawn(b, 1);
            // Obie jednostki maszerują w tym samym kierunku.
            b.units.Clear();
            var a = new Fighter { id = 1, team = 0, x = 0 };
            var c = new Fighter { id = 2, team = 0, x = 0.1f };
            b.units.Add(a);
            b.units.Add(c);
            b.Step(Dt);
            float gap = System.Math.Abs(a.x - c.x);
            Require(b, mode == 0 ? System.Math.Abs(gap - 0.1f) < 0.001f : gap > previousGap,
                "Nieprawidłowe rozsuwanie jednostek");
            previousGap = gap;
            b.hp[1] = 100;
            b.Reset();
            Require(b, b.elapsed == 0 && b.hp[0] == 1200 && b.hp[1] == 1200,
                "Reset nie przywrócił czasu lub zdrowia baz");
            Require(b, b.collision == mode && b.waveSize == 3 + mode &&
                b.damage == 25 && b.interval == 5f, "Reset zmienił ustawienia");

            var ids = new System.Collections.Generic.HashSet<int>();
            bool combat = false;
            int left = Count(b, 0), right = Count(b, 1);
            Require(b, left == b.waveSize && right == b.waveSize, "Błędne fale po resecie");
            bool newLeft = false, newRight = false;
            for (int i = 0; i < 30 * 30 && b.hp[0] > 0 && b.hp[1] > 0; i++)
            {
                b.Step(Dt);
                ids.Clear();
                foreach (var u in b.units)
                {
                    Require(b, ids.Add(u.id), "Powtórzony identyfikator jednostki");
                    Require(b, u.team == 0 || u.team == 1, "Nieznana drużyna");
                    Require(b, u.hp > 0 && u.hp <= 100 && u.hit >= 0 && u.hit <= 1,
                        "Nieprawidłowe zdrowie lub błysk trafienia");
                    Require(b, !float.IsNaN(u.x) && !float.IsInfinity(u.x) &&
                        System.Math.Abs(u.z) < 3f, "Nieprawidłowa pozycja na drodze");
                    combat |= u.hp < 100;
                }
                newLeft |= Count(b, 0) > left;
                newRight |= Count(b, 1) > right;
            }
            Require(b, b.elapsed > 0 && newLeft && newRight, "Brak automatycznej fali lub upływu czasu");
            Require(b, combat, "Brak obrażeń jednostek przez 30 sekund");
        }

        CheckBase(0);
        CheckBase(1);
    }

    static int Count(Battle b, int team)
    {
        int count = 0;
        foreach (var u in b.units)
            if (u.team == team) count++;
        return count;
    }

    static void CheckSpawn(Battle b, int team)
    {
        int before = Count(b, team), total = b.units.Count;
        b.Spawn(team);
        Require(b, Count(b, team) == before + b.waveSize && b.units.Count == total + b.waveSize,
            "Błędna liczebność dodatkowej fali drużyny " + team);
    }

    static void CheckBase(int team)
    {
        var b = new Battle();
        b.Reset();
        int enemy = 1 - team;
        b.hp[enemy] = 1;
        b.Spawn(team);
        // Usuwamy obrońców także po automatycznych falach, aby uniknąć remisu.
        for (int i = 0; i < 60 * 30 && b.hp[enemy] > 0; i++)
        {
            b.units.RemoveAll(u => u.team == enemy);
            b.Step(Dt);
        }
        Require(b, b.hp[enemy] <= 0 && b.hp[team] == 1200,
            "Nieudany atak na pustą bazę drużyny " + enemy);
        float end = b.elapsed;
        int hp = b.hp[enemy];
        b.Step(Dt);
        Require(b, b.elapsed == end && b.hp[enemy] == hp, "Symulacja trwa po zniszczeniu bazy");
    }

    static void Require(Battle b, bool ok, string message)
    {
        if (!ok)
            throw new System.InvalidOperationException(message + " (kolizje " + b.collision +
                ", czas " + b.elapsed + " s)");
    }
}
