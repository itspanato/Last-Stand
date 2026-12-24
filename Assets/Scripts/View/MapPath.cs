using UnityEngine;

// Droga, rzeka albo plac. Punkty to (x, z) w metrach. Jeden punkt daje koło o średnicy width.
public sealed class MapPath : MonoBehaviour
{
    public enum Kind { Road, Water, Paving }
    public Kind kind;
    public float width=5.4f;
    [Tooltip("Gładka krzywa zamiast łamanej")] public bool smooth;
    [Tooltip("Postrzępienie brzegu w metrach")] public float rough=.35f;
    public Vector2[] points=new Vector2[0];

    void OnDrawGizmos()
    {
        Gizmos.color=kind==Kind.Road ? new Color(1,.7f,.2f) : kind==Kind.Water ? Color.cyan : Color.white;
        for(int i=0;i<points.Length;i++)
        {
            var p=new Vector3(points[i].x,.1f,points[i].y);
            Gizmos.DrawWireSphere(p,width*.5f);
            if(i>0) Gizmos.DrawLine(new Vector3(points[i-1].x,.1f,points[i-1].y),p);
        }
    }

    public Vector2[] Line()
    {
        if(!smooth || points.Length<3) return points;
        const int n=8;
        var line=new Vector2[(points.Length-1)*n+1];
        for(int i=0;i<points.Length-1;i++)
        {
            Vector2 a=points[Mathf.Max(0,i-1)],b=points[i],c=points[i+1],d=points[Mathf.Min(points.Length-1,i+2)];
            for(int k=0;k<n;k++)
            {
                float t=k/(float)n,t2=t*t,t3=t2*t;
                line[i*n+k]=.5f*(2*b+(c-a)*t+(2*a-5*b+4*c-d)*t2+(3*b-a-3*c+d)*t3);
            }
        }
        line[line.Length-1]=points[points.Length-1];
        return line;
    }
}
