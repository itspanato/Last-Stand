using System.Collections.Generic;
using UnityEngine;

// Drzewo zachowuje położenie, obrót i rozmiar z MapLayout. Każdy wariant
// powstaje tylko raz, potem Stage rysuje cały zagajnik przez instancing.
public static class Grove
{
    static readonly Dictionary<(Race,string),GameArt.Model> trees=new Dictionary<(Race,string),GameArt.Model>();

    public static GameArt.Model Tree(GameArt art,Race race,string originalName)
    {
        if(trees.TryGetValue((race,originalName),out var tree) && tree.mesh && tree.material) return tree;
        var source=art[originalName];
        int variant=originalName switch {
            "Drzewo-A"=>0, "Drzewo-B"=>1, "Drzewo-Jesien"=>2,
            "Swierk-A"=>3, "Swierk-B"=>4, "Swierk-Maly"=>5, _=>-1
        };
        if(variant<0 || race==Race.Humans) return source;
        palette=(Texture2D)source.material.GetTexture("_Palette");
        var shape=new Shape();
        switch(race)
        {
            case Race.Demons: shape.Snag(variant); break;
            case Race.Fungi: shape.Colony(variant); break;
            case Race.Stones: shape.Tor(variant); break;
            case Race.Undead: if(variant<3) shape.Willow(variant); else shape.Spire(variant); break;
            case Race.Makers: if(variant<3) shape.Pollard(variant); else shape.Mast(variant); break;
            case Race.Swarm: shape.Brood(variant); break;
            case Race.Net: shape.Pylon(variant); break;
            case Race.Hunters: shape.Dusk(variant); break;
            case Race.Bodiless: shape.Shards(variant); break;
            case Race.Paladins: if(variant<3) shape.Column(variant); else shape.Cypress(variant); break;
            case Race.Moon: shape.Moonwood(variant); break;
            default: return source;
        }
        string name=originalName+"-"+race;
        return trees[(race,originalName)]=new GameArt.Model {
            name=name, mesh=shape.Build(name,source.mesh.bounds), material=source.material
        };
    }

    // UV0.x z Paleta.asset (kolumna minus cztery). ModelImport zachowuje te
    // indeksy przy dodawaniu kolorów. Zero jest zastrzeżone dla barwy strony.
    const int Dark=5, Coral=9, Ochre=20, Violet=32, Flame=46, Char=50, Granite=51, Pine=53,
        Root=58, Stem=59, Venom=61, Cream=62, Gill=63, Basalt=65, Rune=66, Slate=67,
        Bark=60, Ashen=38, Tomb=77, TombDark=78, Plank=7, Timber=16, Gilt=10, Moss=21;
    // Barwy nowszych ras szukane po środkowym tonie, bo ich miejsce zależy od kolejności importu.
    static Texture2D palette;
    static readonly Dictionary<int,int> found=new Dictionary<int,int>();
    static int Tone(int hex)
    {
        if(found.TryGetValue(hex,out int known)) return known;
        int best=5, least=int.MaxValue;
        for(int c=5;c<palette.width;c++)
        {
            var q=(Color32)palette.GetPixel(c,1);
            int r=q.r-(hex>>16), g=q.g-(hex>>8&255), b=q.b-(hex&255), d=r*r+g*g+b*b;
            if(d<least) { least=d; best=c; }
        }
        return found[hex]=best-4;
    }
    static readonly Vector3 Up=Vector3.up;
    static Vector3 Radial(float a) => new Vector3(Mathf.Cos(a),0,Mathf.Sin(a));

    sealed class Shape
    {
        readonly List<Vector3> pos=new List<Vector3>(), normals=new List<Vector3>();
        readonly List<Vector4> uv=new List<Vector4>();
        readonly List<int> indices=new List<int>();
        readonly Dictionary<Vector3,int> hull=new Dictionary<Vector3,int>();

        // Widoczna powierzchnia ma płaskie ściany, kontur potrzebuje wspólnych
        // wierzchołków i uśrednionych normalnych, jak w ModelImport.
        int Vertex(Vector3 p,Vector3 normal,Vector4 look)
        {
            pos.Add(p); normals.Add(normal); uv.Add(look);
            return pos.Count-1;
        }
        int Outline(Vector3 p,Vector3 normal)
        {
            if(hull.TryGetValue(p,out int i)) normals[i]+=normal;
            else hull[p]=i=Vertex(p,normal,new Vector4(1,0,.016f,1));
            return i;
        }
        void Face(Vector3 a,Vector3 b,Vector3 c,int color,bool outline=true)
        {
            var n=Vector3.Cross(b-a,c-a).normalized;
            var look=new Vector4(color,0,0,0);
            indices.Add(Vertex(a,n,look)); indices.Add(Vertex(b,n,look)); indices.Add(Vertex(c,n,look));
            if(!outline) return;
            indices.Add(Outline(a,n)); indices.Add(Outline(c,n)); indices.Add(Outline(b,n));
        }
        public Mesh Build(string name,Bounds original)
        {
            float radius=0,height=0;
            foreach(var p in pos)
            {
                radius=Mathf.Max(radius,p.x*p.x+p.z*p.z);
                height=Mathf.Max(height,p.y);
            }
            float w=Mathf.Max(original.extents.x,original.extents.z)/Mathf.Sqrt(radius), h=original.max.y/height;
            for(int i=0;i<pos.Count;i++)
            {
                pos[i]=Vector3.Scale(pos[i],new Vector3(w,h,w));
                normals[i]=Vector3.Scale(normals[i],new Vector3(1/w,1/h,1/w)).normalized;
            }
            var mesh=new Mesh { name=name, hideFlags=HideFlags.DontSave };
            mesh.SetVertices(pos); mesh.SetNormals(normals); mesh.SetUVs(0,uv); mesh.SetTriangles(indices,0);
            mesh.UploadMeshData(true);
            return mesh;
        }

        static Vector3[] Ring(Vector3 center,float radius,int count,float phase=0,float flute=0)
        {
            var loop=new Vector3[count];
            for(int i=0;i<count;i++)
                loop[i]=center+Radial(phase+i*(2*Mathf.PI/count))*(radius*(i%2==0?1+flute:1-flute));
            return loop;
        }
        void Band(Vector3[] lo,Vector3[] hi,int color,int alternate=0)
        {
            for(int i=0;i<lo.Length;i++)
            {
                int j=(i+1)%lo.Length, tone=i%2==0 || alternate==0?color:alternate;
                Face(lo[i],hi[i],hi[j],tone); Face(lo[i],hi[j],lo[j],tone);
            }
        }
        void Tip(Vector3[] ring,Vector3 tip,int color,bool outline=true)
        {
            for(int i=0;i<ring.Length;i++) Face(ring[i],tip,ring[(i+1)%ring.Length],color,outline);
        }

        // Złamane gałęzie mają przekrój prostopadły do osi, także przy ziemi.
        void Limb(Vector3 a,Vector3 b,Vector3 end,float r,bool broken=false,int bark=Char)
        {
            var rot=Quaternion.FromToRotation(Up,end-a);
            Vector3[] Section(Vector3 p,float w)
            {
                var ring=Ring(Vector3.zero,w,5);
                for(int i=0;i<ring.Length;i++) ring[i]=p+rot*ring[i];
                return ring;
            }
            var elbow=Section(b,r*.59f);
            Band(Section(a,r),elbow,bark);
            if(!broken) { Tip(elbow,end,bark); return; }
            var splinter=Section(end,r*.38f);
            Band(elbow,splinter,Char);
            Tip(splinter,end,Flame);
        }

        public void Snag(int v)
        {
            float turn=.65f*v;
            var tilt=Radial(turn)*.14f;
            var foot=Ring(Up*-.04f,.37f,8,turn,.19f);
            var low=Ring(Up*.32f,.21f,8,turn);
            var mid=Ring(Up*1.04f-tilt,.16f,8,turn);
            var high=Ring(Up*1.65f+tilt,.12f,8,turn);
            var crown=Ring(Up*2.08f-tilt*.3f,.095f,8,turn);
            for(int i=0;i<crown.Length;i++) crown[i]+=Up*(i%2==0?.07f:-.04f);
            Band(foot,low,Char,Dark); Band(low,mid,Char); Band(mid,high,Char);
            Band(high,crown,Char); Tip(crown,Up*2.07f-tilt*.3f,Flame);
            // Rozżarzone szczeliny biegną wzdłuż krawędzi kory.
            for(int i=1;i<8;i+=4)
            {
                var d=Radial(turn+i*Mathf.PI/4)*.014f;
                Face(low[i]+d,mid[i]+d,Vector3.Lerp(mid[i],mid[i+1],.38f)+d,Flame,false);
                Face(mid[i]+d,high[i]+d,Vector3.Lerp(mid[i],mid[i+1],.38f)+d,Flame,false);
            }
            // Nasady konarów leżą na łamanej osi pnia.
            var joints=new[] {
                Up*.81f-tilt*.68f, Up*1.04f-tilt, Up*1.29f-tilt*.18f,
                Up*1.52f+tilt*.57f, Up*1.79f+tilt*.58f
            };
            for(int i=0;i<joints.Length;i++)
            {
                float a=i*2.4f+turn;
                var dir=Radial(a);
                Limb(Up*.23f,dir*.4f+Up*.12f,Radial(a+.24f)*(.7f+.07f*(i%3))-Up*.035f,.17f);
                float y=joints[i].y;
                var elbow=dir*(.53f-.033f*i)+Up*(y+.12f+.075f*((i+v)%3));
                var end=Radial(a+.24f)*(.84f-.07f*i)+Up*(y+.55f+.17f*((v+i)%3));
                Limb(joints[i],elbow,end,.126f-.011f*i,(i+v)%2==0);
                Limb(elbow,Radial(a-.26f)*(.72f-.042f*i)+Up*(elbow.y+.02f),
                    Radial(a-.48f)*(.97f-.04f*i)+Up*(y+.44f+.115f*((i+v)%2)),.058f);
            }
        }

        // Martwa wierzba na cmentarzu: gałęzie wyginają się i zwisają aż do ziemi.
        public void Willow(int v)
        {
            float turn=.9f*v;
            var lean=Radial(turn)*.16f;
            int bark=v==1?Bark:Ashen;
            var foot=Ring(Up*-.04f,.34f,7,turn,.16f);
            var low=Ring(Up*.36f,.2f,7,turn);
            var mid=Ring(Up*1.05f+lean,.17f,7,turn);
            var top=Ring(Up*1.62f+lean*.4f,.13f,7,turn);
            Band(foot,low,bark,Bark); Band(low,mid,bark); Band(mid,top,bark);
            Tip(top,Up*1.86f+lean*.2f,bark);
            for(int i=0;i<6;i++)
            {
                float a=turn+i*2.4f, reach=.84f+.08f*(i%3);
                var dir=Radial(a);
                var joint=Up*(1.24f+.07f*i)+lean*.5f;
                var elbow=dir*(reach*.62f)+Up*(1.86f+.05f*((i+v)%3));
                var end=Radial(a+.2f)*reach+Up*(.92f-.12f*((i+v)%3));
                Limb(joint,elbow,end,.105f,false,bark);
                Limb(elbow,Radial(a-.22f)*(reach*.8f)+Up*1.6f,Radial(a-.34f)*(reach*.86f)+Up*(.8f+.14f*(i%2)),.045f,false,bark);
            }
            Headstone(Radial(turn+2.2f)*.72f,turn,v!=1);
        }
        // Uschnięty świerk: sam pień i krótkie, opadające sęki.
        public void Spire(int v)
        {
            float turn=.7f*v;
            int bark=v==4?Bark:Ashen;
            var tip=Up*2.7f+Radial(turn)*.12f;
            var foot=Ring(Up*-.04f,.24f,6,turn,.14f);
            var low=Ring(Up*.4f,.14f,6,turn);
            var high=Ring(Up*1.7f+Radial(turn)*.05f,.075f,6,turn);
            Band(foot,low,bark,Bark); Band(low,high,bark); Tip(high,tip,bark);
            for(int i=0;i<9;i++)
            {
                float y=.72f+.2f*i, reach=.78f-.066f*i;
                var dir=Radial(turn+i*2.4f);
                Limb(Up*y,dir*(reach*.55f)+Up*(y+.03f),dir*reach+Up*(y-.24f),.062f-.004f*i,false,bark);
            }
            Headstone(Radial(turn+1.1f)*.6f,turn+.4f,v!=4);
        }
        // Nagrobek albo krzyż, wrośnięty krzywo w ziemię. Bez widmowej poświaty, bo ta oznacza działające groby.
        void Headstone(Vector3 at,float yaw,bool slab)
        {
            if(slab)
            {
                Slab(at-Up*.04f,yaw,.25f,.11f,.1f,TombDark);
                Slab(at+Up*.06f,yaw,.19f,.065f,.46f,Tomb);
                return;
            }
            Slab(at-Up*.04f,yaw,.055f,.05f,.72f,TombDark);
            Slab(at+Up*.42f,yaw,.2f,.045f,.1f,TombDark);
        }
        void Slab(Vector3 at,float yaw,float w,float d,float h,int color)
        {
            var side=Radial(yaw*.35f); var front=Radial(yaw*.35f+Mathf.PI/2);
            Vector3[] Edge(float y,float s) => new[] {
                at+side*(w*s)+front*(d*s)+Up*y, at-side*(w*s)+front*(d*s)+Up*y,
                at-side*(w*s)-front*(d*s)+Up*y, at+side*(w*s)-front*(d*s)+Up*y };
            var top=Edge(h,.86f);
            Band(Edge(0,1),top,color); Tip(top,at+Up*(h+d*.7f),color);
        }

        // Drzewo przy warsztacie: przycięte konary, świeże deski na pniu i dzwonek na gałęzi.
        public void Pollard(int v)
        {
            float turn=.8f*v;
            var lean=Radial(turn)*.1f;
            var foot=Ring(Up*-.04f,.36f,7,turn,.14f);
            var low=Ring(Up*.34f,.23f,7,turn);
            var top=Ring(Up*1.5f+lean,.17f,7,turn);
            Band(foot,low,Bark,Timber); Band(low,top,Bark); Tip(top,Up*1.56f+lean,Cream);
            int leaf=v==2?Ochre:Moss;
            for(int i=0;i<4;i++)
            {
                float a=turn+i*1.57f+.3f;
                var end=Radial(a)*.62f+Up*(1.62f+.16f*((i+v)%3));
                Limb(Up*(1.1f+.08f*i)+lean*.6f,Radial(a)*.42f+Up*(1.36f+.06f*i),end,.1f,false,Bark);
                Tuft(end,.44f-.04f*((i+v)%3),leaf,a);
            }
            Tuft(Up*1.98f+lean,.5f,leaf,turn);
            // Deski przybite na krzyż.
            for(int i=0;i<2;i++) Slab(Radial(-Mathf.PI/2)*.25f+Up*(.55f+.38f*i),i==0?.5f:-.4f,.34f,.045f,.12f,i==0?Plank:Timber);
            Chime(Radial(turn-1.1f)*.6f+Up*1.32f,.15f);
        }
        // Świerk przerobiony na maszt: same piętra z desek i złota gałka na szczycie.
        public void Mast(int v)
        {
            float turn=.6f*v;
            var foot=Ring(Up*-.04f,.24f,6,turn,.1f);
            var high=Ring(Up*2.4f,.07f,6,turn);
            Band(foot,high,Bark,Timber); Tip(high,Up*2.5f,Bark);
            int tiers=v==5?2:3;
            for(int i=0;i<tiers;i++)
            {
                float y=.62f+.62f*i, r=.82f-.2f*i;
                var rim=Ring(Up*y,r,9,turn+i*.35f,.16f);
                Band(Ring(Up*(y-.09f),r*.6f,9,turn+i*.35f),rim,Pine);
                Tip(rim,Up*(y+.86f-.08f*i),(i+v)%2==0?Pine:Moss);
            }
            for(int i=0;i<3;i++) Slab(Radial(turn+2.1f*i)*.12f+Up*(.2f+.62f*i),turn+2.1f*i,.42f-.08f*i,.05f,.07f,Plank);
            var ball=Ring(Up*2.6f,.13f,7,turn);
            Tip(Reverse(ball),Up*2.46f,Gilt); Tip(ball,Up*2.78f,Gilt);
            Chime(Radial(turn+.7f)*.66f+Up*.44f,.13f);
        }
        static Vector3[] Reverse(Vector3[] ring) { var r=(Vector3[])ring.Clone(); System.Array.Reverse(r); return r; }
        void Tuft(Vector3 c,float r,int color,float phase)
        {
            var mid=Ring(c,r,7,phase,.08f);
            var up=Ring(c+Up*(r*.52f),r*.68f,7,phase+.3f);
            Tip(Reverse(mid),c-Up*(r*.5f),color); Band(mid,up,color); Tip(up,c+Up*(r*.86f),color);
        }
        void Chime(Vector3 c,float r)
        {
            var rim=Ring(c-Up*(1.1f*r),r,8);
            var neck=Ring(c,r*.55f,8);
            Tip(Reverse(rim),c-Up*r,Dark); Band(rim,neck,Gilt); Tip(neck,c+Up*(.4f*r),Gilt);
        }

        // Rój: zakrzywione szpony z chityny wokół nabrzmiałego, bursztynowego worka.
        public void Brood(int v)
        {
            int shell=Tone(0x7a2b41), dark=Tone(0x4a1f38), sac=v%2==0?Tone(0xffa42e):Tone(0x7d3a80), fang=Tone(0xead9ae);
            float turn=.8f*v, tall=v<3?1:1.25f;
            Band(Ring(Up*-.04f,.5f,9,turn,.14f),Ring(Up*.26f,.34f,9,turn),dark);
            for(int i=0;i<5;i++)
            {
                float a=turn+i*1.257f, h=tall*(1.5f+.28f*((i+v)%3));
                var d=Radial(a);
                Limb(d*.3f+Up*.05f,d*.74f+Up*(h*.55f),d*.24f+Up*h,.15f,false,i%2==0?shell:dark);
                Limb(d*.7f+Up*(h*.5f),d*.86f+Up*(h*.56f),d*1.02f+Up*(h*.48f),.05f,false,fang);
            }
            Tuft(Up*(.72f*tall),.42f,sac,turn); Tuft(Radial(turn+.6f)*.62f+Up*.24f,.24f,sac,turn+1);
        }
        // Sieć: słup z poprzeczkami, izolatorami i ekranem zamiast liści.
        public void Pylon(int v)
        {
            int iron=Tone(0x7d7772), cable=Tone(0x2c3238), rust=Tone(0x9c4c26), screen=Tone(0x3dffa0), lead=Tone(0x545c63);
            float turn=.35f*((v%3)-1), h=v<3?2.1f:2.6f;
            Band(Ring(Up*-.04f,.34f,6,turn),Ring(Up*.2f,.28f,6,turn),lead); Tip(Ring(Up*.2f,.28f,6,turn),Up*.24f,lead);
            Band(Ring(Up*.2f,.12f,6,turn),Ring(Up*h,.08f,6,turn),iron); Tip(Ring(Up*h,.08f,6,turn),Up*(h+.12f),rust);
            var side=Radial(turn);
            int arms=v==5?1:2;
            for(int i=0;i<arms;i++)
            {
                float y=h-.3f-.5f*i, w=.82f-.16f*i;
                Slab(Up*y,turn/.35f,w,.05f,.09f,i==0?rust:iron);
                for(int s=-1;s<=1;s+=2)
                {
                    var tip=side*(s*w*.9f)+Up*(y+.08f);
                    Band(Ring(tip,.07f,6),Ring(tip+Up*.14f,.05f,6),lead); Tip(Ring(tip+Up*.14f,.05f,6),tip+Up*.2f,lead);
                    // Kable zwisają aż do ziemi.
                    Limb(tip,side*(s*(w+.12f))+Up*(y*.55f)+Radial(turn+1.57f)*(.2f*s),side*(s*(w*.72f))+Up*.02f+Radial(turn+1.57f)*(.42f*s),.035f,false,cable);
                }
            }
            var face=Radial(-Mathf.PI/2);
            Slab(face*.16f+Up*(h*.42f),0,.27f,.1f,.4f,lead);
            var c=face*.275f+Up*(h*.42f+.2f); var r=Vector3.right*.19f; var u=Up*.12f;
            Face(c-r-u,c-r+u,c+r+u,v%2==0?screen:cable,false); Face(c-r-u,c+r+u,c+r-u,v%2==0?screen:cable,false);
        }
        // Łowcy: czarne, powykręcane drzewo z fioletową koroną i kościanym talizmanem.
        public void Dusk(int v)
        {
            int bark=Tone(0x3a2c46), dark=Tone(0x2a2034), leaf=Tone(0x4a3273), glow=Tone(0xa44dff), bone=Tone(0xd9cba6);
            float turn=.9f*v, tall=v<3?1:1.3f;
            var lean=Radial(turn)*.18f;
            Band(Ring(Up*-.04f,.42f,8,turn,.2f),Ring(Up*.34f*tall,.2f,8,turn),dark);
            Band(Ring(Up*.34f*tall,.2f,8,turn),Ring(Up*1.1f*tall+lean,.16f,8,turn),bark);
            Band(Ring(Up*1.1f*tall+lean,.16f,8,turn),Ring(Up*1.6f*tall-lean*.4f,.11f,8,turn),bark);
            for(int i=0;i<5;i++)
            {
                float a=turn+i*2.4f;
                var end=Radial(a)*(.78f-.05f*i)+Up*(tall*(1.42f+.16f*i));
                Limb(Up*tall*(1.0f+.1f*i)+lean*.6f,Radial(a)*.5f+Up*(tall*(1.16f+.12f*i)),end,.1f,false,bark);
                if((i+v)%4!=3) Tuft(end,.4f-.03f*i,leaf,a);
                Limb(Up*.2f,Radial(a+.4f)*.42f+Up*.12f,Radial(a+.6f)*.74f-Up*.03f,.12f,false,dark);
            }
            Tuft(Up*1.95f*tall,.5f,leaf,turn);
            var hang=Radial(turn+2.4f)*.6f+Up*(.98f*tall);
            Limb(hang+Up*.34f,hang+Up*.2f,hang+Up*.1f,.018f,false,dark); Tuft(hang,.1f,v%2==0?bone:glow,turn);
        }
        // Bezcieleśni: kolumna odłamków, które nie dotykają się nawzajem.
        public void Shards(int v)
        {
            int stone=Tone(0x34285f), deep=Tone(0x1f1740), rift=Tone(0xff4f9e), soul=Tone(0xbdeaff);
            float turn=.7f*v, y=0;
            int count=v<3?4:5;
            Band(Ring(Up*-.04f,.5f,6,turn,.12f),Ring(Up*.16f,.34f,6,turn),deep); Tip(Ring(Up*.16f,.34f,6,turn),Up*.2f,rift);
            y=.34f;
            for(int i=0;i<count;i++)
            {
                float r=(.46f-.06f*i)*(i%2==0?1:.78f), h=.46f+.08f*((i+v)%3);
                var c=Radial(turn+i*2.1f)*(.1f+.05f*(i%2))+Up*(y+h*.5f);
                var ring=Ring(c,r,5,turn+i);
                Tip(Reverse(ring),c-Up*(h*.42f),deep); Tip(ring,c+Up*(h*.5f),i%2==0?stone:deep);
                y+=h*.92f+.08f;
            }
            for(int i=0;i<4;i++)
            {
                var c=Radial(turn+1+i*1.7f)*(.66f-.05f*i)+Up*(.6f+.5f*i);
                var ring=Ring(c,.09f,4,i);
                int k=i%2==0?rift:soul;
                Tip(Reverse(ring),c-Up*.16f,k); Tip(ring,c+Up*.16f,k);
            }
        }
        // Paladyni: kolumna z ogniem w złotej misie albo złocisty cyprys w marmurowej donicy.
        public void Column(int v)
        {
            int marble=Tone(0xf3ede0), shade=Tone(0xd3c8b4), sun=Tone(0xffd040);
            float h=v==1?1.35f:1.8f;
            Slab(Up*-.04f,0,.44f,.44f,.2f,shade);
            Band(Ring(Up*.16f,.28f,10,0),Ring(Up*.26f,.21f,10,0),marble);
            Band(Ring(Up*.26f,.21f,10,0,.05f),Ring(Up*h,.18f,10,0,.05f),marble,shade);
            Slab(Up*h,0,.3f,.3f,.12f,marble);
            var bowl=Ring(Up*(h+.42f),.36f,10);
            Tip(Reverse(bowl),Up*(h+.12f),Gilt); Tip(bowl,Up*(h+.44f),Gilt);
            var fire=Ring(Up*(h+.52f),.24f,7,.3f);
            Tip(Reverse(fire),Up*(h+.36f),Flame); Tip(fire,Up*(h+1.0f),v==2?Flame:sun);
            if(v!=2) return;
            var bush=Radial(-.9f)*.62f;
            Tuft(bush+Up*.22f,.3f,Ochre,0);
        }
        public void Cypress(int v)
        {
            int marble=Tone(0xf3ede0);
            float turn=.5f*v;
            Band(Ring(Up*-.04f,.3f,8),Ring(Up*.3f,.38f,8),marble); Tip(Ring(Up*.3f,.38f,8),Up*.32f,Bark);
            var low=Ring(Up*.46f,.3f,9,turn,.08f); var mid=Ring(Up*1.1f,.42f,9,turn,.1f); var high=Ring(Up*1.9f,.26f,9,turn,.1f);
            int leaf=v==4?Moss:Ochre;
            Tip(Reverse(low),Up*.3f,leaf); Band(low,mid,leaf); Band(mid,high,leaf); Tip(high,Up*2.7f,leaf);
        }
        // Księżyc: jasny pień, granatowe korony i świecące owoce.
        public void Moonwood(int v)
        {
            int bark=Tone(0xe2e8f3), leaf=Tone(0x24376f), light=Tone(0x2f4d95), glow=Tone(0x38b4ff);
            float turn=.8f*v, tall=v<3?1:1.3f;
            var lean=Radial(turn)*.12f;
            Band(Ring(Up*-.04f,.3f,7,turn,.16f),Ring(Up*.36f*tall,.14f,7,turn),bark);
            Band(Ring(Up*.36f*tall,.14f,7,turn),Ring(Up*1.3f*tall+lean,.09f,7,turn),bark);
            for(int i=0;i<4;i++)
            {
                float a=turn+i*1.57f;
                var end=Radial(a)*.56f+Up*(tall*(1.3f+.2f*((i+v)%3)));
                Limb(Up*tall*(.9f+.1f*i)+lean*.7f,Radial(a)*.34f+Up*(tall*(1.1f+.08f*i)),end,.07f,false,bark);
                Tuft(end,.46f-.04f*((i+v)%3),i%2==0?leaf:light,a);
                var fruit=Radial(a+.5f)*.78f+Up*(tall*(1.02f+.17f*((i+v)%3)));
                Tuft(fruit,.085f,glow,a);
            }
            Tuft(Up*1.95f*tall+lean,.52f,leaf,turn);
        }

        public void Colony(int v)
        {
            int cap=v==2?Ochre:v==1 || v==5?Coral:Violet;
            Mushroom(Vector3.zero,v<3?1.38f:1.75f,.85f,cap,true);
            Mushroom(Radial(v)*.79f,.64f+.11f*(v%3),.41f,cap==Violet?Ochre:Violet,false);
            Mushroom(Radial(v+1.95f)*.76f,.42f,.29f,cap,false);
        }
        void Mushroom(Vector3 origin,float y,float r,int cap,bool big)
        {
            int n=big?12:8;
            var tilt=new Vector3(.14f,.02f,-.08f)*r;
            var center=origin+Up*y+tilt;
            var neck=Ring(center-Up*(.24f*r),.21f*r,n);
            var waist=Ring(origin+Up*(.32f*y)-tilt*.44f,.24f*r,n);
            Band(Ring(origin,.36f*r,n,0,.16f),waist,Root);
            Band(waist,neck,Stem);
            var edge=Ring(center,r,n,0,.04f);
            var lip=Ring(center+Up*(.1f*r),1.02f*r,n,0,.04f);
            float rise=cap==Coral?1.04f:cap==Ochre?.68f:.84f;
            var shoulder=Ring(center+Up*(.68f*rise*r),.76f*r,n);
            for(int i=0;i<n;i++)
            {
                float lift=(edge[i].x-center.x)*.24f+.04f*r*Mathf.Sin(2*i);
                edge[i]+=Up*lift; lip[i]+=Up*lift; shoulder[i]+=Up*(lift*.6f);
            }
            Band(neck,edge,Gill,Cream); Band(edge,lip,Cream);
            Band(lip,shoulder,cap);
            var top=center+Up*(rise*r)-tilt*.56f;
            Tip(shoulder,top,cap);
            if(!big) return;
            // Cętki leżą na płaszczyznach kapelusza.
            for(int i=0;i<n;i+=2)
            {
                var c=Vector3.Lerp(top,(shoulder[i]+shoulder[i+1])*.5f,i%4==0?.78f:.54f);
                var nrm=Vector3.Cross(top-shoulder[i],shoulder[i+1]-shoulder[i]).normalized;
                var rot=Quaternion.FromToRotation(Up,nrm);
                var spot=Ring(Vector3.zero,.09f*r*(i%4==0?1.34f:.8f),6);
                for(int j=0;j<spot.Length;j++) spot[j]=c+rot*spot[j];
                Tip(spot,c+nrm*(.042f*r),i%4==0?Cream:Venom,false);
            }
        }

        public void Tor(int v)
        {
            // Łupek pęka pod skosem. Uskoki otaczają pień i żyłę kryształu.
            float a=.8f*v;
            for(int i=0;i<4;i++)
            {
                float yaw=a+i*1.57f, r=.57f-.084f*i, h=(v<3?1.95f:1.5f)-.36f*i;
                var d=Radial(yaw);
                var p=d*(.22f+.12f*i);
                var baseRing=Ring(p-Up*.04f,r,6,yaw,.12f);
                var ledge=Ring(p+Up*(h*.51f),r*.87f,6,yaw);
                var top=p+d*.22f+Up*h;
                var cut=Ring(top,r*.58f,6,yaw);
                for(int k=0;k<6;k++) cut[k]-=Up*(Vector3.Dot(cut[k]-top,d)*.78f);
                Band(baseRing,ledge,Basalt); Band(ledge,cut,Slate,Basalt);
                Tip(cut,top+Up*.07f,Granite);
            }
            for(int i=0;i<3;i++)
            {
                var d=Radial(a+1.1f+i*.41f);
                var p=d*.55f+Up*.32f;
                var q=p+d*.22f+Up*(i==1?.95f:.59f);
                var rim=Ring(q,.14f,5);
                Band(Ring(p,.1f,5),rim,Basalt,Rune); Tip(rim,q+Up*.41f+d*.11f,Rune);
            }
            var root=Radial(a+3.84f)*.52f;
            var trunk=root+Radial(a+4.25f)*.13f;
            float growth=v<3?.78f:1;
            Band(Ring(root,.14f,6),Ring(trunk+Up*(1.78f*growth),.07f,6),Root);
            for(int j=0;j<3;j++)
            {
                var p=trunk+Up*((1.12f+.32f*j)*growth);
                float r=.57f-.115f*j;
                var rim=Ring(p,r,10,j*.33f,.2f);
                Band(Ring(p-Up*.08f,r*.56f,10,j*.33f),rim,Pine);
                Tip(rim,p+Up*(.73f*growth),Pine);
            }
        }
    }
}
