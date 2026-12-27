using UnityEngine;
using UnityEngine.Rendering;

// Śnieżyca: zasłona zamieci nad miejscami, których gracz nie widzi, i śnieg niesiony wiatrem.
// Co jest widoczne, liczą zasady (Battle.Sees). Tu ukrywamy resztę i zmiękczamy brzeg zasłony.
public sealed partial class Battlefield
{
    static readonly Color32 Gale=new Color32(122,146,180,255), Flurry=new Color32(196,212,232,255);
    Battle watched;
    readonly int[] settler=new int[4];
    int fogMask=-1;

    // Widać to, co jest w kadrze i nie ginie w zamieci. Duże rzeczy widać, gdy wystaje choćby ich brzeg.
    bool Sees(in Rect v,Vector3 p,float reach) => Near(v,p,reach) && (!Foggy || (reach<4 ? watched.Sees(0,p.x,p.z) : watched.Sees(0,p.x,p.z,Battle.BuildingWide)));
    bool Foggy => watched!=null && watched.Blind;
    bool Lost(float x,float z) => Foggy && !watched.Sees(0,x,z);
    // Wieża, chaty i płoty rywala znikają razem z jego zamkiem.
    bool Buried(int corner) => Foggy && corner>=0 && corner<4 && !watched.SeesCastle(0,settler[corner]);
    // Odkryta albo zasłonięta osada wymaga nowego rysunku stałych elementów.
    void Watch(Battle b)
    {
        watched=b;
        int mask=0;
        for(int t=0;t<b.Sides;t++)
        {
            settler[b.Place(t)]=t;
            if(!b.Blind || b.SeesCastle(0,t)) mask|=1<<t;
        }
        if(mask!=fogMask) { fogMask=mask; stale=true; }
    }

    // ── Zasłona ─────────────────────────────────────────────────────────
    // Siatka co metr nad całym polem walki i szeroki kołnierz poza nim. Zmieniają się tylko barwy.
    const int VeilHalf=34, VeilSide=2*VeilHalf+3;
    const float VeilSpeed=3.2f;
    Mesh veilMesh;
    Material veilMaterial;
    float[] veilGoal, veilNow, veilRaw;
    Color32[] veilColors;
    int veilStamp=-1;
    Battle veilBattle;
    static float VeilAt(int i) => i==0 ? -110 : i==VeilSide-1 ? 110 : i-1-VeilHalf;

    void MakeVeil()
    {
        int n=VeilSide*VeilSide;
        veilGoal=new float[n]; veilNow=new float[n]; veilRaw=new float[n]; veilColors=new Color32[n];
        var points=new Vector3[n]; var tris=new int[(VeilSide-1)*(VeilSide-1)*6];
        for(int j=0;j<VeilSide;j++) for(int i=0;i<VeilSide;i++) points[j*VeilSide+i]=new Vector3(VeilAt(i),.05f,VeilAt(j));
        for(int j=0,k=0;j<VeilSide-1;j++) for(int i=0;i<VeilSide-1;i++)
        {
            int a=j*VeilSide+i, c=a+VeilSide;
            tris[k++]=a; tris[k++]=c; tris[k++]=c+1; tris[k++]=a; tris[k++]=c+1; tris[k++]=a+1;
        }
        veilMesh=new Mesh { name="Zamieć" };
        veilMesh.MarkDynamic();
        veilMesh.SetVertices(points); veilMesh.SetColors(veilColors); veilMesh.SetTriangles(tris,0);
        veilMesh.bounds=new Bounds(Vector3.zero,Vector3.one*400);
        // Nad wojskiem i drzewami, ale pod paskami zdrowia i płatkami śniegu.
        veilMaterial=new Material(art.overlay) { name="Zamieć",renderQueue=art.overlay.renderQueue-1 };
    }
    void DropVeil()
    {
        foreach(var o in new Object[]{ veilMesh,veilMaterial })
            if(o) { if(Application.isPlaying) Object.Destroy(o); else Object.DestroyImmediate(o); }
        veilMesh=null; veilMaterial=null;
    }
    void AimVeil(Battle b)
    {
        for(int j=0;j<VeilSide;j++) for(int i=0;i<VeilSide;i++)
        {
            // Wierzchołek leży na styku czterech pól.
            float x=VeilAt(i), z=VeilAt(j), n=0;
            for(int k=0;k<4;k++) if(!b.Sees(0,x+(k%2==0?-.5f:.5f),z+(k<2?-.5f:.5f))) n+=.25f;
            veilRaw[j*VeilSide+i]=n;
        }
        for(int j=0;j<VeilSide;j++) for(int i=0;i<VeilSide;i++)
        {
            float sum=0; int count=0;
            for(int q=Mathf.Max(0,j-1);q<=Mathf.Min(VeilSide-1,j+1);q++) for(int p=Mathf.Max(0,i-1);p<=Mathf.Min(VeilSide-1,i+1);p++) { sum+=veilRaw[q*VeilSide+p]; count++; }
            veilGoal[j*VeilSide+i]=sum/count;
        }
    }
    float Cover(float x,float z)
    {
        int i=Mathf.Clamp(Mathf.RoundToInt(x)+VeilHalf+1,0,VeilSide-1), j=Mathf.Clamp(Mathf.RoundToInt(z)+VeilHalf+1,0,VeilSide-1);
        return veilNow[j*VeilSide+i];
    }

    void Blizzard(Battle b,Vector3 right,Vector3 up,in Rect view)
    {
        if(veilMesh==null) MakeVeil();
        // Po meczu i po upadku gracza zasłona się rozwiewa.
        int now=b.FogStamp*4+(b.Ended?1:0)+(!b.Alive(0)?2:0);
        bool fresh=veilBattle!=b;
        if(fresh || now!=veilStamp) { AimVeil(b); veilStamp=now; veilBattle=b; }
        float step=fresh ? 1 : VeilSpeed*Mathf.Min(.1f,Time.unscaledDeltaTime);
        // Co klatkę zmienia się co drugi rząd: różnicy nie widać, a telefon liczy połowę mniej.
        int skip=fresh ? 1 : 2;
        step*=skip;
        for(int j=fresh ? 0 : Time.frameCount%2;j<VeilSide;j+=skip)
        {
            float z=VeilAt(j);
            for(int i=0;i<VeilSide;i++)
            {
                int k=j*VeilSide+i;
                float v=veilNow[k]=Mathf.MoveTowards(veilNow[k],veilGoal[k],step);
                if(v<=0) { veilColors[k].a=0; continue; }
                // Kłęby płyną z wiatrem, więc zasłona nigdy nie jest płaska.
                float x=VeilAt(i), roll=.5f+.5f*Mathf.Sin(x*.31f-clock*1.5f+1.7f*Mathf.Sin(z*.23f+clock*.3f))*Mathf.Cos(z*.37f+x*.11f-clock*.4f);
                var c=Color32.Lerp(Gale,Flurry,roll*.55f);
                c.a=(byte)(255*Mathf.SmoothStep(0,1,v)*(.93f-.09f*roll));
                veilColors[k]=c;
            }
        }
        veilMesh.SetColors(veilColors);
        Graphics.RenderMesh(new RenderParams(veilMaterial) { worldBounds=veilMesh.bounds,shadowCastingMode=ShadowCastingMode.Off,receiveShadows=false },veilMesh,0,Matrix4x4.identity);

        // Smugi trzymają się mapy, więc przesunięcie kamery ich nie ciągnie. Przy wojsku śnieg jest rzadszy.
        var mid=new Vector3(view.center.x,0,view.center.y);
        float w=view.width+16, h=view.height+4;
        for(int i=0;i<110;i++)
        {
            float deep=Hash(i,1), speed=9+15*deep;
            float x=Mathf.Repeat(Hash(i,2)*w+clock*speed-view.center.x,w)-w/2;
            float z=Mathf.Repeat(Hash(i,3)*h-clock*(1.2f+1.6f*deep)+1.2f*Mathf.Sin(clock*.8f+i)-view.center.y,h)-h/2;
            var at=mid+new Vector3(x,0,z);
            float cover=Cover(at.x,at.z), length=.5f+2.4f*Hash(i,4)*(.4f+.6f*cover), thick=.03f+.06f*deep;
            var c=White; c.a=(byte)((38+70*deep)*(.42f+.58f*cover));
            overlay.Face(at,right*length-up*(length*.1f),up*thick,c);
        }
        for(int i=0;i<90;i++)
        {
            // Pojedyncze płatki.
            float deep=Hash(i,11), x=Mathf.Repeat(Hash(i,12)*w+clock*(4+5*deep)-view.center.x,w)-w/2, z=Mathf.Repeat(Hash(i,13)*h-clock*(2.4f+2*deep)+.6f*Mathf.Sin(clock*1.7f+i)-view.center.y,h)-h/2;
            float s=.045f+.05f*deep;
            overlay.Face(mid+new Vector3(x,0,z),right*s,up*s,new Color32(255,255,255,(byte)(120+110*deep)));
        }
    }

    // Obóz w zamieci: stoi namiot tego, kto trzymał go ostatnio.
    bool Forgotten(Battle b,int i)
    {
        if(!b.Blind || b.SeesCamp(0,i)) return false;
        var c=b.camps[i];
        int owner=b.KnownCamp(0,i);
        Place(tent,c.TentX,c.TentZ,owner<0?4:owner,1,1.7f);
        return true;
    }
}
