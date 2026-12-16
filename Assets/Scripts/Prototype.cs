using UnityEngine;
using UnityEngine.Rendering;

public sealed class Prototype : MonoBehaviour
{
    Battle sim;
    Battlefield field;
    BattleHud hud;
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
        sim = new Battle();
        hud = new BattleHud();
        field = new Battlefield();
        field.Sync(sim);
        Debug.Log("Last Stand 0.0.1 ready");
    }

    void Home()
    {
        focus = new Vector3(0,0,2.1f);
        cam.orthographicSize = Mathf.Clamp(19 / cam.aspect,9,16);
        transform.rotation = Quaternion.Euler(53,-16,0);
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
        cam.orthographicSize = Mathf.Clamp(cam.orthographicSize * ratio,4,Mathf.Min(17,30/cam.aspect));
        Move(before - Ground(point));
    }

    void CameraControls()
    {
        int n = Input.touchCount;
        if (n > 0)
        {
            Touch a = Input.GetTouch(0);
            if (previousTouches == 0) blocked = hud.Blocks(a.position);
            if (n >= 2)
            {
                Touch b = Input.GetTouch(1);
                if (b.phase == TouchPhase.Began) blocked |= hud.Blocks(b.position);
                var delta = a.position - b.position;
                if (!blocked && previousTouches == 2 && delta.magnitude > 12)
                    Zoom((delta - a.deltaPosition + b.deltaPosition).magnitude / delta.magnitude,
                        (a.position+b.position)*.5f);
            }
            else if (!blocked && previousTouches == 1 && a.phase == TouchPhase.Moved)
                Move(Ground(a.position-a.deltaPosition)-Ground(a.position));
        }
        else
        {
            var mouse = Input.mousePosition;
            if (Input.GetMouseButtonDown(0)) { dragging = !hud.Blocks(mouse); last = mouse; }
            if (dragging && Input.GetMouseButton(0)) Move(Ground(last)-Ground(mouse));
            else dragging = false;
            last = mouse;
            if (Input.mouseScrollDelta.y != 0 && !hud.Blocks(mouse))
                Zoom(Mathf.Pow(.88f,Input.mouseScrollDelta.y),mouse);
        }
        previousTouches = n;
    }

    void Update()
    {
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

    void OnGUI() => hud.Draw(sim, ref speed, ref paused, Home);
}

