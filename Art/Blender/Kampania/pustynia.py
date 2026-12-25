# Pustynia, mapa Last Stand:  blender -b -P Art/Blender/Kampania/pustynia.py
import sys,os
sys.path.insert(0,os.path.dirname(os.path.abspath(__file__)))
from wspolne import *
start()

def layered(o,x,y,r,h,q,ry=None,cap='Wydma'):
 # Skała z poziomych warstw: jaśniejsze i ciemniejsze pasy, każdy trochę cofnięty.
 N=9;w=[q.uniform(.86,1.12) for _ in range(N)];turn=q.random()*3;s=(ry or r)/r;z=-.05;n=max(3,round(h/.55));e=root('Skała',(x,y,0),o);e.scale=(1,s,1)
 for i in range(n):
  t=i/n;hh=h/n;rr=r*(1-.34*t)*(1.05 if i%2 else .95)
  lat('Warstwa','Piaskowiec' if i%2 else 'PiaskowiecB',e,(0,0,z),[(0,rr*1.03),(hh*.8,rr),(hh,rr*.93)],N,.028,(0,0,turn),False,lambda a,j:w[a]);z+=hh
 if cap:lat('Piasek',cap,e,(0,0,z-.03),[(0,r*.62),(.1,r*.5)],N,.014,(0,0,turn),False,lambda a,j:w[a])

o=asset('Pustynia-Mesa-A');q=rn(3)
for x,y,r,h in [(0,.4,2.1,3.3),(2.1,-.1,1.3,2.0),(-2.0,0,1.15,1.5),(.7,-1.3,.8,.8)]:layered(o,x,y,r,h,q)
o=asset('Pustynia-Mesa-B');q=rn(5)
for x,y,r,h in [(-1.0,.3,1.5,2.7),(1.3,.4,1.7,2.1),(.2,-.7,1.0,1.1)]:layered(o,x,y,r,h,q)
o=asset('Pustynia-Iglica');q=rn(7);layered(o,0,0,.72,3.1,q,None,None);layered(o,.75,-.25,.42,1.2,q,None,None);stone('Głaz','PiaskowiecB',o,(0,0,3.15),(.62,.56,.4),q,.026)
o=asset('Pustynia-Luk');q=rn(9)   # skalny łuk
for s in (-1,1):layered(o,s*1.75,0,.72,1.7,q,None,None)
for i in range(9):
 a=pi*(i+.5)/9;stone('Sklepienie','Piaskowiec' if i%2 else 'PiaskowiecB',o,(cos(a)*1.72,q.uniform(-.06,.06),1.55+sin(a)*1.0),(.56,.6,.46),q,.028,q.random()*3)
o=asset('Pustynia-Glazy');q=rn(11)
for x,y,a,c,h in [(0,.1,.64,.54,.5),(.72,-.2,.4,.36,.32),(-.6,-.2,.42,.36,.36),(.2,-.62,.24,.2,.18)]:stone('Głaz','Piaskowiec' if a>.5 else 'PiaskowiecB',o,(x,y,h*.24),(a,c,h),q,.026,q.random()*3)
def dune(name,w,d,h,seed):
 # Wydma: łagodny grzbiet z ostrą krawędzią, zwrócona w stronę wiatru.
 o=asset(name);q=rn(seed);N=13;pts=[];F=[]
 for j,(y,z) in enumerate([(-1,0),(-.55,.42),(-.08,1),(.12,.72),(.55,.2),(1,0)]):
  for i in range(N):
   t=-1+2*i/(N-1);e=math.sqrt(max(0,1-t*t));pts.append(V((t*w,(y*e+.22*sin(t*2.4+seed))*d,z*h*e**1.3)))
   if i and j:a=(j-1)*N+i-1;F.append((a,a+1,a+1+N,a+N))
 split=N-1;lit=[f for k,f in enumerate(F) if k<2*split];dark=[f for k,f in enumerate(F) if k>=2*split]
 for k,fs in (('Wydma',lit),('Piach',dark)):
  used=sorted({v for f in fs for v in f});at={v:i for i,v in enumerate(used)};mk('Wydma',mesh('Wydma',[pts[v] for v in used],[tuple(at[v] for v in f) for f in fs],False),k,o,line=.02)
dune('Pustynia-Wydma-A',3.6,1.7,1.0,1);dune('Pustynia-Wydma-B',2.3,1.2,.7,4)

# ── Rośliny ───────────────────────────────────────────────────────────────
def limb(o,k,pts,w,N=9):
 for a,d in zip(pts,pts[1:]):rod('Pęd',k,o,a,d,w,.024,N)
 for p in pts[1:]:ball('Kolano',k,o,p,(w,w,w),.024,N)
def ribs(o,x,y,z0,z1,w,k='KaktusB'):
 for i in range(4):
  a=-pi/2+(i-1.5)*.55;rod('Żebro',k,o,(x+cos(a)*w,y+sin(a)*w,z0),(x+cos(a)*w,y+sin(a)*w,z1),.022,0,4)
o=asset('Pustynia-Kaktus-A');limb(o,'Kaktus',[(0,0,0),(0,0,2.5)],.27);limb(o,'Kaktus',[(0,0,.95),(.68,0,1.05),(.68,0,1.95)],.17);limb(o,'Kaktus',[(0,0,1.3),(-.6,0,1.38),(-.6,0,2.05)],.15)
ribs(o,0,0,.15,2.45,.27);ribs(o,.68,0,1.1,1.9,.17)
for x,z in ((0,2.76),(.68,2.12)):lat('Kwiat','PetalB',o,(x,0,z),[(0,.06),(.1,.15),(.13,.05)],7,.012,smooth=False)
o=asset('Pustynia-Kaktus-B');q=rn(13)
for x,y,r in [(0,.05,.42),(.62,-.12,.3),(-.55,-.15,.26)]:
 lat('Kula','Kaktus',o,(x,y,0),[(0,r*.7),(r*.45,r),(r*1.1,r*.93),(r*1.55,r*.4)],14,.022,wob=lambda i,j:1.06 if i%2 else .9)
 lat('Kwiat','PetalB' if r>.35 else 'Platki',o,(x,y,r*1.5),[(0,.07),(.1,.16),(.13,.05)],7,.012,smooth=False)
o=asset('Pustynia-Kaktus-C')
for x,y,z,s,a in [(0,0,.4,.42,0),(.34,.02,.98,.3,.5),(-.3,0,.95,.32,-.4),(.55,0,1.42,.2,.6),(-.1,.02,1.42,.24,.1)]:ball('Placek','KaktusB',o,(x,y,z),(s*.8,.14,s),.022,10,(0,a,0));
for x,z in ((.62,1.64),(-.08,1.68),(-.42,1.28)):ball('Owoc','PetalB',o,(x,0,z),.075,.01,6)
def palm(name,pts,n,r,seed,nuts=True):
 o=asset(name);q=rn(seed)
 for i,(a,d) in enumerate(zip(pts,pts[1:])):rod('Pień','Pien',o,a,d,.19-.022*i,.022,8,.15-.018*i)
 top=V(pts[-1])
 for i in range(n):
  a=2*pi*i/n+q.uniform(-.15,.15);R=r*q.uniform(.88,1.1);dr=V((cos(a),sin(a),0));sd=V((-sin(a),cos(a),0));P2=[];ks=[(0,.05,.0),(.3,.24,.3),(.62,.26,.2),(.86,.17,-.18),(1,.02,-.5)]
  for t,w,z in ks:
   c=top+dr*(R*t)+V((0,0,z*r*.62));P2+=[c-sd*w*r*.62-V((0,0,.07)),c+V((0,0,.05)),c+sd*w*r*.62-V((0,0,.07))]
  F=[]
  for j in range(len(ks)-1):
   for s in (0,1):k=j*3+s;F.append((k,k+3,k+4,k+1))
  up=[f if (P2[f[1]]-P2[f[0]]).cross(P2[f[3]]-P2[f[0]]).z>0 else f[::-1] for f in F]
  mk('Liść',mesh('Liść',P2,up,False),'Palma' if i%2 else 'Leaf',o,line=.02);mk('Liść',mesh('Liść',[p-V((0,0,.012)) for p in P2],[f[::-1] for f in up],False),'Pine',o,line=0)
 if nuts:
  for i in range(3):ball('Kokos','Boot',o,top+V((cos(i*2.1)*.17,sin(i*2.1)*.17,-.12)),.12,.014,7)
palm('Pustynia-Palma-A',[(0,0,0),(.12,0,.9),(.36,0,1.8),(.72,0,2.6)],8,1.35,1);palm('Pustynia-Palma-B',[(0,0,0),(-.1,0,.8),(-.34,0,1.5),(-.5,0,2.1)],7,1.2,2);palm('Pustynia-Palma-Mala',[(0,0,0),(.03,0,.55)],7,.85,3,False)
o=asset('Pustynia-Agawa');q=rn(17)
for i in range(11):
 a=2*pi*i/11+q.uniform(-.1,.1);blades(o,'Kaktus' if i%2 else 'KaktusB',[(cos(a)*.08,sin(a)*.08,cos(a)*.52,sin(a)*.52,.5+.2*(i%3)/2)],.085)
o=asset('Pustynia-Krzew');q=rn(19)
for i in range(11):
 a=q.uniform(0,2*pi);r=q.uniform(.2,.48);p=(cos(a)*r,sin(a)*r,q.uniform(.35,.68));rod('Gałązka','Uschle',o,(0,0,0),p,.03,.008,4,.014);rod('Gałązka','Uschle',o,(p[0]*.6,p[1]*.6,p[2]*.6),(p[0]*.6+q.uniform(-.2,.2),p[1]*.6,p[2]+.05),.018,.006,4,.01)
o=asset('Pustynia-Trawa');q=rn(23);blades(o,'Uschle',[(q.uniform(-.25,.25),q.uniform(-.18,.18),q.uniform(-.2,.2),0,q.uniform(.25,.55)) for _ in range(9)],.035)

# ── Ślady ludzi ───────────────────────────────────────────────────────────
def column(o,x,y,h,r,cap=True,lean=0,k='Mur'):
 e=root('Kolumna',(x,y,0),o);e.rotation_euler=(0,lean,0);box('Baza',k,e,(0,0,.1),(r*2.7,r*2.7,.24),line=.02);lat('Trzon',k,e,(0,0,.2),[(0,r*1.05),(h-.2,r*.88)],10,.022,smooth=False,wob=lambda i,j:1.04 if i%2 else .95)
 if cap:lat('Głowica',k,e,(0,0,h),[(0,r*.95),(.18,r*1.45),(.26,r*1.45)],10,.02,smooth=False);box('Płyta',k,e,(0,0,h+.34),(r*3.1,r*3.1,.18),line=.02)
o=asset('Pustynia-Ruina');q=rn(29)
box('Stylobat','Mur',o,(0,.15,.06),(4.0,1.9,.22),line=.024);column(o,-1.45,.35,2.2,.25);column(o,-.45,.35,2.2,.25);column(o,.6,.35,1.25,.25,False);column(o,1.5,.35,.7,.25,False)
box('Architraw','Mur',o,(-.95,.35,2.74),(1.75,.62,.36),(0,.015,0),.024);box('Fryz','Tkanina',o,(-.95,.02,2.74),(1.5,.03,.12),(0,.015,0),0)
lat('Bęben','Mur',o,(1.0,-.6,.26),[(-.36,.25),(.36,.25)],10,.022,(rad(90),0,.7),False)
for x,y in [(-1.7,-.75),(1.9,-.5),(.1,-.75)]:stone('Gruz','Mur',o,(x,y,.06),(.26,.22,.2),q,.02,x)
o=asset('Pustynia-Obelisk')
box('Cokół','Mur',o,(0,0,.14),(1.15,1.15,.34),line=.024);lat('Trzon','Mur',o,(0,0,.3),[(0,.52),(2.7,.33),(3.15,.02)],4,.028,(0,0,rad(45)),False);lat('Szczyt','Gold',o,(0,0,2.92),[(0,.36),(.42,.02)],4,.02,(0,0,rad(45)),False)
for z,w in ((.95,.34),(1.4,.3),(1.85,.27)):box('Znak','Tkanina',o,(0,-.4+.085*(z-.3)/1.25*1.1,z),(w,.05,.16),(rad(-4),0,0),0)
o=asset('Pustynia-Piramida')
for i in range(6):box('Stopień','Mur' if i%2 else 'Wydma',o,(0,0,.32+i*.62),(6.0-i*1.02,6.0-i*1.02,.66),line=.034,bev=.04)
lat('Szczyt','Gold',o,(0,0,3.95),[(0,.55),(.62,.02)],4,.028,(0,0,rad(45)),False)
prism('Wejście','Dark',o,arch(.8,.75,5),-3.06,-2.6,line=.02);box('Nadproże','Tkanina',o,(0,-3.08,1.32),(1.3,.12,.2),line=.018)
o=asset('Pustynia-Namiot')
lat('Płótno','Canvas',o,(0,0,0),[(0,1.35,1.1),(.75,1.12,.92),(1.75,.12,.1)],8,.028,(0,0,pi/8),False)
lat('Pas','Tkanina',o,(0,0,.62),[(0,1.19,.985),(.2,1.08,.89)],8,.012,(0,0,pi/8),False);prism('Wejście','Dark',o,[(-.36,0),(.36,0),(0,1.05)],-1.08,-.75,line=.014)
rod('Maszt','Wood',o,(0,0,1.6),(0,0,2.25),.04,.012,5);f=root('Proporzec',(0,0,0),o);flag('Proporzec','PetalB',f,.03,2.05,.55,.26)
lat('Dzban','Miedz',o,(1.35,-.75,0),[(0,.13),(.2,.23),(.4,.16),(.5,.1),(.55,.14)],10,.016);lat('Dzban','Mur',o,(1.7,-.5,0),[(0,.1),(.16,.18),(.32,.1),(.38,.12)],10,.014)
o=asset('Pustynia-Szkielet')
for i in range(6):
 x=-1.0+i*.4;h=.95-.1*abs(i-2)
 for s in (-1,1):
  rod('Żebro','Bone',o,(x,s*.06,h+.05),(x+.06,s*.52,h*.62),.055,.012,5,.05);rod('Żebro','Bone',o,(x+.06,s*.52,h*.62),(x+.1,s*.42,-.03),.05,.012,5,.022)
 ball('Krąg','Bone',o,(x,0,h+.05),(.15,.11,.12),.014,7)
ball('Czaszka','Bone',o,(1.72,-.1,.3),(.46,.28,.28),.022,9)
for s in (-1,1):ball('Oczodół','Dark',o,(1.86,-.1+s*.22,.38),(.09,.07,.09),0,6)
rod('Róg','Bone',o,(1.45,-.25,.5),(1.15,-.5,.85),.07,.012,5,.015);rod('Róg','Bone',o,(1.45,.08,.5),(1.15,.35,.85),.07,.012,5,.015)
o=asset('Pustynia-Rekaw')   # rękaw z płótna pokazuje, że idzie wiatr
stone('Podstawa','PiaskowiecB',o,(0,0,.08),(.36,.32,.24),rn(2),.02);rod('Maszt','Wood',o,(0,0,0),(0,0,2.6),.055,.014,6)
for i in range(4):rod('Rękaw','Tkanina' if i%2 else 'Canvas',o,(.05+i*.34,0,2.45-.05*i),(.39+i*.34,0,2.4-.07*i),.22-.035*i,.014,8,.19-.035*i)
finish('Pustynia-01')
