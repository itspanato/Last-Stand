using UnityEngine;
using UnityEngine.Rendering;

public sealed class Prototype : MonoBehaviour
{
    Battle sim;
    Battlefield field;
    BattleHud hud;
    readonly UnitCard card = new UnitCard();
    Vector2 start;
    bool tap, menu = true;
    Camera cam;
    Vector3 focus, last;
    float speed = 1, accumulator;
    bool paused, dragging, blocked;
    int previousTouches;
    const float Tick = 1f / 30f;

    void Awake()
    {
        Application.targetFrameRate = 60;
        Input.simulateMouseWithTouches = true;
        cam = GetComponent<Camera>();
        cam.orthographic = true;
        cam.nearClipPlane = .3f;
        cam.farClipPlane = 110;
        RenderSettings.ambientMode = AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(.65f,.69f,.78f);
        var sun = new GameObject("Sun").AddComponent<Light>();
        sun.type = LightType.Directional;
        sun.shadows = LightShadows.Soft;
        sun.intensity = 1.25f;
        sun.color = new Color(1,.94f,.82f);
        sun.transform.rotation = Quaternion.Euler(48,-38,0);
        RenderSettings.sun = sun;
        Home();
        sim = new Battle(UnitProfile.Read());
        hud = new BattleHud();
        field = new Battlefield();
        field.Sync(sim);
        Debug.Log("Last Stand 0.0.4 ready");
    }

    void StartBattle(Opening? opponent)
    {
        sim = new Battle(sim.stats, opponent);
        hud = new BattleHud();
        menu = tap = dragging = false;
        paused = opponent.HasValue;
        speed = 1;
        accumulator = 0;
        Home();
        field.Sync(sim);
    }

    void Home()
    {
        focus = new Vector3(0,0,sim?.economies == null ? 3.3f : 0);
        cam.orthographicSize = Mathf.Clamp(21 / cam.aspect,10,16);
        transform.rotation = Quaternion.Euler(53,-16,0);
        Move(Vector3.zero);
    }

    void FocusBase()
    {
        focus = new Vector3(-10,0,1);
        cam.orthographicSize = 8;
        Move(Vector3.zero);
    }

    void Move(Vector3 delta)
    {
        focus += delta;
        focus.x = Mathf.Clamp(focus.x,-15,15);
        focus.z = Mathf.Clamp(focus.z,-7,7);
        transform.position = focus - transform.forward * 39;
    }

    Vector3 Ground(Vector2 pos)
    {
        Ray ray = cam.ScreenPointToRay(pos);
        return ray.origin - ray.direction * (ray.origin.y / ray.direction.y);
    }

    void Zoom(float ratio,Vector2 point)
    {
        var before = Ground(point);
        cam.orthographicSize = Mathf.Clamp(cam.orthographicSize * ratio,4,Mathf.Min(25.5f,45/cam.aspect));
        Move(before - Ground(point));
    }

    bool Blocks(Vector2 p) => hud.Blocks(p) || (sim.selected!=null && card.Blocks(p));

    void Pick(Vector2 p)
    {
        float radius = Screen.height * .045f;
        Fighter nearest = null;
        foreach (var f in sim.units)
        {
            Vector2 point = cam.WorldToScreenPoint(new Vector3(f.x,.65f,f.z));
            float d = Vector2.Distance(point,p);
            if (d>=radius) continue;
            nearest=f;
            radius=d;
        }
        sim.selected=nearest;
        if (sim.economies != null)
        {
            int shop = -1;
            if (nearest == null)
            {
                float reach = Mathf.Max(Screen.height*.046f, Screen.height/cam.orthographicSize);
                if (Vector2.Distance(p,cam.WorldToScreenPoint(new Vector3(-14,2,0))) < reach*1.25f) shop=0;
                else if (Vector2.Distance(p,cam.WorldToScreenPoint(Battlefield.BarracksCenter)) < reach) shop=1;
            }
            hud.SelectShop(shop);
        }
    }

    void CameraControls()
    {
        int n = Input.touchCount;
        if (n > 0)
        {
            Touch a = Input.GetTouch(0);
            if (previousTouches == 0)
            {
                blocked = Blocks(a.position);
                start = a.position;
                tap = !blocked && !hud.Expanded;
            }
            if ((start-a.position).magnitude > Screen.height*.015f) tap=false;
            if (n >= 2)
            {
                Touch b = Input.GetTouch(1);
                tap=false;
                if (b.phase == TouchPhase.Began) blocked |= Blocks(b.position);
                var delta = a.position - b.position;
                if (!blocked && previousTouches == 2 && delta.magnitude > 12)
                    Zoom((delta - a.deltaPosition + b.deltaPosition).magnitude / delta.magnitude,
                        (a.position+b.position)*.5f);
            }
            else if (tap && a.phase == TouchPhase.Ended) Pick(a.position);
            else if (!blocked && !tap && previousTouches == 1 && a.phase == TouchPhase.Moved)
                Move(Ground(a.position-a.deltaPosition)-Ground(a.position));
        }
        else if (!Application.isMobilePlatform)
        {
            var mouse = Input.mousePosition;
            if (Input.GetMouseButtonDown(0)) { dragging = !Blocks(mouse); last = mouse; start = mouse; tap=dragging && !hud.Expanded; }
            if (Vector2.Distance(start,mouse)>Screen.height*.015f) tap=false;
            if (tap && Input.GetMouseButtonUp(0)) Pick(mouse);
            if (dragging && Input.GetMouseButton(0)) Move(Ground(last)-Ground(mouse));
            else dragging = false;
            last = mouse;
            if (Input.mouseScrollDelta.y != 0 && !Blocks(mouse))
                Zoom(Mathf.Pow(.88f,Input.mouseScrollDelta.y),mouse);
        }
        previousTouches = n;
    }

    void Update()
    {
        if (menu) return;
        CameraControls();
        if (!paused && sim.hp[0]>0 && sim.hp[1]>0)
        {
            accumulator += Mathf.Min(.12f,Time.unscaledDeltaTime) * speed;
            while (accumulator >= Tick)
            {
                sim.Step(Tick);
                accumulator -= Tick;
            }
        }
        field.Sync(sim);
    }

    void OnGUI()
    {
        if (menu) { hud.Menu(StartBattle); return; }
        hud.Draw(sim, ref speed, ref paused, Home, FocusBase, () => menu = true);
        if (!hud.Expanded) card.Draw(sim);
    }
}
