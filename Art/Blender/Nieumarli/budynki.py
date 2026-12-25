# Budynki nieumarłych:  blender -b -P Art/Blender/Nieumarli/budynki.py -- [zamki koszary reszta ziemia]
# Zamek to opuszczona katedra w ruinie. Poziomy jej nie naprawiają: brakujące mury dopowiada widmowe światło.
# Koszary to grób, który rośnie w kryptę. Zamiast wieży stoi dzwonnica, a dzwon kołysze gra (osobny model).
import sys,os,random
D=os.path.dirname(os.path.abspath(__file__));sys.path.insert(0,os.path.join(D,'..'))
import ls_model as L
from ls_model import *
PART=sys.argv[sys.argv.index('--')+1:] if '--' in sys.argv else ['zamki','koszary','reszta','ziemia']
NUM=['I','II','III','IV']
def new(n):L.fresh();return root(n)
def done(r,name):
 static(r,name);b.context.preferences.filepaths.save_version=0;b.ops.wm.save_as_mainfile(filepath=os.path.join(D,name+'-01.blend'))
def ground(R,w,d,k='Grave',seed=0):lat('Ziemia',k,R,(0,0,0),[(0,w,d),(.04,w*.97,d*.97)],30,.0,wob=lambda i,j:1+.06*sin(i*pi/5+seed)+.035*sin(i*pi*7/15+seed))
def spike(o,p,l,w,rot=(0,0,0),k='Bone',line=.016,N=6):lat('Kolec',k,o,p,[(0,w),(l*.5,w*.62),(l,.008)],N,line,rot)
def gothic(w,spring,h,n=4,bottom=0):
 # Ostrołuk: dwa łuki spotykają się na czubku.
 r=w/2;R=[(r*(1-(i/n)**2),spring+h*sin(pi/2*i/n)) for i in range(n+1)]
 return [(-r,bottom),(r,bottom)]+R+[(-x,z) for x,z in R[-2::-1]]
def window(o,x,y,z,w=.2,h=.5,lit=False,rot=0,line=.012):
 g=root('Okno',(x,y,z),o);g.rotation_euler.z=rot
 prism('Rama','GothicB',g,gothic(w+.1,h*.55,h*.5),-.03,.05,line=line);prism('Szyba','Ghost' if lit else 'Dark',g,gothic(w,h*.55,h*.42),-.055,.0,(0,0,.03),line=0)
 if h>.45:box('Słupek','GothicB',g,(0,-.065,h*.42),(.035,.03,h*.8),line=0,bev=0)
def slope(o,s,x,y0,y1,z0,z1,k='Roof',t=.07,line=.02,over=.12):
 # Połać dachu między kalenicą (x=0, z1) a okapem (|x|, z0).
 q=over/x;e=(s*(x+over),z0-(z1-z0)*q);P=[(0,z1),(0,z1+t*1.3),(e[0],e[1]+t),(e[0],e[1])]
 return prism('Połać',k,o,P if s<0 else P[::-1],y0,y1,line=line)
def candle(o,x,y,z=0,h=.16,flame=True):
 rod('Świeca','Bone',o,(x,y,z),(x,y,z+h),.04,.01,6)
 if flame:lat('Płomyk','Ghost',o,(x,y,z+h),[(0,.03),(.05,.05),(.17,.004)],5,.008,smooth=False)
def wisp(o,p,s,h=1.5,line=.014):
 lat('Widmo','Ghost',o,p,[(-.4*s,.28*s),(0,.55*s),(.5*s,.42*s),(1.0*s*h*.8,.18*s),(1.2*s*h,.008)],7,line,smooth=False,wob=lambda i,j:1+.15*(i%2))
def skull(o,p,s,rot=(0,0,0),lit=False,jaw=True):
 g=root('Czaszka',p,o);g.rotation_euler=rot
 ball('Czaszka','Bone',g,(0,0,0),(s,s*.98,s*.92),.014,10)
 if jaw:box('Szczęka','Bone',g,(0,-s*.45,-s*.8),(s*1.05,s*.8,s*.5),line=.012,bev=s*.12)
 for q in (-1,1):ball('Oczodół','Ghost' if lit else 'Dark',g,(q*s*.4,-s*.82,-s*.05),(s*.27,s*.2,s*.28),0,8)
 ball('Nos','Dark',g,(0,-s*.97,-s*.38),(s*.1,s*.08,s*.13),0,5);return g
def bone(o,a,d,w=.035):
 rod('Kość','Bone',o,a,d,w,.01,6)
 for p in (a,d):ball('Główka','Bone',o,p,w*1.6,.01,6)
def tomb(o,x,y,s=1,rot=0,kind=0,lean=0):
 g=root('Nagrobek',(x,y,0),o);g.rotation_euler=(lean,lean*.6,rot);g.scale=(s,)*3
 if kind==0:prism('Płyta','Gothic',g,gothic(.42,.42,.24),-.07,.07,line=.016);box('Napis','GothicB',g,(0,-.075,.4),(.2,.02,.05),line=0,bev=0);box('Napis','GothicB',g,(0,-.075,.3),(.14,.02,.05),line=0,bev=0)
 elif kind==1:box('Krzyż','Gothic',g,(0,0,.38),(.13,.12,.8),line=.016);box('Krzyż','Gothic',g,(0,0,.52),(.46,.12,.13),line=.016)
 else:prism('Płyta','GothicB',g,[(-.22,0),(.22,0),(.22,.34),(.06,.42),(-.05,.3),(-.22,.5)],-.07,.07,line=.016)
 return g
def banner(o,x,y,z,h=.8,L_=.6,H=.32):
 rod('Maszt','Char',o,(x,y,z),(x,y,z+h),.035,.012,6);spike(o,(x,y,z+h),.16,.06,k='Steel',line=.011);f=flag('Flaga','Team',o,x+.02,z+h-.2,L_,H,.014);f.location.y=y
def drape(o,x,y,z,w,h,tear=0):
 # Długa, postrzępiona chorągiew na murze.
 n=5;P=[(-w/2,0),(w/2,0)]+[(w/2-w*i/n,-h+(.16*h if (i+tear)%2 else 0)) for i in range(n+1)]
 prism('Chorągiew','Team',o,P[::-1],-.03,.02,(x,y,z),line=.016);rod('Drążek','Gold',o,(x-w/2-.06,y-.01,z),(x+w/2+.06,y-.01,z),.03,.01,6);prism('Znak','Bone',o,[(0,.13),(.08,0),(0,-.13),(-.08,0)],-.05,-.03,(x,y,z-h*.42),line=0)
def rubble(o,pts,seed,k=('Gothic','GothicB')):
 q=random.Random(seed)
 for i,(x,y,s) in enumerate(pts):stone('Gruz',k[i%len(k)],o,(x,y,s*.25),(s,s*.85,s*.75),q,.016,q.random()*3)
def deadtree(o,x,y,h=1.6,seed=0,k='Trunk'):
 q=random.Random(seed);p=V((x,y,0));top=p+V((q.uniform(-.15,.15),.0,h*.55));rod('Pień',k,o,p,top,.14*h/1.6,.018,7,.085*h/1.6)
 for i in range(4):
  a=q.uniform(-.4,.4)+i*pi/2;m=top+V((cos(a)*.3*h*.6,sin(a)*.2*h*.6,.22*h));rod('Konar',k,o,top-V((0,0,.05*i)),m,.06,.013,6,.04);rod('Gałąź',k,o,m,m+V((cos(a+.7)*.24,sin(a+.7)*.15,.16*h)),.035,.01,5,.008);rod('Gałąź',k,o,m,m+V((cos(a-.8)*.22,sin(a-.8)*.15,.05*h)),.03,.01,5,.008)

# ── Zamek: opuszczona katedra ─────────────────────────────────────────────
def tower(R,s,n):
 # Lewa wieża stoi, prawa runęła do połowy. Od poziomu III resztę dopowiada widmo.
 x=s*1.12;y=-1.0;w=.94;whole=s<0;H=3.15 if whole else 1.95
 box('Cokół','GothicB',R,(x,y,.17),(w+.2,w+.2,.34),line=.022,bev=.05)
 box('Wieża','Gothic',R,(x,y,H/2+.1),(w,w,H-.1),line=.026,bev=.05)
 for qx in (-1,1):
  for qy in (-1,1):box('Skarpa','GothicB',R,(x+qx*w*.5,y+qy*w*.5,H*.42+.1),(.17,.17,H*.84),line=.015,bev=.03)
 for z in (1.32,2.42):
  if z<H-.2:box('Gzyms','GothicB',R,(x,y,z),(w+.13,w+.13,.1),line=.014,bev=.02)
 window(R,x,y-w/2-.02,1.5,.26,.72 if whole else .36,n>=2)
 window(R,x+s*(w/2+.02),y,1.5,.22,.5 if whole else .3,n>=3,s*pi/2)
 if whole:
  for q in (-1,1):window(R,x+q*.2,y-w/2-.02,2.52,.17,.5,n>=2,line=.01)
  box('Korona','GothicB',R,(x,y,H+.12),(w+.16,w+.16,.16),line=.02,bev=.03)
  for qx in (-1,1):
   for qy in (-1,1):spike(R,(x+qx*.44,y+qy*.44,H+.16),.46,.1,k='Gothic',line=.015,N=4)
  # Ośla czapka dachu, dziurawa po jednej stronie
  lat('Hełm','Team',R,(x,y,H+.2),[(0,.52),(.5,.3),(.98,.02)],4,.022,(0,0,pi/4),False);spike(R,(x,y,H+1.1),.32,.04,k='Gold',line=.01)
 else:
  # Poszarpana korona wyłomu
  for i,(dx,dy,h) in enumerate(((-.32,-.32,.5),(.33,-.3,.2),(.32,.32,.62),(-.3,.32,.85),(0,.36,.35),(-.36,0,.6))):box('Wyłom',['Gothic','GothicB'][i%2],R,(x+dx,y+dy,H+h/2),(.28,.28,h),(0,0,.1*i),.018,.03)
  box('Wnętrze','Dark',R,(x,y,H+.06),(.55,.55,.04),line=0,bev=0)
  if n>=3:
   for qx in (-1,1):
    for qy in (-1,1):rod('Widmowy słup','Ghost',R,(x+qx*.36,y+qy*.36,H+.1),(x+qx*.36,y+qy*.36,3.0),.055,.012,6)
   box('Widmowy gzyms','Ghost',R,(x,y,3.05),(w+.06,w+.06,.12),line=.016,bev=.03)
   lat('Widmowy hełm','Ghost',R,(x,y,3.12),[(0,.5),(.5,.28),(1.0,.015)],4,.018,(0,0,pi/4),False)
   lat('Dzwon','Gold',R,(x,y,2.35),[(0,.27),(.07,.24),(.26,.17),(.38,.09),(.42,.02)],11,.014)
def castle(n):
 R=new('Zamek-Nieumarli-'+NUM[n-1]);ground(R,2.8,2.55,seed=n)
 for i,(x,y) in enumerate(((0,-1.95),(.1,-2.2),(-.12,-2.42))):box('Bruk','GothicB',R,(x,y,.05),(.8-.1*i,.2,.07),(0,0,.08*i-.06),.01,.02)
 for s in (-1,1):tower(R,s,n)
 # Fasada z rozetą i trzema portalami
 box('Fasada','Gothic',R,(0,-.98,1.18),(1.4,.6,2.36),line=.026,bev=.04);box('Galeria','GothicB',R,(0,-1.0,1.16),(1.42,.72,.12),line=.014,bev=.02)
 prism('Szczyt','Gothic',R,[(-.66,0),(.66,0),(.2,.62),(.02,.5),(-.14,.74)],-.18,.18,(0,-.86,2.34),line=.02)
 lat('Rozeta','GothicB',R,(0,-1.3,1.78),[(-.05,.47),(.05,.47)],18,.018,(rad(90),0,0),False);lat('Szkło','Ghost' if n>=2 else 'Dark',R,(0,-1.35,1.78),[(-.02,.38),(.02,.38)],18,0,(rad(90),0,0),False)
 for i in range(8 if n>1 else 6):a=i*pi/4+.2;rod('Szpros','GothicB',R,(cos(a)*.1,-1.39,1.78+sin(a)*.1),(cos(a)*.4,-1.39,1.78+sin(a)*.4),.022,0,5)
 ball('Oko rozety','Light' if n>=2 else 'GothicB',R,(0,-1.4,1.78),(.12,.04,.12),0,9)
 prism('Portal','GothicB',R,gothic(.74,.42,.46),-1.42,-1.2,line=.018);prism('Wrota','Ghost' if n>=4 else 'Dark',R,gothic(.5,.38,.36),-1.45,-1.4,line=0);prism('Skrzydło','Wood',R,[(-.24,0),(.0,0),(.0,.66),(-.24,.42)],-1.5,-1.44,line=.012)
 # Nawa: mury stoją, a dach zapadł się w środku
 for s in (-1,1):box('Nawa','Gothic',R,(s*.72,.75,.78),(.2,2.7,1.56),line=.022,bev=.03)
 box('Posadzka','Dark',R,(0,.75,.62),(1.26,2.6,.04),line=0,bev=0);prism('Apsyda','Gothic',R,[(-.8,0),(.8,0),(.8,1.56),(0,2.5),(-.8,1.56)],1.95,2.15,line=.022)
 holes=((-1,1),(1,1),(1,2));Y=[-.68,.0,.62,1.3,2.16]
 for i in range(4):
  for s in (-1,1):
   if (s,i) in holes:
    if n>=4:slope(R,s,.8,Y[i]+.03,Y[i+1]-.03,1.55,2.5,'Ghost',.05,.014)
   else:slope(R,s,.8,Y[i],Y[i+1],1.55,2.5,'Roof' if (i+s)%3 else 'Shroud')
 for y in (.0,.3,.62,.96,1.3):
  for s in (-1,1):rod('Krokiew','Wood' if n<4 else 'Ghost',R,(s*.8,y,1.56),(0,y,2.52),.045,.012,6)
 rod('Kalenica','Boot',R,(0,-.6,2.55),(0,.35,2.52),.06,.014,6);rod('Kalenica','Boot',R,(0,1.0,2.42),(0,2.1,2.55),.06,.014,6)
 # Transept
 for s in (-1,1):
  g=root('Ramię',(s*.8,.98,0),R);g.rotation_euler.z=s*pi/2;box('Transept','Gothic',g,(0,-.45,.7),(.86,.95,1.4),line=.022,bev=.03);prism('Szczyt','Gothic',g,[(-.45,0),(.45,0),(0,.62)],-.92,-.78,(0,0,1.4),line=.018)
  for q in (-1,1):slope(g,q,.44,-.98,.06,1.38,1.98,'Team' if s<0 or q<0 else 'Roof',.06,.018,.1)
  window(g,0,-.95,.5,.34,.78,n>=2)
 # Łęki oporowe wzdłuż nawy: jeden jest zerwany
 for i,y in enumerate((-.1,.42,1.62,2.0)):
  for s in (-1,1):
   if (i,s)==(1,1):rubble(R,[(1.55,.3,.2),(1.3,.55,.14)],4);continue
   box('Filar','GothicB',R,(s*1.56,y,.5),(.17,.17,1.0),line=.015,bev=.03);spike(R,(s*1.56,y,.98),.34,.1,k='Gothic',line=.013,N=4);rod('Łęk','Gothic',R,(s*1.54,y,.86),(s*.82,y,1.46),.065,.014,6)
 # Iglica: najpierw leży złamana na dachu, a z czasem staje w niej widmo.
 c=(0,.98)
 box('Podstawa iglicy','GothicB',R,(*c,2.5),(.42,.42,.3),line=.018)
 if n<3:
  g=root('Iglica',(.25,1.1,2.55),R);g.rotation_euler=(rad(-28),rad(68),0);lat('Iglica','Roof',g,(0,0,0),[(0,.2),(.9,.08),(1.45,.01)],6,.018,smooth=False)
 if n==2:wisp(R,(*c,2.75),.24,1.6)
 if n>=3:
  h=.75+.35*(n-2);lat('Widmowa iglica','Ghost',R,(*c,2.62),[(0,.24),(.35,.2),(.4,.27),(.48,.17),(h+.55,.09),(h+1.25,.008)],6,.018,smooth=False)
 if n==4:
  for i in range(3):lat('Aureola','Ghost',R,(*c,3.25+.42*i),[(-.025,.42-.1*i),(.025,.42-.1*i)],16,.01,smooth=False)
 # Chorągwie drużyny, gargulce, świece i nagrobki
 drape(R,-1.12,-1.52,1.28,.5,.95,0);drape(R,1.12,-1.52,1.28,.5,.8,1)
 if n>=2:
  for s in (-1,1):banner(R,s*2.15,-1.3,0,1.4+.1*n,.6)
  for x in (-.62,-.45,.45,.62):candle(R,x,-1.75,0,.14+.1*(abs(x)<.5))
 if n>=3:
  for s in (-1,1):
   g=root('Gargulec',(s*.62,-1.32,2.42),R);g.rotation_euler.z=s*.5;ball('Tułów','GothicB',g,(0,0,0),(.12,.22,.13),.012,7);ball('Łeb','GothicB',g,(0,-.24,.08),(.1,.12,.1),.012,7)
   for q in (-1,1):spike(g,(q*.07,-.2,.14),.14,.03,(0,q*.4,0),'GothicB',.009);prism('Skrzydło','GothicB',g,[(0,0),(q*.3,.28),(q*.22,-.02)],.0,.05,line=.01)
 T=[(-2.2,.2,0),(2.25,.05,1),(-2.1,1.1,2),(2.1,1.35,0),(-1.7,1.95,1)]
 for i,(x,y,k) in enumerate(T):tomb(R,x,y,.85,.25*(-1)**i,k,.12*(-1)**i)
 rubble(R,[(1.75,-.55,.3),(1.95,-.9,.2),(1.7,-1.55,.16),(2.0,-.3,.15),(.55,2.3,.18)],7+n)
 if n==4:
  for s in (-1,1):skull(R,(s*1.72,-1.9,.24),.24,(0,0,s*.3),True)
  for s in (-1,1):wisp(R,(s*2.25,.75,.35),.24,1.6)
 done(R,R.name)
if 'zamki' in PART:
 for n in (1,2,3,4):castle(n)

# ── Koszary: grób, mauzoleum, krypta, ossuarium ───────────────────────────
def hand(o,x,y,s=1,rot=0):
 g=root('Ręka',(x,y,0),o);g.scale=(s,)*3;g.rotation_euler=(.2,.15,rot);bone(g,(0,0,-.05),(0,0,.34),.045)
 for i in range(4):a=(i-1.5)*.3;rod('Palec','Bone',g,(0,0,.36),(sin(a)*.2,-.05,.36+cos(a)*.2),.026,.009,5,.012)
def barracks(n):
 R=new('Koszary-Nieumarli-'+NUM[n-1]);ground(R,1.95+.08*n,1.45+.05*n,seed=n*2)
 if n==1:
  # Rozkopany grób z odsuniętą płytą
  box('Cembrowina','Gothic',R,(0,.1,.16),(1.5,1.05,.32),line=.024,bev=.05);box('Dół','Dark',R,(0,.1,.32),(1.2,.75,.03),line=0,bev=0);box('Wieko','GothicB',R,(.62,.28,.44),(1.3,.86,.16),(0,rad(14),.5),.022,.04);prism('Krzyż na wieku','Bone',R,[(-.05,-.25),(.05,-.25),(.05,.25),(-.05,.25)],-.01,.02,(.62,.2,.56),(rad(-80),0,.5),0)
  hand(R,-.35,.0,1.1,.3);hand(R,-.05,.25,.85,-.4);tomb(R,-.45,.85,1.5,0,0);drape(R,-.45,.73,.86,.42,.6,1);tomb(R,.75,1.0,1.1,-.2,1,.1);deadtree(R,1.45,.75,1.7,3)
 else:
  w=1.0+.12*(n-2);d=.75;H=[0,1.0,1.2,1.35][n-1]
  for i in range(2):box('Stopień','GothicB',R,(0,-.62-.16*(1-i),.07+.12*i),(1.2-.15*i,.4,.14),line=.014,bev=.02)
  box('Podstawa','GothicB',R,(0,.25,.13),(2*w+.2,2*d+.1,.26),line=.022,bev=.04);box('Krypta','Gothic',R,(0,.25,.2+H/2),(2*w-.2,2*d-.2,H),line=.026,bev=.04)
  for s in (-1,1):
   slope(R,s,w,-.62,1.05,H+.2,H+.75,'Team' if s<0 else 'Roof',.09,.022,.1)
   lat('Kolumna','Bone' if n>=3 else 'Gothic',R,(s*(w-.18),-.62,.2),[(0,.15),(.06,.11),(H-.08,.1),(H,.16)],9,.016,smooth=False)
  prism('Tympanon','Gothic',R,[(-w-.02,0),(w+.02,0),(0,.62)],-.74,-.55,(0,0,H+.18),line=.02)
  prism('Rama','GothicB',R,gothic(.72,H*.42,.42),-.58,-.44,(0,0,.2),line=.016);prism('Wejście','Ghost' if n>=3 else 'Dark',R,gothic(.5,H*.4,.34),-.61,-.56,(0,0,.2),line=0)
  if n==2:skull(R,(0,-.8,H+.42),.17,(rad(-15),0,0));tomb(R,-1.5,-.35,1,.2,0,.08);tomb(R,1.5,-.2,1,-.2,1,-.08);candle(R,-.75,-.85);candle(R,.75,-.85);hand(R,1.2,-.85,.8)
  if n>=3:
   skull(R,(0,-.84,H+.46),.24,(rad(-15),0,0),True)
   for s in (-1,1):
    lat('Kapliczka','Gothic',R,(s*(w+.32),-.3,0),[(0,.3),(.85,.26),(.92,.32),(1.0,.3)],4,.02,(0,0,pi/4),False);spike(R,(s*(w+.32),-.3,.98),.7+.35*(n-3),.24,(0,0,pi/4),'GothicB',.018,4);window(R,s*(w+.32),-.53,.28,.18,.45,True)
    candle(R,s*.62,-1.0,0,.2);candle(R,s*.82,-.95,0,.12)
   for s in (-1,1):banner(R,s*1.72,-.75,0,1.2+.1*n,.5,.28)
  if n==4:
   # Ossuarium: sygnaturka z widmem i żebra olbrzyma obejmujące dach
   lat('Sygnaturka','GothicB',R,(0,.3,H+.6),[(0,.34),(.5,.3),(.55,.38)],6,.018,smooth=False);lat('Widmo','Ghost',R,(0,.3,H+1.1),[(0,.3),(.35,.2),(1.15,.01)],6,.018,smooth=False)
   for i in range(6):a=i*pi/3+pi/6;prism('Okienko','Ghost',R,gothic(.16,.16,.12),-.01,.02,(cos(a)*.32,.3+sin(a)*.32,H+.68),(0,0,a+pi/2),0)
   for y in (.0,.45,.9):
    for s in (-1,1):
     q=[V((s*(w+.42),y,.1)),V((s*(w+.5),y,.85)),V((s*(w+.18),y-.05,1.5)),V((s*.42,y-.1,H+.95))];ws=[.1,.1,.08,.02]
     for i in range(3):rod('Żebro','Bone',R,q[i],q[i+1],ws[i],.016,7,ws[i+1])
  else:
   if n==3:
    for i in range(6):y=-.5+.3*i;ball('Kręg','Bone',R,(0,y,H+.86),(.11,.1,.1),.013,7);spike(R,(0,y,H+.92),.2,.045,line=.01)
   rubble(R,[(1.55,.7,.2),(-1.6,.6,.24)],n)
 done(R,R.name)
if 'koszary' in PART:
 for n in (1,2,3,4):barracks(n)

if 'reszta' in PART:
 # Dzwonnica: kamienna rama. Dzwon jest osobnym modelem i kołysze się w grze na wysokości 2,35.
 R=new('Dzwonnica-Nieumarli');ground(R,1.35,1.2)
 box('Cokół','GothicB',R,(0,0,.18),(1.9,1.3,.36),line=.022,bev=.05);box('Cokół','Gothic',R,(0,0,.45),(1.65,1.05,.22),line=.02,bev=.04)
 for s in (-1,1):
  box('Filar','Gothic',R,(s*.68,0,1.5),(.3,.62,2.0),line=.024,bev=.04)
  for z in (1.0,2.0):box('Gzyms','GothicB',R,(s*.68,0,z),(.38,.7,.1),line=.013,bev=.02)
  spike(R,(s*.68,0,2.6),.75,.24,(0,0,pi/4),'GothicB',.018,4);box('Skarpa','GothicB',R,(s*.95,0,.95),(.2,.34,.95),(0,-s*.12,0),.016,.03)
 rod('Belka','Wood',R,(-.75,0,2.42),(.75,0,2.42),.11,.018,8);prism('Łuk','Gothic',R,[(-.6,0),(-.45,0),(0,.5),(.45,0),(.6,0),(0,.75)],-.16,.16,(0,0,2.5),line=.018)
 spike(R,(0,0,3.18),.4,.06,k='Gold',line=.012);drape(R,-.68,-.34,1.95,.3,.8,0);drape(R,.68,-.34,1.95,.3,.8,1);candle(R,-.35,-.75);candle(R,.0,-.8,0,.22);candle(R,.32,-.74);skull(R,(1.05,-.65,.14),.15,(0,0,.4))
 done(R,R.name)
 # Dzwon: punkt obrotu leży na górze, w zerze.
 R=new('Dzwon-Nieumarli');lat('Dzwon','Gold',R,(0,0,-.98),[(0,.5),(.05,.52),(.14,.43),(.42,.32),(.68,.27),(.82,.16),(.87,.03)],16,.022);lat('Pas','Team',R,(0,0,-.62),[(0,.368),(.12,.345)],16,.01,smooth=False)
 rod('Serce','Char',R,(0,0,-.75),(0,0,-1.1),.04,.01,6);ball('Serce','Char',R,(0,0,-1.12),.11,.014,8);rod('Ucho','Steel',R,(0,0,-.14),(0,0,.04),.07,.012,6);prism('Pęknięcie','Ghost',R,[(0,0),(.05,.2),(-.02,.36),(.07,.55),(-.06,.34),(-.03,.18)],-.47,-.3,(.08,0,-.96),(rad(-14),0,0),0)
 done(R,R.name)
 # Chata: przydrożna kostnica z martwym drzewem
 R=new('Chata-Nieumarli');ground(R,1.25,1.1)
 box('Kostnica','Gothic',R,(-.12,.15,.45),(1.05,.95,.9),line=.024,bev=.04)
 for s in (-1,1):slope(root('g',(-.12,0,0),R),s,.53,-.42,.72,.88,1.5,'Team' if s<0 else 'Roof',.08,.02,.12)
 prism('Szczyt','Gothic',R,[(-.5,0),(.5,0),(0,.58)],-.33,-.2,(-.12,0,.88),line=.018);prism('Drzwi','Dark',R,gothic(.36,.3,.26),-.37,-.3,(-.12,0,.02),line=.012);skull(R,(-.12,-.38,1.1),.13);deadtree(R,.85,.35,1.5,8);tomb(R,.62,-.6,.8,-.3,1,.12);tomb(R,-.85,-.55,.75,.2,0,-.1);done(R,R.name)
 # Kości na polu bitwy
 R=new('Kosci');skull(R,(0,-.02,.15),.15,(rad(-20),.2,.3),jaw=False);bone(R,(-.28,-.12,.05),(.24,.16,.06));bone(R,(-.22,.18,.05),(.27,-.14,.07))
 for i in range(3):q=[V((-.1+.1*i,.2,.03)),V((-.14+.1*i,.26,.2)),V((-.06+.1*i,.16,.3))];rod('Żebro','Bone',R,q[0],q[1],.025,.008,5);rod('Żebro','Bone',R,q[1],q[2],.025,.008,5,.01)
 done(R,R.name)
 # Nagrobek przy obozie z perkiem Stare Krypty
 R=new('Nagrobek');tomb(R,0,0,1);candle(R,.26,-.16,0,.1);done(R,R.name)
 # Pocisk: widmowa czaszka ze smugą
 R=new('Pocisk-Widmo');ball('Widmo','Ghost',R,(0,.02,0),(.17,.2,.17),.02,9)
 for s in (-1,1):ball('Oczodół','Dark',R,(s*.065,-.16,.03),(.045,.04,.055),0,6)
 ball('Usta','Dark',R,(0,-.16,-.07),(.035,.03,.04),0,6)
 for x,y,z,s in ((.04,.3,.03,.11),(-.05,.46,-.02,.075),(.02,.6,.03,.045)):ball('Ślad','Ghost',R,(x,y,z),s,.012,7)
 done(R,R.name)
 # Ruiny
 R=new('Ruiny-Zamek-Nieumarli');lat('Pogorzelisko','GraveB',R,(0,0,0),[(0,3.0,2.6),(.03,2.9,2.5)],26,0,wob=lambda i,j:1+.07*sin(i*pi*3/13)+.05*sin(i*pi*7/13))
 prism('Fasada','Gothic',R,[(-1.5,0),(1.3,0),(1.2,.5),(.8,.35),(.6,.9),(.35,.75),(-.1,1.25),(-.5,.95),(-.9,1.7),(-1.45,1.5)],-1.1,-.75,line=.026);prism('Wrota','Dark',R,gothic(.5,.36,.34),-1.14,-1.08,(-.2,0,0),line=.014)
 box('Mur','GothicB',R,(-.85,.6,.4),(.22,2.2,.8),line=.02);box('Mur','GothicB',R,(.95,.9,.22),(.22,1.5,.44),(0,0,.1),.02)
 for y in (.1,.7,1.3):rod('Krokiew','Boot',R,(-.8,y,.8),(.3,y+.2,.12),.06,.014,6)
 lat('Dzwon','Gold',R,(.55,-.1,.3),[(0,.5),(.05,.52),(.14,.43),(.5,.31),(.78,.16),(.82,.03)],14,.022,(rad(70),.5,0));rubble(R,[(-1.9,-.9,.35),(1.7,-1.0,.4),(1.4,.1,.3),(-1.7,.9,.28),(.1,1.7,.35),(1.9,.7,.25),(-.5,-1.6,.22),(.8,-1.6,.26)],11);candle(R,-.2,-1.5);done(R,R.name)
 R=new('Ruiny-Koszary-Nieumarli');lat('Pogorzelisko','GraveB',R,(0,0,0),[(0,1.85,1.45),(.03,1.8,1.4)],24,0,wob=lambda i,j:1+.07*sin(i*pi/4)+.05*sin(i*pi*7/12))
 box('Cokół','GothicB',R,(0,.2,.12),(1.8,1.3,.24),line=.02,bev=.04);prism('Ściana','Gothic',R,[(-.85,0),(.8,0),(.7,.3),(.3,.2),(.05,.65),(-.3,.5),(-.8,1.05)],.5,.7,(0,0,.2),line=.022);box('Dół','Dark',R,(0,0,.245),(.9,.7,.02),line=0,bev=0);hand(R,.1,-.05,.9,.2)
 rod('Kolumna','Gothic',R,(-.9,-.75,.13),(.3,-.95,.13),.13,.018,8);skull(R,(.75,-.7,.2),.19,(.2,.3,-.4));rubble(R,[(-1.4,.2,.25),(1.35,.3,.3),(1.1,-.5,.18),(-1.1,-.4,.16)],12);done(R,R.name)

# ── Martwa ziemia: cmentarz naokoło katedry, z przerwą na trzy drogi ──────
if 'ziemia' in PART:
 R=new('Ziemia-Nieumarli');q=random.Random(5);N=64;r=9.5;ph=[q.uniform(0,6) for _ in range(3)];w=lambda a:1+.035*sin(3*a+ph[0])+.03*sin(7*a+ph[1])+.02*sin(13*a+ph[2])
 def blot(k,rr,z,cx=0,cy=0,m=N,sh=0):mk('Plama',mesh('Plama',[(cx+cos(2*pi*i/m)*rr*w(2*pi*i/m+sh),cy+sin(2*pi*i/m)*rr*w(2*pi*i/m+sh),z) for i in range(m)]+[(cx,cy,z)],[(i,(i+1)%m,m) for i in range(m)],False),k,R,line=0)
 blot('Grave',r*.97,.006);blot('GraveB',r*.88,.009)
 for i in range(30):a=q.uniform(0,2*pi);u=q.uniform(.28,.82)*r;blot('Grave',q.uniform(.03,.08)*r,.012,cos(a)*u,sin(a)*u,14,i)
 # Drogi wychodzą pod kątem 0, 45 i 90 stopni, więc groby stoją tylko po drugiej stronie.
 for i in range(26):
  a=rad(116+218*(i+q.uniform(.1,.9))/26);u=r*q.uniform(.79,.92)
  if i%7==3:deadtree(R,cos(a)*u,sin(a)*u,q.uniform(1.1,1.6),i)
  else:tomb(R,cos(a)*u,sin(a)*u,q.uniform(.7,1.05),q.uniform(-.35,.35),i%3,q.uniform(-.16,.16))
 for a in (22,68):
  for d in (.72,.86):tomb(R,cos(rad(a))*r*d,sin(rad(a))*r*d,.8,q.uniform(-.3,.3),int(d*100)%3,.1)
 done(R,R.name)
