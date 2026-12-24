using UnityEngine;
using System.Collections.Generic;
public sealed class FootmanPreview:MonoBehaviour {
 [System.Serializable] class Data { public Part[] parts; public float[] frames, scales; }
 [System.Serializable] class Part {public string name;public int parent; public float[] v,n,w;public int[] t,c;}
 public TextAsset clipData, archerData, heavyData, mageData, heroData;
 public Shader toon;
 sealed class Figure {
  public Data data;
  public Transform[] joints;
  public Transform pivot;
 }
 Figure footman,archer,heavy,mage,hero;
 Camera cam;float time,angle=215;bool strike,paused,far,slow;
 Vector3 Vec(float[] a,int i)=>new Vector3(a[i],a[i+1],a[i+2]);
 Quaternion Rot(float[] a,int i){return new Quaternion(a[i],a[i+1],a[i+2],a[i+3]);}
 Mesh Build(Part p){
  int count=p.w.Length;var v=new Vector3[count*2];var n=new Vector3[count*2];
  var colors=new Color32[count*2];var mid=new List<Vector4>();var hi=new List<Vector4>();var tris=new List<int>(p.t);
  for(int j=0;j<count*2;j++){
   int i=j%count,k=i*9;var c=p.c;
   v[j]=Vec(p.v,i*3);n[j]=Vec(p.n,i*3);
   colors[j]=new Color32((byte)c[k],(byte)c[k+1],(byte)c[k+2],255);
   mid.Add(new Vector4(c[k+3]/255f,c[k+4]/255f,c[k+5]/255f,j>=count?p.w[i]:0));
   hi.Add(new Vector4(c[k+6]/255f,c[k+7]/255f,c[k+8]/255f,j>=count?1:0));
  }
  for(int i=p.t.Length-1;i>=0;i--)if(p.w[p.t[i]]>0)tris.Add(p.t[i]+count);
  var mesh=new Mesh{name=p.name,vertices=v,normals=n,colors32=colors};
  mesh.SetUVs(0,mid);mesh.SetUVs(1,hi);mesh.SetTriangles(tris,0);return mesh;
 }
 void Start(){
  Application.targetFrameRate=60;Input.simulateMouseWithTouches=true;
  cam=GetComponent<Camera>();cam.orthographic=true;cam.clearFlags=CameraClearFlags.SolidColor;cam.backgroundColor=new Color(.79f,.84f,.61f);
  footman=Create(clipData);
  archer=Create(archerData);
  if(heavyData)heavy=Create(heavyData);
  if(mageData)mage=Create(mageData);
  if(heroData)hero=Create(heroData);
  RenderSettings.ambientMode=UnityEngine.Rendering.AmbientMode.Flat;RenderSettings.ambientLight=Color.white;
  Debug.Log("Units ready "+footman.joints.Length+" / "+archer.joints.Length+(heavy!=null?" / "+heavy.joints.Length:"")+(mage!=null?" / "+mage.joints.Length:"")+(hero!=null?" / "+hero.joints.Length:""));
 }
 Figure Create(TextAsset clip){
  var data=JsonUtility.FromJson<Data>(clip.text);
  var pivot=new GameObject(clip.name).transform;
  var mat=new Material(toon);var joints=new Transform[data.parts.Length];
  for(int i=0;i<joints.Length;i++){
   var p=data.parts[i];var o=new GameObject(p.name);joints[i]=o.transform;
   o.transform.SetParent(p.parent>=0?joints[p.parent]:pivot,false);
   if(p.v.Length>0){o.AddComponent<MeshFilter>().sharedMesh=Build(p);o.AddComponent<MeshRenderer>().sharedMaterial=mat;}
  }
  var shadow=GameObject.CreatePrimitive(PrimitiveType.Sphere);shadow.transform.localScale=new Vector3(1.3f,.018f,.9f);
  var sm=new Material(Resources.Load<Material>("Valley"));sm.color=new Color(.36f,.42f,.19f);shadow.GetComponent<Renderer>().sharedMaterial=sm;
  shadow.transform.SetParent(pivot,false);
  return new Figure{data=data,joints=joints,pivot=pivot};
 }
 float last;
 void Update(){
  if(Input.GetMouseButtonDown(0))last=Input.mousePosition.x;
  if(Input.GetMouseButton(0)&&Input.mousePosition.y>Screen.height*.18f){angle+=(last-Input.mousePosition.x)*300/Screen.width;last=Input.mousePosition.x;}
  if(!paused)time+=Time.deltaTime*(slow ? .32f : 1)*30;
  cam.orthographicSize=far?(hero!=null?6.2f:mage!=null?5.4f:4.6f):Mathf.Max(1.59f,(hero!=null?6.7f:mage!=null?5.6f:heavy!=null?4.5f:3.55f)/cam.aspect);cam.transform.rotation=Quaternion.Euler(far?53:24,angle,0);
  cam.transform.position=new Vector3(0,.97f,0)-cam.transform.forward*9-cam.transform.up*(far?.4f:.16f);
  var row=new List<Figure>{footman};if(heavy!=null)row.Add(heavy);if(hero!=null)row.Add(hero);row.Add(archer);if(mage!=null)row.Add(mage);
  float gap=row.Count>4?2.1f:row.Count>3?2.05f:row.Count>2?2.05f:2.46f;
  for(int i=0;i<row.Count;i++)Pose(row[i],(i-(row.Count-1)*.5f)*gap);
 }
 void Pose(Figure figure,float offset){
  figure.pivot.position=cam.transform.right*offset;
  var data=figure.data;var joints=figure.joints;
  int duration=strike?data.frames.Length/(7*joints.Length)-26:24;
  float t=time%duration;
  int f=(int)t+(strike?25:0);
  for(int i=0;i<joints.Length;i++){
   int a=(f*joints.Length+i)*7,b=a+joints.Length*7;
   joints[i].localPosition=Vector3.Lerp(Vec(data.frames,a),Vec(data.frames,b),t%1);
   joints[i].localRotation=Quaternion.Slerp(Rot(data.frames,a+3),Rot(data.frames,b+3),t%1);
   if(data.scales!=null && data.scales.Length>0)
    joints[i].localScale=Vector3.Lerp(Vec(data.scales,a/7*3),Vec(data.scales,b/7*3),t%1);
  }
 }
 void OnGUI(){
  float s=Mathf.Min(Screen.width/900f,Screen.height/412f);
  GUI.matrix=Matrix4x4.TRS(new Vector3(Screen.width*.5f-440*s,Screen.height-67*s),Quaternion.identity,Vector3.one*s);
  GUI.skin.button.fontSize=20;GUI.skin.button.fontStyle=FontStyle.Bold;
  bool Key(int i,string label,bool on=false){GUI.backgroundColor=on?new Color(.25f,.64f,1):new Color(.17f,.22f,.3f);return GUI.Button(new Rect(i*147,0,141,54),label);}
  if(Key(0,"Chód",!strike)){strike=false;time=0;paused=false;}
  if(Key(1,"Atak",strike)){strike=true;time=0;paused=false;}
  if(Key(2,paused?"Wznów":"Pauza",paused))paused=!paused;
  if(Key(3,slow?"Tempo 1×":"Zwolnij",slow))slow=!slow;
  if(Key(4,far?"Zbliżenie":"Widok gry",far))far=!far;
  if(Key(5,"Obróć"))angle+=45;
 }
}