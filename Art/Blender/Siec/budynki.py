# Budynki Sieci:  blender -b -P Art/Blender/Siec/budynki.py -- [początki nazw]
# Zamek to ogromna, zmęczona głowa człowieka podłączona do maszyny. Poziomy dokładają aparaturę, a nie zdrowie.
# Rany-Siec-I i II to osobne modele. Gra nakłada je na głowę, gdy zamek traci życie, więc głowa stoi zawsze w tym samym miejscu.
import sys,os
sys.path.insert(0,os.path.join(os.path.dirname(os.path.abspath(__file__)),'..'))
from wspolne import *
home(__file__)
K='Siec'
HX,HY,HZ=0,.1,1.95
def cable(o,pts,w=.06,k='Cable'):path(o,pts,k,w,w,.013,7)
def lamp(o,p,s,k='Screen',line=.012):ball('Lampka',k,o,p,s,line,8)
def rack(o,x,y,h=1.5,w=.62,rot=0,seed=0):
 g=root('Szafa',(x,y,0),o);g.rotation_euler.z=rot;q=random.Random(seed);box('Szafa','Lead',g,(0,0,h/2),(w,.5,h),line=.02,bev=.05);box('Daszek','Team',g,(0,0,h+.04),(w+.1,.58,.12),line=.016,bev=.03)
 for i in range(int(h/.27)):
  z=.24+.27*i;box('Półka','Dark',g,(0,-.255,z),(w*.78,.02,.17),line=0,bev=0)
  for j in range(3):lamp(g,((j-1)*w*.22,-.27,z),(.035,.02,.035),('Screen','Amber','Screen','Rift')[q.randrange(3)],0)
 return g
def screen(o,x,y,z,w,h,rot=0,tilt=0):
 g=root('Ekran-pusty',(x,y,z),o);g.rotation_euler=(tilt,0,rot);box('Obudowa','Iron',g,(0,0,0),(w+.14,.14,h+.14),line=.016,bev=.04);box('Ekran','Screen',g,(0,-.075,0),(w,.02,h),line=0,bev=0)
 P=[(-.45,0),(-.2,0),(-.12,.3),(0,-.34),(.1,.12),(.18,0),(.45,0)]
 for a,d in zip(P,P[1:]):rod('Puls','Dark',g,(a[0]*w,-.09,a[1]*h),(d[0]*w,-.09,d[1]*h),.014,0,4)
def antenna(o,x,y,z,h):
 rod('Maszt','Iron',o,(x,y,z),(x,y,z+h),.05,.014,7,.025)
 for i in range(3):w=.34-.08*i;rod('Antena','Iron',o,(x-w,y,z+h*(.6+.14*i)),(x+w,y,z+h*(.6+.14*i)),.024,.01,5)
 lamp(o,(x,y,z+h+.05),.08,'Amber')
def dish(o,x,y,z,s,rot=0):
 g=root('Talerz-pusty',(x,y,z),o);g.rotation_euler=(rad(52),0,rot);lat('Talerz','Iron',g,(0,0,0),[(0,.1*s),(.12*s,.42*s),(.3*s,.66*s),(.31*s,.6*s)],16,.018);lat('Pole','Team',g,(0,0,.312*s),[(0,.56*s),(.01,.5*s)],16,0);rod('Igła','Iron',g,(0,0,.1*s),(0,0,.62*s),.03,.01,6);lamp(g,(0,0,.66*s),.08*s)
def head(R):
 g=root('Głowa',(HX,HY,HZ),R);s=1.0
 ball('Czaszka','Pale',g,(0,.08,.12),(.98,.95,.98),.03,18,rings=(-80,-58,-36,-14,8,30,52,76));lat('Żuchwa','Pale',g,(0,-.14,-.95),[(0,.46,.42),(.2,.66,.62),(.55,.82,.78),(.8,.86,.82)],16,.024)
 ball('Nos','Pale',g,(0,-.98,-.2),(.16,.2,.22),.016,10);
 for q in (-1,1):
  ball('Oczodół','Meat',g,(q*.36,-.8,.06),(.27,.14,.2),0,12);ball('Policzek','Pale',g,(q*.46,-.72,-.32),(.24,.16,.18),0,10);ball('Ucho','Pale',g,(q*.98,.08,-.06),(.12,.2,.26),.018,9);prism('Brew','Boot',g,[(q*.12,.0),(q*.62,-.12),(q*.62,-.05),(q*.12,.1)][::q],-.98,-.84,(0,.02,.28),line=.01)
 # Lewe oko patrzy, prawe zastąpiła kamera
 ball('Oko','White',g,(-.36,-.88,.04),(.17,.09,.12),.0,11);ball('Tęczówka','Steel',g,(-.36,-.955,.02),(.07,.03,.07),0,9);ball('Źrenica','Dark',g,(-.36,-.978,.02),(.035,.015,.04),0,7);box('Powieka','Pale',g,(-.36,-.93,.125),(.38,.12,.09),(rad(-12),0,0),.01,.03)
 lat('Kamera','Lead',g,(.36,-.84,.05),[(0,.24),(.22,.22),(.24,.17)],14,.017,(rad(90),0,0),False);lamp(g,(.36,-1.07,.05),(.15,.04,.15),line=0);ball('Źrenica','Dark',g,(.36,-1.105,.05),(.05,.015,.05),0,8)
 # Usta rozchylone, z rurą
 prism('Usta','Dark',g,[(-.26,.02),(0,.07),(.26,.02),(.16,-.08),(-.16,-.08)][::-1],-.86,-.7,(0,-.02,-.58),line=.012);path(g,[(.06,-.8,-.6),(.1,-1.12,-.74),(.32,-1.2,-1.1),(.5,-1.1,-1.5)],'Rust',.075,.075,.014,8)
 for x in (-.3,-.1,.1,.3):rod('Zmarszczka','Meat',g,(x-.09,-.78+.2*abs(x),.62),(x+.09,-.78+.2*abs(x),.61),.016,0,4)
 lat('Obręcz','Iron',g,(0,.08,.5),[(-.09,.93),(.09,.88)],20,.018,smooth=False)
 for i in range(7):a=-pi/2+(i-3)*.42;ball('Nit','Rust',g,(cos(a)*.93,.08+sin(a)*.93,.5),.06,.01,7)
 for q in (-1,1):lat('Elektroda','Rust',g,(q*.84,-.32,.3),[(0,.13),(.09,.12)],10,.013,(rad(70),0,q*rad(68)),False)
 return g
def castle(n):
 def f(R):
  ground(R,2.85,2.6,'Lead',n);lat('Cokół','Iron',R,(0,.1,0),[(.03,1.75),(.3,1.7),(.36,1.45),(.72,1.35),(.95,.95),(1.15,.8)],16,.026,smooth=False);lat('Pas','Team',R,(0,.1,.42),[(0,1.46),(.22,1.42)],16,.018,smooth=False)
  for i in range(8):a=i*pi/4+pi/8;box('Wspornik','Rust',R,(cos(a)*1.6,.1+sin(a)*1.6,.28),(.28,.2,.46),(0,0,a),.016,.03)
  head(R)
  # Kable z czubka głowy do szaf i do ziemi
  N=4+2*n
  for i in range(N):
   a=pi*(i+.5)/N;x=cos(a);y=.25+.7*sin(a);cable(R,[(x*.45,HY+.1+.3*sin(a),HZ+.95),(x*1.05,y*1.1,HZ+1.25+.12*(i%2)),(x*1.75,y*1.5,HZ+.35),(x*2.0,y*1.55,.6),(x*2.2,y*1.6,.08)],.055+.012*(i%3))
   lat('Gniazdo','Rust',R,(x*.45,HY+.1+.3*sin(a),HZ+.86),[(0,.12),(.14,.1)],8,.012,smooth=False)
  rack(R,-1.95,.55,1.15+.12*n,rot=-.35,seed=1);rack(R,1.95,.55,1.0+.14*n,rot=.35,seed=2)
  if n<4:screen(R,-1.55,-1.35,.62,.62,.42,-.35,.12);rod('Stojak','Iron',R,(-1.55,-1.3,0),(-1.55,-1.3,.4),.06,.013,7)
  if n>=2:
   screen(R,1.55,-1.35,.62,.62,.42,.35,.12);rod('Stojak','Iron',R,(1.55,-1.3,0),(1.55,-1.3,.4),.06,.013,7);antenna(R,-2.1,1.35,0,2.3+.25*n);ribbon(R,-.0,-1.42,.86,.5,.55)
  if n>=3:
   dish(R,2.0,1.35,1.75,1.05,-.4);rack(R,2.0,1.4,1.55,seed=5);rack(R,-1.35,1.75,1.7,seed=6)
   for s in (-1,1):
    path(R,[(s*1.5,.9,.9),(s*1.75,.6,2.2),(s*1.35,.1,3.1),(s*.85,-.1,2.95)],'Lead',.11,.08,.018,8);lat('Szczypce','Rust',R,(s*.85,-.1,2.95),[(-.16,.05),(0,.14),(.12,.12)],8,.013,smooth=False)
  if n==4:
   # Korona z aparatury nad głową
   ring(R,(0,.15,3.42),1.08,.09,'Iron',.018,22,(0,0,0),.08)
   for i in range(8):a=i*pi/4+.2;rod('Pręt','Rust',R,(cos(a)*1.08,.15+sin(a)*1.08,3.4),(cos(a)*1.2,.15+sin(a)*1.2,3.95),.05,.013,7,.03);lamp(R,(cos(a)*1.2,.15+sin(a)*1.2,4.0),.1,'Screen' if i%2 else 'Amber')
   for s in (-1,1):screen(R,s*1.55,-1.35,1.25,.62,.42,s*.35,.12);rod('Stojak','Iron',R,(s*1.55,-1.3,0),(s*1.55,-1.3,1.1),.06,.013,7)
 model('Zamek-%s-%s'%(K,NUM[n-1]),f)
def barracks(n):
 def f(R):
  ground(R,1.95+.08*n,1.45+.05*n,'Lead',n*2);h=.95+.12*n;w=1.8+.16*n
  box('Hala','Iron',R,(0,.25,h/2+.06),(w,1.35,h),line=.026,bev=.06);box('Dach','Team',R,(0,.25,h+.12),(w+.16,1.5,.17),line=.022,bev=.05);box('Próg','Rust',R,(0,-.5,.08),(1.1,.3,.14),line=.014,bev=.02)
  prism('Rama','Rust',R,[(-.46,0),(.46,0),(.46,.62),(.3,.8),(-.3,.8),(-.46,.62)],-.52,-.4,line=.018);prism('Wrota','Dark',R,[(-.34,0),(.34,0),(.34,.56),(.22,.68),(-.22,.68),(-.34,.56)],-.54,-.5,line=0)
  for i in range(3):box('Pas ostrzegawczy','Amber',R,(-.2+.2*i,-.55,.04),(.1,.02,.09),(0,.5,0),0,0)
  lamp(R,(0,-.54,.92),.08)
  for i in range(n):x=(-1 if i%2 else 1)*(w/2-.24-.4*(i//2));rod('Komin','Rust',R,(x,.55,h+.15),(x,.55,h+.75+.1*n-.2*(i//2)),.13,.017,9);lat('Wylot','Dark',R,(x,.55,h+.76+.1*n-.2*(i//2)),[(0,.11),(.02,.11)],9,0)
  for s in (-1,1):box('Kratka','Lead',R,(s*(w/2-.3),-.44,.62),(.34,.06,.34),line=.013,bev=.02);[box('Szpara','Dark',R,(s*(w/2-.3),-.475,.53+.09*i),(.26,.02,.035),line=0,bev=0) for i in range(3)]
  if n>=2:screen(R,-.0,-.42,h+.36,.7,.32,0,.15);cable(R,[(.5,-.3,h+.2),(1.0,-.55,h*.8),(1.25,-.7,.3),(1.5,-.8,.06)])
  if n>=3:
   antenna(R,-w/2+.3,.2,h+.15,1.2);dish(R,w/2-.35,.1,h+.42,.6,-.3)
   for s in (-1,1):rack(R,s*(w/2+.26),-.05,.95,.4,seed=n+s)
  if n==4:
   for s in (-1,1):path(R,[(s*.9,-.2,h+.15),(s*1.1,-.55,h+.75),(s*.62,-.95,h+.55)],'Lead',.09,.06,.016,8);lamp(R,(s*.6,-.98,h+.5),.11,'Amber')
 model('Koszary-%s-%s'%(K,NUM[n-1]),f)
for n in (1,2,3,4):castle(n);barracks(n)
def wounds(n):
 def f(R):
  g=root('Rany',(HX,HY,HZ),R);q=random.Random(3)
  # Zgaszona kamera, opadła powieka, siniaki, pęknięcia z iskrami i zerwane kable
  box('Powieka','Pale',g,(-.36,-.955,.05),(.4,.1,.16 if n==1 else .22),(rad(-10),0,0),.01,.03)
  for x,z,s in ((-.52,-.42,.16),(.62,.36,.14),(.12,.72,.15)):ball('Siniak','Meat',g,(x,-.8+.5*x*x-.02,z),(s,.1,s*.8),0,9)
  prism('Krew','GlassR',g,[(-.03,0),(.03,0),(.045,-.4),(0,-.5),(-.04,-.38)],-1.04,-.96,(.02,-.12,-.32),line=0)
  for i in range(2+2*n):a=pi*(i+.6)/(2+2*n);x=cos(a);cable(R,[(x*.5,HY+.4*sin(a),HZ+1.0),(x*.9,HY+.4*sin(a),HZ+1.35),(x*1.15,HY-.1,HZ+1.1)],.05);lamp(R,(x*1.17,HY-.12,HZ+1.06),.08,'Amber')
  if n==2:
   lamp(g,(.36,-1.1,.05),(.16,.03,.16),'Dark',0);prism('Pęknięcie','Amber',g,[(0,.5),(.1,.2),(.03,.02),(.14,-.24),(-.04,.0),(.0,.22),(-.06,.42)][::-1],-.0,.03,(.1,-.9,.42),(rad(-28),0,.1),0);prism('Pęknięcie','Dark',g,[(0,.36),(.08,.06),(.02,-.3),(-.05,.04)],0,.03,(-.62,-.78,-.1),(0,0,-.6),0)
   ball('Język','Meat',g,(-.06,-.92,-.66),(.1,.12,.05),.01,8)
 model('Rany-Siec-'+NUM[n-1],f)
wounds(1);wounds(2)
def tower(R):
 box('Stopa','Lead',R,(0,0,.14),(1.0,1.0,.28),line=.022,bev=.06)
 for x in (-1,1):
  for y in (-1,1):rod('Noga','Iron',R,(x*.38,y*.38,.2),(x*.2,y*.2,2.1),.06,.015,7)
 for z in (.8,1.4):box('Rama','Rust',R,(0,0,z),(.72-.14*z,.72-.14*z,.07),line=.012,bev=.01)
 lat('Rdzeń','Copper',R,(0,0,.3),[(0,.13),(1.8,.11)],9,.013);box('Głowica','Team',R,(0,0,2.2),(.72,.72,.26),line=.022,bev=.06);ball('Kula','Screen',R,(0,0,2.72),.34,.022,13);ball('Blask','Light',R,(-.1,-.25,2.84),(.08,.04,.09),0,7)
 for i in range(3):a=i*2*pi/3+pi/2;path(R,[(cos(a)*.3,sin(a)*.3,2.3),(cos(a)*.52,sin(a)*.52,2.7),(cos(a)*.3,sin(a)*.3,3.15)],'Rust',.07,.02,.014,7)
 cable(R,[(.4,-.3,.2),(.7,-.6,.3),(.95,-.8,.05)])
model('Wieza-'+K,tower)
def hut(R):
 ground(R,1.2,1.05,'Lead');box('Kontener','Rust',R,(0,.12,.42),(1.3,.9,.8),line=.024,bev=.05);box('Dach','Team',R,(0,.12,.86),(1.4,1.0,.12),line=.018,bev=.03)
 for i in range(5):box('Żebro','Iron',R,(-.52+.26*i,-.34,.42),(.05,.04,.68),line=.009,bev=0)
 box('Drzwi','Dark',R,(.26,-.37,.34),(.34,.03,.56),line=0,bev=0);screen(R,-.26,-.4,.5,.34,.24);antenna(R,.45,.3,.9,.9);cable(R,[(-.6,.1,.8),(-.95,-.1,.6),(-1.0,-.4,.05)])
model('Chata-'+K,hut)
def ruin(R):
 lat('Pogorzelisko','Char',R,(0,0,0),[(0,2.9,2.5),(.03,2.8,2.4)],26,0,wob=lambda i,j:1+.07*sin(i*pi*3/13)+.05*sin(i*pi*7/13));lat('Cokół','Iron',R,(0,.1,0),[(.03,1.75),(.28,1.65),(.34,1.3)],16,.024,smooth=False)
 # Głowa odłączona: maszyna została, a w środku nie ma już nikogo
 ring(R,(.2,.0,.55),.9,.09,'Iron',.018,20,(rad(18),rad(-12),0),.08)
 for i in range(7):a=2*pi*i/7;cable(R,[(cos(a)*.6,.1+sin(a)*.6,.4),(cos(a)*1.2,.1+sin(a)*1.1,.75),(cos(a)*1.8,.1+sin(a)*1.6,.08)])
 rack(R,-1.7,.7,.8,seed=3).rotation_euler=(rad(-14),rad(16),-.3);screen(R,1.4,-1.1,.3,.6,.4,.4,rad(-50));rubble(R,[(1.9,.5,.3),(-1.6,-1.3,.28),(.4,-1.7,.2)],8,('Lead','Rust','Iron'))
model('Ruiny-Zamek-'+K,ruin)
def ruin2(R):
 lat('Pogorzelisko','Char',R,(0,0,0),[(0,1.8,1.4),(.03,1.7,1.35)],24,0,wob=lambda i,j:1+.07*sin(i*pi/4)+.05*sin(i*pi*7/12));box('Podłoga','Iron',R,(0,.2,.1),(1.9,1.3,.18),line=.02,bev=.03);prism('Ściana','Iron',R,[(-.9,0),(.85,0),(.8,.4),(.35,.25),(.1,.7),(-.4,.5),(-.9,1.0)],.6,.75,(0,0,.18),line=.02);box('Dach','Team',R,(.5,-.1,.42),(1.0,.9,.1),(rad(12),rad(28),.3),.018,.03);cable(R,[(-.5,.4,.3),(-.9,-.1,.6),(-1.4,-.5,.05)]);rubble(R,[(1.3,.4,.25),(-1.2,-.6,.2),(.5,-1.0,.16)],9,('Lead','Rust'))
model('Ruiny-Koszary-'+K,ruin2)
def bolt(R):
 ball('Iskra','Screen',R,(0,0,0),(.12,.15,.12),.014,9);ball('Blask','Light',R,(0,-.1,.04),(.05,.04,.05),0,6)
 for r in (0,1.05,2.1):path(R,[(0,0,0),(cos(r*2)*.13,.18,sin(r*2)*.13),(cos(r*2+1.2)*.08,.32,sin(r*2+1.2)*.08),(cos(r*2)*.14,.52,sin(r*2)*.14)],'Screen',.03,.008,.008,5)
model('Pocisk-Iskra',bolt)
