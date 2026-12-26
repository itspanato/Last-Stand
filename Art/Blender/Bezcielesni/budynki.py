# Budynki Bezcielesnych:  blender -b -P Art/Blender/Bezcielesni/budynki.py -- [początki nazw]
# Zamek to tesserakt nad popękaną płytą. Zewnętrzna klatka (Tesserakt) jest osobnym modelem i obraca się w grze.
# Koszary to urny: mniejsze niemożliwe bryły, w których krążą dusze. Po ich upadku zostaje wyrwa.
import sys,os
sys.path.insert(0,os.path.join(os.path.dirname(os.path.abspath(__file__)),'..'))
from wspolne import *
home(__file__)
K='Bezcielesni'
def gaze(o,p,s,look=(0,-1,.6),line=.01):
 d=V(look).normalized();ball('Oko','Gaze',o,p,s,line,10);g=root('Źrenica-pusta',V(p)+d*s*.82,o);g.rotation_euler=d.to_track_quat('-Y','Z').to_euler();ball('Źrenica','Dark',g,(0,0,0),(s*.2,s*.26,s*.6),0,7)
def slab(o,x,y,s,h,rot,z=0,k='VoidB'):
 g=root('Płyta-pusta',(x,y,z),o);g.rotation_euler.z=rot;lat('Płyta',k,g,(0,0,0),[(0,s*.8),(h*.6,s),(h,s*.94)],5,.022,smooth=False)
def cracks(o,R,n,seed=0):
 q=random.Random(seed)
 for i in range(n):
  a=2*pi*(i+q.random()*.6)/n;P=[];r=R*.35
  L_=[];Q=[]
  for j in range(5):t=j/4;rr=R*(.3+.68*t);aa=a+(.16*(-1)**j)*t;w=.07*(1-t)+.012;L_.append((cos(aa)*rr-sin(aa)*w,sin(aa)*rr*.92+cos(aa)*w,.055));Q.append((cos(aa)*rr+sin(aa)*w,sin(aa)*rr*.92-cos(aa)*w,.055))
  mk('Pęknięcie',mesh('Pęknięcie',L_+Q,[(j,j+1,j+6,j+5) for j in range(4)],False),'Rift',o,line=0)
def cage(o,s,w,k,line=.016,knob=None,inner=0,ki=None):
 C=[V((x,y,z))*s for x in (-1,1) for y in (-1,1) for z in (-1,1)]
 for i in range(8):
  for j in range(i+1,8):
   if (C[i]-C[j]).length<2.01*s:rod('Krawędź',k,o,C[i],C[j],w,line,6)
  if knob:ball('Węzeł',knob,o,C[i],w*1.9,line,8)
  if inner:rod('Przekątna',ki or k,o,C[i],C[i]*inner,w*.55,line*.7,5)
def spirits(o,p,R,n,s=.09,seed=0):
 for i in range(n):a=i*2.4+seed;z=(i+.5)/n*2-1;r=R*(1-z*z)**.5;q=V(p)+V((cos(a)*r,sin(a)*r,z*R));ball('Dusza','Soul',o,q,(s,s,s*1.25),.009,8)
def tentacle(o,x,y,h,w=.14,lean=.4,k='Tentacle',cups=True):
 q=V((x,y,0));d=q.normalized();P=[q,q+d*lean*.5+V((0,0,h*.45)),q+d*lean*.2+V((0,0,h*.85)),q-d*lean*.5+V((0,0,h)),q-d*lean*.8+V((0,0,h*.86))];path(o,P,k,w,.016,.016,8)
 if cups:
  for i in range(3):m=P[i].lerp(P[i+1],.5);ball('Przyssawka','Rift',o,m-d*w*.7,(w*.34,w*.34,w*.34),0,6)
def castle(n):
 def f(R):
  ground(R,2.85,2.6,'Void',n);cracks(R,2.55,6+2*n,n);q=random.Random(n)
  lat('Płyta','VoidB',R,(0,.1,0),[(.03,1.75,1.65),(.3,1.65,1.55),(.38,1.45,1.35)],8,.026,(0,0,pi/8),False);lat('Pas','Team',R,(0,.1,.36),[(0,1.38,1.3),(.18,1.32,1.24)],8,.02,(0,0,pi/8),False);lat('Płyta','Void',R,(0,.1,.5),[(0,1.12),(.24,1.02)],8,.02,(0,0,pi/8),False);lat('Studnia','Rift',R,(0,.1,.73),[(0,.72),(.03,.7)],16,0)
  for i in range(3):box('Stopień','VoidB',R,(0,-1.55-.2*i,.26-.09*i),(.95+.12*i,.24,.12),line=.013,bev=.02)
  # Jądro wisi w środku klatki, którą dorysowuje gra
  g=root('Jądro',(0,.1,2.35),R);g.rotation_euler=(.5,.4,.3);cage(g,.42,.055,'Team',.014,'Soul');ball('Serce','Rift',R,(0,.1,2.35),.26,.014,11);gaze(R,(0,-.12,2.42),.13,(0,-1,.7))
  lat('Słup','Rift',R,(0,.1,.75),[(0,.2),(.55,.06),(1.2,.02)],7,.0)
  for i in range(4+n):
   a=2*pi*(i+.5)/(4+n)+.25;x,y=cos(a),sin(a)
   if y<-.8:continue
   tentacle(R,x*1.95,.1+y*1.75,.95+.22*n+.3*(i%2),.13+.012*n,.45,'Tentacle' if i%2 else 'VoidB')
  for i in range(3+n):a=2*pi*i/(3+n)+.9;h=.45+.12*n;crystal(R,(cos(a)*2.3,.1+sin(a)*2.05,0),h,.17,'VoidB',(sin(a)*-.3,cos(a)*.3,0),.016)
  if n>=2:
   for s in (-1,1):ribbon(R,s*.75,-1.36,.98,.34,.55,mark='Rift',rot=s*.12)
   for x,y,s in ((-1.25,-1.15,.17),(1.3,-1.1,.15)):gaze(R,(x,y,.4),s,(x*.3,-1,.8))
  if n>=3:
   for s in (-1,1):
    for z in range(3):slab(R,s*(1.75-.12*z),.75,.34-.05*z,.42,.4*z,.9*z*.6+.35+.35*z);
    gaze(R,(s*1.5,.6,2.55),.2,(s*.2,-1,.6));spirits(R,(s*1.55,.75,1.7),.55,4,.07,s)
  if n==4:
   for i in range(6):a=2*pi*i/6+.2;g=root('Odłam',(cos(a)*1.75,.15+sin(a)*1.4,3.3+.25*(i%2)),R);g.rotation_euler=(a,.6*i,.3);cage(g,.15,.03,'Rift',.01)
   prism('Pęknięcie nieba','Rift',R,[(0,-.9),(.16,-.3),(.05,.0),(.24,.5),(0,1.0),(-.1,.45),(-.26,.1),(-.05,-.25)],.95,1.0,(0,.2,3.1),line=.016)
 model('Zamek-%s-%s'%(K,NUM[n-1]),f)
model('Tesserakt',lambda R:(cage(R,.86,.075,'VoidB',.018,'Rift',.52,'Soul'),))
def barracks(n):
 def f(R):
  ground(R,1.9+.08*n,1.42+.05*n,'Void',n*2);cracks(R,1.6,5+n,n+9);lat('Cokół','VoidB',R,(0,.1,0),[(.02,1.0+.05*n),(.24,.95+.05*n),(.3,.8)],6,.024,smooth=False);lat('Pas','Team',R,(0,.1,.27),[(0,.8),(.16,.75)],6,.018,smooth=False)
  # Urna: dwie przenikające się piramidy z prętów, środek pusty
  z=1.12+.06*n;s=.62+.05*n;c=V((0,.1,z));T=[c+V((cos(a)*s,sin(a)*s,0)) for a in (pi/4,3*pi/4,5*pi/4,7*pi/4)];up=c+V((0,0,s*1.15));dn=c-V((0,0,s*.95))
  for i in range(4):
   rod('Pręt','VoidB',R,T[i],T[(i+1)%4],.05,.014,6);rod('Pręt','Team',R,T[i],up,.055,.014,6);rod('Pręt','VoidB',R,T[i],dn,.05,.014,6);ball('Węzeł','Rift',R,T[i],.09,.012,8)
  ball('Węzeł','Rift',R,up,.1,.012,8);ball('Ciemność','Void',R,c,s*.44,.014,11);spirits(R,c,s*.55,2+2*n,.075,n)
  for i in range(1+n):a=pi*(i+.5)/(1+n);tentacle(R,cos(a)*1.25,.2+sin(a)*.85,.55+.14*n,.09,.3,'Tentacle' if i%2 else 'VoidB',False)
  if n>=2:gaze(R,(0,-.72,.32),.14,(0,-1,.8));[crystal(R,(q*1.45,-.45,0),.55,.13,'VoidB',(0,q*.25,0)) for q in (-1,1)]
  if n>=3:
   for q in (-1,1):g=root('Bryła',(q*1.25,-.15,1.25),R);g.rotation_euler=(.6,.5,q*.4);cage(g,.17,.035,'Rift',.01);ball('Dusza','Soul',g,(0,0,0),.08,.008,7)
  if n==4:
   ring(R,c,s*1.32,.045,'Rift',.012,18,(rad(62),rad(20),0));ring(R,c,s*1.45,.04,'Soul',.01,18,(rad(100),rad(-28),0))
 model('Koszary-%s-%s'%(K,NUM[n-1]),f)
for n in (1,2,3,4):castle(n);barracks(n)
# W miejscu wieży jest wielki krąg przywołania. Z jego szczeliny wyrasta w grze Prastary, a strzelają oczy na słupach z tyłu.
def tower(R):
 cracks(R,2.75,11,4)
 for r,h,z,k in ((2.35,.16,0,'VoidB'),(2.0,.14,.16,'Void')):lat('Stopień',k,R,(0,0,z),[(0,r,r*.92),(h,r*.96,r*.88)],10,.024,smooth=False)
 lat('Krąg','Team',R,(0,0,.3),[(0,1.72,1.58),(.045,1.68,1.54)],20,.016,smooth=False)
 lat('Płyta','VoidB',R,(0,0,.345),[(0,1.44,1.32),(.03,1.42,1.3)],20,.012,smooth=False)
 lat('Otchłań','Rift',R,(0,0,.375),[(0,1.22,1.1),(.03,1.18,1.06)],13,0,smooth=False,wob=lambda i,j:1+.13*(-1)**i)
 lat('Dno','Dark',R,(0,0,.405),[(0,.92,.82),(.02,.88,.78)],13,0,smooth=False,wob=lambda i,j:1+.13*(-1)**i)
 # Pochylone głazy: wysokie z tyłu, niskie po bokach, przód pusty, żeby było widać, kto wychodzi.
 for q in (-1,1):
  for a,h,w in ((1.18,2.7,.34),(.62,1.9,.29),(.08,1.15,.25),(-.42,.62,.2)):
   x=q*cos(a)*2.02;y=sin(a)*1.86;g=root('Głaz',(x,y,.12),R);g.rotation_euler=(-.17*sin(a),-q*.17*cos(a),q*.4)
   lat('Głaz','VoidB' if h>1.5 else 'Void',g,(0,0,0),[(0,w),(h*.72,w*.78),(h,w*.2)],5,.022,smooth=False)
   lat('Pas','Team',g,(0,0,h*.42),[(0,w*.98),(.12,w*.95)],5,.014,smooth=False)
   if h>1.5:prism('Runa','Rift',g,[(0,-.24),(.07,0),(0,.24),(-.07,0)],-.02,.03,(0,-w*.86,h*.24),(rad(4),0,0),.01)
 for q in (-1,1):
  gaze(R,(q*.62,1.5,3.06),.27,(q*.2,-1,.4),.016)
  path(R,[(q*.72,1.66,1.9),(q*.86,1.7,2.5),(q*.62,1.6,2.9)],'Tentacle',.1,.03,.014,7)
  tentacle(R,q*2.3,-.35,.75,.1,.3,'Tentacle',False);tentacle(R,q*1.5,-1.75,.42,.08,.25,'VoidB',False)
model('Wieza-'+K,tower)
def hut(R):
 ground(R,1.2,1.05,'Void');cracks(R,1.0,5,6);lat('Obelisk','VoidB',R,(-.1,.15,0),[(0,.52),(.9,.4),(1.25,.05)],4,.024,(0,0,pi/4),False);lat('Pas','Team',R,(-.1,.15,.55),[(0,.49),(.2,.46)],4,.016,(0,0,pi/4),False);gaze(R,(-.1,-.24,.86),.14);tentacle(R,.75,.2,.8,.09,.25,cups=False);tentacle(R,-.85,.1,.6,.08,.2,'VoidB',False);crystal(R,(.6,-.5,0),.4,.1,'Rift',(0,.3,0))
model('Chata-'+K,hut)
def rift(R,s):
 lat('Wyrwa','Void',R,(0,0,0),[(0,2.7*s,2.3*s),(.03,2.6*s,2.2*s)],26,0,wob=lambda i,j:1+.09*sin(i*pi*3/13)+.06*sin(i*pi*7/13));cracks(R,2.5*s,9,2);lat('Otchłań','Rift',R,(0,.05,.035),[(0,1.15*s,.85*s),(.03,1.1*s,.8*s)],13,0,smooth=False,wob=lambda i,j:1+.14*(-1)**i);lat('Dno','Dark',R,(0,.05,.07),[(0,.85*s,.6*s),(.02,.8*s,.55*s)],13,0,smooth=False,wob=lambda i,j:1+.14*(-1)**i)
def ruin(R):
 rift(R,1)
 for i in range(7):a=2*pi*i/7+.4;slab(R,cos(a)*1.55,.05+sin(a)*1.25,.3+.06*(i%3),.3+.2*(i%2),i*.7,k='VoidB' if i%2 else 'Void')
 g=root('Klatka',(.9,-.75,.45),R);g.rotation_euler=(.7,.4,.5)
 for a,d in (((-.4,-.4,-.4),(.4,-.4,-.4)),((.4,-.4,-.4),(.4,.4,-.4)),((.4,-.4,-.4),(.4,-.4,.4)),((-.4,-.4,-.4),(-.4,-.4,.1))):rod('Krawędź','VoidB',g,a,d,.06,.016,6)
 tentacle(R,-1.1,.6,.7,.13,.3)
model('Ruiny-Zamek-'+K,ruin)
def ruin2(R):
 rift(R,.62)
 for i in range(5):a=2*pi*i/5+.7;tentacle(R,cos(a)*.75,.05+sin(a)*.55,.55+.2*(i%2),.09,.35,'Tentacle' if i%2 else 'VoidB',False)
 for i in range(5):a=2*pi*i/5+.1;crystal(R,(cos(a)*1.3,sin(a)*1.0,0),.35,.12,'VoidB',(sin(a)*-.5,cos(a)*.5,0))
model('Ruiny-Koszary-'+K,ruin2)
def whisper(R):
 ball('Szept','Soul',R,(0,0,0),(.13,.17,.13),.015,9);ball('Oko','Rift',R,(0,-.13,.02),(.05,.04,.07),0,7)
 for x,y,z,s in ((.05,.26,.03,.08),(-.05,.42,-.02,.055),(.03,.55,.03,.035)):ball('Ślad','Rift',R,(x,y,z),s,.01,7)
model('Pocisk-Szept',whisper)
