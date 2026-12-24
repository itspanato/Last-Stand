# Assety mapy:  blender -b -P Art/Blender/Mapa/assety.py
# Każdy asset to jeden korzeń z częściami. Zapisuje Mapa-01.blend i po jednym pliku JSON na asset.
import sys,os,random
sys.path.insert(0,os.path.join(os.path.dirname(os.path.abspath(__file__)),'..'))
import ls_model as L
from ls_model import *
L.fresh()
made=[]
def asset(name):
 r=root(name,(len(made)%8*6,-(len(made)//8)*7,0));made.append(r);return r
def rn(s):return random.Random(s)

# ── Drzewa ────────────────────────────────────────────────────────────────
def crown(o,blobs,k,z=0,line=.03,N=8):
 for x,y,h,s in blobs:ball('Korona',k,o,(x,y,z+h),(s,s*.95,s*.86),line,N,(0,0,x*7),(-62,-14,32,72))
def trunk(o,h,w,k='Trunk'):
 lat('Pień',k,o,(0,0,0),[(0,w*1.75),(.09,w*1.2),(h*.6,w*.86),(h,w*1.1)],7,.022,wob=lambda i,j:1+.16*(i%2) if j==0 else 1)
def leafy(name,k,seed,big=1):
 o=asset(name);trunk(o,.95,.17)
 q=rn(seed);bl=[(0,0,1.62,.74)]
 for i in range(5):
  a=i*2*pi/5+q.uniform(-.2,.2)+.4;bl.append((cos(a)*.56*big,sin(a)*.5*big,1.22+q.uniform(-.05,.2),.5+q.uniform(-.03,.1)))
 crown(o,bl,k);return o
leafy('Drzewo-A','Leaf',4);leafy('Drzewo-B','LeafB',9,1.12);leafy('Drzewo-Jesien','Autumn',3,.95)
def pine(name,k,tiers,h,r):
 o=asset(name);trunk(o,.5,.14)
 for j in range(tiers):
  t=j/tiers;z=.36+h*t*.82;rr=r*(1-t*.72);hh=h*(.62-.13*t)
  lat('Gałęzie',k,o,(0,0,z),[(0,rr*.72),(.05,rr),(hh*.5,rr*.5),(hh,.03)],14,.026,(0,0,j*.6),False,lambda i,jj:1+(.13 if i%2 else -.11)*(1 if jj<2 else .5))
pine('Swierk-A','Pine',3,2.35,.86);pine('Swierk-B','PineB',4,2.9,.9);pine('Swierk-Maly','PineB',2,1.35,.6)
o=asset('Pniak');lat('Pniak','Trunk',o,(0,0,0),[(0,.33),(.08,.25),(.32,.24)],9,.02,wob=lambda i,j:1+.18*(i%3==0)*(j==0));lat('Słoje','Coat',o,(0,0,.32),[(0,.2),(.012,.2)],9,.008);rod('Siekiera','Wood',o,(.06,-.05,.35),(.44,-.2,.72),.028);box('Ostrze','Steel',o,(.09,-.07,.42),(.24,.05,.15),(0,.7,-.36),.012,.01)

# ── Skały i rośliny ───────────────────────────────────────────────────────
for i,(k,parts) in enumerate([('Rock',[(0,0,.62,.5,.5),(.5,-.2,.3,.27,.26)]),('Rock',[(0,0,.46,.4,.34)]),('RockB',[(0,0,.7,.52,.74),(-.55,-.14,.4,.33,.4),(.42,-.32,.32,.25,.24)])]):
 o=asset('Skala-'+'ABC'[i]);q=rn(20+i)
 for x,y,a,c,h in parts:stone('Głaz',k,o,(x,y,h*.22),(a,c,h),q,.026,q.random()*3)
 if i!=1:ball('Mech','Moss',o,(-.08,-.02,parts[0][4]*1.02),(parts[0][2]*.52,parts[0][3]*.46,.09),.014,8)
o=asset('Krzak');crown(o,[(0,0,.3,.42),(.42,-.08,.22,.31),(-.38,-.03,.21,.3)],'LeafB',0,.024,8)
o=asset('Krzak-Kwiaty');crown(o,[(0,0,.28,.4),(.36,.04,.21,.3)],'Leaf',0,.024,8)
for i,(x,z,y) in enumerate([(-.18,.52,-.24),(.1,.6,-.12),(.02,.32,-.39),(.42,.38,-.17),(-.3,.36,-.17)]):ball('Kwiat','PetalB' if i%2 else 'Petal',o,(x,y,z),(.07,.07,.06),.009,6,rings=(-60,0,60))
def blades(o,k,pts,w,line=.0):
 for x,y,dx,dy,h in pts:
  s=V((w,0,0));a=V((x,y,0));tip=V((x+dx,y+dy,h));mid=(a+tip)/2+V((-dx*.18,0,h*.1))
  mk('Źdźbło',mesh('Źdźbło',[a-s,a+s,mid+s*.8,tip,mid-s*.8],[(0,1,2,4),(4,2,3)],False),k,o,line=line)
o=asset('Trawa-A');blades(o,'Reed',[(-.09,0,-.17,0,.24),(-.03,0,-.05,0,.38),(.04,0,.07,0,.33),(.1,0,.2,0,.2)],.035)
o=asset('Trawa-B');blades(o,'Moss',[(-.05,0,-.13,0,.22),(.02,0,.03,0,.31),(.08,0,.15,0,.19)],.034)
o=asset('Kwiaty')
for i,(x,y,k) in enumerate([(-.24,.05,'Petal'),(.02,-.12,'Petal'),(.25,.08,'PetalB'),(.08,.22,'Petal'),(-.12,-.26,'PetalB')]):
 blades(o,'Moss',[(x,y,.02,0,.17)],.022);ball('Płatki',k,o,(x+.02,y,.2),(.075,.075,.045),.008,6,rings=(-60,0,60));ball('Środek','Gold',o,(x+.02,y-.02,.235),(.032,.032,.025),0,5,rings=(-60,0,60))
o=asset('Trzciny');blades(o,'Reed',[(-.2,.05,-.3,0,.62),(-.08,0,-.1,0,.95),(.06,.03,.08,0,.86),(.18,0,.32,0,.66),(.02,-.1,-.2,0,.5),(.1,-.1,.24,0,.45)],.045,.008)
for x,h in [(-.13,1.0),(.13,1.18)]:rod('Łodyga','Reed',o,(x,.04,0),(x*1.3,.04,h),.018,.006,5);lat('Pałka','Cattail',o,(x*1.3,.04,h-.28),[(0,.02),(.03,.062),(.25,.062),(.29,.02)],7,.012)
o=asset('Lilie')
for x,y,r in [(0,0,.24),(.4,.14,.18),(.17,-.26,.15)]:lat('Liść','Moss',o,(x,y,.012),[(0,r),(.018,r)],10,.01,wob=lambda i,j:.35 if i==2 else 1)
ball('Kwiat','PetalB',o,(0,0,.07),(.09,.09,.06),.009,6,rings=(-60,0,60))
o=asset('Grzyby')
for x,y,s in [(0,0,1),(.2,-.09,.7),(-.16,-.12,.55)]:rod('Nóżka','White',o,(x,y,0),(x,y,.16*s),.05*s,.01,6);lat('Kapelusz','PetalB',o,(x,y,.14*s),[(0,.14*s),(.06*s,.13*s),(.13*s,.04*s)],8,.012)

# ── Mosty: jezdnia wzdłuż X, szerokość 5,6 ────────────────────────────────
def bridge(name,LN,W):
 o=asset(name);q=rn(7);n=int(LN/.42)
 for i in range(n):
  x=-LN/2+(i+.5)*LN/n;box('Deska','Wood' if q.random()>.28 else 'Coat',o,(x,q.uniform(-.05,.05),.03),(LN/n-.035,W+q.uniform(0,.16),.09),(0,0,q.uniform(-.008,.008)),.012,.016)
 for s in (-1,1):
  y=s*(W/2+.08);box('Belka','Boot',o,(0,y,.0),(LN+.1,.16,.2),line=.018)
  for i in range(4):
   x=-LN/2+.12+i*(LN-.24)/3;lat('Słupek','Wood',o,(x,y,-.3),[(0,.12),(.96,.12),(1.0,.09)],8,.018);lat('Obręcz','Gold',o,(x,y,.42),[(0,.13),(.07,.13)],8,.006)
  rod('Poręcz','Coat',o,(-LN/2-.02,y,.53),(LN/2+.02,y,.53),.055,.014,6)
bridge('Most',4.3,5.7);bridge('Most-Duzy',7.6,7.0)

# ── Drobiazgi osady ───────────────────────────────────────────────────────
o=asset('Plot')
for x in (-.9,0,.9):lat('Słupek','Wood',o,(x,0,0),[(0,.075),(.58,.075),(.66,.02)],6,.016,smooth=False)
for z in (.22,.43):box('Żerdź','Coat',o,(0,-.05,z),(2.0,.05,.09),(0,.02,0),.012,.012)
o=asset('Beczki')
def barrel(x,y,s=1):
 lat('Beczka','Coat',o,(x,y,0),[(0,.17*s),(.2*s,.22*s),(.4*s,.17*s)],10,.018)
 for z in (.08,.29):lat('Obręcz','Rock',o,(x,y,z*s),[(0,.205*s),(.04*s,.21*s)],10,.006)
barrel(0,0);barrel(.42,-.12,.88);box('Skrzynia','Wood',o,(.12,-.46,.17),(.36,.32,.32),(0,0,.3),.018)
o=asset('Drewno')
for x,y,z in [(-.22,0,.12),(.02,0,.12),(.26,0,.12),(-.1,0,.32),(.14,0,.32),(.02,0,.51)]:rod('Kłoda','Trunk',o,(x,-.5,z),(x,.5,z),.12,.016,8);rod('Słoje','Thatch',o,(x,-.515,z),(x,-.5,z),.085,0,8)
o=asset('Siano');lat('Bela','Thatch',o,(0,.0,.34),[(-.32,.33),(-.28,.36),(.28,.36),(.32,.33)],12,.02,(rad(90),0,.5));lat('Bela','Thatch',o,(.66,-.2,0),[(0,.3),(.04,.33),(.44,.33),(.48,.3)],12,.02)
o=asset('Woz');box('Skrzynia','Wood',o,(0,0,.45),(1.2,.66,.1));
for s in (-1,1):
 box('Burta','Coat',o,(0,s*.33,.62),(1.24,.06,.26));lat('Koło','Boot',o,(-.12,s*.42,.3),[(-.035,.3),(.035,.3)],12,.016,(rad(90),0,0));lat('Piasta','Gold',o,(-.12,s*.46,.3),[(-.03,.08),(.03,.08)],8,.008,(rad(90),0,0));rod('Dyszel','Wood',o,(.55,s*.2,.44),(1.25,s*.14,.16),.035)
for i in range(4):ball('Worek','Canvas',o,(-.4+.26*i,(.1 if i%2 else -.1),.68),(.2,.19,.2),.016,8)
o=asset('Studnia');lat('Cembrowina','Stone',o,(0,0,0),[(0,.46),(.42,.44),(.44,.4)],10,.022,smooth=False);lat('Woda','Water',o,(0,0,.44),[(0,.33),(.008,.33)],10,0)
for s in (-1,1):box('Słup','Wood',o,(s*.4,0,.75),(.09,.09,.8))
prism('Daszek','Team',o,[(-.62,1.06),(.62,1.06),(0,1.52)],-.42,.42);rod('Wał','Coat',o,(-.38,0,.88),(.38,0,.88),.05)
o=asset('Drogowskaz');rod('Słup','Wood',o,(0,0,0),(0,0,1.15),.055,.016,6)
for z,s in [(.95,1),(.68,-1)]:prism('Strzałka','Coat',o,[(-.3*s,-.09),(.28*s,-.09),(.42*s,0),(.28*s,.09),(-.3*s,.09)],-.1,-.05,(0,0,z),line=.014)
o=asset('Latarnia');lat('Słup','Boot',o,(0,0,0),[(0,.13),(.1,.07),(1.1,.05)],7,.016);rod('Ramię','Boot',o,(0,0,1.08),(.3,0,1.12),.035);lat('Klosz','Flame',o,(.3,0,.82),[(0,.07),(.2,.1)],6,.014,smooth=False);lat('Daszek','Gold',o,(.3,0,1.02),[(0,.14),(.1,.03)],6,.014,smooth=False)
o=asset('Posag')   # sześcienna podstawa, podkowa ludzi na kolumnie
box('Cokół','Plinth',o,(0,0,.14),(.95,.95,.28));lat('Kolumna','Stone',o,(0,0,.28),[(0,.3),(.08,.24),(.9,.21),(1.0,.3),(1.1,.3)],10,.022)
pts=[]
for i in range(11):
 a=rad(130+280*i/10);pts.append(V((cos(a)*.34,0,1.62+sin(a)*.34)))
for p,q in zip(pts,pts[1:]):rod('Podkowa','Gold',o,p,q,.085,.014,7)
o=asset('Kolumna-Ruina');q=rn(3);box('Baza','Plinth',o,(0,0,.1),(.7,.7,.2));lat('Trzon','Stone',o,(0,0,.2),[(0,.26),(.8,.23),(.92,.23)],9,.022,wob=lambda i,j:1);lat('Złom','Block',o,(0,0,1.1),[(0,.23),(.1+.02,.18)],9,.018,(0,.25,0),False);lat('Bęben','Stone',o,(.62,-.25,.2),[(-.25,.22),(.25,.22)],9,.022,(rad(90),0,.7))

# ── Neutralny obóz: barwa Team zmienia się razem z właścicielem ───────────
o=asset('Oboz')
def tent(x,y,s,rot):
 a=root('Namiot',(x,y,0),o);a.rotation_euler.z=rot;a.scale=(s,s,s)
 N=8
 for i in range(N):
  a0=2*pi*i/N;a1=2*pi*(i+1)/N
  p=[V((cos(t)*r,sin(t)*r,z)) for r,z in ((1.0,0),(.82,.62),(.05,1.5)) for t in (a0,a1)]
  mk('Płótno',mesh('Płótno',p+[V((0,0,.02))],[(0,1,3,2),(2,3,5,4),(1,0,6),(0,2,4,6),(3,1,6,5)],True),'Team' if i%2 else 'Canvas',a,line=.02)
 prism('Wejście','Dark',a,[(-.3,0),(.3,0),(0,.8)],-1.03,-.8,line=.01);lat('Lamówka','Gold',a,(0,0,.6),[(0,.85),(.05,.82)],8,.01,smooth=False);ball('Gałka','Gold',a,(0,0,1.53),.09,.014,7)
tent(-.75,.35,1.05,.2);tent(.85,.62,.78,-.35)
rod('Maszt','Wood',o,(.25,-.05,0),(.25,-.05,2.75),.055,.016,7);ball('Gałka','Gold',o,(.25,-.05,2.8),.1,.014,7);f=flag('Sztandar','Team',o,.3,2.35,1.15,.62,.018,5);f.location.y=-.05
for i in range(7):
 a=i*2*pi/7;ball('Kamień','Rock',o,(.95+cos(a)*.3,-.85+sin(a)*.3,.05),(.1,.1,.08),.012,6,rings=(-50,0,50))
for r,k,h in [(.2,'Flame',.5),(.11,'Gold',.62)]:lat('Ogień',k,o,(.95,-.86-.02*(k=='Gold'),.03),[(0,r*.8),(h*.3,r),(h,.01)],6,.012,smooth=False)
box('Skrzynia','Wood',o,(-.35,-1.02,.18),(.56,.36,.3),(0,0,.15));box('Złoto','Gold',o,(-.35,-1.02,.35),(.46,.27,.12),(0,0,.15),.012,.05)
barrel(-1.42,-.72,.95)

# ── Gruzy zniszczonych budynków ───────────────────────────────────────────
def ruin(name,w,d,seed,burn):
 o=asset(name);q=rn(seed)
 lat('Pogorzelisko','Char',o,(0,0,.0),[(.0,w*.62,d*.68),(.03,w*.6,d*.66)],14,0,wob=lambda i,j:1+.14*sin(i*2.4))
 for i in range(int(w*3.6)):
  a=q.uniform(0,2*pi);r=q.uniform(.45,1);s=q.uniform(.16,.4);stone('Gruz','Block' if i%3 else 'Plinth',o,(cos(a)*r*w*.46,sin(a)*r*d*.5,.05),(s,s*.8,s*.8),q,.02,q.random()*3)
 for x,y,h,ww in [(-w*.36,d*.28,1.15,.7),(w*.34,d*.3,.85,.8),(-w*.38,-d*.3,.6,.55),(w*.4,-d*.26,1.0,.42)]:
  prism('Mur','Stone',o,[(-ww/2,0),(ww/2,0),(ww/2,h*.55),(ww*.18,h*.62),(0,h),(-ww*.24,h*.9),(-ww/2,h*.7)],-.14,.14,(x,y,0),(0,0,q.uniform(-.3,.3)),.02)
 for i in range(5):
  x=q.uniform(-w*.3,w*.3);rod('Belka',q.choice(['Char','Boot']),o,(x,q.uniform(-d*.3,d*.1),.1),(x+q.uniform(-.8,.8),q.uniform(0,d*.35),q.uniform(.3,.95)),.065,.016,6)
 for x,y in burn:
  for r,k,h in [(.2,'Flame',.5),(.11,'Gold',.62)]:lat('Ogień',k,o,(x,y-.02*(k=='Gold'),.12),[(0,r*.8),(h*.3,r),(h,.01)],6,.012,smooth=False)
 rod('Złamany maszt','Wood',o,(w*.1,0,.05),(w*.24,-.1,1.35),.05,.014,6);f=flag('Strzęp','Team',o,0,0,.5,.36);f.location=(w*.24,-.1,1.2)
ruin('Ruiny-Koszary',3.3,2.3,5,[(.5,-.4)]);ruin('Ruiny-Zamek',5.2,4.2,8,[(1.1,-.6),(-1.2,.3),(.2,1.0)])

# ── Dalsze tło ────────────────────────────────────────────────────────────
def cliff(name,seed,peaks,snow):
 o=asset(name);q=rn(seed)
 for x,y,r,h in peaks:
  k=q.randint(0,9);w=[q.uniform(.8,1.16) for _ in range(9)]
  lat('Zbocze','Cliff',o,(x,y,-.1),[(0,r),(h*.36,r*.8),(h*.42,r*.62),(h*.78,r*.36),(h,r*.1)],9,.05,(0,0,k),False,lambda i,j:w[(i+j)%9])
  lat('Darń','Moss',o,(x,y,-.12),[(0,r*1.18),(.16,r*1.1)],9,.03,(0,0,k),False,lambda i,j:w[i%9])
  if snow:lat('Śnieg','Snow',o,(x,y,h*.74-.1),[(0,r*.43),(h*.05,r*.41),(h*.28,r*.1)],9,.03,(0,0,k),False,lambda i,j:w[(i+3)%9]*(1.12 if i%2 and j==0 else 1))
cliff('Gora-A',1,[(0,0,2.6,4.6),(2.3,-.5,1.7,2.7),(-2.1,-.3,1.6,2.4)],True);cliff('Gora-B',6,[(0,0,2.1,2.9),(1.9,.2,1.5,2.0)],False);cliff('Pagorek',4,[(0,0,1.5,1.1)],False)
def house(name,w,d,h,k,seed,chim=True):
 o=asset(name);box('Podmurówka','Plinth',o,(0,0,.1),(w+.14,d+.14,.2));prism('Ściany','Canvas',o,[(-w/2,.2),(w/2,.2),(w/2,h),(0,h+w*.42),(-w/2,h)],-d/2,d/2)
 for x in (-w/2,0,w/2):box('Belka','Boot',o,(x,-d/2-.02,(h+.2)/2+(w*.21 if x==0 else 0)),(.09,.06,h-.15+(w*.42 if x==0 else 0)),line=.01)
 box('Belka','Boot',o,(0,-d/2-.02,h),(w,.06,.09),line=.01)
 for s in (-1,1):
  n=V((s*.42,0,.5)).normalized();a=math.atan2(.42*w,w/2)
  box('Połać',k,o,(s*w*.29,0,h+w*.2),(w*.74,d+.36,.13),(0,s*a,0),.024,.03)
 prism('Drzwi','Wood',o,arch(.42,.5,5),-d/2-.06,-d/2,(-w*.24,0,.2),line=.014);box('Okno','Dark',o,(w*.25,-d/2-.03,.72),(.28,.05,.28),line=.02)
 if chim:box('Komin','Rock',o,(w*.27,d*.2,h+w*.42),(.24,.24,.7))
 return o
house('Chata-A',1.7,1.5,.98,'Thatch',1);house('Chata-B',2.1,1.5,1.08,'PetalB',2)
o=asset('Mlyn');lat('Wieża','Canvas',o,(0,0,0),[(0,.95),(.3,.88),(2.5,.6)],10,.03,smooth=False);lat('Cokół','Plinth',o,(0,0,0),[(0,1.05),(.36,.98)],10,.024,smooth=False);lat('Dach','PetalB',o,(0,0,2.45),[(0,.8),(.1,.8),(.95,.05)],10,.03,smooth=False);prism('Drzwi','Wood',o,arch(.5,.6,5),-1.0,-.8,(0,0,.1),line=.016);box('Okno','Dark',o,(0,-.72,1.65),(.26,.12,.32),line=.02)
s=asset('Mlyn-Smigla')
for i in range(4):
 a=root('Ramię',(0,0,0),s);a.rotation_euler.y=i*pi/2+.35;box('Drąg','Boot',a,(0,0,.85),(.07,.06,1.7),line=.012);box('Płótno','Canvas',a,(.19,.0,1.05),(.34,.03,1.15),line=.014)
ball('Piasta','Gold',s,(0,-.05,0),.13,.014,8)
o=asset('Pole');q=rn(2)
box('Ziemia','Soil',o,(0,-.02,.0),(4.36,3.36,.05),line=0)
for j in range(6):
 for i in range(9):
  x=-1.75+i*.44+q.uniform(-.06,.06);y=-1.3+j*.5;h=q.uniform(.3,.42);lat('Zboże','Wheat',o,(x,y,0),[(0,.09),(h*.6,.15),(h,.03)],5,.014,smooth=False)
box('Strach','Wood',o,(.2,.2,.6),(.06,.06,1.2));box('Ręce','Wood',o,(.2,.2,.8),(.8,.05,.05));ball('Głowa','Thatch',o,(.2,.2,1.18),.16,.014,8);lat('Kapelusz','Boot',o,(.2,.2,1.26),[(0,.26),(.03,.26),(.05,.14),(.22,.1)],8,.014)

o=asset('Strzala');rod('Drzewce','Wood',o,(0,.4,0),(0,-.35,0),.035,.02,6);lat('Grot','Steel',o,(0,-.32,0),[(0,.1),(.24,.005)],4,.02,(rad(90),0,0),False)
for a in (0,pi/2):box('Lotka','White',o,(0,.32,0),(.2,.18,.025),(0,a,0),.014,.004)
o=asset('Kula-Magii');ball('Kula','Arcane',o,(0,0,0),.2,.03,10);ball('Blask','Light',o,(-.05,-.09,.12),.08,0,7);lat('Smuga','Arcane',o,(0,.1,0),[(0,.15),(.5,.01)],8,.02,(rad(-90),0,0))
for r in made:static(r,r.name,1)
b.context.preferences.filepaths.save_version=0
b.ops.wm.save_as_mainfile(filepath=REPO+'Art/Blender/Mapa/Mapa-01.blend')
