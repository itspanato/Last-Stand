using System.Collections.Generic;
using UnityEngine;

// Podgląd ziemi osady ludzi na trawie z wariantu B, z makietami budynków
// w skali wieży i koszar z Battlefield. Kamera 53° jak w grze.
public sealed class SettlementPreview : MonoBehaviour
{
    public GroundStyle humans;
    public GameObject barracks, tower, castle;
    public GameObject[] castleLevels;
    static readonly string[] Levels={"I","II","III","IV"};
    int castleIndex=1;
    GameObject Castle => castleLevels!=null && castleLevels.Length==4 && castleLevels[castleIndex] ? castleLevels[castleIndex] : castle;
    public Shader groundShader, mockupShader;
    // Trawa z referencji wariantu B (sama mapa ma jeszcze stary kolor).
    static readonly Color Grass=new Color32(0x8C,0xC4,0x45,255);
    SettlementGround ground;
    readonly List<GameObject> mockups=new List<GameObject>();
    Camera cam; int seed=1; bool buildings=true, close; int solo; float yaw;   // solo: 0 osada, 1 koszary, 2 wieża, 3 zamek
    Material unlit;

    void Start() => Setup();

    // Zamek po lewej, koszary i kuźnia z wejściami od strony kamery, wieża przy drodze na front.
    struct Building { public Vector2 at; public float w,d,h; public bool round, isBarracks, isTower, isCastle; }
    static readonly Building[] layout={
        new Building{at=new Vector2(-3.4f,.6f),w=3.6f,d=3.6f,h=2.6f,round=true,isCastle=true},
        new Building{at=new Vector2(.6f,2.6f),w=3.4f,d=2.2f,h=1.6f,isBarracks=true},
        new Building{at=new Vector2(1.2f,-1.6f),w=2.8f,d=2f,h=1.5f},
        new Building{at=new Vector2(4.6f,1.4f),w=1.7f,d=1.7f,h=2.4f,round=true,isTower=true},
    };
    static readonly Vector4[] roads={ new Vector4(3.5f,-1.2f,14,-2.2f), new Vector4(-3.2f,-2.5f,-1.5f,-11) };

    public void Setup()
    {
        Application.targetFrameRate=60; Input.simulateMouseWithTouches=true;
        cam=GetComponent<Camera>(); cam.orthographic=true;
        cam.clearFlags=CameraClearFlags.SolidColor; cam.backgroundColor=Grass;
        if(!humans) humans=GroundStyle.Humans();
        Make();
        Frame();
    }

    void Make()
    {
        if(ground) DestroyImmediate(ground.gameObject);
        foreach(var m in mockups) if(m) DestroyImmediate(m);
        mockups.Clear();
        if(solo==1 && barracks)
        {
            ground=SettlementGround.Create(humans,Vector3.zero,new Vector2(3.6f,2.7f),seed,
                new[]{new Vector4(0,1.75f,0,-1)},new[]{new Vector4(0,-1.7f,1.5f,-8)});
            if(buildings) mockups.Add(Instantiate(barracks));
            return;
        }
        if(solo==2 && tower)
        {
            ground=SettlementGround.Create(humans,Vector3.zero,new Vector2(2.6f,2.2f),seed,
                new[]{new Vector4(0,1.15f,0,-1)},new[]{new Vector4(0,-1.6f,1.2f,-8)});
            if(buildings) mockups.Add(Instantiate(tower));
            return;
        }
        if(solo==3 && castle)
        {
            ground=SettlementGround.Create(humans,new Vector3(0,0,-.2f),new Vector2(4.6f,3.9f),seed,
                new[]{new Vector4(0,2.9f,.2f,-1)},new[]{new Vector4(0,-2.6f,0,-9)});
            if(buildings) mockups.Add(Instantiate(Castle));
            return;
        }
        var fp=new Vector4[layout.Length];
        for(int i=0;i<layout.Length;i++)
        {
            var b=layout[i];
            fp[i]=new Vector4(b.at.x,b.isCastle&&castle&&buildings?2.9f*CastleScale:Mathf.Max(b.w,b.d)*.5f,b.at.y,Model(b)&&buildings?-1:b.d*.5f);
        }
        ground=SettlementGround.Create(humans,Vector3.zero,new Vector2(6.4f,4.6f),seed,fp,roads);
        if(buildings) foreach(var b in layout)
        {
            if(Model(b))
            {
                var o=Instantiate(Model(b),new Vector3(b.at.x,0,b.at.y),Quaternion.identity);
                // Zamek ma 5,6 × 4,6; w osadzie zmniejszony do obrysu makiety, w widoku „Zamek” pełna skala.
                if(b.isCastle) o.transform.localScale=Vector3.one*CastleScale;
                mockups.Add(o);
            }
            else Mockup(b);
        }
    }

    GameObject Model(Building b) => b.isBarracks?barracks:b.isTower?tower:b.isCastle?Castle:null;
    const float CastleScale=.66f;

    // Makiety tylko po to, żeby ocenić ziemię pod bryłami: jasne mury, niebieskie dachy, ciemne wejście.
    void Mockup(Building b)
    {
        if(!unlit) unlit=new Material(mockupShader?mockupShader:Shader.Find("Universal Render Pipeline/Unlit"));
        Color wall=new Color32(0xEE,0xDC,0xB0,255), shade=new Color32(0xC9,0xB2,0x86,255), roof=new Color32(0x23,0x60,0xBF,255), door=new Color32(0x5A,0x33,0x20,255);
        var at=new Vector3(b.at.x,0,b.at.y);
        if(b.round)
        {
            Piece(PrimitiveType.Cylinder,at+Vector3.up*b.h*.5f,new Vector3(b.w,b.h*.5f,b.d),wall);
            Piece(PrimitiveType.Cylinder,at+Vector3.up*(b.h+.2f),new Vector3(b.w*1.12f,.2f,b.d*1.12f),roof);
            Piece(PrimitiveType.Cube,at+new Vector3(0,.45f,-b.d*.5f),new Vector3(.6f,.9f,.1f),door);
        }
        else
        {
            Piece(PrimitiveType.Cube,at+Vector3.up*b.h*.5f,new Vector3(b.w,b.h,b.d),wall);
            Piece(PrimitiveType.Cube,at+new Vector3(0,b.h*.5f,-b.d*.5f-.01f),new Vector3(b.w,b.h,.02f),shade);
            Piece(PrimitiveType.Cube,at+Vector3.up*(b.h+.3f),new Vector3(b.w*1.08f,.6f,b.d*1.1f),roof);
            Piece(PrimitiveType.Cube,at+new Vector3(0,.45f,-b.d*.5f-.03f),new Vector3(.7f,.9f,.04f),door);
        }
    }

    void Piece(PrimitiveType type,Vector3 at,Vector3 scale,Color color)
    {
        var o=GameObject.CreatePrimitive(type); o.name="Makieta";
        DestroyImmediate(o.GetComponent<Collider>());
        o.transform.position=at; o.transform.localScale=scale;
        var m=new Material(unlit); m.SetColor("_BaseColor",color); o.GetComponent<Renderer>().sharedMaterial=m;
        mockups.Add(o);
    }

    void Frame()
    {
        if(solo>0)
        {
            cam.orthographicSize=solo==3?(close?5.15f:6.6f):close?(solo==2?3.6f:3.15f):4.7f;
            cam.transform.rotation=Quaternion.Euler(53,yaw,0);
            cam.transform.position=new Vector3(0,solo==3?1.24f:solo==2?1.58f:.64f,0)-cam.transform.forward*30;
            return;
        }
        float width=close?12:22;
        cam.orthographicSize=Mathf.Max(width/(2*Mathf.Max(cam.aspect,.1f)),close?4.2f:6.5f);
        cam.transform.rotation=Quaternion.Euler(53,yaw,0);
        cam.transform.position=new Vector3(close?-.5f:1,0,close?1.15f:-.6f)-cam.transform.forward*40;
    }

    float last;
    void Update()
    {
        if(Input.GetMouseButtonDown(0)) last=Input.mousePosition.x;
        if(Input.GetMouseButton(0)&&Input.mousePosition.y>Screen.height*.18f){ yaw+=(last-Input.mousePosition.x)*200/Screen.width; last=Input.mousePosition.x; }
        Frame();
    }

    void OnGUI()
    {
        float s=Mathf.Min(Screen.width/900f,Screen.height/412f);
        if((solo==0||solo==3) && buildings && castleLevels!=null && castleLevels.Length==4){
            GUI.matrix=Matrix4x4.TRS(new Vector3(Screen.safeArea.x+10*s,Screen.height-Screen.safeArea.yMax+9*s,0),Quaternion.identity,Vector3.one*s);
            GUI.skin.button.fontSize=18;GUI.skin.button.fontStyle=FontStyle.Bold;
            GUI.backgroundColor=new Color(.13f,.19f,.28f);
            GUI.Box(new Rect(0,0,212,74),"Poziom zamku");
            for(int i=0;i<4;i++){
                GUI.backgroundColor=i==castleIndex?new Color(.25f,.64f,1):new Color(.17f,.22f,.3f);
                if(GUI.Button(new Rect(4+i*51,23,49,46),Levels[i]) && castleIndex!=i){
                    castleIndex=i;Make();
                }
            }
        }
        GUI.matrix=Matrix4x4.TRS(new Vector3(Screen.width*.5f-438*s,Screen.height-67*s),Quaternion.identity,Vector3.one*s);
        GUI.skin.button.fontSize=16; GUI.skin.button.fontStyle=FontStyle.Bold;
        bool Key(int i,string label,bool on=false){ GUI.backgroundColor=on?new Color(.25f,.64f,1):new Color(.17f,.22f,.3f); return GUI.Button(new Rect(i*126,0,120,54),label); }
        if(Key(0,buildings?"Bez budynków":"Budynki",!buildings)){ buildings=!buildings; Make(); }
        if(Key(1,"Nowy kształt")){ seed++; Make(); }
        if(Key(2,close?"Oddal":"Zbliżenie",close)) close=!close;
        if(Key(3,"Obróć")) yaw+=45;
        if(barracks && Key(4,solo==1?"Osada":"Koszary",solo==1)) Solo(1);
        if(tower && Key(5,solo==2?"Osada":"Wieża",solo==2)) Solo(2);
        if(castle && Key(6,solo==3?"Osada":"Zamek",solo==3)) Solo(3);
    }
    void Solo(int kind)
    {
        solo=solo==kind?0:kind; buildings=true; close=solo>0; yaw=0; Make();
    }
}