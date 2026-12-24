# Budynki Ludu Grzybni:  blender -b -P Art/Blender/Grzyby/budynki.py -- [zamki koszary reszta]
# Budynki są żywymi grzybami: zamek to okratek w spróchniałym pniu, koszary to gwiazdosz, wieża to palce diabła, chata to czernidłaki.
import bmesh,math
import sys,os,random
D=os.path.dirname(os.path.abspath(__file__));sys.path.insert(0,os.path.join(D,'..'))
import ls_model as L
from ls_model import *
PART=sys.argv[sys.argv.index('--')+1:] if '--' in sys.argv else ['zamki','koszary','reszta']
def new(n):L.fresh();return root(n)
def done(r,name):
 static(r,name);b.context.preferences.filepaths.save_version=0;b.ops.wm.save_as_mainfile(filepath=os.path.join(D,name+'-01.blend'))
def cap(o,p,r,h,k='Team',N=16,lip=.12,line=.024,gill='Gill',tilt=0,rot=0):
 g=root('Kapelusz',p,o);g.rotation_euler=(tilt,0,rot)
 lat('Kapelusz',k,g,(0,0,0),[(-lip,r*.9),(-lip*.25,r)]+[(h*sin(a),r*cos(a)) for a in (.2,.48,.8,1.12,1.42)],N,line)
 lat('Blaszki',gill,g,(0,0,0),[(-lip*2.4,r*.45),(-lip*.8,r*.9)],N,.012,smooth=False);return g
def spots(g,r,h,where,k='Cream',flat=.3):
 for az,el,s in where:
  a=rad(az);e=rad(el);p=(r*cos(e)*cos(a),r*cos(e)*sin(a),h*sin(e));n=V((cos(e)*cos(a)/r,cos(e)*sin(a)/r,sin(e)/h))
  lat('Kropka',k,g,p,[(-.03,s),(s*flat*.6,s*.88),(s*flat,s*.45)],9,.014,n.to_track_quat('Z','Y').to_euler())
def door(o,w,h,y,z=0,bars=False):
 prism('Futryna','Root',o,arch(w*1.32,h*1.04,7),y-.1,y+.14,(0,0,z),line=.02);prism('Drzwi','Dark' if bars else 'Wood',o,arch(w,h,7),y-.15,y,(0,0,z),line=.012)
 if bars:
  for i in (-1,0,1):rod('Korzeń','Root',o,(i*w*.27,y-.18,z),(i*w*.22,y-.18,z+h*1.35-abs(i)*.08),.035,.01,5)
  for j in (.35,.8):rod('Korzeń','Root',o,(-w*.46,y-.18,z+h*j),(w*.46,y-.18,z+h*j),.028,.01,5)
 else:ball('Klamka','Gold',o,(w*.28,y-.18,z+h*.55),.04,.008,6)
def window(o,x,y,z,s,a=0,lit='Venom'):
 g=root('Okno',(x,y,z),o);g.rotation_euler.z=a
 lat('Rama','Root',g,(0,0,0),[(-.05,s*1.35),(.05,s*1.35)],9,.014,(rad(90),0,0),False);lat('Szyba',lit,g,(0,-.04,0),[(0,s),(.03,s)],9,0,(rad(90),0,0),False)
 box('Szpros','Root',g,(0,-.085,0),(s*.22,.03,s*2),line=0,bev=0);box('Szpros','Root',g,(0,-.085,0),(s*2,.03,s*.22),line=0,bev=0)
def roots(o,r,n,seed,l=.5,z=.2):
 q=random.Random(seed)
 for i in range(n):
  a=2*pi*(i+q.uniform(-.2,.2))/n
  if abs(((a+pi/2+pi)%(2*pi))-pi)<.42:continue   # wolne przejście przed wejściem
  u=l*q.uniform(.8,1.25);rod('Korzeń','Root',o,(cos(a)*r*.8,sin(a)*r*.8,z),(cos(a)*(r+u),sin(a)*(r+u),-.03),.13*l/.5,.018,6,.04)
def tower(R,x,y,r,h,cr,ch,lvl=0,face=True,seed=1):
 # Wieża-grzyb: trzon, pierścień i kapelusz.
 o=root('Wieża',(x,y,0),R);lat('Trzon','Stem',o,(0,0,0),[(0,r*1.35),(.22,r*1.22),(h*.45,r),(h,r*.86)],12,.021,smooth=False)
 lat('Pierścień','Cream',o,(0,0,h*.72),[(-.16,r*1.32),(-.1,r*1.36),(.02,r*.95)],12,.015,smooth=False,wob=lambda i,j:1+.06*(i%2)*(j<2))
 roots(o,r*1.1,6,seed,.3,.15)
 if face:window(o,0,-r*.99,h*.46,.12)
 g=cap(o,(0,0,h),cr,ch,N=14);spots(g,cr,ch,[(-100,34,cr*.15),(-50,50,cr*.13),(-150,46,cr*.12),(0,30,cr*.14),(60,42,cr*.13),(130,30,cr*.14),(185,28,cr*.12)])
 if lvl>1:lat('Obręcz','Gold',g,(0,0,-.02),[(-.05,cr*1.02),(.05,cr*1.03)],14,.012,smooth=False)
 return o,g
def banner(o,x,y,z,h=.8,L_=.6,H=.32):
 rod('Maszt','Root',o,(x,y,z),(x,y,z+h),.035,.012,6);ball('Gałka','Gold',o,(x,y,z+h),.06,.011,7);f=flag('Flaga','Team',o,x+.02,z+h-.24,L_,H,.014);f.location.y=y
def small(o,x,y,s,k='Team',seed=0):
 g=root('Grzybek',(x,y,0),o);g.scale=(s,)*3;lat('Trzonek','Stem',g,(0,0,0),[(0,.15),(.4,.1)],8,.016);c=cap(g,(0,0,.4),.34,.27,k,10,.05,.018);spots(c,.34,.27,[(-90+seed*40,40,.07),(30+seed*40,45,.06),(150+seed*40,35,.06)])
def glow(o,x,y,z,s=.12):ball('Zarodnik','Venom',o,(x,y,z),s,.014,8);ball('Blask','Light',o,(x-s*.3,y-s*.8,z+s*.4),s*.28,0,5,rings=(-60,0,60))
def ground(R,w,d,k='Moss'):lat('Grzybnia',k,R,(0,0,0),[(0,w,d),(.04,w*.97,d*.97)],30,.0,wob=lambda i,j:1+.045*sin(i*pi/5)+.025*sin(i*pi*7/15))

# ── Bryły żywych budynków ──
def tube(o,k,P,W,N=7,line=.02,flat=1):
 # Wygięta macka lub korzeń: punkty i promienie.
 P=[V(p) for p in P];pts=[];n=len(P)
 for i,p in enumerate(P):
  t=(P[min(i+1,n-1)]-P[max(i-1,0)]).normalized();u=t.cross(V((0,0,1)));u=u.normalized() if u.length>.05 else V((1,0,0));w=u.cross(t)
  pts+=[p+(u*cos(2*pi*a/N)+w*sin(2*pi*a/N)*flat)*W[i] for a in range(N)]
 F=[(i*N+a,i*N+(a+1)%N,(i+1)*N+(a+1)%N,(i+1)*N+a) for i in range(n-1) for a in range(N)]+[tuple(range(N)),tuple(range((n-1)*N,n*N))]
 return mk('Macka',mesh('Macka',pts,F),k,o,line=line,smooth=True)
def around(a,r,z):return (cos(a)*r,sin(a)*r,z)
def bigroots(R,r,l,n,seed,z=.55):
 # Grube korzenie pełzną we wszystkie strony, każdy innej długości.
 q=random.Random(seed)
 for i in range(n):
  a=2*pi*i/n+q.uniform(-.13,.13)-pi/2+pi/n;e=l*q.uniform(.75,1.15);c=q.choice((-1,1))*q.uniform(.12,.3)
  tube(R,'Bark',[around(a,r*.75,z),around(a,r*1.05,z*.62),around(a+c*.35,r+e*.4,.17),around(a+c*.2,r+e*.72,.13),around(a+c,r+e,.0)],[.34,.3,.2,.14,.04],7,.022)
def shelf(o,a,r,z,q,th=.2,gold=False):
 # Huba: półkolisty stopień w barwie drużyny wyrastający z pnia.
 g=root('Huba',around(a,r,z),o);g.rotation_euler=(0,0,a);n=11
 def half(w,h,d=0):return [(d+w*cos(pi*i/(n-1)-pi/2),w*sin(pi*i/(n-1)-pi/2),h) for i in range(n)]
 def slab(k,rows,line):
  P=[p for w,h,d in rows for p in half(w,h,d)];m=len(rows);mk('Huba',mesh('Huba',P,[tuple(range(n)),tuple(range((m-1)*n,m*n))]+[(j*n+i,j*n+(i+1)%n,(j+1)*n+(i+1)%n,(j+1)*n+i) for j in range(m-1) for i in range(n)]),k,g,line=line)
 slab('Cream',[(q*.72,-th*.8,0),(q*1.02,-.02,0)],.016);slab('Team',[(q,-.02,0),(q*1.0,th*.35,0),(q*.7,th,-.05)],.022);slab('Gold' if gold else 'Cream',[(q*.5,th*.9,-.05),(q*.42,th*1.12,-.05)],0)
def stump(R,r,h,seed,N=18,ragged=True):
 # Spróchniały pień: bruzdy, poszarpany brzeg i świecące wnętrze.
 q=random.Random(seed);f=[1+.09*(1 if i%3==0 else -.35)+q.uniform(-.03,.03) for i in range(N)]
 lat('Pień','Bark',R,(0,0,0),[(0,r*1.42),(.22,r*1.24),(h*.45,r*1.02),(h*.8,r),(h,r*1.07)],N,.028,smooth=False,wob=lambda i,j:f[i])
 lat('Słoje','Gill',R,(0,0,h),[(0,r*.99),(.03,r*.97)],N,.0,smooth=False,wob=lambda i,j:f[i]);lat('Dziupla','Dark',R,(0,0,h+.03),[(0,r*.8),(.02,r*.8)],N,0,smooth=False,wob=lambda i,j:f[i]);lat('Jad','Venom',R,(0,0,h+.05),[(0,r*.68),(.03,r*.66)],N,0,smooth=False,wob=lambda i,j:1+.05*sin(i*2.1))
 if ragged:
  for i in range(N):
   a=2*pi*i/N;t=.16+.42*q.random()*(1.3 if i%3==0 else .6);lat('Drzazga','Bark',R,around(a,r*.98*f[i],h-.05),[(0,.2),(t*.6,.15),(t,.02)],5,.016,(0,.1*cos(a),a),False)
def maw(R,r,w,h):
 # Paszcza w korzeniach zamiast bramy.
 prism('Paszcza','Root',R,arch(w*1.35,h*1.05,8),-r-.1,-r+.35,line=.022);prism('Głąb','Dark',R,arch(w,h,8),-r-.14,-r,line=0)
 for i in range(5):
  x=(i-2)*w*.19;z=h+w*.5*cos((i-2)*.62)-.04;lat('Kieł','Cream',R,(x,-r-.16,z),[(0,.075),(.3+.08*(i%2),.008)],5,.012,(pi,0,0),False)
def lamp(R,a,r,z,l,s=.17):
 # Czułek z wiszącym świecącym zarodnikiem.
 tube(R,'Stem',[around(a,r,z),around(a,r+l*.35,z+l*.75),around(a+.12,r+l*.8,z+l*.95),around(a+.2,r+l*1.1,z+l*.62)],[.1,.075,.055,.035],6,.016);x,y,w=around(a+.2,r+l*1.1,z+l*.62-s);glow(R,x,y,w,s)
def cage(o,z,r,w,cut=-.55,gold=True):
 # Okratek: kratowana kula z pięciokątnymi oknami, a w środku świeci rdzeń.
 bm=bmesh.new();bmesh.ops.create_icosphere(bm,subdivisions=1,radius=1);bm.faces.ensure_lookup_table()
 c=[f.calc_center_median().normalized() for f in bm.faces];E=[tuple(f.index for f in e.link_faces) for e in bm.edges];bm.free()
 for i,j in E:
  if min(c[i].z,c[j].z)<cut:continue
  m=(c[i]+c[j]).normalized();tube(o,'Team',[c[i]*r+V((0,0,z)),m*r*1.03+V((0,0,z)),c[j]*r+V((0,0,z))],[w*1.15,w,w*1.15],7,.02)
 for q in c:
  if q.z>=cut:ball('Węzeł','Gold' if gold else 'Team',o,q*r*1.02+V((0,0,z)),w*1.5,.016,8)

def castle(n):
 # Prastary pień: z jego wnętrza wykluwa się okratek. I jajo, II pęknięte jajo, III macki, IV cała klatka z rdzeniem.
 R=new('Zamek-Grzyby-'+['I','II','III','IV'][n-1]);r=1.28+.07*n;h=1.0+.28*n
 bigroots(R,r,1.35+.1*n,9,n+2);stump(R,r,h,4);maw(R,r*1.12,.8,.55)
 # Huby wspinają się spiralą dookoła pnia
 m=3+2*n
 for i in range(m):
  a=-pi/2+.75+i*(2*pi-1.2)/(m-1)*(1 if n<3 else 1.0);shelf(R,a,r*.93,.42+(h-.55)*((i*.62)%1),.62+.06*n-.06*(i%3),gold=n>2)
 for i in range([0,2,4,5][n-1]):lamp(R,[-.25,pi+.25,.95,pi-.95,pi/2][i],r*.95,h-.1,.8+.06*n)
 if n==1:
  ball('Jajo','Team',R,(0,0,h+.32),(.72,.72,.68),.028,14);spots(root('Plamy',(0,0,h+.32),R),.72,.68,[(-90,30,.14),(-30,50,.11),(-150,48,.12),(30,25,.13),(100,45,.12),(170,20,.12)])
 elif n==2:
  ball('Jajo','Venom',R,(0,0,h+.42),(.7,.7,.72),.02,12)
  for i in range(5):
   a=2*pi*i/5-pi/2+.6;P=[around(a,.72,h-.05),around(a,1.0,h+.45),around(a,.82,h+.95),around(a,.42,h+1.22)];tube(R,'Team',P,[.36,.36,.27,.07],8,.024,.55)
   x=around(a,1.07,h+.62);ball('Kropka','Cream',R,x,.1,.012,7)
 elif n==3:
  ball('Rdzeń','Venom',R,(0,0,h+.5),(.66,.66,.7),.022,12);ball('Blask','Light',R,(-.2,-.38,h+.85),.17,0,7)
  for i in range(6):
   a=2*pi*i/6-pi/2+pi/6;tube(R,'Team',[around(a,.85,h-.1),around(a,1.32,h+.45),around(a,1.38,h+1.05),around(a,1.0,h+1.6),around(a+.25,.5,h+1.75),around(a+.5,.3,h+1.5)],[.27,.25,.21,.17,.12,.05],8,.024)
   for u,z in ((1.6,.75),(1.42,1.36)):ball('Przyssawka','Cream',R,around(a,u,h+z),.095,.012,7)
 else:
  z=h+1.0;ball('Rdzeń','Venom',R,(0,0,z),(.72,.72,.78),.022,12);ball('Blask','Light',R,(-.22,-.42,z+.4),.19,0,7);cage(R,z,1.42,.155)
  for i in range(5):a=2*pi*i/5+pi/2;tube(R,'Team',[around(a,1.0,h-.15),around(a,1.35,z-.55),around(a,1.42,z-.1)],[.26,.2,.15],7,.022)
  for i in range(5):a=2*pi*i/5+pi/2;lat('Kolec','Gold',R,around(a,.42,z+1.36),[(0,.12),(.42,.015)],6,.016,(0,.32,a),False)
  ball('Szczyt','Light',R,(0,0,z+1.62),.15,.016,8)
 done(R,R.name)
if 'zamki' in PART:
 for n in (1,2,3,4):castle(n)

def petal(o,a,P,W,k='Team',stripe='Cream',th=.12,line=.022):
 # Płat gwiazdosza: P to (odległość, wysokość) kolejnych punktów, W ich szerokości.
 g=root('Płat',(0,0,0),o);g.rotation_euler.z=a;n=len(P)
 def slab(k,W,up,th,line,to):
  pts=[]
  for (x,z),w in list(zip(P,W))[:to]:pts+=[(x,-w,z+up),(x,0,z+up+th*.9),(x,w,z+up),(x,0,z+up-th)]
  m=len(pts)//4;F=[(i*4+j,i*4+(j+1)%4,i*4+4+(j+1)%4,i*4+4+j) for i in range(m-1) for j in range(4)]+[(0,1,2,3),tuple(range(4*m-4,4*m))];mk('Płat',mesh('Płat',pts,F),k,g,line=line)
 slab(k,W,0,th,line,n)
 if stripe:slab(stripe,[w*.34 for w in W],th*.62,.05,0,n-1)
def sack(R,z,r,n,gold):
 # Worek z zarodnikami i dziobem, z którego wychodzi wojsko.
 lat('Worek','Stem',R,(0,0,z),[(0,r*.55),(r*.3,r*.93),(r*.75,r),(r*1.2,r*.78),(r*1.42,r*.45)],14,.026)
 lat('Kołnierz','Gold' if gold else 'Coat',R,(0,0,z+r*1.36),[(0,r*.52),(.1,r*.5),(.3,r*.3)],12,.018,smooth=False,wob=lambda i,j:1+.07*(i%2));lat('Dziób','Venom',R,(0,0,z+r*1.36+.3),[(0,r*.24),(.03,r*.22)],10,0,smooth=False)
 for i in range(3+n):a=-pi/2+(i-(2+n)/2)*(2*pi/(3+n));ball('Plama','Coat',R,around(a,r*.95,z+r*(.62+.25*(i%2))),(.11,.11,.09),.01,6)
def pod(R,a,r,s):
 x,y,_=around(a,r,0);o=root('Kokon',(x,y,0),R);o.scale=(s,)*3;lat('Gniazdo','Bark',o,(0,0,0),[(0,.44),(.18,.4),(.26,.3)],9,.02,smooth=False,wob=lambda i,j:1+.1*(i%2));ball('Kokon','Team',o,(0,0,.46),(.3,.3,.42),.022,10)
 for t in (-1.9,-1.1,.6,2.4):ball('Plama','Venom',o,(cos(t)*.27,sin(t)*.27,.52+.1*(t>0)),.075,.0,6)
def barracks(n):
 # Gwiazdosz, czyli wylęgarnia. I–II leży rozłożony na ziemi, III–IV staje na własnych płatach.
 R=new('Koszary-Grzyby-'+['I','II','III','IV'][n-1]);k=[5,7,6,7][n-1];off=-pi/2+pi/k;L_=[1.55,1.95,1.8,1.9][n-1]
 if n<3:
  for i in range(k):
   a=off+2*pi*i/k;petal(R,a,[(.35,.3),(.8,.4),(L_*.72,.24),(L_*.92,.12),(L_*1.08,.3)],[.36,.46-.03*n,.33,.17,.03])
  sack(R,.28,.66+.1*n,n,False)
 else:
  up=.75 if n==3 else 1.1
  if n==4:
   for i in range(k):petal(R,off+pi/k+2*pi*i/k,[(.5,.12),(1.1,.16),(1.7,.13),(2.15,.06),(2.4,.2)],[.3,.38,.28,.14,.02],'Coat','Gill',.08)
  for i in range(k):
   a=off+2*pi*i/k;petal(R,a,[(.4,up+.18),(.85,up+.34),(1.3,up+.12),(L_*.92,up*.45),(L_*1.02,.05)],[.34,.42,.36,.25,.1],th=.14)
   if n==4:ball('Pazur','Gold',R,around(a,L_*1.02,.1),(.15,.15,.14),.016,7)
  sack(R,up+.15,.84 if n==3 else .92,n,n==4)
  lat('Rdzeń','Venom',R,(0,0,0),[(0,.55),(up*.5,.34),(up+.3,.45)],10,.018)
 for i,(a,r,s) in enumerate([(-.62,1.62,.8),(pi+.62,1.7,.95),(.5,1.75,.85),(pi-.5,1.7,1.0)][:[1,3,4,4][n-1]]):pod(R,a,r*(1.08 if n>2 else 1),s*(1 if n<3 else 1.1))
 if n==4:
  for i in range(4):lamp(R,pi/4+i*pi/2,.62,up+.95,.62,.14)
 done(R,R.name)
if 'koszary' in PART:
 for n in (1,2,3,4):barracks(n)

if 'reszta' in PART:
 # Wieża: palce diabła, pięć macek z rozerwanego jaja
 R=new('Wieza-Grzyby');ground(R,1.0,.95);bigroots(R,.5,.55,5,7,.3);lat('Jajo','Stem',R,(0,0,0),[(0,.5),(.3,.68),(.62,.62),(.72,.55)],12,.024,smooth=False,wob=lambda i,j:1+(.13*(i%2) if j==3 else 0));lat('Wnętrze','Dark',R,(0,0,.7),[(0,.5),(.02,.5)],12,0)
 for i in range(5):
  a=2*pi*i/5-pi/2+.3;tube(R,'Team',[around(a,.26,.55),around(a,.36,1.15),around(a,.44,1.75),around(a,.72,2.25),around(a+.1,1.08,2.35),around(a+.2,1.2,2.1)],[.2,.19,.17,.14,.1,.03],7,.022)
  for u,z in ((.24,1.55),(.55,2.28),(.88,2.47)):ball('Przyssawka','Cream',R,around(a,u,z),.075,.01,6)
 ball('Rdzeń','Venom',R,(0,0,1.75),.27,.02,9);rod('Szypuła','Stem',R,(0,0,.6),(0,0,1.6),.1,.014,7);done(R,'Wieza-Grzyby')
 # Chata: kępa czernidłaków, wysokie dzwony o postrzępionym brzegu
 R=new('Chata-Grzyby');ground(R,1.1,.95)
 for x,y,h,q in ((0,.12,1.15,.62),(-.62,-.12,.72,.45),(.6,-.05,.85,.48),(.22,-.55,.4,.3)):
  o=root('Czernidłak',(x,y,0),R);o.rotation_euler=(0,x*.16,0);lat('Trzon','Stem',o,(0,0,0),[(0,q*.5),(h,q*.36)],10,.018,smooth=False)
  lat('Dzwon','Thatch',o,(0,0,h-.3),[(-.05,q*1.05),(.15,q*.95),(.6*q+.2,q*.84),(1.25*q+.2,q*.5),(1.55*q+.2,q*.14)],14,.022,smooth=False,wob=lambda i,j:1+(.09*(i%2) if j<2 else 0));lat('Czubek','Coat',o,(0,0,h-.1+1.4*q),[(0,q*.33),(.12*q+.05,q*.26),(.3*q+.05,.03)],9,.014)
 door(R,.3,.3,-.23);done(R,'Chata-Grzyby')
 def scorch(R,w):lat('Pogorzelisko','Char',R,(0,0,0),[(0,w*.62,w*.52),(.03,w*.6,w*.5)],26,0,wob=lambda i,j:1+.07*sin(i*pi*3/13)+.05*sin(i*pi*7/13))
 def debris(R,w,q,n,kinds):
  for i in range(n):a=q.uniform(0,2*pi);u=q.uniform(.6,1);s=q.uniform(.14,.3);stone('Strzęp',kinds[i%len(kinds)],R,(cos(a)*u*w*.5,sin(a)*u*w*.42,.05),(s,s*.8,s*.7),q,.018,q.random()*3)
 # Ruiny zamku: rozłupany pień i połamana klatka
 R=new('Ruiny-Zamek-Grzyby');scorch(R,5);bigroots(R,1.1,1.3,7,5,.35);q=random.Random(8);f=[q.uniform(.9,1.1) for _ in range(16)]
 lat('Pień','Bark',R,(0,.1,0),[(0,1.6),(.3,1.35),(.62,1.25)],16,.026,smooth=False,wob=lambda i,j:f[i]);lat('Wnętrze','Dark',R,(0,.1,.62),[(0,1.0),(.02,1.0)],16,0,smooth=False)
 for i in range(16):a=2*pi*i/16;t=q.uniform(.15,1.0 if 3<i<9 else .4);lat('Drzazga','Bark',R,(cos(a)*1.15,sin(a)*1.15+.1,.55),[(0,.25),(t*.6,.17),(t,.02)],5,.018,(0,0,a),False)
 for a,x,y in ((.3,1.3,-1.1),(2.2,-1.5,-.9),(-.5,.3,-1.7)):tube(R,'Team',[(x-cos(a)*.7,y-sin(a)*.7,.05),(x,y,.5),(x+cos(a)*.5,y+sin(a)*.5,.35),(x+cos(a)*.8,y+sin(a)*.8,.06)],[.17,.15,.12,.06],7,.02)
 shelf(R,-1.1,1.15,.4,.5);debris(R,5,q,12,['Bark','Gill','Root']);ball('Rdzeń','Venom',R,(-.15,.05,.62),(.4,.4,.2),.016,9);done(R,R.name)
 # Ruiny koszar: zwiędła gwiazda, w której rośnie nowy kokon
 R=new('Ruiny-Koszary-Grzyby');scorch(R,3.4);q=random.Random(5)
 for i in range(6):petal(R,-pi/2+pi/6+2*pi*i/6+q.uniform(-.15,.15),[(.35,.1),(.8,.22),(1.2,.1),(1.5,.06),(1.7,.22)],[.3,.34,.24,.13,.02],'Bark','Gill',.09)
 lat('Worek','Gill',R,(0,0,0),[(0,.55),(.3,.68),(.42,.6)],11,.02,smooth=False,wob=lambda i,j:1+(.16*(i%2) if j==2 else 0));lat('Wnętrze','Dark',R,(0,0,.4),[(0,.5),(.02,.5)],11,0);ball('Kokon','Team',R,(0,0,.5),(.24,.24,.3),.018,9);debris(R,3.4,q,8,['Gill','Bark','Root']);done(R,R.name)
 # Grzybnia na ziemi wokół budynku. Promień 1, Unity rozciąga ją do zasięgu.
 R=new('Grzybnia');q=random.Random(3);w=lambda i,j:1+.05*sin(i*2*pi*5/40)+.035*sin(i*2*pi*11/40+1);lat('Ziemia','Mycel',R,(0,0,0),[(0,1),(.012,.985)],40,0,smooth=False,wob=w)
 def vein(a,r,l,wd,depth):
  x,y=cos(a)*r,sin(a)*r;P=[(x,y)]
  for i in range(3):a+=q.uniform(-.3,.3);x+=cos(a)*l/3;y+=sin(a)*l/3;P.append((x,y))
  pts=[];nrm=(-sin(a),cos(a))
  for i,(x,y) in enumerate(P):t=wd*(1-.28*i);pts+=[(x+nrm[0]*t,y+nrm[1]*t,.02),(x-nrm[0]*t,y-nrm[1]*t,.02)]
  if max(x*x+y*y for x,y in P)<.93:mk('Nić',mesh('Nić',pts,[(i*2,i*2+1,i*2+3,i*2+2) for i in range(3)],False),'Cream',R,line=0)
  if depth:
   for s in (-1,1):e=P[2] if s>0 else P[3];vv=math.atan2(e[1],e[0]);vein2(e,vv+s*q.uniform(.4,.7),l*.55,wd*.6)
 def vein2(e,a,l,wd):
  f=(e[0]+cos(a)*l,e[1]+sin(a)*l)
  if f[0]**2+f[1]**2<.9:mk('Nić',mesh('Nić',[(e[0]-sin(a)*wd,e[1]+cos(a)*wd,.02),(e[0]+sin(a)*wd,e[1]-cos(a)*wd,.02),(f[0]+sin(a)*wd*.3,f[1]-cos(a)*wd*.3,.02),(f[0]-sin(a)*wd*.3,f[1]+cos(a)*wd*.3,.02)],[(0,1,2,3)],False),'Cream',R,line=0)
 for i in range(13):vein(2*pi*i/13+q.uniform(-.1,.1),.3,q.uniform(.5,.62),.017,1)
 for i in range(9):a=q.uniform(0,2*pi);u=q.uniform(.55,.88);lat('Kiełek','Venom',R,(cos(a)*u,sin(a)*u,.018),[(0,.02),(.006,.017)],7,0)
 for o in R.children:
  if o.name.startswith('Nić') and o.data.polygons[0].normal.z<0:o.data.flip_normals()
 done(R,'Grzybnia')
 # Zarodnik na ziemi (rośnie do grzybka) i pocisk z zarodników
 R=new('Zarodnik');lat('Kiełek','Stem',R,(0,0,0),[(0,.13),(.16,.09)],6,.016);lat('Kapelusz','Team',R,(0,0,.17),[(-.03,.17),(0,.2),(.1,.15),(.17,.05)],8,.018)
 for x,y in ((.2,-.1),(-.17,-.14)):lat('Blask','Venom',R,(x,y,0),[(0,.045),(.05,.055),(.1,.01)],5,.01)
 done(R,'Zarodnik')
 R=new('Pocisk-Jad');ball('Jad','Venom',R,(0,0,0),.18,.028,9);ball('Blask','Light',R,(-.05,-.08,.11),.07,0,6)
 for i,(x,y,z,s) in enumerate([(.06,.26,.03,.1),(-.05,.42,-.02,.07),(.02,.55,.03,.045)]):ball('Ślad','Venom',R,(x,y,z),s,.018,7)
 done(R,'Pocisk-Jad')
