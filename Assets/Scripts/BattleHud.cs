using UnityEngine;

public partial class BattleHud
{
    static readonly Color Slate = new Color32(16, 25, 36, 245);
    static readonly Color Key = new Color32(48, 65, 82, 255);
    static readonly Color Gold = new Color32(250, 203, 121, 255);
    static readonly Color Blue = new Color32(96, 191, 255, 255);
    static readonly Color Red = new Color32(255, 125, 108, 255);
    static readonly string[] CollisionNames = { "Brak", "Miękka", "Twarda" };
    bool expanded, four, showMap;
    Rect Mini => Box(bar,0,108,136,136);
    int activeFrames;
    float activeSeconds;
    int AverageFps => activeSeconds>0 ? Mathf.RoundToInt(activeFrames/activeSeconds) : 0;

    public void Overview(Battle b,TacticalMap map,Camera camera,System.Action<Vector2> jump)
    {
        showMap=b.four && !b.Ended && !b.Choosing && b.selected==null && !campList && observer==0;
        if(showMap) map.Draw(Mini,b,camera,jump);
    }

    public void ConfirmExit(System.Action cancel,System.Action restart,System.Action leave)
    {
        Layout();
        var r=Box(bar,176,120,520,210);
        Fill(r,Slate);
        Fill(Box(r,0,0,520,3),Gold);
        Text(Box(r,0,13,520,44),"Mecz wstrzymany",Gold,23);
        Text(Box(r,0,60,520,34),"Wyjście lub restart usunie postęp tej bitwy.",Color.white,18);
        if(Button(Box(r,12,105,496,45),"Wróć do meczu",Blue)) cancel();
        if(Button(Box(r,12,155,245,44),"Zacznij od nowa",Key)) restart();
        if(Button(Box(r,263,155,245,44),"Wyjdź do menu",Key)) leave();
    }
    int observer;
    Rect Report => Box(bar,0,108,376,284);
    public bool Expanded => expanded;
    int tab, frame = -1, samples, fps;
    float sampleTime, savedUntil;
    readonly int[] alive = new int[2];
    GUIStyle label;
    Rect bar, panel;
    float scale;

    void Layout()
    {
        Rect safe = Screen.safeArea;
        scale = Mathf.Min(safe.width / 896f, safe.height / 480f);
        float top = Screen.height - safe.yMax + 12 * scale;
        bar = new Rect(safe.center.x - 436 * scale, top, 872 * scale, 100 * scale);
        panel = new Rect(bar.xMax - 516 * scale, top + 108 * scale, 516 * scale, 350 * scale);
    }

    public bool Blocks(Vector2 screenPosition)
    {
        Layout();
        screenPosition.y = Screen.height - screenPosition.y;
        return (showMap && Mini.Contains(screenPosition)) || (campList && CampPanel.Contains(screenPosition)) || (results && Score.Contains(screenPosition))
            || bar.Contains(screenPosition) || (observer>0 && Report.Contains(screenPosition))
            || (four && LaneBar.Contains(screenPosition)) || (expanded && panel.Contains(screenPosition))
            || (match && (Dock.Contains(screenPosition) || (shop >= 0 && Shop.Contains(screenPosition))));
    }

    Rect Box(Rect area, float x, float y, float w, float h)
    {
        return new Rect(area.x + x * scale, area.y + y * scale, w * scale, h * scale);
    }

    static void Fill(Rect r, Color color)
    {
        if (Event.current.type != EventType.Repaint || r.width <= 0) return;
        Color old = GUI.color;
        GUI.color = color;
        GUI.DrawTexture(r, Texture2D.whiteTexture);
        GUI.color = old;
    }

    void Text(Rect r, string value, Color color, int size = 20)
    {
        label.fontSize = Mathf.Max(1, Mathf.RoundToInt(size * scale));
        label.normal.textColor = color;
        GUI.Label(r, value, label);
    }

    bool Button(Rect r, string title, Color bg, bool enabled = true)
    {
        bool old = GUI.enabled;
        GUI.enabled = old && enabled;
        bool pressed = GUI.Button(r, GUIContent.none, GUIStyle.none);
        if (GUI.enabled && r.Contains(Event.current.mousePosition))
            bg = Color.Lerp(bg, Color.white, 0.13f);
        Fill(r, GUI.enabled ? bg : Key);
        Text(r, title, !enabled ? Color.gray : bg.grayscale > 0.54f ? Slate : Color.white, 18);
        GUI.enabled = old;
        return pressed;
    }

    void BaseHealth(float x, string name, int hp, int max, Color color)
    {
        Text(Box(bar, x, 6, 164, 34), name + "  " + Mathf.Max(0, hp), color, 18);
        Fill(Box(bar, x, 45, 164, 10), Key);
        Fill(Box(bar, x, 45, 164 * Mathf.Clamp01(hp / (float)max), 10), color);
    }

    void SampleFrames(bool playing)
    {
        if (frame != Time.frameCount)
        {
            frame = Time.frameCount;
            if(playing)
            {
                activeFrames++;
                activeSeconds+=Time.unscaledDeltaTime;
            }
            samples++;
            sampleTime += Time.unscaledDeltaTime;
            if (sampleTime >= 0.5f)
            {
                fps = Mathf.RoundToInt(samples / sampleTime);
                sampleTime = 0;
                samples = 0;
            }
        }
    }

    void Metrics(Battle b)
    {
        alive[0] = alive[1] = 0;
        foreach (Fighter f in b.units)
            if (f.hp > 0) alive[f.team]++;
        Fill(Box(bar, 10, 68, 852, 1), Key);
        for (int team = 0; team < 2; team++)
        {
            float x = 6 + team * 430;
            Color color = team == 0 ? Blue : Red;
            Text(Box(bar, x, 69, 108, 30), "Żywi " + alive[team], color, 16);
            Text(Box(bar, x + 108, 69, 144, 30), "Zabójstwa " + b.kills[team], color, 16);
            Text(Box(bar, x + 252, 69, 174, 30), "Zadano " + b.dealt[team], color, 16);
        }
    }

    Rect Cell(float x, int row, float width)
    {
        return Box(panel, x, 8 + row * 48, width, 44);
    }

    int Stepper(int row, string name, int value, int min, int max, int jump, string display)
    {
        Text(Cell(6, row, 198), name, Color.white, 18);
        Text(Cell(320, row, 72), display, Gold, 19);
        if (Button(Cell(206, row, 52), "-" + jump, Key, value > min)) return Mathf.Max(min, value - jump);
        if (Button(Cell(264, row, 52), "-", Key, value > min)) return value - 1;
        if (Button(Cell(396, row, 52), "+", Key, value < max)) return value + 1;
        if (Button(Cell(454, row, 52), "+" + jump, Key, value < max)) return Mathf.Min(max, value + jump);
        return value;
    }

    void Army(Battle b, int team, bool ended)
    {
        int total = 0;
        for (int kind = 0; kind < 4; kind++)
        {
            int n = b.counts[team, kind];
            b.counts[team, kind] = Stepper(kind + 1, b.stats[kind].label, n, 0, 50, 10, n.ToString());
            total += b.counts[team, kind];
        }
        int bonus = b.bonus[team];
        b.bonus[team] = Stepper(5, "Premia do ataku", bonus, -5, 20, 5, bonus.ToString("+0;-0;0"));
        if (bonus != b.bonus[team])
            foreach (var u in b.units)
                if (u.team == team) u.bonus = b.bonus[team];
        if (Button(Cell(10, 6, 496), "Wyślij falę (" + total + ")", team == 0 ? Blue : Red,
                   !ended && total > 0)) b.Spawn(team);
    }

    void Rules(Battle b, ref bool paused)
    {
        int half = Mathf.RoundToInt(b.interval * 2);
        int next = Stepper(1, "Odstęp fal", half, 2, 60, 10, b.interval.ToString("0.#").Replace('.', ',') + " s");
        if (next != half) b.interval = next * 0.5f;
        Text(Cell(6, 2, 198), "Kolizja", Color.white, 18);
        for (int i = 0; i < 3; i++)
            if (Button(Cell(206 + 102 * i, 2, 96), CollisionNames[i], b.collision == i ? Gold : Key))
                b.collision = i;
        if (Button(Cell(10, 3, 496), "Automatyczne fale   " + (b.autoWaves ? "TAK" : "NIE"),
                   b.autoWaves ? Gold : Key)) b.autoWaves = !b.autoWaves;
        if (Button(Cell(10, 4, 496), "Niezniszczalne bazy   " + (b.immortal ? "TAK" : "NIE"),
                   b.immortal ? Gold : Key)) b.immortal = !b.immortal;
        if (Button(Cell(10, 5, 496), "Usuń jednostki", Key))
        {
            b.selected = null;
            b.ClearUnits();
        }
        if (Button(Cell(10, 6, 496), "Restart bitwy", Key))
        {
            b.Reset();
            paused = false;
        }
    }

    void Scenarios(Battle b, ref float speed, ref bool paused)
    {
        Text(Cell(8, 1, 500), "Scenariusz zapisuje ustawienia i tempo.", Color.white, 18);
        Text(Cell(8, 2, 500), "Wczytanie rozpocznie bitwę od nowa.", Color.white, 18);
        bool exists = Scenario.Exists;
        if (Button(Cell(10, 3, 496), exists ? "Nadpisz scenariusz" : "Zapisz scenariusz", Key))
        {
            Scenario.Save(b, speed);
            savedUntil = Time.realtimeSinceStartup + 2;
        }
        if (Button(Cell(10, 4, 496), "Wczytaj scenariusz", Gold, exists))
        {
            speed = Scenario.Load(b);
            paused = false;
            expanded = false;
            savedUntil = 0;
        }
        Text(Cell(8, 5, 500), Time.realtimeSinceStartup < savedUntil ? "Zapisano" :
             exists ? "" : "Brak zapisu", Gold, 18);
    }

    public void Draw(Battle b, ref float speed, ref bool paused, System.Action home, System.Action focusBase, System.Action<int> visit, System.Action menu, System.Action restart, bool returnView)
    {
        Layout();
        if (label == null)
            label = new GUIStyle { alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold };

        if(b.Choosing) { ChoosePerk(b,menu); return; }
        bool ended = b.Ended;
        four=b.four;
        if(four && ended && !finished)
        {
            results=finished=true;
            b.selected=null;
            shop=-1;
            campList=false;
            observer=0;
        }
        Fill(bar, Slate);
        if (Button(Box(bar, 10, 9, 88, 54), returnView?"Powrót":"Widok", returnView?Gold:Key))
        {
            expanded = false;
            home?.Invoke();
            return;
        }
        if(four)
        {
            for(int t=0;t<4;t++)
                if(Button(Box(bar,104+t*87,9,82,54),b.hp[t]>0?b.hp[t].ToString():"×",SideColor(t)))
                    visit(t);
            // A gold strip marks the leader, whose soldiers are worth more gold.
            if(b.Leader>=0) Fill(Box(bar,104+b.Leader*87,63,82,3),Gold);
        }
        else
        {
            BaseHealth(110, "Niebiescy", b.hp[0], b.CastleMax(0), Blue);
            BaseHealth(286, "Czerwoni", b.hp[1], b.CastleMax(1), Red);
        }
        int seconds = Mathf.FloorToInt(b.elapsed);
        Text(Box(bar, 454, 4, 100, 34), (seconds / 60).ToString("00") + ":" +
             (seconds % 60).ToString("00"), Color.white, 22);
        SampleFrames(!paused && !ended);
        match = b.economies != null;
        if (match) Wallet(b, ended, focusBase);
        else Metrics(b);
        Text(Box(bar, 454, 36, 100, 26), fps > 0 ? fps + " FPS" : "— FPS", Gold, 16);
        if (Button(Box(bar, 558, 9, 104, 54), ended ? "Od nowa" : paused ? "Wznów" : "Pauza",
                   ended || paused ? Gold : Key))
        {
            if (ended)
            {
                if(match) restart();
                else { b.Reset(); paused=false; home(); }
                return;
            }
            else paused = !paused;
        }
        if (Button(Box(bar, 670, 9, 78, 54), speed.ToString("0.#").Replace('.', ',') + "×", Key))
            speed = speed < 1 ? 1 : speed < 2 ? 2 : speed < 4 ? 4 : 0.5f;
        if (match)
        {
            if (Button(Box(bar, 756, 9, 106, 54), "Menu", Key)) menu();
            else
            {
                if (!ended) DrawShop(b,visit);
                if (b.selected!=null) { observer=0; campList=results=false; }
                if (campList) ListCamps(b,visit);
                if (results) ShowResults(b,restart,menu);
                if (observer>0) DrawReport(b);
            }
            return;
        }
        if (Button(Box(bar, 756, 9, 106, 54), expanded ? "Zwiń" : "Testy", expanded ? Gold : Key))
        {
            expanded = !expanded;
            if (expanded) b.selected = null;
        }
        if (!expanded) return;
        Fill(panel, Slate);
        if (Button(Cell(10, 0, 132), "Niebiescy", tab == 0 ? Blue : Key)) tab = 0;
        if (Button(Cell(146, 0, 128), "Czerwoni", tab == 1 ? Red : Key)) tab = 1;
        if (Button(Cell(278, 0, 92), "Bitwa", tab == 2 ? Gold : Key)) tab = 2;
        if (Button(Cell(374, 0, 132), "Scenariusz", tab == 3 ? Gold : Key)) tab = 3;
        if (tab < 2) Army(b, tab, ended);
        else if (tab == 2) Rules(b, ref paused);
        else Scenarios(b, ref speed, ref paused);
        if (tab == 3 && Button(Cell(10, 6, 496), "Menu główne", Key)) menu();
    }
}
