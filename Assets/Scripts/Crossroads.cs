using UnityEngine;

public partial class Battlefield
{
    void Crossroads(Geometry g)
    {
        g.Box(0,-.8f,0,220,.3f,220,Water);
        g.Box(0,-.4f,0,55,.62f,55,Grass);
        for(int t=0;t<4;t++)
        {
            float x=Battle.X(t), z=Battle.Z(t);
            g.Round(x,-.1f,z,8.35f,.13f,1,16,Stone);
            g.Round(x,.03f,z,7.9f,.03f,1,16,Sand);
            for(int l=0;l<2;l++)
            {
                var a=new Vector3(x,l*.012f,z);
                var dir=new Vector3(Battle.DX(t,l),0,Battle.DZ(t,l));
                var side=Vector3.Cross(Vector3.up,dir);
                int n=l==0?38:27;
                for(int i=6;i<n;i++)
                {
                    var p=a+dir*i;
                    int tile=i%6==0?Stone:Sand;
                    g.Quad(p-side*2.7f,p+dir-side*2.7f,p+dir+side*2.7f,p+side*2.7f,tile);
                    for(int s=-1;s<=1;s+=2)
                    {
                        var q=p+side*(s*2.85f)+dir*.5f;
                        g.Box(q.x,.02f,q.z,.62f,.16f,.62f,i%5==0?Chalk:Stone);
                    }
                }
            }
            for(int l=0;l<3;l++)
            {
                var p=new Vector3(x,0,z)+new Vector3(Battle.DX(t,l),0,Battle.DZ(t,l))*9;
                g.Round(p.x,.075f,p.z,1,.04f,1,8,Team(t));
            }
        }
        for(int i=0;i<4;i++) CampSite(g,new Camp(i));
        g.Round(0,.1f,0,6,.06f,1,16,Slate);
        g.Round(0,.16f,0,5.6f,.03f,1,16,Stone);
        g.Round(0,.19f,0,3.8f,.02f,1,16,Chalk);
        g.Round(0,.21f,0,3.45f,.02f,1,16,Stone);
        g.Round(0,.23f,0,1.3f,.03f,1,8,Gold);
        for(int i=0;i<800;i++)
        {
            float x=Range(-27,27),z=Range(-27,27),a=Mathf.Abs(x),b=Mathf.Abs(z);
            if((a>21 && b<5) || (b>21 && a<5)) continue;
            if(Mathf.Abs(a-19)<4 || Mathf.Abs(b-19)<4 || Mathf.Abs(a-b)<6) continue;
            float h=Range(.65f,1.45f);
            g.Round(x,-.12f,z,h,.08f,1,6,Moss);
            if(i%5==0) g.Round(x,-.05f,z,.65f,.7f,.5f,6,Slate);
            else
            {
                g.Box(x,.36f,z,.23f,.94f,.23f,Bark);
                g.Round(x,.32f,z,h*.65f,h*1.35f,.06f,6,Pine);
                g.Round(x,.32f+h*.62f,z,h*.52f,h*1.2f,.04f,6,i%9==0?Rust:Leaf);
            }
        }
    }

    void FrontBars(Battle b,Vector3 right,Vector3 up)
    {
        CampMarkers(b,right,up);
        for(int t=0;t<4;t++)
        {
            bool live=b.hp[t]>0;
            if(castles[t].activeSelf!=live) castles[t].SetActive(live);
            if(live) Bar(new Vector3(Battle.X(t),6.3f,Battle.Z(t)),right*5,up*.55f,b.hp[t]/(float)b.CastleMax(t),t);
            for(int l=0;l<3;l++)
            {
                int i=b.Slot(t,l);
                bool standing=b.gateHp[i]>0;
                if(barracks[i].activeSelf!=standing) barracks[i].SetActive(standing);
                if(rubble[i].activeSelf==standing) rubble[i].SetActive(!standing);
                var p=new Vector3(Battle.GX(t,l),0,Battle.GZ(t,l));
                if(standing) Bar(p+Vector3.up*3,right*3.5f,up*.42f,b.gateHp[i]/(float)b.BarracksMax(t),t);
                if(t==0 && l==b.lane) Ring(p+Vector3.up*.14f,2.4f,.19f,Gold,1);
            }
        }
    }
}
