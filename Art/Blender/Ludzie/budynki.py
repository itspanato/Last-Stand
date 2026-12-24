# Budynki ludzi do bitwy:  blender -b -P Art/Blender/Ludzie/budynki.py
# Tylko część:  ... -P budynki.py -- zamki | koszary | nowe
# Uproszczone wersje gotowych modeli (zamek I–IV, koszary II, wieża) oraz nowe koszary I, III i IV.
import sys,os
D=os.path.dirname(os.path.abspath(__file__));sys.path.insert(0,os.path.join(D,'..'))
import ls_model as L
from ls_model import *
PART=sys.argv[sys.argv.index('--')+1:] if '--' in sys.argv else ['zamki','koszary','nowe']
def load(f,n):
 b.ops.wm.open_mainfile(filepath=os.path.join(D,f));r=b.data.objects[n];L.use(r.users_collection[0]);return r
def keep(f):
 b.context.preferences.filepaths.save_version=0;b.ops.wm.save_as_mainfile(filepath=os.path.join(D,f))
for f,n in [] if 'zamki' not in PART else [('Zamek-I-02','Zamek-I'),('Zamek-II-02','Zamek-II'),('Zamek-III-02','Zamek-III'),('Zamek-IV-02','Zamek-IV')]:
 static(load(f+'.blend','Zamek_Ludzi'),n,.36,.1)
if 'zamki' in PART:static(load('Wieza-02.blend','Wieza_Ludzi'),'Wieza',.4,.08)
if 'koszary' in PART:static(load('Koszary-II-02.blend','Koszary_II'),'Koszary-II',.45,.075)

def turret(R,x,y,r,h,roof,gold):
 o=root('Wieżyczka',(x,y,0),R)
 lat('Cokół','Plinth',o,(0,0,0),[(0,r*1.18),(.2,r*1.15),(.26,r*1.02)],12,.018,smooth=False)
 lat('Mur','Stone',o,(0,0,.2),[(0,r),(h-.2,r*.93)],12,.018,smooth=False)
 lat('Gzyms','Block',o,(0,0,h),[(-.1,r*.95),(.06,r*1.2),(.2,r*1.2)],12,.016,smooth=False)
 for i in range(8):
  a=i*pi/4+.39;box('Blanka','Stone',o,(cos(a)*r*1.1,sin(a)*r*1.1,h+.25),(.2,.14,.16),(0,0,a+pi/2),.012,.02)
 lat('Dach','Team',o,(0,0,h+.2),[(0,r*1.18),(.05,r*1.2),(roof*.45,r*.72),(roof,.03)],12,.02,smooth=False)
 if gold:
  for z,w in [(.02,1.22),(roof*.45-.03,.75)]:lat('Obręcz','Gold',o,(0,0,h+.2+z),[(0,r*w),(.06,r*(w-.02))],12,.008,smooth=False)
 ball('Gałka','Gold',o,(0,0,h+.24+roof),.085,.012,7)
 prism('Okno','Dark',o,arch(.16,.14,5,-.13),-r*1.02,-r*.7,(0,0,h*.62),line=.016)
 rod('Maszt','Gold',o,(0,0,h+roof+.2),(0,0,h+roof+.72),.022,.008,6);flag('Flaga','Team',o,.02,h+roof+.58,.52,.26)
 return o

if 'koszary' in PART:
 # III: ta sama sala między dwiema wieżyczkami
 R=load('Koszary-II-02.blend','Koszary_II')
 for o in list(R.children):
  if o.name.startswith(('Stojak','Chorągiew')):remove(o)
 for s in (-1,1):turret(R,s*1.63,-.52,.46,1.72,1.0,False)
 for x in (-.86,.86):
  lat('Postument','Block',R,(x,-1.02,0),[(0,.17),(.34,.15),(.38,.19),(.44,.19)],8,.014,smooth=False);ball('Kula','Gold',R,(x,-1.02,.55),.13,.014,8)
 keep('Koszary-III-01.blend');static(R,'Koszary-III',.45,.075)

 # IV: złote okucia i wieża z gniazdem gryfa
 for s in (-1,1):
  for o in [c for c in R.children if c.name.startswith('Wieżyczka')]:
   if 'złoto' in o:continue
   o['złoto']=1
   for z,w in [(1.94,1.23),(2.33,.77)]:lat('Obręcz','Gold',o,(0,0,z),[(0,.46*w),(.07,.46*(w-.02))],12,.008,smooth=False)
 T=root('Gniazdo',(0,.55,0),R)
 lat('Mur','Stone',T,(0,0,1.2),[(0,.6),(1.75,.54)],12,.018,smooth=False)
 lat('Gzyms','Block',T,(0,0,2.9),[(0,.56),(.16,.8),(.3,.8)],12,.018,smooth=False);lat('Obręcz','Gold',T,(0,0,3.04),[(0,.83),(.09,.83)],12,.01,smooth=False)
 lat('Gniazdo','Thatch',T,(0,0,3.16),[(0,.6),(.12,.74),(.26,.66),(.27,.4)],12,.02,smooth=False,wob=lambda i,j:1+.08*(i%2))
 prism('Okno','Dark',T,arch(.22,.2,5,-.18),-.62,-.4,(0,0,2.45),line=.018)
 G=root('Gryf',(0,0,3.3),T)   # złoty posąg na szczycie
 ball('Tułów','Gold',G,(0,.08,.24),(.2,.34,.24),.016,9);ball('Pierś','White',G,(0,-.2,.36),(.18,.17,.24),.014,8);ball('Głowa','White',G,(0,-.3,.66),(.17,.19,.17),.014,8)
 lat('Dziób','Gold',G,(0,-.45,.64),[(0,.08),(.17,.01)],6,.012,(rad(112),0,0))
 for s in (-1,1):
  ball('Oko','Eye',G,(s*.09,-.45,.71),.03,0,6)
  mk('Skrzydło',mesh('Skrzydło',[(s*.1,-.06,.4),(s*.55,.05,.95),(s*.85,.16,.88),(s*.8,.2,.6),(s*.55,.2,.38),(s*.2,.2,.26),(s*.12,.05,.33),(s*.55,.12,.88),(s*.83,.21,.84),(s*.78,.26,.57),(s*.54,.26,.35),(s*.2,.27,.24)],[(0,1,2,3,4,5),(6,7,8,9,10,11),(0,1,7,6),(1,2,8,7),(2,3,9,8),(3,4,10,9),(4,5,11,10),(5,0,6,11)]),'Team',G,line=.016)
 keep('Koszary-IV-01.blend');static(R,'Koszary-IV',.45,.075)


if 'nowe' in PART:
 # I: otwarta wiata ze strzechą i manekinem
 L.fresh();R=root('Koszary_I')
 lat('Klepisko','Coat',R,(0,-.05,0),[(.0,1.75,1.2),(.03,1.72,1.17)],18,.0,wob=lambda i,j:1+.05*sin(i*2.7))
 for x in (-1.25,1.25):
  for y,h in ((-.62,1.12),(.72,1.12)):lat('Słup','Wood',R,(x,y,0),[(0,.12),(h,.1)],8,.018);lat('Stopa','Rock',R,(x,y,0),[(0,.2),(.12,.17)],8,.014,smooth=False)
 for y in (-.62,.72):box('Belka','Boot',R,(0,y,1.14),(2.85,.13,.14),line=.016)
 for x in (-1.25,1.25):
  prism('Szczyt','Wood',R,[(-.0,1.92),(-.1,1.92),(-.1,1.1),(.1,1.1),(.1,1.92)],-.06,.06,(x,.05,0),line=.014)
  for s in (-1,1):rod('Zastrzał','Coat',R,(x,.05+s*.6,1.18),(x,.05,1.8),.05,.012,6)
 for s in (-1,1):
  q=[(-1.62,0),(1.62,0)];pts=[];rows=[(0,2.02,.0),(.36,1.76,.05),(.72,1.44,.1),(1.08,1.12,.12)]
  for y,z,j in rows:
   for i in range(9):pts.append((-1.62+i*.405,.05+s*y,z+(.05 if i%2 and y>1 else 0)))
  n=len(pts);pts+=[(x,y,z-.14) for x,y,z in pts];f=[]
  for r in range(3):
   for i in range(8):a=r*9+i;f+=[(a,a+1,a+10,a+9),(a+n,a+9+n,a+10+n,a+1+n)]
  e=[*range(0,9)]+[17,26,35]+[*range(34,26,-1)]+[18,9]
  f+=[(e[i],e[(i+1)%len(e)],e[(i+1)%len(e)]+n,e[i]+n) for i in range(len(e))]
  mk('Strzecha',mesh('Strzecha',pts,f),'Team',R,line=.024)
 rod('Kalenica','Wood',R,(-1.7,.05,2.06),(1.7,.05,2.06),.085,.018,8)
 for x in (-1.1,-.35,.4,1.1):box('Wiązanie','Boot',R,(x,.05,2.07),(.08,.3,.13),line=.012)
 m=root('Manekin',(.35,-.35,0),R);rod('Słupek','Wood',m,(0,0,0),(0,0,.5),.06,.014);ball('Tułów','Thatch',m,(0,0,.66),(.22,.18,.26),.016,9);ball('Głowa','Thatch',m,(0,0,1.02),.16,.016,9);rod('Ręce','Wood',m,(-.42,0,.76),(.42,0,.76),.05,.012)
 for k,r,y in (('PetalB',.13,-.175),('White',.085,-.19),('PetalB',.04,-.2)):lat('Tarcza','%s'%k,m,(0,y,.68),[(0,r),(.01,r)],10,.006 if r>.1 else 0,(rad(90),0,0))
 st=root('Stojak',(-.72,-.5,0),R)
 box('Belka','Wood',st,(0,0,.5),(.8,.08,.08),line=.014)
 for x in (-.36,.36):box('Noga','Boot',st,(x,0,.27),(.08,.12,.54),line=.014)
 for i in (-1,0,1):rod('Włócznia','Wood',st,(i*.2,-.03,.04),(i*.25,.06,1.05),.03,.01,6);lat('Grot','Steel',st,(i*.25,.06,1.05),[(0,.03),(.07,.08),(.24,.004)],4,.012,smooth=False)
 rod('Maszt','Wood',R,(1.25,.05,1.9),(1.25,.05,2.85),.045,.014,6);ball('Gałka','Gold',R,(1.25,.05,2.88),.07,.012,7);f=flag('Flaga','Team',R,1.28,2.6,.72,.38,.015);f.location.y=.05
 for i in range(9):
  a=rad(205+i*17 if i<4 else 275+(i-4)*17+10)
 for s in (-1,1):
  for i in range(4):
   x=s*(1.72-.08*i*i*.35);y=.35-.42*i;lat('Płot','Coat',R,(x,y,0),[(0,.065),(.42,.065),(.5,.02)],6,.014,smooth=False)
   if i<3:rod('Żerdź','Wood',R,(x,y,.28),(s*(1.72-.08*(i+1)**2*.35),y-.42,.28),.035,.01,5)
 for i,(x,y,w,h) in enumerate([(-.25,-1.12,.4,.24),(.2,-1.2,.42,.25),(-.02,-1.5,.38,.22)]):box('Bruk','Slab',R,(x,y,.04),(w,h,.07),(0,0,.1*i-.1),.008,.02)
 keep('Koszary-I-01.blend');static(R,'Koszary-I',1,.05)
