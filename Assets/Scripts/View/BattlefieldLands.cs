using UnityEngine;

// To, co rusza się na mapach z kopalnią, pustynią, wulkanem i Rozdarciem. Reszta tych map to zwykłe elementy z prefabów.
public sealed partial class Battlefield
{
    static readonly Color32 Sand=new Color32(236,190,116,255), Crust=new Color32(42,28,30,255), Glow=new Color32(255,150,40,255);
    GameArt.Model cart, magma, chasm;
    Prop shaft;

    // Szyb przyjmuje barwę właściciela, a lawa zmienia drogi, więc nie należą do stałych elementów mapy.
    bool Moving(GameArt.Model model,Matrix4x4 matrix)
    {
        if(model.name=="Kopalnia-Wozek") cart=model;
        if(model.name=="Wulkan-Lawa") { magma=model; return true; }
        if(model.name=="Rozdarcie-Otchlan") { chasm=model; return true; }
        if(model.name!="Kopalnia-Szyb") return false;
        shaft=new Prop { model=model,matrix=matrix,at=new Vector3(matrix.m03,0,matrix.m23) };
        return true;
    }

    void Wonders(Battle b,Vector3 right,Vector3 up,in Rect view)
    {
        if(b.land==Land.Mine) Mine(b,right,up,view);
        else if(b.land==Land.Desert) Sandstorm(b,right,up,view);
        else if(b.land==Land.Volcano) for(int i=0;i<4;i++) Eruption(b,i,right,up,view);
        else if(b.land==Land.Rift) Rift(b,right,up,view);
        else if(b.land==Land.Blizzard) Blizzard(b,right,up,view);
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
        var veil=Sand; veil.a=(byte)(56*level+10*near);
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
            c.a=(byte)((55+75*deep)*power);
            overlay.Face(at,right*length,up*thick,c);
            c.a=(byte)(c.a*.45f);
            overlay.Face(at,right*(length*1.35f),up*(thick*2.6f),c);
        }
        // Grubsze kłęby toczą się przy ziemi.
        for(int i=0;i<16*level;i++)
        {
            float x=Mathf.Repeat(Hash(i,7)*w+clock*(6+4*Hash(i,8))-view.center.x,w)-w/2, z=Mathf.Repeat(Hash(i,9)*h-view.center.y,h)-h/2;
            var c=Sand; c.a=(byte)(24*level);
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

    // ── Rozdarcie ───────────────────────────────────────────────────────
    static readonly Color32 Rifted=new Color32(190,84,255,255), Pale=new Color32(238,196,255,255), Abyss=new Color32(24,14,38,255), Calm=new Color32(255,214,92,255);
    // Drżenie obrazu tuż po wstrząsie, w metrach. W pauzie obraz stoi.
    public static Vector2 Tremble(Battle b)
    {
        float age=b.elapsed-b.QuakeTime;
        if(b.land!=Land.Rift || age<0 || age>1.1f) return Vector2.zero;
        float force=.3f*(1-age/1.1f)*(1-age/1.1f);
        return new Vector2(Mathf.Sin(age*71),Mathf.Sin(age*89+1))*force;
    }
    void Rift(Battle b,Vector3 right,Vector3 up,in Rect view)
    {
        float age=b.elapsed-b.QuakeTime, part=b.QuakeWait<=Battle.QuakeWarning ? 1-(b.QuakeWait-1)/(float)Battle.QuakeWarning : 0;
        float pulse=.5f+.5f*Mathf.Sin(clock*(4+6*part)), burst=age>=0 ? Mathf.Clamp01(1-age/1.6f) : 0;
        Chasm(b,right,up,view,age,part,pulse,burst);
        if(part<=0 && burst<=0) return;
        for(int t=0;t<4;t++)
        {
            if(!b.Alive(t)) continue;
            // Złoty krąg: ta strona zburzyła budynek i ziemia ją oszczędzi. Fioletowy: ziemia uderzy.
            bool safe=burst>0 ? b.spared[t] : b.mercy[t];
            if(b.hp[t]>0) Tremor(b,b.HomeX(t),b.HomeZ(t),3.7f,safe,part,pulse,burst,age,t,right,up,view);
            for(int l=0;l<3;l++) if(b.gateHp[b.Slot(t,l)]>0 || burst>0 && !safe) Tremor(b,b.GateAtX(t,l),b.GateAtZ(t,l),2.2f,safe,part,pulse,burst,age,4+t*3+l,right,up,view);
        }
    }
    void Chasm(Battle b,Vector3 right,Vector3 up,in Rect view,float age,float part,float pulse,float burst)
    {
        // Dno rośnie w chwili wstrząsu. Pęknięcia sięgają dalej niż miejsce, które rani.
        float before=Mathf.Max(1.1f,Battle.RiftSize(b.Quakes-1)), r=b.Quakes==0 ? 1.1f : Mathf.Lerp(before,b.RiftRadius,Mathf.SmoothStep(0,1,age/.5f));
        if(!Sees(view,Vector3.zero,r+8)) return;
        if(chasm!=null) stage.Draw(chasm,Matrix4x4.TRS(new Vector3(0,.012f,0),Quaternion.Euler(0,b.Quakes*37,0),new Vector3(r,1,r)));
        byte glow=(byte)(110+60*pulse*part+85*burst);
        for(int k=0;k<9;k++)
        {
            float a=k*.698f+.35f*Hash(k,2), reach=1.4f+(1.2f+.34f*b.Quakes)*(.6f+.8f*Hash(k,5))+1.2f*burst;
            var at=new Vector3(Mathf.Cos(a),0,Mathf.Sin(a))*(r*.96f);
            for(int j=0;j<4;j++)
            {
                a+=(Hash(k*7+j,3)-.5f)*1.1f;
                var way=new Vector3(Mathf.Cos(a),0,Mathf.Sin(a)); var side=new Vector3(-way.z,0,way.x); var next=at+way*(reach/4);
                float w=.17f*(1-j/4f), v=.17f*(1-(j+1)/4f);
                Vector3 low=new Vector3(0,.026f,0), high=new Vector3(0,.031f,0);
                marks.Quad(at+low-side*(w+.05f),at+low+side*(w+.05f),next+low+side*(v+.03f),next+low-side*(v+.03f),Abyss);
                var c=j%2==0?Rifted:Pale; c.a=glow;
                marks.Quad(at+high-side*w*.6f,at+high+side*w*.6f,next+high+side*v*.6f,next+high-side*v*.6f,c);
                at=next;
            }
        }
        if(part>0)
        {
            // Zapowiedź pokazuje, dokąd sięgnie następny wstrząs.
            float far=Battle.RiftSize(b.Quakes+1);
            marks.Disc(0,0,far,new Color32(170,60,230,(byte)(26+44*part*pulse)),.024f);
            marks.Ring(0,0,far+.08f,.4f,Ink,.034f);
            marks.Ring(0,0,far,.27f,Rifted,.037f,part);
        }
        if(burst>0)
        {
            float run=Mathf.Clamp01(age/1.1f);
            marks.Ring(0,0,r+16*run,1.1f*(1-run)+.08f,new Color32(226,160,255,(byte)(200*(1-run))),.04f);
            for(int k=0;k<34;k++)
            {
                // Odłamki i światło buchają ze szczelin.
                float a=6.283f*Hash(k,2), t=Mathf.Clamp01(age/1.3f), d=r*Mathf.Sqrt(Hash(k,4))*(1+.3f*t), high=(3+5*Hash(k,5))*4*t*(1-t)*.6f, s=.24f*(1-t)+.03f;
                overlay.Face(new Vector3(Mathf.Cos(a)*d,high,Mathf.Sin(a)*d),right*s,up*s,k%3==0?Abyss:k%3==1?Rifted:Pale);
            }
        }
        // Iskry wciąż unoszą się znad szczelin.
        for(int k=0;k<10+Mathf.RoundToInt(14*part);k++)
        {
            float t=clock*.35f+k*.618f, p=Mathf.Repeat(t,1), a=k*2.4f+Mathf.Floor(t)*1.3f, d=r*Mathf.Sqrt(Hash(k,7)), s=.085f*Mathf.Sin(Mathf.PI*p);
            overlay.Face(new Vector3(Mathf.Cos(a)*d,.1f+2.4f*p,Mathf.Sin(a)*d),right*s,up*s,k%3==0?Pale:Rifted);
        }
    }
    void Tremor(Battle b,float x,float z,float r,bool safe,float part,float pulse,float burst,float age,int seed,Vector3 right,Vector3 up,in Rect view)
    {
        if(!Sees(view,new Vector3(x,0,z),r+2)) return;
        var c=safe?Calm:Rifted;
        if(part>0)
        {
            c.a=(byte)(120+110*pulse);
            marks.Ring(x,z,r,.2f,c,.036f,1,safe?0:3);
            return;
        }
        if(safe)
        {
            c.a=(byte)(230*burst);
            marks.Ring(x,z,r*(1+.25f*(1-burst)),.3f*burst+.05f,c,.036f);
            return;
        }
        for(int k=0;k<5;k++)
        {
            // Pęknięcia pod murami.
            float a=k*1.257f+Hash(seed,k), len=r*(.7f+.5f*Hash(k,seed+1));
            Vector3 way=new Vector3(Mathf.Cos(a),0,Mathf.Sin(a)), side=new Vector3(-way.z,0,way.x), from=new Vector3(x,.034f,z)+way*r*.45f, to=from+way*len;
            var hot=Rifted; hot.a=(byte)(230*burst);
            marks.Quad(from-side*.13f,from+side*.13f,to,to,hot);
        }
        for(int k=0;k<22;k++)
        {
            // Drobny gruz sypie się spod murów i odskakuje od ziemi.
            float a=6.283f*Hash(k,seed+2), p=Mathf.Clamp01(age/(.7f+.8f*Hash(k,seed+3))), s=(.06f+.09f*Hash(k,seed+4))*(1-p), high=(.8f+1.8f*Hash(k,seed))*4*p*(1-p);
            var d=k%4==0?Rifted:k%4==1?Abyss:new Color32(214,202,210,255);
            overlay.Face(new Vector3(x+Mathf.Cos(a)*r*(.65f+.7f*p),.1f+high,z+Mathf.Sin(a)*r*(.65f+.6f*p)),right*s,up*s,d);
        }
    }
}
