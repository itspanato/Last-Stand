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
        var shape=new Shape();
        switch(race)
        {
            case Race.Demons: shape.Snag(variant); break;
            case Race.Fungi: shape.Colony(variant); break;
            case Race.Stones: shape.Tor(variant); break;
            case Race.Undead: if(variant<3) shape.Willow(variant); else shape.Spire(variant); break;
            case Race.Makers: if(variant<3) shape.Pollard(variant); else shape.Mast(variant); break;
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
