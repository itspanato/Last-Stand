# Budynki Ludu Grzybni:  blender -b -P Art/Blender/Grzyby/budynki.py -- [zamki koszary reszta]
# Zamek to wielki borowik, wokół którego co poziom wyrastają kolejne wieże-grzyby. Rozmiary i miejsce bramy jak u ludzi.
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

def castle(n):
 R=new('Zamek-Grzyby-'+['I','II','III','IV'][n-1]);ground(R,2.6,2.3)
 r=1.15+.06*n;h=1.75+.32*n;cr=1.95+.1*n;ch=1.15+.12*n
 lat('Trzon','Stem',R,(0,.25,0),[(0,r*1.25),(.35,r*1.2),(h*.5,r),(h,r*.82)],16,.026,smooth=False)
 lat('Pierścień','Cream',R,(0,.25,h*.78),[(-.26,r*1.26),(-.17,r*1.3),(.03,r*.92)],16,.02,smooth=False,wob=lambda i,j:1+.05*(i%2)*(j<2))
 g=cap(R,(0,.25,h+.05),cr,ch,N=20,lip=.2,line=.03,tilt=-.08)
 spots(g,cr,ch,[(-90,22,.27),(-124,30,.22),(-56,31,.24),(-160,20,.24),(-18,22,.26),(20,45,.22),(60,25,.26),(105,40,.24),(150,28,.26),*([(-90,62,.2)] if n<3 else [])])
 door(R,.72,.72,.25-r*1.13,0,n>2);roots(R,r*1.15,11,3,.6,.3)
 for s in (-1,1):window(R,s*r*.62,.25-r*.86,h*.53,.15,s*.65)
 glow(R,-.62,-1.25,.62);glow(R,.62,-1.25,.62)
 for s in (-1,1):rod('Latarnia','Root',R,(s*.62,-1.25,0),(s*.62,-1.25,.54),.05,.014,6,.035)
 for i,(x,y) in enumerate([(-.18,-1.45),(.2,-1.7),(-.1,-1.98)]):box('Bruk','Slab',R,(x,y,.04),(.46,.24,.08),(0,0,.12*i-.1),.01,.02)
 # II: wieże z przodu, III: tylne wieże i mur z korzeni, IV: złoto, korona i świecące zarodniki
 lo=n
 if n>=2:
  for s in (-1,1):o,_=tower(R,s*1.85,-1.0,.4,1.25+.1*n,.72,.52,n-1,True,5+s);banner(o,0,0,1.25+.1*n+.45,.7) if n>=3 else None
 else:small(R,-1.75,-.9,1.35,'Team',1);small(R,1.7,-1.05,1.1,'Team',2);small(R,2.0,-.55,.75,'Team',3)
 if n>=3:
  for s in (-1,1):tower(R,s*1.95,1.15,.44,2.1+.12*n,.78,.58,n-1,True,8+s)
  for s in (-1,1):
   for i in range(5):
    a=(s*(.98+.17*i),-1.28+.05*i);rod('Pal','Root',R,(a[0],a[1],0),(a[0]+.03*s,a[1],.62+.1*(i%2)),.1,.016,6,.055)
   rod('Wić','Bark',R,(s*.85,-1.33,.36),(s*1.75,-1.1,.4),.05,.013,6)
 else:small(R,-1.9,.9,1.5 if n==1 else 1.9,'Team',2);small(R,1.95,.85,1.2 if n==1 else 1.7,'Team',1)
 if n>=2:lat('Obręcz','Gold',g,(0,0,-.03),[(-.08,cr*1.01),(.08,cr*1.02)],20,.016,smooth=False)
 if n<3:banner(g,0,0,ch-.05,.8 if n>1 else .7,.7,.36)
 else:
  # Drugie piętro: mniejszy borowik wyrasta z kapelusza, na IV z koroną i dwoma bocznymi wieżyczkami
  uh=.72 if n==3 else 1.0;u=root('Piętro',(0,0,ch-.12),g);lat('Trzon','Stem',u,(0,0,0),[(0,.74),(.15,.66),(uh,.54)],13,.022,smooth=False);lat('Pierścień','Cream',u,(0,0,uh*.72),[(-.14,.74),(-.08,.77),(.03,.58)],13,.014,smooth=False,wob=lambda i,j:1+.05*(i%2)*(j<2))
  for x in (-.3,.3):window(u,x,-.53,uh*.36,.11,x*1.1)
  q=1.0 if n==3 else 1.12;top=cap(u,(0,0,uh),q,.72,N=16,lip=.13);spots(top,q,.72,[(-90,30,.16),(-140,42,.13),(-40,44,.14),(5,24,.14),(50,42,.12),(95,26,.14),(150,30,.13)])
  lat('Obręcz','Gold',top,(0,0,-.03),[(-.05,q*1.01),(.06,q*1.02)],16,.014,smooth=False)
  if n==3:lat('Guz','Gold',top,(0,0,.67),[(0,.2),(.08,.17),(.14,.05)],10,.014);banner(top,0,0,.75,.85,.8,.42)
  else:
   lat('Korona','Gold',top,(0,0,.56),[(0,.52),(.18,.56),(.18,.44)],16,.018,smooth=False)
   for i in range(8):a=2*pi*i/8-pi/2;lat('Ząb','Gold',top,(cos(a)*.52,sin(a)*.52,.7),[(0,.12),(.32,.015)],5,.016,(0,0,a),False);ball('Klejnot','Venom' if i%2 else 'PetalB',top,(cos(a)*.565,sin(a)*.565,.65),.055,.009,7)
   glow(top,0,0,.86,.24)
   for x in (-1,1):
    k=root('Boczna',(x*1.2,-.35,ch*.62),g);lat('Trzon','Stem',k,(0,0,-.2),[(0,.27),(.75,.2)],10,.018,smooth=False);c=cap(k,(0,0,.52),.46,.36,N=12,lip=.07,line=.02);spots(c,.46,.36,[(-100,35,.075),(-30,45,.065),(40,30,.07),(150,40,.07)]);lat('Obręcz','Gold',c,(0,0,-.02),[(-.03,.465),(.04,.47)],12,.01,smooth=False)
 done(R,R.name)
if 'zamki' in PART:
 for n in (1,2,3,4):castle(n)

def shelfcap(o,p,r,az,th=.15):
 g=root('Półka',p,o);g.rotation_euler=(0,0,rad(az));n=9
 def half(q,z):return [(q*cos(pi*i/(n-1)-pi/2),q*sin(pi*i/(n-1)-pi/2),z) for i in range(n)]
 def slab(k,a,z0,c,z1,line):P=half(a,z0)+half(c,z1);mk('Huba',mesh('Huba',P,[tuple(range(n)),tuple(range(n,2*n))]+[(i,(i+1)%n,(i+1)%n+n,i+n) for i in range(n)]),k,g,line=line)
 slab('Cream',r*.82,-th*.45,r*1.04,0,.016);slab('Team',r,0,r*.62,th,.018)
def barracks(n):
 # Zwalony pień-koszary: im wyższy poziom, tym więcej grzybów na grzbiecie i wież po bokach.
 R=new('Koszary-Grzyby-'+['I','II','III','IV'][n-1]);ground(R,2.0 if n<3 else 2.25,1.45)
 if n==1:
  # Wielki kapelusz na pieńku jak wiata, pod nim stojak z cierniami
  for x,y in ((-.95,-.55),(.95,-.55),(-.95,.7),(.95,.7)):rod('Podpora','Root',R,(x*1.08,y,0),(x*.9,y*.9,1.25),.1,.018,7,.075)
  lat('Trzon','Stem',R,(0,.15,0),[(0,.5),(.2,.42),(1.3,.36)],12,.02,smooth=False);g=cap(R,(0,.08,1.28),1.62,.78,N=18,lip=.15,line=.028,tilt=-.06)
  spots(g,1.62,.78,[(-90,28,.23),(-140,38,.19),(-45,42,.2),(-5,22,.2),(45,40,.18),(95,28,.22),(150,25,.2)]);banner(g,0,0,.72,.7)
  for i in (-1,0,1):rod('Kij','Wood',R,(.95+i*.18,-1.0,0),(.95+i*.12,-.78,.72),.03,.011,6);lat('Kolec','Cream',R,(.95+i*.12,-.78,.7),[(0,.07),(.3,.005)],6,.011,(-.28,0,0))
  small(R,-1.5,-.75,1.0,'Team',1);small(R,-1.15,-1.05,.65,'Team',2);glow(R,-.35,-.75,.14,.14);glow(R,-.1,-.9,.1,.1)
  return done(R,R.name)
 k=root('Kłoda',(0,.1,.86),R);W=1.35
 lat('Kłoda','Bark',k,(-W,0,0),[(0,.86),(.12,.9),(W,.84),(2*W-.12,.9),(2*W,.86)],14,.026,(0,rad(90),0),False,lambda i,j:1+.05*(i%2))
 for s in (-1,1):
  for q,m,t in ((.76,'Gill',.02),(.5,'Coat',.04),(.32,'Gill',.06)):lat('Słoje',m,k,(s*(W-.01),0,0),[(0,q),(t,q*.97)],14,.012 if q>.7 else 0,(0,s*rad(90),0),False)
 door(R,.62,.6,-.76)
 for s in (-1,1):window(R,s*.86,-.74,.95,.14)
 for s in (-1,1):shelfcap(R,(s*.86,-.72,1.28),.36,-90)
 shelfcap(R,(0,-.72,1.36),.42,-90)
 for x,y,q,z in [(0,.15,1.0,1.6),(-.95,.25,.72,1.5),(.95,.2,.78,1.5)]:
  o=root('Grzyb',(x,y,z),R);lat('Trzonek','Stem',o,(0,0,0),[(0,.24*q),(.42*q,.18*q)],10,.018);g=cap(o,(0,0,.4*q),.66*q,.46*q,N=14);spots(g,.66*q,.46*q,[(-90,32,.11*q),(-30,45,.09*q),(-150,42,.1*q),(30,28,.1*q),(90,40,.09*q),(150,28,.1*q)])
  if x==0:banner(g,0,0,.42,.62,.55,.3)
  if n==4:lat('Obręcz','Gold',g,(0,0,-.02),[(-.05,.67*q),(.04,.68*q)],14,.012,smooth=False)
 ball('Mech','Moss',R,(-.45,-.1,1.68),(.4,.42,.12),.016,9);ball('Mech','Moss',R,(.5,.35,1.66),(.35,.4,.12),.016,9)
 for i,(x,y) in enumerate([(-.1,-1.1),(.14,-1.32)]):box('Bruk','Slab',R,(x,y,.04),(.42,.22,.08),(0,0,.15*i-.1),.01,.02)
 if n==2:small(R,-1.55,-.75,1.05,'Team',1);small(R,1.5,-.85,.85,'Team',2)
 else:
  for s in (-1,1):tower(R,s*1.72,-.55,.33,1.45,.62,.46,n-2,True,3+s)
  glow(R,-.55,-1.1,.5);glow(R,.55,-1.1,.5)
  for s in (-1,1):rod('Latarnia','Root',R,(s*.55,-1.1,0),(s*.55,-1.1,.42),.05,.013,6,.035)
 if n==4:
  # Gniazdo kani: wysoki trzon z rozłożonym parasolem
  o=root('Gniazdo',(0,.72,0),R);lat('Trzon','Stem',o,(0,0,0),[(0,.4),(1.5,.3),(2.95,.24)],11,.02,smooth=False);lat('Pierścień','Coat',o,(0,0,2.45),[(-.12,.42),(-.05,.45),(.04,.27)],11,.014,smooth=False)
  lat('Parasol','Team',o,(0,0,3.0),[(-.12,.98),(-.05,1.08),(.12,.92),(.3,.58),(.4,.32),(.52,.24),(.6,.06)],18,.026,wob=lambda i,j:1+.04*(i%2)*(j<2));lat('Blaszki','Gill',o,(0,0,3.0),[(-.03,.3),(-.1,.97)],18,.01,smooth=False)
  for i in range(8):a=i*pi/4;q=.72 if i%2 else .84;ball('Łuska','Coat',o,(cos(a)*q,sin(a)*q,3.0+(.24 if i%2 else .17)),(.13,.11,.045),.012,6,(0,0,a),(-60,0,60))
  lat('Guz','Gold',o,(0,0,3.5),[(0,.22),(.1,.17),(.17,.04)],10,.014)
 done(R,R.name)
if 'koszary' in PART:
 for n in (1,2,3,4):barracks(n)

if 'reszta' in PART:
 R=new('Wieza-Grzyby');ground(R,.95,.95);o,g=tower(R,0,0,.5,1.95,.95,.68,1,False,4);door(R,.38,.36,-.6);window(R,0,-.5,1.15,.13);banner(g,0,0,.62,.62,.52,.28);small(R,.72,-.45,.7,'Team',1);done(R,R.name)
 R=new('Chata-Grzyby');ground(R,1.15,1.0);lat('Trzon','Stem',R,(0,0,0),[(0,.78),(.2,.74),(.95,.62)],13,.022,smooth=False);g=cap(R,(0,0,.95),1.2,.72,'Thatch',16,.13);spots(g,1.2,.72,[(-90,30,.17),(-40,44,.14),(-145,40,.15),(10,28,.15),(70,40,.14),(140,28,.16)])
 door(R,.42,.42,-.74);window(R,-.5,-.5,.62,.11,-.75);rod('Komin','Root',g,(.5,.2,.45),(.55,.2,1.0),.1,.016,7,.08);small(R,.95,-.5,.75,'Thatch',2);done(R,R.name)
 def ruin(name,w,seed,n):
  R=new(name);q=random.Random(seed);lat('Pogorzelisko','Char',R,(0,0,0),[(0,w*.62,w*.52),(.03,w*.6,w*.5)],26,0,wob=lambda i,j:1+.07*sin(i*pi*3/13)+.05*sin(i*pi*7/13))
  lat('Trzon','Stem',R,(-.1*w,.1*w,0),[(0,w*.24),(.3,w*.22),(.75,w*.2)],12,.022,smooth=False,wob=lambda i,j:1+.05*(i%2));lat('Wnętrze','Gill',R,(-.1*w,.1*w,.74),[(0,w*.17),(.02,w*.16)],12,.01,smooth=False)
  g=cap(R,(w*.24,-w*.12,.34),w*.3,w*.2,'Team',14,.1);g.rotation_euler=(rad(38),rad(48),0);spots(g,w*.3,w*.2,[(-90,40,w*.045),(0,40,w*.04),(120,45,w*.045),(210,35,w*.04)])
  for i in range(n):
   a=q.uniform(0,2*pi);u=q.uniform(.55,1);s=q.uniform(.14,.3);stone('Strzęp',['Stem','Gill','Root'][i%3],R,(cos(a)*u*w*.5,sin(a)*u*w*.42,.05),(s,s*.8,s*.7),q,.018,q.random()*3)
  for i in range(5):a=q.uniform(0,2*pi);rod('Korzeń','Root',R,(cos(a)*w*.2,sin(a)*w*.18,.1),(cos(a)*w*.48,sin(a)*w*.42,q.uniform(.05,.6)),.09,.016,6,.03)
  for x,y in [(-.28,-.2),(.05,.3)][:1 if w<4 else 2]:
   for r,k,h in [(.2,'Venom',.5),(.11,'Light',.6)]:lat('Dym',k,R,(x*w,y*w-.02*(k=='Light'),.1),[(0,r*.8),(h*.3,r),(h,.01)],6,.012,smooth=False)
  small(R,-.38*w,.2*w,.7,'Team',1);done(R,name)
 ruin('Ruiny-Zamek-Grzyby',5,8,15);ruin('Ruiny-Koszary-Grzyby',3.4,5,10)
 # Zarodnik na ziemi (rośnie do grzybka) i pocisk z zarodników
 R=new('Zarodnik');lat('Kiełek','Stem',R,(0,0,0),[(0,.13),(.16,.09)],6,.016);lat('Kapelusz','Team',R,(0,0,.17),[(-.03,.17),(0,.2),(.1,.15),(.17,.05)],8,.018)
 for x,y in ((.2,-.1),(-.17,-.14)):lat('Blask','Venom',R,(x,y,0),[(0,.045),(.05,.055),(.1,.01)],5,.01)
 done(R,'Zarodnik')
 R=new('Pocisk-Jad');ball('Jad','Venom',R,(0,0,0),.18,.028,9);ball('Blask','Light',R,(-.05,-.08,.11),.07,0,6)
 for i,(x,y,z,s) in enumerate([(.06,.26,.03,.1),(-.05,.42,-.02,.07),(.02,.55,.03,.045)]):ball('Ślad','Venom',R,(x,y,z),s,.018,7)
 done(R,'Pocisk-Jad')
