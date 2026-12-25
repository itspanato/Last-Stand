using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// Rysuje modele grupami. Każdy rodzaj modelu to jedno wywołanie, niezależnie od liczby żołnierzy.
public sealed class Stage
{
    const int Limit=400;
    sealed class Batch
    {
        public readonly Mesh mesh;
        public readonly Material material;
        public readonly List<Matrix4x4[]> matrices=new List<Matrix4x4[]>();
        public readonly List<Vector4[]> looks=new List<Vector4[]>();
        public readonly List<MaterialPropertyBlock> blocks=new List<MaterialPropertyBlock>();
        public int count;
        public Batch(Mesh m,Material a) { mesh=m; material=a; }
        public void Add(in Matrix4x4 matrix,Vector4 look)
        {
            int page=count/Limit;
            if(page==matrices.Count)
            {
                matrices.Add(new Matrix4x4[Limit]);
                looks.Add(new Vector4[Limit]);
                blocks.Add(new MaterialPropertyBlock());
            }
            matrices[page][count%Limit]=matrix;
            looks[page][count++%Limit]=look;
        }
        public void Render()
        {
            for(int page=0;page*Limit<count;page++)
            {
                blocks[page].SetVectorArray(Look,looks[page]);
                var p=new RenderParams(material) { worldBounds=new Bounds(Vector3.zero,Vector3.one*400),
                    matProps=blocks[page], shadowCastingMode=ShadowCastingMode.Off, receiveShadows=false };
                Graphics.RenderMeshInstanced(p,mesh,0,matrices[page],Mathf.Min(Limit,count-page*Limit));
            }
        }
    }
    static readonly int Look=Shader.PropertyToID("_Inst"), Ink=Shader.PropertyToID("_LS_Ink");
    readonly Dictionary<GameArt.Model,Batch> batches=new Dictionary<GameArt.Model,Batch>();
    readonly Batch shadows;

    public Stage(GameArt art) { shadows=new Batch(art.disc,art.shadow); }

    public void Begin()
    {
        foreach(var b in batches.Values) b.count=0;
        shadows.count=0;
    }
    public void Draw(GameArt.Model model,in Matrix4x4 matrix,int team=4,int frame=0,float flash=0,float tint=0)
    {
        if(!batches.TryGetValue(model,out var b)) batches[model]=b=new Batch(model.mesh,model.material);
        b.Add(matrix,new Vector4(team,frame,flash,tint));
    }
    // Światło pada z lewej i z góry, więc cień jest przesunięty w prawo i w dół ekranu.
    public void Shadow(float x,float z,float r,float lift=0,float softness=0) => shadows.Add(Matrix4x4.TRS(
        new Vector3(x+r*.34f+lift*.4f,.018f,z-r*.16f-lift*.25f),Quaternion.identity,new Vector3(r*1.18f,1,r*.8f)),new Vector4(softness,0,0,0));
    public void Render()
    {
        foreach(var b in batches.Values) if(b.count>0) b.Render();
        if(shadows.count>0) shadows.Render();
    }
    public long Triangles { get { long n=0; foreach(var b in batches.Values) n+=b.count*(long)b.mesh.GetIndexCount(0)/3; return n; } }
    public static void Lens(Camera cam) => Shader.SetGlobalFloat(Ink,2*cam.orthographicSize/Mathf.Max(1,cam.pixelHeight));
}
