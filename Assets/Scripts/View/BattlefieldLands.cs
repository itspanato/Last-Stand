using UnityEngine;

// To, co rusza się na mapach z kopalnią, pustynią i wulkanem. Reszta tych map to zwykłe elementy z prefabów.
public sealed partial class Battlefield
{
    static readonly Color32 Sand=new Color32(236,190,116,255), Crust=new Color32(42,28,30,255), Glow=new Color32(255,150,40,255);
    GameArt.Model cart, magma;
    Prop shaft;

    // Szyb przyjmuje barwę właściciela, a lawa zmienia drogi, więc nie należą do stałych elementów mapy.
    bool Moving(GameArt.Model model,Matrix4x4 matrix)
    {
        if(model.name=="Kopalnia-Wozek") cart=model;
        if(model.name=="Wulkan-Lawa") { magma=model; return true; }
        if(model.name!="Kopalnia-Szyb") return false;
        shaft=new Prop { model=model,matrix=matrix,at=new Vector3(matrix.m03,0,matrix.m23) };
        return true;
    }

    void Wonders(Battle b,Vector3 right,Vector3 up,in Rect view)
    {
        if(b.land==Land.Mine) Mine(b,right,up,view);
        else if(b.land==Land.Desert) Sandstorm(b,right,up,view);
        else if(b.land==Land.Volcano) for(int i=0;i<4;i++) Eruption(b,i,right,up,view);
    }

    void Mine(Battle b,Vector3 right,Vector3 up,in Rect view)
    {
        if(shaft.model==null || !Sees(view,shaft.at,10)) return;
        int owner=b.MineOwner;
        var side=owner<0 ? White : Sides[owner];
        stage.Draw(shaft.model,shaft.matrix,owner<0?4:owner);
        stage.Shadow(shaft.at.x,shaft.at.z,3.4f,softness:1);
        float r=Battle.MineRadius;
        marks.Ring(0,0,r+.06f,.34f,Ink,.028f);
        side.a=(byte)(b.MineShut?110:255);
        marks.Ring(0,0,r,.2f,side,.031f,1,owner<0?2:0);
        if(b.MineChallenger>=0) marks.Ring(0,0,r-.32f,.26f,Sides[b.MineChallenger],.034f,b.MineProgress/(float)Battle.MineTicks);
        float since=b.elapsed-b.MineTime;
        if(since>=0 && since<1.2f)
        {
            var flash=side; flash.a=(byte)(170*(1-since/1.2f));
            marks.Disc(0,0,r*Mathf.Min(1,since*2.4f),flash,.026f);
        }
        if(owner<0 || b.MineShut) return;
        // Pełny wózek zjeżdża po torach na plac i wraca po następny ładunek.
        float t=Mathf.Repeat(clock/5,1), way=Mathf.SmoothStep(0,1,Mathf.PingPong(t*2,1));
        if(cart!=null)
        {
            stage.Draw(cart,Matrix4x4.TRS(new Vector3(shaft.at.x,.05f,Mathf.Lerp(shaft.at.z-1.6f,4.6f,way)),Quaternion.Euler(0,90,0),Vector3.one*1.05f),owner);
            stage.Shadow(shaft.at.x,Mathf.Lerp(shaft.at.z-1.6f,4.6f,way),.5f);
        }
        float pay=Mathf.Repeat(b.elapsed,1);
        stage.Draw(coin,Matrix4x4.TRS(shaft.at+new Vector3(1.9f,3.4f+pay*1.4f,-1),Quaternion.Euler(20,0,0),Vector3.one*(.8f*Mathf.Sin(Mathf.PI*Mathf.Sqrt(pay)))));
    }

    // Zasłona piasku i smugi niesione wiatrem. Smugi trzymają się mapy, więc przesunięcie kamery ich nie ciągnie.
    void Sandstorm(Battle b,Vector3 right,Vector3 up,in Rect view)
    {
        bool soon=b.StormWait>0 && b.StormWait<=Battle.StormWarning;
        float level=b.StormLevel, near=soon ? .3f*(1-(b.StormWait-1)/(float)Battle.StormWarning) : 0, power=Mathf.Max(level,near);
        if(power<=0) return;
        float wide=view.width/2, tall=view.height/2*up.z;
        var mid=new Vector3(view.center.x,0,view.center.y);
        var veil=Sand; veil.a=(byte)(92*level+12*near);
        if(level>0) overlay.Face(mid,right*(wide+1),up*(tall+1),veil);
        float w=view.width+16, h=view.height+4;
        int count=Mathf.RoundToInt(90*power);
        for(int i=0;i<count;i++)
        {
            float deep=Hash(i,1), speed=10+16*deep;
            float x=Mathf.Repeat(Hash(i,2)*w+clock*speed-view.center.x,w)-w/2;
            float z=Mathf.Repeat(Hash(i,3)*h+1.4f*Mathf.Sin(clock*.7f+i)-view.center.y,h)-h/2;
            float length=1.2f+3.4f*Hash(i,4), thick=.035f+.1f*deep;
            var at=mid+new Vector3(x,0,z);
            var c=i%4==0 ? new Color32(255,240,200,255) : i%4==1 ? new Color32(196,138,74,255) : Sand;
            c.a=(byte)((70+90*deep)*power);
            overlay.Face(at,right*length,up*thick,c);
            c.a=(byte)(c.a*.45f);
            overlay.Face(at,right*(length*1.35f),up*(thick*2.6f),c);
        }
        // Grubsze kłęby toczą się przy ziemi.
        for(int i=0;i<16*level;i++)
        {
            float x=Mathf.Repeat(Hash(i,7)*w+clock*(6+4*Hash(i,8))-view.center.x,w)-w/2, z=Mathf.Repeat(Hash(i,9)*h-view.center.y,h)-h/2;
            var c=Sand; c.a=(byte)(34*level);
            for(int k=0;k<3;k++) overlay.Face(mid+new Vector3(x+k*.9f,.4f+.25f*Mathf.Sin(clock*2+i+k),z),right*(2.6f-.5f*k),up*(.5f+.28f*k),c);
        }
    }

    void Eruption(Battle b,int i,Vector3 right,Vector3 up,in Rect view)
    {
        var c=b.camps[i];
        float r=Battle.LavaRadius;
        if(!Sees(view,new Vector3(c.x,0,c.z),r+3)) return;
        bool closed=b.Closed(i), next=b.LavaNext==(i&1) && b.LavaWait>0 && b.LavaWait<=Battle.LavaWarning;
        float age=b.LavaAge;
        if(next)
        {
            // Zapowiedź: ziemia pęka i żarzy się coraz mocniej.
            float part=1-(b.LavaWait-1)/(float)Battle.LavaWarning, pulse=.5f+.5f*Mathf.Sin(clock*(5+5*part));
            marks.Disc(c.x,c.z,r,new Color32(230,70,20,(byte)(30+70*part*pulse)),.02f);
            marks.Ring(c.x,c.z,r+.08f,.42f,Ink,.03f);
            marks.Ring(c.x,c.z,r,.28f,Glow,.033f,part);
            for(int k=0;k<9;k++)
            {
                float a=k*.698f+.3f*Hash(k,i), len=r*(.45f+.5f*part), bend=.35f*(Hash(k,3)-.5f);
                Vector3 d=new Vector3(Mathf.Cos(a),0,Mathf.Sin(a)), s=new Vector3(-d.z,0,d.x), o=new Vector3(c.x,.024f,c.z), m=o+d*len*.55f+s*bend*len, e=o+d*len;
                var hot=new Color32(255,140,36,(byte)(120+120*pulse*part));
                marks.Quad(o-s*.1f,o+s*.1f,m+s*.08f,m-s*.08f,hot); marks.Quad(m-s*.08f,m+s*.08f,e,e,hot);
            }
            Sparks(new Vector3(c.x,0,c.z),r*.9f,10+Mathf.RoundToInt(20*part),right,up);
        }
        if(closed)
        {
            float grown=Mathf.SmoothStep(0,1,age/1.4f), size=r*grown*(1+.008f*Mathf.Sin(clock*1.7f+i));
            if(magma!=null) stage.Draw(magma,Matrix4x4.TRS(new Vector3(c.x,.012f,c.z),Quaternion.Euler(0,i*90+clock*1.2f,0),new Vector3(size,1,size)));
            // Obóz stoi na wysepce zastygłej skały.
            marks.Disc(c.TentX,c.TentZ,1.9f*grown,Crust,.03f);
            for(int k=0;k<3;k++)
            {
                float p=Mathf.Repeat(clock*.16f+k/3f,1);
                marks.Ring(c.x,c.z,size*(.2f+.72f*p),.12f,new Color32(255,214,96,(byte)(130*Mathf.Sin(Mathf.PI*p))),.032f,1,k+2);
            }
            for(int k=0;k<12;k++)
            {
                // Bąble pęcznieją i pryskają.
                float t=clock*.5f+k*.618f, life=Mathf.Repeat(t,1), a=k*2.4f+Mathf.Floor(t)*1.7f, q=size*.85f*Mathf.Sqrt(Hash(k,6));
                marks.Disc(c.x+Mathf.Cos(a)*q,c.z+Mathf.Sin(a)*q,.26f*life,life>.85f?Ember:Glow,.036f);
            }
            Sparks(new Vector3(c.x,0,c.z),size*.95f,26,right,up);
            if(age<1.2f)
                for(int k=0;k<30;k++)
                {
                    // Fontanna przy wylaniu.
                    float a=6.283f*Hash(k,2), t=age/1.2f, far=r*.8f*Hash(k,4)*t, high=(3+4*Hash(k,5))*4*t*(1-t)*.6f, s=.2f*(1-t)+.04f;
                    overlay.Face(new Vector3(c.x+Mathf.Cos(a)*far,high,c.z+Mathf.Sin(a)*far),right*s,up*s,k%2==0?Lava:Ember);
                }
        }
        else if(b.LavaRoads>=0 && age<8 && b.LavaChanges>0)
        {
            // Droga stygnie: skorupa pęka, dymi i znika.
            float left=Mathf.Clamp01((8-age)/5);
            marks.Disc(c.x,c.z,r,new Color32(48,34,36,(byte)(225*left)),.02f);
            marks.Ring(c.x,c.z,r*Mathf.Clamp01(1-age/3),.3f,new Color32(255,110,30,(byte)(200*Mathf.Clamp01(1-age/3))),.024f);
            for(int k=0;k<12;k++)
            {
                float life=Mathf.Repeat(clock*.4f+k*.618f,1), s=.16f+.4f*life;
                var at=new Vector3(c.x+r*.8f*(Hash(k,1)*2-1),.2f+2.2f*life,c.z+r*.7f*(Hash(k,2)*2-1));
                overlay.Face(at,right*s,up*s,new Color32(210,200,200,(byte)(70*left*(1-life))));
            }
        }
    }
}
