# Budynki demonów:  blender -b -P Art/Blender/Demony/budynki.py -- [zamki koszary reszta ziemia znak]
# Zamek to głowa człowieka wystająca z ziemi. Koszary to ręka, którą każdy poziom bardziej wykrzywia. Zamiast wieży stoi portal.
import sys,os,random
D=os.path.dirname(os.path.abspath(__file__));sys.path.insert(0,os.path.join(D,'..'))
import ls_model as L
from ls_model import *
PART=sys.argv[sys.argv.index('--')+1:] if '--' in sys.argv else ['zamki','koszary','reszta','ziemia','znak']
NUM=['I','II','III','IV']
def new(n):L.fresh();return root(n)
def done(r,name):
 static(r,name);b.context.preferences.filepaths.save_version=0;b.ops.wm.save_as_mainfile(filepath=os.path.join(D,name+'-01.blend'))
def spike(o,p,l,w,rot=(0,0,0),k='Horn',line=.016,N=6):lat('Kolec',k,o,p,[(0,w),(l*.5,w*.62),(l,.008)],N,line,rot)
def ground(R,w,d,k='Taint',seed=0):lat('Spaczenie',k,R,(0,0,0),[(0,w,d),(.04,w*.97,d*.97)],30,.0,wob=lambda i,j:1+.06*sin(i*pi/5+seed)+.035*sin(i*pi*7/15+seed))
def flame(o,p,s,h=1.0,k='Lava',lean=0,line=.016):
 g=root('Ogień',p,o);g.rotation_euler=(0,lean,0)
 lat('Płomień',k,g,(0,0,0),[(-.45*s,.3*s),(0,.62*s),(.5*s*h,.46*s),(1.0*s*h,.2*s),(1.5*s*h,.01)],8,line,smooth=False,wob=lambda i,j:1+.17*(i%2))
 lat('Żar','Light',g,(0,-.36*s,-.05*s),[(-.25*s,.12*s),(.05*s,.3*s),(.45*s*h,.2*s),(.85*s*h,.01)],7,0);return g
def crack(o,pts,w=.05,z=.05,k='Lava'):
 for a,d in zip(pts,pts[1:]):
  q=V((d[0]-a[0],d[1]-a[1],0));l=q.length;u=V((-q.y,q.x,0))/l*w
  mk('Szczelina',mesh('Szczelina',[(a[0]-u.x,a[1]-u.y,z),(a[0]+u.x,a[1]+u.y,z),(d[0]+u.x*.6,d[1]+u.y*.6,z),(d[0]-u.x*.6,d[1]-u.y*.6,z)],[(0,1,2,3)],False),k,o,line=0)
def banner(o,x,y,z,h=.8,L_=.6,H=.32):
 rod('Maszt','Char',o,(x,y,z),(x,y,z+h),.035,.012,6);spike(o,(x,y,z+h),.16,.06,k='Gold',line=.011);f=flag('Flaga','Team',o,x+.02,z+h-.2,L_,H,.014);f.location.y=y
def rocks(o,r,n,seed,front=.5):
 q=random.Random(seed)
 for i in range(n):
  a=2*pi*(i+q.uniform(-.25,.25))/n
  if abs(((a+pi/2+pi)%(2*pi))-pi)<front:continue
  s=q.uniform(.2,.42);stone('Skała','TaintB',o,(cos(a)*r,sin(a)*r*.9,0),(s,s*.9,s*q.uniform(.8,1.5)),q,.02,q.random()*3)

# ── Zamek: głowa ──────────────────────────────────────────────────────────
def castle(n):
 R=new('Zamek-Demony-'+NUM[n-1]);ground(R,2.75,2.45,seed=n)
 for i,a in enumerate((-2.6,-.5,.35,2.7,1.6)):
  if i<n+1:crack(R,[(cos(a)*1.5,sin(a)*1.4),(cos(a+.1)*2.0,sin(a+.1)*1.85),(cos(a-.04)*2.55,sin(a-.04)*2.3)],.06)
 rocks(R,1.95,13,4,.35)
 # Twarz patrzy w górę, bo gra ogląda zamek z wysoka.
 h=root('Głowa',(0,.5,.75),R);h.rotation_euler.x=rad(-34);F='Flesh'
 lat('Czaszka',F,h,(0,0,0),[(-1.5,.9,.95),(-1.05,1.22,1.25),(-.4,1.42,1.42),(.3,1.52,1.5),(1.0,1.46,1.48),(1.55,1.12,1.18),(1.9,.6,.65),(2.0,.2,.2)],20,.03)
 ball('Szczęka',F,h,(0,-.62,-.88),(.86,.78,.52),.026,14)
 for s in (-1,1):
  ball('Policzek',F,h,(s*.82,-.98,.1),(.42,.4,.36),.022,11,(0,s*.3,0))
  ball('Ucho',F,h,(s*1.5,.05,.35),(.16,.34,.46),.022,10,(0,s*.15,0));ball('Małżowina','Hide',h,(s*1.6,-.08,.35),(.08,.2,.3),0,8)
  # Oczodół: ciemna głębia w grubej powiece
  ball('Powieka',F,h,(s*.6,-1.27,.72),(.47,.24,.34),.024,13,(0,s*.14,0));ball('Oczodół','Dark',h,(s*.6,-1.4,.72),(.36,.17,.24),.012,12,(0,s*.14,0))
  prism('Brew','Hide',h,[(-.46,-.06),(.44,-.16*1),(.5,.06),(.0,.2),(-.46,.12)] if s>0 else [(-.5,.06),(-.44,-.16),(.46,-.06),(.46,.12),(0,.2)],-.14,.2,(s*.6,-1.45,1.08),(rad(8),-s*(.16+.07*n),0),.02)
 prism('Nos',F,h,[(-.13,.62),(.13,.62),(.3,-.1),(.12,-.24),(-.12,-.24),(-.3,-.1)],-.27,.3,(0,-1.5,.32),(rad(12),0,0),.022)
 for s in (-1,1):ball('Nozdrze','Dark',h,(s*.12,-1.72,.12),(.075,.07,.06),0,7)
 ball('Wargi','Hide',h,(0,-1.22,-.5),(.72,.36,.52),.024,16);ball('Gardło','Dark',h,(0,-1.42,-.5),(.58,.24,.4),.012,15)
 for z,d,m in ((-.17,-1,5),(-.84,1,4)):
  for i in range(m):x=(i-(m-1)/2)*.2;lat('Ząb','Cream',h,(x,-1.6+abs(x)*.22,z+abs(x)*.12*d),[(0,.085),(d*.17,.06)] if d>0 else [(-.17,.06),(0,.085)],6,.012,smooth=False)
 # Obręcz z barwą drużyny i rogi, które rosną z poziomem
 lat('Opaska','Team',h,(0,0,1.28),[(-.17,1.44,1.45),(-.12,1.5,1.51),(.1,1.42,1.43),(.14,1.34,1.36)],20,.022,smooth=False);ball('Klejnot','Lava',h,(0,-1.5,1.28),(.16,.1,.2),.014,8)
 for s in (-1,1):
  if n==1:break   # na początku to zwykła ludzka głowa
  e=.35+.32*n;q=[V((s*1.0,-.1,1.45)),V((s*(1.0+.42*e),-.12,1.45+.32*e)),V((s*(1.0+.58*e),-.2,1.45+.82*e)),V((s*(1.0+.36*e),-.32,1.45+1.3*e))];w=[.26,.22,.14,.012]
  for i in range(3):rod('Róg','Horn',h,q[i],q[i+1],w[i]*(.75+.1*n),.022,9,w[i+1]*(.75+.1*n))
  if n>1:lat('Obrączka','Gold',h,q[0],[(.16,.235*(.75+.1*n)),(.28,.225*(.75+.1*n))],9,.013,(q[1]-q[0]).to_track_quat('Z','Y').to_euler(),False)
 # Pęknięcia skóry rozświetlają się na wyższych poziomach
 if n>=3:
  for s in (-1,1):
   for x,z,l in ((.95,.2,.5),(.5,1.02,.34)):prism('Pęknięcie','Lava',h,[(0,0),(.07,-l*.4),(.02,-l),(-.05,-l*.45)],-.05,.03,(s*x,-1.36+.1*(x>.9),z),(0,s*.3,0),0)
 # Ogień: najpierw usta, potem oczy, na końcu wszystko naraz
 def up(p):return h.matrix_local@V(p)
 b.context.view_layer.update()
 if n>=2:
  ball('Żar ust','Lava',h,(0,-1.52,-.52),(.5,.2,.32),0,13);m=up((0,-1.6,-.42));flame(R,m,.5+.07*n,.8+.22*n)
  for s in (-1,1):flame(R,m+V((s*.33,.02,-.05)),.3+.03*n,.8+.16*n,lean=s*.22)
 if n>=3:
  for s in (-1,1):ball('Żar oka','Lava',h,(s*.6,-1.49,.72),(.3,.13,.19),0,11,(0,s*.14,0));flame(R,up((s*.6,-1.56,.8)),.32+.05*(n-3),1.0+.5*(n-3),lean=s*.14)
 else:
  for s in (-1,1):ball('Blask','Hide',h,(s*.6,-1.5,.7),(.1,.08,.07),0,6)
 for s in (-1,1):
  if n>=2:banner(R,s*2.05,-1.25,0,1.35+.12*n,.62)
  if n>=3:
   rod('Słup','TaintB',R,(s*1.45,-1.75,0),(s*1.45,-1.75,.75),.17,.018,7,.12);flame(R,(s*1.45,-1.75,.9),.24)
  if n==4:
   for i in range(3):a=.25+i*.62;spike(R,(s*cos(a)*2.3,sin(a)*2.0,0),1.5-.2*i,.24,(-sin(a)*.3,s*cos(a)*-.35,0),'Horn',.02,7)
 for i,(x,y) in enumerate([(-.1,-1.95),(.14,-2.2)]):box('Bruk','Slab',R,(x,y,.05),(.46,.2,.07),(0,0,.12*i-.1),.01,.02)
 done(R,R.name)
if 'zamki' in PART:
 for n in (1,2,3,4):castle(n)

# ── Koszary: ręka ─────────────────────────────────────────────────────────
def chain(o,p,az,bend,lens,w,k='Flesh',claw=.0,side=0):
 # Palec: stawy odginane po kolei. az to wychylenie na bok, bend to zgięcie do przodu w każdym stawie.
 q=V(p);f=side
 for i,l in enumerate(lens):
  f+=bend[i];d=V((sin(az)*cos(f)+.0,-sin(f),cos(az)*cos(f)));e=q+d*l
  rod('Palec',k,o,q,e,w*(1-.13*i),.02,8,w*(1-.13*(i+1)));ball('Staw',k,o,e,w*(1-.13*(i+1))*1.12,.016,8);q=e;az*=.96
 if claw:rod('Pazur','Claw',o,q-d*.02,q+(d+V((0,-.35,-.1))).normalized()*claw,w*.66,.014,6,.008)
def barracks(n):
 R=new('Koszary-Demony-'+NUM[n-1]);ground(R,1.95+.1*n,1.4+.05*n,seed=n*2);rocks(R,1.15,9,10+n,.6);t=n-1
 for i,a in enumerate((-2.5,-.65,.5,2.6)):
  if i<n:crack(R,[(cos(a)*.8,sin(a)*.6),(cos(a+.12)*1.3,sin(a+.12)*.95),(cos(a)*1.8,sin(a)*1.25)],.05)
 # Przedramię: na wyższych poziomach skręca się i wygina.
 bx=[(0,0),(.0,.05),(-.22,.08),(-.34,.06)][t];lean=[0,.05,.16,.26][t]
 K='Flesh' if n<4 else 'Hide';P=[V((0,.15,0)),V((bx[0]*.6-.02*t,.15+bx[1],.55)),V((bx[0],.15+bx[1],1.05))]
 rod('Przedramię',K,R,P[0],P[1],.46,.026,11,.37);rod('Przedramię',K,R,P[1],P[2],.38,.024,11,.3)
 if t:ball('Łokieć',K,R,P[1],.39,.02,11)
 for i in range(t):   # ścięgna owijające rękę
  for j in range(5):
   a=j*1.15+i*2.1;a2=a+1.15;u=V((cos(a)*.41,.17+sin(a)*.41,.12+j*.19));v=V((cos(a2)*.37,.17+sin(a2)*.37,.31+j*.19));s=V((bx[0]*j/6,0,0));rod('Ścięgno','Hide' if n<4 else 'Lava',R,u+s,v+V((bx[0]*(j+1)/6,0,0)),.065,.012,6,.055)
 g=root('Dłoń',P[2],R);g.rotation_euler=(rad(-14),lean,[0,.08,.2,-.12][t])
 lat('Bransoleta','Team',g,(0,0,-.1),[(-.13,.38),(-.09,.42),(.09,.4),(.13,.34)],12,.02,smooth=False);lat('Obręcz','Gold',g,(0,0,-.1),[(-.035,.43),(.035,.43)],12,.012,smooth=False)
 prism('Śródręcze',K,g,[(-.32,0),(.32,0),(.5,.32),(.48,.78),(.2,.88),(-.2,.88),(-.48,.78),(-.5,.32)],-.17,.17,(0,0,0),line=.026)
 ball('Kłąb',K,g,(-.3,-.16,.3),(.2,.13,.27),.014,9);ball('Kłąb',K,g,(.3,-.15,.34),(.17,.1,.25),.014,9)
 if n==1:prism('Linia','Hide',g,[(-.26,.02),(.24,.1),(.24,.14),(-.26,.06)],-.2,-.1,(0,0,.5),line=0)
 else:
  # Oko w dłoni otwiera się z poziomem
  e=.1+.055*t;ball('Powieka','Hide',g,(0,-.17,.52),(.3,.07,e*1.35),.013,12);ball('Oko','Lava',g,(0,-.215,.52),(.22,.05,e),0,11);ball('Źrenica','Dark',g,(0,-.255,.52),(.045,.03,e*.85),0,7)
 A=[(-.42,-.25),(-.15,-.08),(.14,.07),(.4,.24)];LN=[(.33,.27,.2),(.4,.31,.23),(.38,.3,.22),(.3,.24,.18)]
 bend=[[(.04,.05,.05)]*4,[(.02,.28,.35),(-.06,.3,.42),(.05,.22,.34),(.1,.34,.4)],[(-.2,.75,.6),(.2,-.3,.95),(-.15,.62,.75),(.35,.5,.35)],[(-.45,1.05,.75),(.1,-.65,1.5),(-.35,.95,.95),(.25,-.55,1.55)]][t]
 for i,(x,a) in enumerate(A):
  az=a*(1+.32*t)+[0,.05,-.12,.2][t]*(-1)**i;ln=[l*(1+.1*t+(.16 if (i+t)%3==0 and t>1 else 0)) for l in LN[i]];chain(g,(x,0,.8 if abs(x)<.3 else .72),az,bend[i],ln,.125-.006*t,K,.16+.09*t if t else .1)
 chain(g,(-.46,-.03,.3),-1.0-.1*t,[(.1,.1),(.2,.35),(-.3,.95),(-.5,1.4)][t],(.36,.28),.135,K,.14+.08*t)
 if n==4:   # drugi kciuk i kolce na grzbiecie dłoni
  chain(g,(.48,-.02,.34),1.15,(-.3,1.2),(.36,.3),.12,K,.38)
  for z in (.25,.6):spike(g,(.0,.14,z),.45,.1,(rad(-70),0,0))
 for s in (-1,1):
  if n>=2:banner(R,s*1.35,-.55,0,1.0+.1*n,.5,.28)
  if n>=3:spike(R,(s*.95,.62,0),1.0+.2*t,.2,(-.2,s*-.25,0),line=.02);flame(R,(s*.85,-.85,.3),.2);rod('Misa','Char',R,(s*.85,-.85,0),(s*.85,-.85,.22),.1,.014,7,.16)
 done(R,R.name)
if 'koszary' in PART:
 for n in (1,2,3,4):barracks(n)

if 'reszta' in PART:
 # Portal: dwa ogromne rogi, między nimi wir
 R=new('Portal-Demony');ground(R,1.35,1.15)
 for i in range(3):lat('Stopień',['TaintB','Taint','TaintB'][i],R,(0,0,i*.1),[(0,1.12-.17*i,.86-.13*i),(.1,1.08-.17*i,.82-.13*i)],10,.018,smooth=False)
 for s in (-1,1):
  q=[V((s*.72,0,.25)),V((s*1.02,0,1.0)),V((s*.92,0,1.8)),V((s*.45,0,2.4)),V((s*.02,-.02,2.62))];w=[.27,.25,.2,.13,.03]
  for i in range(4):rod('Róg','Horn',R,q[i],q[i+1],w[i],.022,9,w[i+1])
  for i in (1,2):lat('Obręcz','Team',R,q[i],[(-.12,w[i]*1.22),(.12,w[i]*1.16)],9,.016,(q[i+1]-q[i-1]).to_track_quat('Z','Y').to_euler(),False);spike(R,q[i]+V((s*.18,0,.02)),.34,.09,(0,s*1.15,0),'Claw',.013)
  rod('Słup','Char',R,(s*1.0,-.62,.0),(s*1.0,-.62,.5),.09,.014,7,.07);flame(R,(s*1.0,-.62,.64),.2)
 for k,a,y in (('Arcane',1,.04),('Petal',.0,0)):
  if a:lat('Wir',k,R,(0,.05,1.32),[(-.05,.86,1.06),(.05,.86,1.06)],20,.014,(rad(90),0,0),False)
 for j in range(3):   # ramiona wiru
  P=[]
  for i in range(9):u=i/8;a=j*2*pi/3+u*3.6;P.append((cos(a)*(.12+.68*u),sin(a)*(.12+.86*u)))
  for (x,z),(x2,z2) in zip(P,P[1:]):rod('Ramię wiru','Lava' if j==0 else 'Light',R,(x,-.02,1.32+z),(x2,-.02,1.32+z2),.045,0,5,.05)
 ball('Źródło','Light',R,(0,-.03,1.32),(.16,.05,.2),0,10);ball('Oko','Lava',R,(0,-.12,2.58),(.17,.14,.2),.015,9);ball('Źrenica','Dark',R,(0,-.25,2.58),(.04,.03,.14),0,6)
 for x in (-.42,.42):spike(R,(x,-.62,.1),.34,.09,(rad(18),0,0),'Horn')
 done(R,R.name)
 # Chata: czaszka olbrzyma
 R=new('Chata-Demony');ground(R,1.2,1.05);h=root('Czaszka',(0,.05,.62),R);h.rotation_euler.x=rad(-18)
 ball('Czaszka','Cream',h,(0,.05,.2),(.92,.88,.74),.026,16);prism('Szczęka','Cream',h,[(-.52,.3),(.52,.3),(.44,-.42),(-.44,-.42)],-.9,-.2,(0,0,-.1),line=.024)
 for s in (-1,1):ball('Oczodół','Dark',h,(s*.37,-.72,.2),(.25,.2,.23),.012,10);ball('Żar','Lava',h,(s*.37,-.88,.18),(.09,.06,.08),0,7);rod('Kieł','Horn',h,(s*.62,-.6,-.2),(s*.8,-.95,-.55),.09,.015,7,.01)
 prism('Nos','Dark',h,[(-.1,0),(.1,0),(0,.2)],-.95,-.8,(0,0,-.08),line=0);prism('Wejście','Dark',h,arch(.4,.22,6),-.96,-.88,(0,0,-.52),line=.012)
 for i in range(4):box('Ząb','Cream',h,((i-1.5)*.24,-.92,-.18),(.18,.1,.17),line=.012)
 banner(h,.35,.2,.85,.6,.5,.28);rocks(R,1.05,7,8,.7);done(R,R.name)
 # Pocisk
 R=new('Pocisk-Ogien');ball('Żar','Light',R,(0,-.03,.02),.12,0,8);ball('Ogień','Lava',R,(0,.03,0),(.17,.2,.17),.024,9)
 for x,y,z,s in ((.05,.3,.04,.11),(-.06,.46,-.02,.08),(.02,.6,.03,.05)):ball('Ślad','Lava',R,(x,y,z),s,.016,7)
 done(R,R.name)
 def ruin(name,w,seed,hand):
  R=new(name);q=random.Random(seed);lat('Pogorzelisko','Taint',R,(0,0,0),[(0,w*.6,w*.52),(.03,w*.58,w*.5)],26,0,wob=lambda i,j:1+.07*sin(i*pi*3/13)+.05*sin(i*pi*7/13))
  for a in (-2.4,-.6,.7,2.5):crack(R,[(cos(a)*w*.12,sin(a)*w*.1),(cos(a+.2)*w*.3,sin(a+.2)*w*.26),(cos(a)*w*.5,sin(a)*w*.42)],.05)
  if hand:
   rod('Kikut','Flesh',R,(-.15,.1,0),(-.22,.1,.62),.42,.024,11,.32);ball('Kość','Cream',R,(-.22,.08,.66),(.17,.17,.14),.014,8)
   g=root('Dłoń',(.75,-.35,.18),R);g.rotation_euler=(rad(-82),0,.5);prism('Śródręcze','Flesh',g,[(-.3,0),(.3,0),(.46,.4),(.4,.75),(-.4,.75),(-.46,.4)],-.15,.15,line=.022)
   for i,x in enumerate((-.33,-.11,.12,.33)):chain(g,(x,0,.7),(x)*.7,(.5,.7,.6),(.26,.2,.15),.11,'Flesh',.1)
  else:
   lat('Skorupa','Flesh',R,(-.3,.45,0),[(0,1.3,1.2),(.45,1.35,1.25),(.8,1.15,1.05)],16,.026,smooth=False,wob=lambda i,j:1-.16*(j==2)*(i%3==0));lat('Wnętrze','Dark',R,(-.3,.45,.7),[(0,.95,.85),(.12,.9,.8)],14,0)
   ball('Oczodół','Dark',R,(.1,-.82,.42),(.34,.16,.25),.014,11);prism('Zęby','Cream',R,[(-.5,0),(.5,0),(.42,.16),(-.42,.16)],-.12,.12,(1.1,-1.35,.06),(rad(-60),0,.4),.016)
   rod('Róg','Horn',R,(1.0,.2,.15),(1.9,-.3,.2),.24,.022,9,.14);rod('Róg','Horn',R,(1.9,-.3,.2),(2.25,-.9,.35),.14,.018,9,.01)
  for i in range(11):a=q.uniform(0,2*pi);u=q.uniform(.6,1);s=q.uniform(.14,.3);stone('Gruz',['Flesh','TaintB','Flesh'][i%3],R,(cos(a)*u*w*.48,sin(a)*u*w*.4,.05),(s,s*.8,s*.7),q,.018,q.random()*3)
  flame(R,(-.3 if not hand else .3,.3,.75 if not hand else .15),.34 if not hand else .24);done(R,name)
 ruin('Ruiny-Zamek-Demony',5.2,5,False);ruin('Ruiny-Koszary-Demony',3.3,6,True)

# ── Spaczona ziemia: płaska plama z żyłami lawy ───────────────────────────
def land(name,r,seed,veins,spikes):
 R=new(name);q=random.Random(seed);N=64;ph=[q.uniform(0,6) for _ in range(4)]
 w=lambda a:1+.035*sin(3*a+ph[0])+.03*sin(7*a+ph[1])+.02*sin(13*a+ph[2])
 def blot(k,rr,z,cx=0,cy=0,m=N,sh=0):
  P=[(cx+cos(2*pi*i/m)*rr*w(2*pi*i/m+sh),cy+sin(2*pi*i/m)*rr*w(2*pi*i/m+sh),z) for i in range(m)];mk('Plama',mesh('Plama',P+[(cx,cy,z)],[(i,(i+1)%m,m) for i in range(m)],False),k,R,line=0)
 blot('TaintB',r*.97,.006);blot('Taint',r*.9,.009)
 for i in range(veins*2):a=q.uniform(0,2*pi);u=q.uniform(.25,.8)*r;blot('TaintB',q.uniform(.05,.1)*r,.012,cos(a)*u,sin(a)*u,14,i)
 for i in range(veins):
  a=2*pi*(i+q.uniform(-.2,.2))/veins;P=[];u=r*q.uniform(.3,.42)
  while u<r*.86:P.append((cos(a)*u,sin(a)*u));u+=r*.09;a+=q.uniform(-.14,.14)
  crack(R,P,.075,.015);x,y=P[len(P)//2];c=a+q.choice((-1,1))*.9;crack(R,[(x,y),(x+cos(c)*r*.08,y+sin(c)*r*.08),(x+cos(c+.3)*r*.15,y+sin(c+.3)*r*.15)],.05,.015)
 for i in range(spikes):
  a=2*pi*(i+q.uniform(-.3,.3))/spikes;u=r*q.uniform(.9,.96)
  for k in range(2):l=q.uniform(.28,.6);spike(R,(cos(a+k*.05)*u,sin(a+k*.05)*u,0),l,l*.24,(-sin(a)*.4,cos(a)*.4,0),'Horn' if k else 'TaintB',.014,5)
 done(R,name)
if 'ziemia' in PART:land('Ziemia-Demony',9.5,3,17,22);land('Plama-Demony',5,8,10,11)

# ── Znak z ognia nad zamkiem. Osobny model: żeby zmienić znak, wystarczy podmienić tę część. ──
if 'znak' in PART:
 # Rogata korona z okiem, zwrócona do kamery gry.
 R=new('Znak-Demony')
 def ribbon(P,w,k='Lava',y=0):
  for i,(a,d) in enumerate(zip(P,P[1:])):rod('Ogień',k,R,(a[0],y,a[1]),(d[0],y,d[1]),w[i],.024 if k=='Lava' else 0,7,w[i+1])
 for s in (-1,1):
  C=[(s*.15,-.62),(s*.75,-.5),(s*1.15,-.05),(s*1.35,.6),(s*1.15,1.35)];ribbon(C,[.14,.16,.17,.13,.01]);ribbon(C[:4],[.05,.07,.07,.02],'Light',-.12)
  for x,z,h in ((.42,-.5,.62),(.82,-.3,.72)):spike(R,(s*x,0,z+.32),h,.12,(0,s*.12,0),'Lava',.022)
 spike(R,(0,0,.38),.95,.15,k='Lava',line=.022)
 lat('Oko','Lava',R,(0,0,0),[(-.07,.62,.36),(.07,.62,.36)],18,.026,(rad(90),0,0),False);lat('Białko','Light',R,(0,-.09,0),[(-.02,.48,.25),(.02,.48,.25)],16,0,(rad(90),0,0),False);ball('Źrenica','Dark',R,(0,-.13,0),(.11,.04,.23),0,9)
 for s in (-1,1):spike(R,(s*.6,0,0),.4,.09,(0,s*rad(90),0),'Lava',.018)
 done(R,R.name)
