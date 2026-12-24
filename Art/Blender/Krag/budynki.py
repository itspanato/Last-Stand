# Budynki Kamiennego Kręgu:  blender -b -P Art/Blender/Krag/budynki.py -- [zamki koszary reszta]
# Nie ma tu ścian, drzwi ani dachów. Budynek to otwarty krąg ciemnych menhirów, a nad nim gra zawiesza kryształ (Krag-Serce).
# Z każdym poziomem krąg rośnie na boki i w górę: przybywa głazów, nadproży i lewitujących płyt.
import sys,os,random
D=os.path.dirname(os.path.abspath(__file__));sys.path.insert(0,os.path.join(D,'..'))
import ls_model as L
from ls_model import *
PART=sys.argv[sys.argv.index('--')+1:] if '--' in sys.argv else ['zamki','koszary','reszta']
LV=['I','II','III','IV']
def new(n):L.fresh();return root(n)
def done(r,name):
 static(r,name);b.context.preferences.filepaths.save_version=0;b.ops.wm.save_as_mainfile(filepath=os.path.join(D,name+'-01.blend'))
def crystal(o,p,r,h,k='Team',rot=(0,0,0),N=6,line=.022,low=.45):
 # Dwustronny ostrosłup: dół krótszy, góra dłuższa.
 return lat('Kryształ',k,o,p,[(-h*low,.012),(-h*.08,r*.96),(h*.12,r),(h*(1-low),.012)],N,line,rot,False)
def slab(o,p,w,d,h,rot=(0,0,0),k='Basalt',top=.78,lean=0,line=.026,seed=0):
 # Menhir: czterokątna płyta zwężana ku górze, ze ściętym skosem.
 q=random.Random(seed);W,E=w/2,d/2;j=lambda:q.uniform(.92,1.08)
 pts=[(-W*j(),-E,0),(W*j(),-E,0),(W*j(),E,0),(-W*j(),E,0),(-W*1.04,-E*1.04,h*.45),(W*1.04,-E*1.04,h*.45),(W*1.04,E*1.04,h*.45),(-W*1.04,E*1.04,h*.45),
  (-W*top,-E*.85,h*q.uniform(.88,.94)),(W*top,-E*.85,h),(W*top,E*.85,h*.99),(-W*top,E*.85,h*q.uniform(.86,.93))]
 F=[(0,1,5,4),(1,2,6,5),(2,3,7,6),(3,0,4,7),(4,5,9,8),(5,6,10,9),(6,7,11,10),(7,4,8,11),(8,9,10,11),(3,2,1,0)]
 g=root('Menhir',p,o);g.rotation_euler=rot;mk('Głaz',mesh('Głaz',pts,F,bev=.045),k,g,line=line);return g
RUNES=[[((-.5,-1),(-.5,1)),((-.5,1),(.5,.35)),((.5,.35),(-.5,-.2))],[((0,-1),(0,1)),((0,1),(-.6,.4)),((0,1),(.6,.4))],
 [((-.5,-1),(.5,0)),((.5,0),(-.5,1))],[((-.5,-1),(-.5,1)),((.5,-1),(.5,1)),((-.5,.4),(.5,-.4))],[((0,-1),(0,1)),((0,.9),(.6,.4)),((0,.2),(.6,-.3))]]
def rune(g,i,z,s,y,w=.05,k='Rune'):
 for (a,c),(e,f) in RUNES[i%5]:
  u=V((a*s*.7,y,z+c*s));v=V((e*s*.7,y,z+f*s));rod('Runa',k,g,u,v,w,0,4)
def menhir(o,a,r,w,h,n=0,lean=.0,ru=True,d=None,ry=None,k='Basalt',z=0):
 # Głaz w kręgu pod kątem a (stopnie), licem na zewnątrz.
 t=rad(a);d=d or w*.55;g=slab(o,(cos(t)*r,sin(t)*(ry or r),z),w,d,h,(0,0,t+pi/2),k,seed=n*7+int(a));g.rotation_euler.x=0
 q=root('Pochył',(0,0,0),g)
 # Runy patrzą w stronę kamery: tylne głazy mają je od środka kręgu.
 if ru:rune(g,n,h*.56,h*.17,d*.55 if 15<a%360<165 else -d*.55)
 return g
def lintel(o,a0,a1,r,z,h=.3,d=.42,ry=None,k='Basalt',over=.16):
 p=V((cos(rad(a0))*r,sin(rad(a0))*(ry or r),z));q=V((cos(rad(a1))*r,sin(rad(a1))*(ry or r),z));m=(p+q)/2;v=q-p
 return box('Nadproże',k,o,m+V((0,0,h/2)),(v.length+over*2+.3,d,h),(0,0,math.atan2(v.y,v.x)),.026,.05)
def ground(R,r,ry=None,ring=True):
 ry=ry or r;lat('Plac','Slate',R,(0,0,0),[(0,r,ry),(.05,r*.98,ry*.98)],28,0,smooth=False,wob=lambda i,j:1+.03*sin(i*pi*3/7))
 if ring:
  # Runiczny rowek świeci w posadzce
  n=24;P=[];F=[]
  for i in range(n):
   a=2*pi*i/n
   for q in (.80,.86):P.append((cos(a)*r*q,sin(a)*ry*q,.062))
  for i in range(n):
   if i%6==5:continue
   j=(i+1)%n;F.append((2*i,2*i+1,2*j+1,2*j))
  mk('Rowek',mesh('Rowek',P,F,False),'Rune',R,line=0)
def steps(R,y,n=3,w=.9):
 for i in range(n):box('Stopień','RockB',R,(0,y-.34*i,.05),(w-.12*i,.26,.1),(0,0,.05*(-1)**i),.016,.03)
def shard(o,p,s,k='Team',rot=0):crystal(o,p,s*.3,s,k,(.18*cos(rot),.18*sin(rot),rot),5,.018,.2)
def floating(o,p,w,h,rot,n,k='Basalt'):
 g=slab(o,p,w,w*.5,h,rot,k,.7,seed=n);crystal(g,(0,0,-.05),w*.26,h*.3,'Rune',N=5,line=.014,low=.8);rune(g,n,h*.52,h*.2,-w*.28,.04);return g
def cairn(o,x,y,s,seed=1):
 q=random.Random(seed);z=0
 for i,(r,k) in enumerate([(.3,'Basalt'),(.23,'RockB'),(.15,'Basalt')]):stone('Kamień',k,o,(x+q.uniform(-.03,.03),y,z+r*s*.4),(r*s,r*s*.9,r*s*.62),q,.018,i);z+=r*s*.92

def castle(n):
 R=new('Zamek-Krag-'+LV[n-1]);r=2.05+.13*n;ground(R,r+.42,(r+.42)*.92);ry=r*.9
 steps(R,-ry-.12,2,1.0)
 # Podest serca: niski, szeroki ołtarz pośrodku. Kryształ zawiesza nad nim gra.
 lat('Ołtarz','RockB',R,(0,.1,0),[(0,1.0),(.16,.98),(.18,.8),(.34,.76)],8,.024,smooth=False);lat('Misa','Rune',R,(0,.1,.33),[(0,.52),(.03,.5)],8,0,smooth=False)
 for i in range(4):shard(R,(.62*cos(pi/4+i*pi/2),.1+.62*sin(pi/4+i*pi/2),.3),.34+.05*n,'Team',i*1.6)
 # Krąg otwarty od frontu. Tylne głazy najwyższe, przednie niskie, żeby widać było środek.
 A=[[35,90,145],[20,62,118,160],[12,50,90,130,168],[8,41,74,106,139,172]][n-1]
 H=[1.75,2.0,2.35,2.6][n-1]
 for i,a in enumerate(A):menhir(R,a,r,.72,H*(.8+.2*sin(rad(a))),i,ry=ry)
 front=[[215,325],[205,335],[200,232,308,340],[200,232,308,340]][n-1]
 for i,a in enumerate(front):menhir(R,a,r,.6,(.95 if a in (232,308) else 1.25)+.09*n,i+2,ry=ry)
 if n>=2:
  for a0,a1 in ([(62,118)] if n==2 else [(50,90),(90,130)] if n==3 else [(41,74),(74,106),(106,139)]):lintel(R,a0,a1,r,H*(.8+.2*sin(rad(min(a0,a1 if a1<90 else 180-a1))))-.04,.32,.46,ry)
 if n>=3:
  # Dwa wielkie obeliski po bokach bramy
  for s in (-1,1):
   g=slab(R,(s*1.02,-ry-.05,0),.46,.46,1.7+.25*(n-3),(0,0,0),'Basalt',.62,seed=9+s);rune(g,3+s,.95,.3,-.27,.055);crystal(R,(s*1.02,-ry-.05,2.1+.25*(n-3)),.2,.62,'Team')
 if n==4:
  # Lewitujący drugi krąg: cztery płyty nad głazami
  for i,a in enumerate((28,152,205,335)):floating(R,(cos(rad(a))*(r+.05),sin(rad(a))*ry,2.62 if a<180 else 2.05),.52,.95,(0,.1*(1 if a<90 or a>270 else -1),rad(a)+pi/2),i)
  for s in (-1,1):crystal(R,(s*.62,ry*.98,3.28),.24,.85,'Team')
  crystal(R,(0,ry*1.02,3.42),.34,1.25,'Team')
 for i,(a,s) in enumerate([(250,.7),(290,.55),(182,.6),(358,.65)][:n+1]):t=rad(a);cairn(R,cos(t)*(r+.32),sin(t)*(ry+.3),s,i+2) if a not in (250,290) else shard(R,(cos(t)*(r+.1),sin(t)*(ry+.05),0),s*.8,'Team',a)
 done(R,R.name)
if 'zamki' in PART:
 for n in (1,2,3,4):castle(n)

def barracks(n):
 # Koszary to brama z trzech głazów (trylit). Wojsko „wychodzi” ze świetlistej tafli między filarami.
 R=new('Koszary-Krag-'+LV[n-1]);ground(R,1.62+.1*n,1.3+.05*n);h=1.45+.17*n;w=.78+.05*n
 for s in (-1,1):g=slab(R,(s*w,.18,0),.56,.6,h,(0,0,0),seed=n*3+s);rune(g,n+s+1,h*.55,h*.17,-.35,.05)
 box('Nadproże','Basalt',R,(0,.18,h+.13),(2*w+.95,.66,.36),(0,0,0),.028,.06);rune(R,n+1,h+.13,.12,-.18,.04)
 # Tafla bramy
 prism('Tafla','Rune',R,[(-w+.26,.05),(w-.26,.05),(w-.26,h-.03),(-w+.26,h-.03)],.16,.2,line=0);prism('Głębia','Team',R,[(-w+.38,.16),(w-.38,.16),(w-.38,h-.18),(-w+.38,h-.18)],.13,.15,line=0)
 prism('Próg','RockB',R,[(-w+.2,0),(w-.2,0),(w-.2,.1),(-w+.2,.1)],-.32,.1,line=.018);steps(R,-.75,2,.7)
 side=[[],[(150,.95),(30,.95)],[(150,1.15),(30,1.15),(205,.8),(335,.8)],[(140,1.5),(40,1.5),(178,1.15),(2,1.15),(212,.85),(328,.85)]][n-1]
 for i,(a,q) in enumerate(side):menhir(R,a,1.5+.08*n,.46,q,i,ry=1.08)
 if n==1:
  cairn(R,-1.35,-.45,.85,3);cairn(R,1.4,.3,.7,5);shard(R,(1.25,-.6,0),.5,'Team',1);shard(R,(-1.2,.55,0),.42,'Team',2)
 else:
  for s in (-1,1):shard(R,(s*1.2,-.85,0),.4+.06*n,'Team',s)
 if n>=3:
  # Drugie piętro bramy unosi się nad pierwszym
  z=h+.62;box('Nadproże','Basalt',R,(0,.18,z),(1.35+.2*(n-3),.5,.28),(0,.0,0),.026,.05)
  for s in (-1,1):crystal(R,(s*(.42+.1*(n-3)),.18,h+.36),.1,.34,'Rune',N=5,line=.012,low=.5)
 if n==4:
  for s in (-1,1):floating(R,(s*(w+.42),.18,h+.42),.4,.78,(0,s*.16,0),2+s)
 done(R,R.name)
if 'koszary' in PART:
 for n in (1,2,3,4):barracks(n)

if 'reszta' in PART:
 # Kryształ, który gra unosi, obraca i powiększa z poziomem
 R=new('Krag-Serce');crystal(R,(0,0,0),.52,1.6,'Team',N=6,line=.034);lat('Rdzeń','Light',R,(0,0,.0),[(-.03,.53),(.05,.545),(.13,.535)],6,0,smooth=False)
 for i in range(3):t=2*pi*i/3;crystal(R,(cos(t)*.86,sin(t)*.86,.05+.12*(i%2)),.12,.42,'Rune',N=5,line=.018)
 done(R,'Krag-Serce')
 R=new('Wieza-Krag');ground(R,.8,.74,False);g=slab(R,(0,0,0),.72,.66,1.15,(0,0,0),'Basalt',.86,seed=4);rune(g,1,.62,.26,-.38,.06)
 h=slab(R,(0,0,1.38),.6,.55,.85,(0,.04,.12),'Basalt',.8,seed=5);rune(h,2,.45,.2,-.32,.05);crystal(R,(0,0,1.27),.16,.24,'Rune',N=5,line=.012,low=.5);crystal(R,(0,0,2.75),.27,.95,'Team');cairn(R,.62,-.35,.55,3);done(R,'Wieza-Krag')
 R=new('Chata-Krag');ground(R,1.05,.92,False)
 for a,q in ((200,.75),(340,.75),(90,.85)):menhir(R,a,.62,.42,q,int(a)%4,ry=.5,ru=False)
 stone('Dach','Basalt',R,(0,.05,.95),(1.02,.8,.3),random.Random(4),.028,.2,2);ball('Mech','Moss',R,(.18,.1,1.16),(.52,.4,.1),.014,9);crystal(R,(0,-.05,.38),.13,.5,'Rune',N=5,line=.014);cairn(R,.95,-.45,.6,2);done(R,'Chata-Krag')
 def ruin(name,w,seed,n):
  R=new(name);q=random.Random(seed);lat('Plac','Slate',R,(0,0,0),[(0,w*.55,w*.47),(.03,w*.53,w*.46)],26,0,smooth=False,wob=lambda i,j:1+.06*sin(i*pi*3/13))
  for i in range(n):
   a=2*pi*i/n+q.uniform(-.2,.2);u=w*.4;x,y=cos(a)*u,sin(a)*u*.85
   if i%2:g=slab(R,(x,y,.16),.5,.3,w*.26,(rad(84),0,a+q.uniform(-.6,.6)),seed=i)
   else:g=slab(R,(x,y,0),.52,.34,w*q.uniform(.09,.15),(0,q.uniform(-.15,.15),a+pi/2),seed=i,top=.95)
  for i in range(n):a=q.uniform(0,6.28);u=q.uniform(.1,.9)*w*.42;s=q.uniform(.1,.24);stone('Odłam','RockB' if i%3 else 'Basalt',R,(cos(a)*u,sin(a)*u*.85,.05),(s,s*.8,s*.7),q,.016,a)
  # Zgaszony kryształ leży przełamany
  crystal(R,(-.12*w,-.02*w,.2),.1*w,.34*w,'Team',(rad(78),0,.7),6,.022,.1);crystal(R,(.14*w,.06*w,.12),.07*w,.2*w,'Team',(rad(95),0,2.4),6,.02,.1);done(R,name)
 ruin('Ruiny-Zamek-Krag',5,3,9);ruin('Ruiny-Koszary-Krag',3.4,8,6)
 # Pocisk: odłamek runiczny
 R=new('Pocisk-Runa');crystal(R,(0,.0,0),.13,.52,'Rune',(rad(-90),0,0),5,.028,.55)
 for y,s in ((.34,.055),(.5,.035)):crystal(R,(0,y,0),s,s*3,'Light',(rad(90),0,0),4,.0,.5)
 done(R,'Pocisk-Runa')
