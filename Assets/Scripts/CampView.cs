using UnityEngine;

public partial class Battlefield
{
    static void CampSite(Geometry g,Camp c)
    {
        float x=c.TentX,z=c.TentZ;
        g.Round(x,-.1f,z,2.52f,.18f,1,12,Shade);
        g.Round(x,.08f,z,2.24f,.08f,1,12,Sand);
        g.Round(x-.6f,.16f,z,1.35f,.48f,.94f,8,Bark);
        g.Round(x-.6f,.64f,z,1.57f,1.59f,.08f,8,Chalk);
        g.Box(x-.6f,.64f,z-1.11f,.65f,.92f,.27f,Ink);
        g.Box(x+1.12f,1.65f,z,.13f,3.2f,.13f,Bark);
        g.Box(x+1.12f,3.28f,z,.24f,.24f,.24f,Gold);
        for(int i=0;i<3;i++)
            g.Round(x+.68f+i*.41f,.17f,z-.87f,.21f,.31f+.13f*i,1,8,Gold);
    }

    void CampMarkers(Battle b,Vector3 right,Vector3 up)
    {
        foreach(var c in b.camps)
        {
            int color=c.Owner<0?White:Team(c.Owner);
            var p=new Vector3(c.TentX,2.65f,c.TentZ)+right*1.12f;
            Face(bars,p-right*1.25f,right*1.25f,up*.55f,Ink);
            Face(bars,p-right*1.25f+Vector3.Cross(up,right)*.02f,right*1.15f,up*.45f,color);
            var road=new Vector3(c.x,.125f,c.z);
            Ring(road,Camp.Radius,.10f,c.Contested?Violet:color,1);
            if(c.Challenger>=0)
                Bar(p+up*.94f-right*1.2f,right*3.4f,up*.39f,c.Progress/(float)Camp.CaptureTicks,c.Challenger);
            if(c.Owner>=0 && c.Payment<20 && !c.Contested && c.Challenger<0)
                Face(bars,p+up*(.9f+c.Payment*.05f),right*.19f,up*.21f,Gold);
        }
    }
}
