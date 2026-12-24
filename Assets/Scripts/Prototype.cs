using UnityEngine;
using UnityEngine.Rendering;

public sealed class Prototype : MonoBehaviour
{
    Battle sim;
    Battlefield field, duel, board;
    BattleHud hud;
    readonly UnitCard card = new UnitCard();
    readonly TacticalMap map = new TacticalMap();
    bool confirmExit, wasPaused;
    Vector3 savedFocus;
    float savedZoom;
    bool returnView;
    Vector2 start;
    bool tap, menu = true;
    Camera cam;
    Vector3 focus, last;
    float speed = 1, accumulator;
    bool paused, dragging, blocked;
    int previousTouches, matches;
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
        field = duel = new Battlefield();
        field.Sync(sim);
        Debug.Log("Last Stand 0.1.7 ready");
    }

    void StartBattle(Opening? opponent,bool four)
    {
        // Rivals switch between two sets of perks, starting with the newest one.
        sim = new Battle(sim.stats,opponent,four,matches++%2==0);
        field.ShowMap(false);
        field = four ? (board ??= new Battlefield(true)) : duel;
        field.ShowMap(true);
        hud = new BattleHud();
        menu = tap = dragging = confirmExit = returnView = false;
        previousTouches=0;
        blocked=false;
        paused = four || opponent.HasValue;
        speed = 1;
        accumulator = 0;
        Home();
        field.Sync(sim);
    }

    void OnDestroy() => map.Dispose();

    void Restart() => StartBattle(sim.opponent,sim.four);

    void RequestMenu()
    {
        if(sim.Choosing || sim.Ended || sim.economies==null)
        {
            menu=true;
            return;
        }
        wasPaused=paused;
        paused=true;
        confirmExit=true;
        tap=dragging=false;
    }

    void CancelExit()
    {
        confirmExit=false;
        paused=wasPaused;
    }

    void OnApplicationPause(bool suspended)
    {
        if(!suspended || menu) return;
        paused=wasPaused=true;
        tap=dragging=false;
        previousTouches=0;
        accumulator=0;
    }

    void Jump(Vector2 point)
    {
        returnView=false;
        focus=new Vector3(point.x,0,point.y);
        cam.orthographicSize=Mathf.Min(12,cam.orthographicSize);
        Move(Vector3.zero);
    }

    void Home()
    {
        if(returnView)
        {
            returnView=false;
            focus=savedFocus;
            cam.orthographicSize=savedZoom;
            Move(Vector3.zero);
            return;
        }
        if(sim?.four==true) { Visit(-1); return; }
        focus = new Vector3(0,0,sim?.economies == null ? 3.3f : 0);
        cam.orthographicSize = Mathf.Clamp(21 / cam.aspect,10,16);
        transform.rotation = Quaternion.Euler(53,-16,0);
        Move(Vector3.zero);
    }

    void Visit(int t)
    {
        returnView=false;
        if(t>=6 && t<10 && sim.four)
        {
            var c=sim.camps[t-6];
            focus=new Vector3(c.x,0,c.z+2);
            cam.orthographicSize=12;
            Move(Vector3.zero);
            return;
        }
        if(t==5 && sim.heroes[0].Body!=null)
        {
            var f=sim.heroes[0].Body;
            focus=new Vector3(f.x,0,f.z);
            cam.orthographicSize=8;
            Move(Vector3.zero);
            return;
        }
        transform.rotation=Quaternion.Euler(58,0,0);
        cam.orthographicSize=t<0?37:13;
        focus=t<0?new Vector3(0,0,3):t==4?Vector3.zero:
            new Vector3(Battle.X(t)*.83f,0,Battle.Z(t)*.83f+1);
        Move(Vector3.zero);
    }

    void FocusBase()
    {
        if(sim.four)
        {
            if(!returnView) { savedFocus=focus; savedZoom=cam.orthographicSize; }
            Visit(0);
            returnView=true;
            return;
        }
        focus = new Vector3(-10,0,1);
        cam.orthographicSize = 8;
        Move(Vector3.zero);
    }

    void Move(Vector3 delta)
    {
        focus += delta;
        if(sim?.four==true)
        {
            focus.x=Mathf.Clamp(focus.x,-23,23);
            focus.z=Mathf.Clamp(focus.z,-23,23);
        }
        else
        {
            focus.x = Mathf.Clamp(focus.x,-15,15);
            focus.z = Mathf.Clamp(focus.z,-7,7);
        }
        transform.position = focus - transform.forward * (sim?.four==true?60:39);
    }

    Vector3 Ground(Vector2 pos)
    {
        Ray ray = cam.ScreenPointToRay(pos);
        return ray.origin - ray.direction * (ray.origin.y / ray.direction.y);
    }

    void Zoom(float ratio,Vector2 point)
    {
        var before = Ground(point);
        cam.orthographicSize = Mathf.Clamp(cam.orthographicSize * ratio,4,sim.four?38:Mathf.Min(25.5f,45/cam.aspect));
        Move(before - Ground(point));
    }

    bool Blocks(Vector2 p) => hud.Blocks(p) || (sim.selected!=null && card.Blocks(p));

    void Pick(Vector2 p)
    {
        if(sim.four)
        {
            float best = Mathf.Max(Screen.height*.031f,Screen.height/cam.orthographicSize);
            for(int i=0;i<4;i++)
            {
                var c=sim.camps[i];
                var tent=new Vector3(c.TentX,1,c.TentZ);
                if(Vector2.Distance(cam.WorldToScreenPoint(tent),p)<best)
                {
                    sim.selected=null;
                    hud.OpenCamps();
                    return;
                }
            }
            int pick=-1;
            for(int l=0;l<=3;l++)
            {
                var point=l==3?new Vector3(Battle.X(0),2,Battle.Z(0)):
                    new Vector3(Battle.GX(0,l),1,Battle.GZ(0,l));
                float distance=Vector2.Distance(cam.WorldToScreenPoint(point),p);
                if(distance<best) { best=distance; pick=l; }
            }
            if(pick>=0)
            {
                if(pick<3) sim.lane=pick;
                sim.selected=null;
                hud.SelectShop(pick==3?0:1);
                return;
            }
        }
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
            if (!sim.four && nearest == null)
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
        if(Input.GetKeyDown(KeyCode.Escape))
        {
            if(confirmExit) CancelExit();
            else RequestMenu();
            return;
        }
        if(confirmExit) return;
        if (!sim.Choosing) CameraControls();
        if (!paused && !sim.Ended)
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
        if(confirmExit) { hud.ConfirmExit(CancelExit,Restart,()=>menu=true); return; }
        hud.Draw(sim, ref speed, ref paused, Home, FocusBase, Visit, RequestMenu, Restart, returnView);
        if (!menu && !confirmExit) hud.Overview(sim,map,cam,Jump);
        if (!hud.Expanded) card.Draw(sim);
    }
}
