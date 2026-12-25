# Pola kampanii:  blender -b -P Art/Blender/Kampania/pola.py
# Zagony mają 4,36 × 3,36 m, tak jak dotychczasowe „Pole”, więc układa się je co 4,3 i 3,4 m.
import sys,os
sys.path.insert(0,os.path.dirname(os.path.abspath(__file__)))
from wspolne import *
start()
def bed(name,k='Gleba',rows=0,rk='Gleba'):
 o=asset(name);box('Ziemia',k,o,(0,0,0),(4.36,3.36,.05),line=0,bev=0)
 for j in range(rows):box('Redlina',rk,o,(0,-1.4+j*2.8/(rows-1),.05),(4.2,.24,.12),line=0,bev=.05)
 return o

# ── Zagony ────────────────────────────────────────────────────────────────
def corn(o,x,y,h,q,k='Klos'):lat('Kłosy',k,o,(x,y,0),[(0,.13),(h*.55,.19),(h*.8,.19),(h,.05)],5,.013,(0,0,q.random()*3),False)
o=bed('Pola-Zboze');q=rn(2)
for j in range(7):
 for i in range(11):corn(o,-1.98+i*.396+q.uniform(-.05,.05),-1.42+j*.47,q.uniform(.42,.56),q)
o=bed('Pola-Zniwa','Sciern');q=rn(4)   # w połowie skoszone, ze snopami
for j in range(9):
 for i in range(16):
  if j>4:continue
  box('Rżysko','Klos',o,(-2.0+i*.265,-1.45+j*.36,.06),(.09,.07,.1),(0,0,i),0,0)
for j in range(3):
 for i in range(11):corn(o,-1.98+i*.396,.52+j*.44,q.uniform(.42,.55),q)
def sheaf(o,x,y,s=1):
 lat('Snop','Klos',o,(x,y,0),[(0,.24*s),(.3*s,.1*s),(.4*s,.13*s),(.62*s,.23*s),(.68*s,.12*s)],8,.018,smooth=False,wob=lambda i,j:1.1 if i%2 else .92);lat('Powrósło','Dachowka',o,(x,y,.27*s),[(0,.125*s),(.07*s,.12*s)],8,.008)
for x,y in [(-1.3,-.85),(.05,-.55),(1.35,-.95)]:sheaf(o,x,y)
o=bed('Pola-Slonecznik',rows=4);q=rn(6)
for j in range(4):
 for i in range(7):
  x=-1.83+i*.61+q.uniform(-.07,.07);y=-1.4+j*2.8/3;h=q.uniform(.72,.92);rod('Łodyga','Zywoplot',o,(x,y,0),(x,y,h),.03,.01,5)
  ball('Liść','Kapusta',o,(x+.11,y,h*.45),(.15,.07,.04),.01,6,(0,-.4,0),(-50,0,50))
  a=root('Tarcza',(x,y-.05,h),o);a.rotation_euler=(rad(48),0,q.uniform(-.3,.3));lat('Płatki','Platki',a,(0,0,0),[(0,.25),(.035,.25)],14,.012,smooth=False,wob=lambda i,j:1.1 if i%2 else .76);lat('Pestki','Pestki',a,(0,0,.03),[(0,.13),(.04,.11)],8,.0)
o=bed('Pola-Kapusta',rows=5);q=rn(8)
for j in range(5):
 for i in range(7):
  x=-1.83+i*.61;y=-1.4+j*.7;s=q.uniform(.85,1.1);lat('Liście','Zywoplot',o,(x,y,.07),[(0,.12*s),(.07*s,.25*s)],10,.012,(0,0,i),False,lambda i,j:1.08 if i%2 else .86);ball('Główka','Kapusta',o,(x,y,.18*s),(.17*s,.17*s,.14*s),.012,8)
bed('Pola-Zaorane',rows=9)
o=bed('Pola-Dynie',rows=4);q=rn(10)
def pumpkin(o,x,y,s,z=.05):
 lat('Dynia','Dynia',o,(x,y,z),[(0,.13*s),(.08*s,.25*s),(.22*s,.26*s),(.31*s,.12*s)],12,.016,(0,0,x),wob=lambda i,j:1.06 if i%2 else .9);rod('Ogonek','Zywoplot',o,(x,y,z+.28*s),(x+.05*s,y,z+.42*s),.035*s,.008,5)
for j in range(4):
 for i in range(5):
  x=-1.7+i*.85+q.uniform(-.14,.14);y=-1.4+j*2.8/3+q.uniform(-.06,.06)
  if q.random()>.18:pumpkin(o,x,y,q.uniform(.8,1.2))
  for d in (-.32,.3):lat('Liść','Sad',o,(x+d,y+.12,.12),[(0,.15),(.03,.13)],7,.01,(.15,d*.5,d),wob=lambda i,j:.6 if i==0 else 1)
o=bed('Pola-Winnica',rows=4);q=rn(12)
for j in range(4):
 y=-1.4+j*2.8/3;rod('Drut','Coat',o,(-2.0,y,.68),(2.0,y,.68),.02,.006,4)
 for i in range(5):
  x=-1.9+i*.95;rod('Palik','Wood',o,(x,y,0),(x,y,.85),.035,.01,5)
  if i<4:
   for d in (.25,.68):ball('Liście','Sad',o,(x+d,y,.55),(.3,.18,.25),.016,8,(0,0,d*4),(-60,-12,30,72))
   for d in (.2,.5,.78):ball('Grona','Arcane',o,(x+d,y-.17,.44+.08*(d==.5)),(.07,.06,.11),.01,6,rings=(-60,0,60))

# ── Drzewa i miedze ───────────────────────────────────────────────────────
o=asset('Pola-Topola');trunk(o,.7,.13);lat('Korona','Topola',o,(0,0,.45),[(0,.18),(.35,.46),(1.3,.55),(2.4,.36),(3.1,.06)],9,.03,smooth=False,wob=lambda i,j:1+(.1 if (i+j)%2 else -.08))
def apple(name,seed,fruit,k='Sad'):
 o=asset(name);q=rn(seed);trunk(o,.9,.16);bl=[(0,0,1.5,.62)]
 for i in range(5):a=i*2*pi/5+.3;bl.append((cos(a)*.52,sin(a)*.46,1.2+q.uniform(-.05,.15),.45+q.uniform(-.03,.07)))
 crown(o,bl,k,.028)
 for i in range(11):
  a=-pi/2+q.uniform(-1.5,1.5);z=q.uniform(1.0,1.75);r=.93-.34*max(0,z-1.35)/.4;ball('Owoc',fruit,o,(cos(a)*r,sin(a)*r*.93,z),.085,.012,7,rings=(-60,0,60))
apple('Pola-Jablon',5,'Jablko');apple('Pola-Grusza',9,'Platki','Topola')
o=asset('Pola-Wierzba');lat('Pień','Trunk',o,(0,0,0),[(0,.42),(.3,.29),(.95,.3),(1.15,.4),(1.28,.3)],9,.022,wob=lambda i,j:1.1 if i%2 else .92)
crown(o,[(0,0,1.72,.62),(.5,0,1.55,.44),(-.48,-.05,1.55,.46),(.03,-.36,1.45,.42),(.05,.35,1.6,.44)],'Topola',.028,9,.74);q=rn(20)
for i in range(16):
 a=i*2*pi/16;h=q.uniform(.55,.95);lat('Witki','Topola' if i%3 else 'Sad',o,(cos(a)*.84,sin(a)*.66-.04,1.56-h),[(0,.02),(h*.4,.09),(h,.12)],5,.014,smooth=False)
def hedge(name,L_,seed):
 o=asset(name);q=rn(seed);n=int(L_/.5)
 for i in range(n):ball('Żywopłot','Zywoplot',o,(-L_/2+(i+.5)*L_/n,q.uniform(-.05,.05),.32),(.36,.34,q.uniform(.36,.46)),.024,8,(0,0,i*1.3),(-60,-12,32,72))
 for i in range(n):
  if q.random()>.45:ball('Kwiat','Petal' if i%2 else 'Lilia',o,(-L_/2+(i+.5)*L_/n+q.uniform(-.1,.1),-.27,.5),(.06,.06,.05),.008,6,rings=(-60,0,60))
hedge('Pola-Zywoplot',3.0,3)
def wall(name,seed,xs,r=.3):
 o=asset(name);q=rn(seed)
 for lay in range(2):
  for i,x in enumerate(xs):stone('Kamień',['Rock','Omszaly','Kreda','Rock'][q.randrange(4)],o,(x+.17*lay,q.uniform(-.04,.04),.13+lay*.25),(.26,.22,.17),q,.02,q.random()*3)
wall('Pola-Murek',7,[-1.3+i*.37 for i in range(8)])
o=asset('Pola-Brama')
for s in (-1,1):lat('Słup','Wood',o,(s*1.5,0,0),[(0,.12),(1.05,.12),(1.18,.04)],7,.018,smooth=False)
for z in (.24,.5,.76):box('Żerdź','Coat',o,(-.72,-.1,z),(1.4,.06,.1),line=.012)
box('Zastrzał','Coat',o,(-.72,-.15,.5),(1.4,.05,.09),(0,.36,0),.012);box('Tablica','Coat',o,(0,0,1.32),(3.2,.1,.24),(0,.015,0),.018)
o=asset('Pola-Maki');q=rn(16)
for i in range(11):
 x=q.uniform(-.6,.6);y=q.uniform(-.38,.38);h=q.uniform(.2,.34);blades(o,'Topola',[(x,y,.02,0,h)],.022);lat('Płatki','Jablko' if i%4 else 'Chaber',o,(x+.02,y,h-.02),[(0,.04),(.05,.095)],10,.008,wob=lambda i,j:1.08 if i%2 else .92)
o=asset('Pola-Trawa');q=rn(18);blades(o,'Klos',[(q.uniform(-.25,.25),q.uniform(-.08,.08),q.uniform(-.2,.2),0,q.uniform(.3,.55)) for _ in range(8)],.03);blades(o,'Topola',[(q.uniform(-.25,.25),-.04,q.uniform(-.2,.2),0,q.uniform(.2,.35)) for _ in range(5)],.034)

# ── Gospodarstwo ──────────────────────────────────────────────────────────
o=asset('Pola-Stodola');box('Podmurówka','Rock',o,(0,0,.14),(3.3,2.9,.3),line=.026);W=1.5;H=1.75
prism('Ściany','Deska',o,[(-W,.25),(W,.25),(W,H),(.85,H+.85),(0,H+1.2),(-.85,H+.85),(-W,H)],-1.3,1.3,line=.028)
for x0,z0,x1,z1 in [(-W-.16,H-.14,-.85,H+.9),(-.88,H+.88,.02,H+1.28)]:
 for s in (-1,1):
  c=((x0+x1)/2*s*1,0,(z0+z1)/2+.05);ln=math.hypot(x1-x0,z1-z0)+.08;box('Dach','Dachowka',o,c,(ln,3.0,.14),(0,-s*math.atan2(z1-z0,x1-x0),0),.026,.03)
for s in (-1,1):box('Naroże','Kreda',o,(s*(W-.06),-1.32,(H+.25)/2),(.14,.08,H-.25),line=.01)
box('Futryna','Kreda',o,(0,-1.33,1.62),(1.72,.1,.14),line=.012)
for s in (-1,1):
 box('Wrota','Deska',o,(s*.42,-1.36,.92),(.8,.08,1.28),line=.016,bev=.01)
 for a in (1,-1):box('Krzyż','Kreda',o,(s*.42,-1.42,.92),(1.42,.04,.09),(0,a*1.02,0),.0,0)
 box('Rama','Kreda',o,(s*.82,-1.41,.92),(.09,.05,1.3),line=0,bev=0)
prism('Strych','Dark',o,arch(.62,.4,6),-1.36,-1.28,(0,0,1.95),line=.02);ball('Siano','Klos',o,(0,-1.34,2.05),(.27,.14,.14),.014,8)
o=asset('Pola-Chalupa');w,d,h=2.5,1.7,1.12
box('Podmurówka','Rock',o,(0,0,.12),(w+.14,d+.14,.26),line=.024);box('Ściany','Kreda',o,(0,0,.7),(w,d,.95),line=.024)
for y0,s in [(-.48,-1),(.48,1)]:box('Połać','Klos',o,(0,y0,h+.42),(w+.44,1.35,.2),(-s*.72,0,0),.028,.06)
box('Kalenica','Strzecha',o,(0,0,h+.87),(w+.5,.34,.16),line=.02,bev=.06)
for x in (-1.2,-.42,.42,1.2):box('Słup','Boot',o,(x,-d/2-.02,.7),(.1,.07,.92),line=.01)
prism('Drzwi','Wood',o,arch(.46,.5,5),-d/2-.08,-d/2,(0,0,.2),line=.014)
for x in (-.8,.8):
 box('Okno','Dark',o,(x,-d/2-.03,.78),(.32,.06,.3),line=.016);box('Skrzynka','Jablko',o,(x,-d/2-.12,.57),(.4,.14,.1),line=.01)
box('Komin','Rock',o,(.75,.3,h+1.0),(.3,.3,.75),line=.02)
o=asset('Pola-Spichlerz');lat('Ściana','Kreda',o,(0,0,.3),[(0,.82),(1.7,.76)],10,.028,smooth=False);lat('Dach','Dachowka',o,(0,0,1.95),[(0,1.05),(.1,1.05),(1.15,.05)],10,.028,smooth=False);ball('Gałka','Gold',o,(0,0,3.12),.09,.014,7)
for z in (.75,1.45):lat('Obręcz','Boot',o,(0,0,z),[(0,.825),(.09,.82)],10,.01,smooth=False)
for i in range(6):a=i*pi/3+.3;box('Podpora','Rock',o,(cos(a)*.66,sin(a)*.66,.16),(.26,.26,.34),(0,0,a),.018)
prism('Drzwi','Wood',o,arch(.46,.5,5),-.9,-.7,(0,0,.34),line=.016)
for s in (-1,1):rod('Drabina','Wood',o,(.5+s*.14,-1.15,0),(.42+s*.14,-.76,1.75),.03,.01,5)
for i in range(6):rod('Szczebel','Wood',o,(.35-.01*i,-1.1+i*.06,.22+i*.27),(.63-.01*i,-1.1+i*.06,.22+i*.27),.022,.006,4)
o=asset('Pola-Stog');lat('Stóg','Klos',o,(0,0,0),[(0,.82),(.3,.95),(.85,.84),(1.45,.42),(1.75,.1)],12,.028,smooth=False,wob=lambda i,j:1.05 if (i+j)%2 else .94);rod('Żerdź','Wood',o,(0,0,1.6),(.03,0,2.15),.045,.012,6);rod('Widły','Wood',o,(1.05,-.45,0),(.72,-.35,1.1),.03,.01,5)
o=asset('Pola-Snopy')
for x,y,s in [(-.42,.05,1.1),(.12,.22,1.15),(.5,-.12,1.0),(-.08,-.3,1.05)]:sheaf(o,x,y,s)
o=asset('Pola-Bele')
for x,y,r in [(-.55,.1,.2),(.5,-.1,-.4)]:lat('Bela','Klos',o,(x,y,.44),[(-.4,.41),(-.36,.45),(.36,.45),(.4,.41)],12,.022,(rad(90),0,r))
lat('Bela','Klos',o,(.02,.02,1.18),[(-.4,.41),(-.36,.45),(.36,.45),(.4,.41)],12,.022,(rad(90),0,-.1))
o=asset('Pola-Strach');rod('Żerdź','Wood',o,(0,0,0),(0,0,1.45),.05,.014,6);rod('Ręce','Wood',o,(-.68,0,1.0),(.68,0,1.06),.04,.012,6)
prism('Koszula','Dachowka',o,[(-.24,-.42),(.24,-.42),(.2,.12),(.6,.1),(.6,.28),(-.6,.24),(-.6,.06),(-.2,.1)],-.1,.1,(0,0,.92),line=.018);ball('Głowa','Canvas',o,(0,-.1,1.4),(.22,.21,.22),.018,8)
lat('Kapelusz','Boot',o,(0,.08,1.5),[(0,.3),(.035,.29),(.05,.18),(.26,.09)],9,.016,(-.42,.12,0))
for s in (-1,1):
 ball('Oko','Dark',o,(s*.08,-.27,1.47),.032,0,5,rings=(-60,0,60))
 blades(o,'Klos',[(s*.62,-.02,s*.18,0,.0),(s*.62,-.02,s*.2,0,.0)],.03)
 for d in (-.12,0,.12):rod('Słoma','Klos',o,(s*.6,0,1.05+s*.03),(s*.84,0,1.05+d),.022,.008,4)
o=asset('Pola-Woz-Siano');box('Skrzynia','Wood',o,(0,0,.5),(1.7,.86,.12),line=.02)
for s in (-1,1):
 for x in (-.5,.5):lat('Koło','Boot',o,(x,s*.52,.32),[(-.04,.32),(.04,.32)],12,.016,(rad(90),0,0));lat('Piasta','Gold',o,(x,s*.57,.32),[(-.03,.08),(.03,.08)],8,.008,(rad(90),0,0))
 for z in (.7,.92):box('Drabina','Coat',o,(0,s*.46,z),(1.76,.06,.07),(s*.14,0,0),.012)
 for x in (-.8,0,.8):box('Kłonica','Wood',o,(x,s*.46,.78),(.07,.07,.5),line=.01)
 rod('Dyszel','Wood',o,(.85,s*.2,.48),(1.65,s*.15,.2),.04,.012,5)
for x,z,s in [(-.42,.98,.5),(.36,.98,.52),(0,1.24,.5)]:ball('Siano','Klos',o,(x,0,z),(s,.46,.34),.024,9,(0,0,x*2),(-60,-14,30,72))
o=asset('Pola-Ule')
for i,(x,y) in enumerate([(-.7,.06),(0,-.06),(.7,.08)]):
 for s in (-1,1):box('Noga','Boot',o,(x+s*.17,y,.1),(.07,.3,.22),line=.01)
 lat('Ul','Klos',o,(x,y,.2),[(0,.28),(.12,.32),(.14,.3),(.28,.3),(.3,.27),(.42,.25),(.44,.21),(.6,.05)],10,.018,smooth=False);lat('Wlot','Dark',o,(x,y-.3,.32),[(-.02,.06),(.04,.06)],7,0,(rad(90),0,0))
o=asset('Pola-Kapliczka');box('Cokół','Rock',o,(0,0,.14),(.95,.85,.28),line=.024);box('Słup','Kreda',o,(0,0,.82),(.66,.58,1.15),line=.024);prism('Wnęka','Dark',o,arch(.38,.34,6),-.33,-.28,(0,0,.78),line=.016);lat('Świeca','Flame',o,(0,-.34,.8),[(0,.05),(.1,.07),(.24,.01)],6,.008,smooth=False)
gable(o,.8,.66,1.36,.5,'Dachowka',.14,.1,line=.02);prism('Szczyt','Kreda',o,[(-.33,0),(.33,0),(0,.42)],-.29,.29,(0,0,1.38),line=.014);rod('Podkowa','Gold',o,(0,0,1.85),(0,0,2.1),.03,.01,5)
for i in range(6):a=i/5*pi;b_=(i+1)/5*pi;i<5 and rod('Podkowa','Gold',o,(cos(a)*.14,0,2.2-sin(a)*.14+.02),(cos(b_)*.14,0,2.2-sin(b_)*.14+.02),.035,.01,6)
for x in (-.36,.38):ball('Kwiaty','Jablko' if x<0 else 'Platki',o,(x,-.52,.12),(.17,.13,.12),.014,8)
o=asset('Pola-Kosze');q=rn(24)
for x,y,k in [(0,0,'Jablko'),(.52,-.12,'Kapusta')]:
 lat('Kosz','Coat',o,(x,y,0),[(0,.2),(.26,.28),(.3,.27)],10,.018,smooth=False)
 for i in range(6):a=i*pi/3;ball('Plon',k,o,(x+cos(a)*.14,y+sin(a)*.13,.33+.03*(i%2)),.1,.012,7,rings=(-60,0,60))
pumpkin(o,-.5,-.12,.95,0);pumpkin(o,-.32,-.46,.62,0)
o=asset('Pola-Plug');rod('Grządziel','Wood',o,(-.7,0,.42),(.8,0,.36),.055,.014,6)
for s in (-1,1):rod('Rączka','Wood',o,(-.5,s*.06,.4),(-1.05,s*.24,.86),.04,.012,5)
prism('Lemiesz','Steel',o,[(-.34,.0),(.2,-.02),(-.06,.4),(-.3,.4)],-.07,.07,line=.018);lat('Kółko','Boot',o,(.72,0,.2),[(-.04,.2),(.04,.2)],10,.014,(rad(90),0,0))
finish('Pola-01')
