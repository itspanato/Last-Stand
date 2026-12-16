using UnityEngine;

public class BattleHud
{
    static readonly Color Slate = new Color32(16, 25, 36, 245);
    static readonly Color Key = new Color32(48, 65, 82, 255);
    static readonly Color Gold = new Color32(250, 203, 121, 255);
    static readonly Color Blue = new Color32(96, 191, 255, 255);
    static readonly Color Red = new Color32(255, 125, 108, 255);
    static readonly string[] CollisionNames = { "Brak", "Miękka", "Twarda" };
    bool expanded;
    GUIStyle label;
    Rect bar, panel;
    float scale;

    void Layout()
    {
        Rect safe = Screen.safeArea;
        scale = Mathf.Min(safe.width / 896f, safe.height / 480f);
        float top = Screen.height - safe.yMax + 12 * scale;
        bar = new Rect(safe.center.x - 436 * scale, top, 872 * scale, 72 * scale);
        panel = new Rect(bar.xMax - 400 * scale, top + 82 * scale, 400 * scale, 372 * scale);
    }

    public bool Blocks(Vector2 screenPosition)
    {
        Layout();
        screenPosition.y = Screen.height - screenPosition.y;
        return bar.Contains(screenPosition) || (expanded && panel.Contains(screenPosition));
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
        Text(r, title, bg.grayscale > 0.54f ? Slate : Color.white);
        GUI.enabled = old;
        return pressed;
    }

    void BaseHealth(float x, string name, int hp, Color color)
    {
        Text(Box(bar, x, 6, 164, 34), name + "  " + Mathf.Max(0, hp), color, 18);
        Fill(Box(bar, x, 45, 164, 10), Key);
        Fill(Box(bar, x, 45, 164 * Mathf.Clamp01(hp / 1200f), 10), color);
    }

    int Adjust(int row, string name, int value, int min, int max, int step, string display)
    {
        float y = 10 + row * 59;
        Text(Box(panel, 6, y, 158, 52), name, Color.white, 18);
        Text(Box(panel, 220, y, 116, 52), display, Gold);
        if (Button(Box(panel, 166, y, 54, 52), "-", Key, value > min))
            return Mathf.Max(min, value - step);
        if (Button(Box(panel, 336, y, 54, 52), "+", Key, value < max))
            return Mathf.Min(max, value + step);
        return value;
    }

    public void Draw(Battle b, ref float speed, ref bool paused, System.Action home)
    {
        Layout();
        if (label == null)
            label = new GUIStyle { alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold };

        bool ended = b.hp[0] <= 0 || b.hp[1] <= 0;
        Fill(bar, Slate);
        if (Button(Box(bar, 10, 9, 88, 54), "Widok", Key))
        {
            expanded = false;
            home?.Invoke();
            return;
        }
        BaseHealth(110, "Niebiescy", b.hp[0], Blue);
        BaseHealth(286, "Czerwoni", b.hp[1], Red);
        int seconds = Mathf.FloorToInt(b.elapsed);
        Text(Box(bar, 454, 8, 100, 56), (seconds / 60).ToString("00") + ":" +
             (seconds % 60).ToString("00"), Color.white, 22);
        if (Button(Box(bar, 558, 9, 104, 54), ended ? "Od nowa" : paused ? "Wznów" : "Pauza",
                   ended || paused ? Gold : Key))
        {
            if (ended) { b.Reset(); paused = false; }
            else paused = !paused;
        }
        if (Button(Box(bar, 670, 9, 78, 54), speed.ToString("0.#").Replace('.', ',') + "×", Key))
            speed = speed < 1 ? 1 : speed < 2 ? 2 : speed < 4 ? 4 : 0.5f;
        if (Button(Box(bar, 756, 9, 106, 54), expanded ? "Zwiń" : "Testy", expanded ? Gold : Key))
            expanded = !expanded;

        if (!expanded) return;
        Fill(panel, Slate);
        Fill(Box(panel, 0, 0, 400, 3), Gold);
        b.waveSize = Adjust(0, "Liczba w fali", b.waveSize, 1, 30, 1, b.waveSize.ToString());
        b.damage = Adjust(1, "Obrażenia", b.damage, 5, 100, 5, b.damage.ToString());
        int halfSeconds = Mathf.RoundToInt(b.interval * 2);
        int next = Adjust(2, "Odstęp fal", halfSeconds, 2, 60, 1,
                          b.interval.ToString("0.#").Replace('.', ',') + " s");
        if (next != halfSeconds) b.interval = next * 0.5f;
        b.collision = Adjust(3, "Kolizja", b.collision, 0, 2, 1, CollisionNames[b.collision]);
        if (Button(Box(panel, 10, 250, 186, 52), "+ Niebiescy", Blue, !ended)) b.Spawn(0);
        if (Button(Box(panel, 204, 250, 186, 52), "+ Czerwoni", Red, !ended)) b.Spawn(1);
        if (Button(Box(panel, 10, 310, 380, 52), "Restart bitwy", Key))
        {
            b.Reset();
            paused = false;
        }
    }
}

