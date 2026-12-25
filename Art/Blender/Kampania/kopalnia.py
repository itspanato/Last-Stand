# Stara kopalnia, mapa Last Stand:  blender -b -P Art/Blender/Kampania/kopalnia.py
import sys,os
sys.path.insert(0,os.path.dirname(os.path.abspath(__file__)))
from wspolne import *
start()

def wheel(o,x,y,z,r,k='Rdza',w=.1,spokes=6):
 # Koło linowe w płaszczyźnie XZ, przodem do kamery.
 N=16;out=[(r*cos(2*pi*i/N),r*sin(2*pi*i/N)) for i in range(N)];inn=[(p*.8,q*.8) for p,q in out]
 pts=[(p,s,q) for s in (-w,w) for ring in (out,inn) for p,q in ring];F=[]
 for i in range(N):
  j=(i+1)%N;F+=[(i,j,N+j,N+i),(2*N+i,3*N+i,3*N+j,2*N+j),(i,2*N+i,2*N+j,j),(N+i,N+j,3*N+j,3*N+i)]
 mk('Koło',mesh('Koło',pts,F),k,o,(x,y,z),line=.022)
 for i in range(spokes//2):
  a=pi*i/(spokes//2);rod('Szprycha','Boot',o,(x-cos(a)*r*.82,y,z-sin(a)*r*.82),(x+cos(a)*r*.82,y,z+sin(a)*r*.82),.045,.01,5)
 lat('Piasta','Steel',o,(x,y,z),[(-w*1.5,.13),(w*1.5,.13)],8,.014,(rad(90),0,0))
def vein(o,x,y,z,s,q,n=4):
 # Złote kryształy wystające ze skały.
 for i in range(n):
  a=q.uniform(-.7,.7);b_=q.uniform(-.5,.2);h=s*q.uniform(.7,1.25)
  lat('Złoto','Gold',o,(x+q.uniform(-.5,.5)*s,y+q.uniform(-.2,.2)*s,z),[(0,s*.2),(h*.62,s*.24),(h,.02)],5,.014,(b_,a,q.random()*3),False)

# ── Szyb: barwa daszków i chorągwi mówi, czyja jest kopalnia ──────────────
o=asset('Kopalnia-Szyb');q=rn(5)
for x,y,r,h,c in [(-1.9,.9,1.0,1.9,'Darn'),(1.95,1.0,1.05,2.1,'Darn'),(-1.0,1.7,1.1,2.6,'Darn'),(1.0,1.75,1.1,2.8,'Darn'),(0,1.5,1.0,2.2,None),(-2.75,.35,.6,1.0,None),(2.8,.4,.62,1.15,None)]:
 block(o,x,y,r,h,'Ochra' if x<0 else 'OchraB',q,c,7,ch=.16)
prism('Wnętrze','Dark',o,[(-.72,0),(.72,0),(.72,1.35),(-.72,1.35)],.1,.7,line=.01)
for s in (-1,1):box('Stempel','Wood',o,(s*.82,.05,.74),(.24,.26,1.5),(0,s*.04,0),.022)
box('Belka','Wood',o,(0,.03,1.56),(2.1,.3,.26),line=.024)
# Wieża wyciągowa stoi nad wejściem na czterech nogach.
for s in (-1,1):
 for y,t in ((-.1,.55),(1.5,.95)):rod('Noga','Wood',o,(s*1.35,y,1.45 if y>0 else 0),(s*.42,t,4.5),.13,.022,6,.1)
 rod('Zastrzał','Coat',o,(s*1.2,.0,.75),(-s*.62,.42,3.45),.06,.014,5)
for z,w in ((2.35,1.72),(3.4,1.2)):box('Rygiel','Coat',o,(0,.3+.06*z,z),(w,.16,.17),line=.018)
box('Pomost','Wood',o,(0,.72,4.5),(1.5,1.0,.16),line=.024)
wheel(o,0,.62,4.98,.62)
rod('Lina','Boot',o,(0,.3,1.2),(0,.38,4.4),.03,.006,4)
for s in (-1,1):
 a=math.atan2(.62,.85);box('Daszek','Team',o,(s*.52,.75,5.86),(1.24,1.35,.13),(0,s*a,0),.028,.03)
for s in (-1,1):
 for y in (.2,1.28):rod('Słupek','Wood',o,(s*.66,y,4.55),(s*.66,y,5.72),.055,.012,5)
rod('Maszt','Boot',o,(0,.75,6.1),(0,.75,7.35),.045,.012,6);f=root('Chorągiew',(0,.75,0),o);flag('Chorągiew','Team',f,.04,6.98,1.15,.62,.016)
for s in (-1,1):
 # Proporce po bokach wejścia.
 rod('Drzewce','Boot',o,(s*1.45,-.35,0),(s*1.45,-.35,2.15),.04,.012,6);box('Proporzec','Team',o,(s*1.45,-.4,1.55),(.5,.05,.95),line=.016,bev=.01)
 lat('Gałka','Gold',o,(s*1.45,-.35,2.12),[(0,.06),(.08,.1),(.2,.02)],7,.012)
 lantern(o,s*.98,-.12,1.2)
vein(o,-2.0,.1,.95,.5,q,4);vein(o,2.05,.12,1.0,.55,q,4);vein(o,-1.05,.75,2.05,.42,q,3);vein(o,2.75,-.12,.6,.36,q,3)
for i in range(4):box('Podkład','Boot',o,(0,-.25-i*.42,.03),(1.0,.17,.07),line=.01)
for s in (-1,1):box('Szyna','Steel',o,(s*.3,-.9,.1),(.06,1.75,.07),line=.01,bev=.01)

o=asset('Kopalnia-Zyla');q=rn(21)
for x,y,a,c,h in [(0,.1,.75,.6,.72),(.75,-.15,.45,.4,.42),(-.68,-.18,.48,.4,.46)]:stone('Głaz','Ruda',o,(x,y,h*.24),(a,c,h),q,.026,q.random()*3)
vein(o,0,-.12,.45,.55,q,5);vein(o,.7,-.32,.25,.36,q,3);vein(o,-.62,-.34,.28,.34,q,2)
o=asset('Kopalnia-Halda');q=rn(23)
lat('Hałda','Ochra',o,(0,0,0),[(0,1.55,1.15),(.35,1.15,.85),(.75,.62,.46),(.98,.16,.12)],11,.03,smooth=False,wob=lambda i,j:1+.1*sin(i*2.3+j))
for i in range(9):
 a=q.uniform(-2.9,-.25);r=q.uniform(.7,1.35);stone('Urobek','Ruda' if i%3 else 'Gold',o,(cos(a)*r,sin(a)*r*.75,.1+.45*(1.4-r)),(.2,.17,.15),q,.014,i)
rod('Łopata','Wood',o,(.75,-.35,.35),(1.05,-.45,1.35),.035,.01,5);box('Szufla','Steel',o,(.72,-.34,.3),(.24,.05,.3),(0,.3,0),.012)
o=asset('Kopalnia-Glazy');q=rn(25)
for x,y,a,c,h in [(0,.1,.62,.52,.58),(.68,-.18,.4,.35,.34),(-.6,-.2,.42,.36,.42)]:stone('Głaz','OchraB' if a<.5 else 'Ochra',o,(x,y,h*.24),(a,c,h),q,.026,q.random()*3)
def quarry(name,seed,cap,h):
 # Ściana odkrywki w dwóch stopniach.
 o=asset(name);q=rn(seed)
 for x,y,r,t in [(-1.65,.4,.64,1.1),(-.95,.42,.62,1.0),(-.25,.46,.68,1.16),(.45,.4,.62,.98),(1.05,.44,.66,1.12),(1.75,.4,.6,1.0)]:block(o,x,y,r,h*t,'Ochra' if q.random()>.4 else 'OchraB',q,cap,7,ch=.15)
 for x,y,r,t in [(-1.4,-.35,.55,.5),(-.5,-.4,.6,.42),(.4,-.38,.56,.52),(1.3,-.36,.58,.44)]:block(o,x,y,r,h*t,'OchraB',q,None,6)
 if seed%2:vein(o,-.2,-.2,h*.52,.4,q,3);vein(o,1.35,-.1,h*.5,.34,q,2)
quarry('Kopalnia-Skarpa',31,'Darn',2.0);quarry('Kopalnia-Skarpa-B',32,'Darn',2.3)
o=asset('Kopalnia-Wozek');q=rn(8)
for x in (-.28,.28):
 for s in (-1,1):lat('Koło','Boot',o,(x,s*.36,.17),[(-.04,.15),(.04,.15)],9,.012,(rad(90),0,0))
box('Kosz','Rdza',o,(0,0,.46),(.98,.66,.44),line=.022,bev=.05);box('Obręcz','Steel',o,(0,0,.67),(1.04,.72,.07),line=.014)
for i in range(8):stone('Złoto','Gold',o,(-.33+.22*(i%4),(-.13 if i<4 else .14),.74+q.uniform(0,.1)),(.18,.16,.15),q,.014,i)
o=asset('Kopalnia-Dom')
box('Podmurówka','Ochra',o,(0,0,.14),(2.5,1.9,.3),line=.024);box('Ściany','Coat',o,(0,0,.85),(2.3,1.7,1.2),line=.022)
for x in (-1.1,-.36,.36,1.1):box('Słup','Wood',o,(x,-.87,.85),(.14,.08,1.2),line=.012)
prism('Szczyt','Coat',o,[(-1.15,0),(1.15,0),(0,.95)],-.83,.83,(0,0,1.44));gable(o,2.4,1.8,1.4,1.05,'Miedz',.26,.13)
prism('Drzwi','Boot',o,arch(.52,.55,5),-.98,-.86,(-.68,0,.3),line=.014);box('Okno','Flame',o,(.05,-.9,.95),(.44,.06,.36),line=.018);box('Szpros','Boot',o,(.05,-.94,.95),(.05,.05,.38),line=0)
box('Komin','Ochra',o,(.7,.3,2.0),(.34,.34,1.0),line=.022)
rod('Kilof','Wood',o,(.72,-.98,.3),(1.0,-.93,1.15),.03,.01,5);rod('Grot','Steel',o,(.72,-.95,1.08),(1.25,-.93,1.12),.045,.012,5,.02)
o=asset('Kopalnia-Skrzynie');q=rn(41)
box('Skrzynia','Wood',o,(-.4,.05,.3),(.72,.6,.6),(0,0,.12),.022);box('Okucie','Steel',o,(-.4,.05,.3),(.1,.64,.64),(0,0,.12),.012);box('Skrzynia','Coat',o,(.36,.1,.24),(.6,.52,.48),(0,0,-.2),.02)
lat('Beczka','Wood',o,(.25,-.5,0),[(0,.2),(.25,.26),(.52,.2)],10,.018);lat('Obręcz','Steel',o,(.25,-.5,.18),[(0,.258),(.08,.265)],10,.01)
for i in range(7):stone('Złoto','Gold',o,(.36+q.uniform(-.2,.2),.1+q.uniform(-.16,.16),.52+q.uniform(0,.1)),(.13,.12,.1),q,.012,i)
o=asset('Kopalnia-Zuraw')
for s in (-1,1):rod('Noga','Wood',o,(s*.65,.1,0),(0,0,2.5),.09,.018,6)
rod('Noga','Wood',o,(0,.85,0),(0,0,2.5),.09,.018,6);rod('Ramię','Coat',o,(-.55,.2,2.0),(1.55,-.3,3.0),.08,.018,6)
rod('Lina','Boot',o,(1.5,-.29,2.95),(1.5,-.29,1.05),.022,.006,4);lat('Wiadro','Rdza',o,(1.5,-.29,.6),[(0,.2),(.42,.3)],9,.018);q=rn(3)
for i in range(4):stone('Złoto','Gold',o,(1.5+q.uniform(-.13,.13),-.29+q.uniform(-.13,.13),1.02),(.14,.13,.11),q,.012,i)
lat('Kołowrót','Boot',o,(-.35,.12,1.15),[(-.4,.16),(.4,.16)],8,.014,(0,rad(90),0))
o=asset('Kopalnia-Stemple')
for i in range(5):rod('Bal','Trunk',o,(-1.0,-.36+i*.24 if i<3 else -.24+(i-3)*.24,.13 if i<3 else .34),(1.0,-.36+i*.24 if i<3 else -.24+(i-3)*.24,.13 if i<3 else .34),.12,.016,7)
o=asset('Kopalnia-Krzak')
for x,y,z,s,k in [(0,0,.26,.42,'Autumn'),(.46,-.08,.18,.32,'Darn'),(-.42,-.06,.2,.34,'Miedz')]:ball('Liście',k,o,(x,y,z),(s,s*.86,s*.68),.022,9,(0,0,x*3),(-60,-12,30,72))
o=asset('Kopalnia-Trawa');q=rn(9)
blades(o,'Darn',[(q.uniform(-.3,.3),q.uniform(-.2,.2),q.uniform(-.12,.12),0,q.uniform(.25,.5)) for _ in range(9)],.04)
finish('Kopalnia-01')
