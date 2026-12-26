# Budynki Roju:  blender -b -P Art/Blender/Roj/budynki.py -- [początki nazw]
# Nic tu nie jest zbudowane, wszystko wyrosło: kopiec z żebrami, paszcza zamiast bramy, bursztynowe worki i kolce.
import sys,os
sys.path.insert(0,os.path.join(os.path.dirname(os.path.abspath(__file__)),'..'))
from wspolne import *
home(__file__)
K='Roj'
def sac(o,p,s,line=.015):ball('Worek','Amber',o,p,s,line,10)
def horn(o,x,y,z,h,w,out=.35,k='Chitin',tip='Fang'):
 q=V((x,y,0)).normalized() if abs(x)+abs(y)>.01 else V((0,0,0));a=V((x,y,z));m=a+q*out*h*.5+V((0,0,h*.5));e=a+q*out*h*.3+V((0,0,h))
 path(o,[a,m,a.lerp(e,.85)+q*.04],k,w,w*.5,.018,8);rod('Szpic',tip,o,a.lerp(e,.85)+q*.04,e-q*.1,w*.5,.016,7,.008)
def mawgate(o,y,z,s,rot=78,k='Meat'):
 g=root('Paszcza-pusta',(0,y,z),o);g.rotation_euler.x=rad(rot);lat('Wargi',k,g,(0,0,0),[(-.1,s*1.2),(.08,s*1.22),(.16,s*.95)],14,.02);lat('Gardło','Dark',g,(0,0,.13),[(0,s*.93),(.05,s*.9)],14,0,smooth=False);ball('Żar','Amber',g,(0,-s*.25,.185),(s*.45,s*.32,.03),0,10)
 for i in range(11):a=2*pi*i/11+.1;lat('Ząb','Fang',g,(cos(a)*s*.94,sin(a)*s*.94,.15),[(0,s*.13),(s*.42,.006)],5,.01,(sin(a)*1.0,-cos(a)*1.0,0),False)
def ribs(o,n,R,z0,z1,k='Chitin',w=.1,skip=()):
 for i in range(n):
  a=2*pi*(i+.5)/n-pi/2
  if i in skip:continue
  path(o,[(cos(a)*R,sin(a)*R*.92,.02),(cos(a)*R*1.0,sin(a)*R*.92,z0*.6),(cos(a)*R*.72,sin(a)*R*.66,z1*.78),(cos(a)*R*.38,sin(a)*R*.34,z1)],k,w,w*.45,.016,7)
def eggs(o,pts):
 for x,y,s in pts:lat('Jajo','Meat',o,(x,y,0),[(0,.14*s),(.12*s,.22*s),(.32*s,.18*s),(.42*s,.08*s)],9,.014);ball('Zarodek','Amber',o,(x,y-.1*s,.24*s),(.12*s,.13*s,.13*s),0,7)
def castle(n):
 def f(R):
  ground(R,2.85,2.6,'Slime',n);q=random.Random(n)
  lat('Kopiec','ChitinB',R,(0,.15,0),[(0,2.1,1.95),(.35,1.95,1.8),(.9,1.62,1.5),(1.35,1.3,1.2),(1.6+.1*n,.95,.9)],18,.03,wob=lambda i,j:1+.05*sin(i*1.9+j));lat('Mięso','Meat',R,(0,.15,1.2),[(0,1.32,1.22),(.3+.1*n,1.05,1.0),(.75+.16*n,.72,.7),(1.1+.24*n,.4,.4),(1.25+.3*n,.14)],15,.026)
  ribs(R,12,2.12,1.0,1.95+.2*n,skip=(0,11,5) if n<3 else (0,11));mawgate(R,-1.62,.78,.62)
  top=2.45+.3*n
  # Płyty drużyny jak dach
  for i,(z,w) in enumerate(((1.55,1.32),(1.98+.06*n,1.02),(2.35+.14*n,.72))[:2+(n>1)]):lat('Pancerz','Team',R,(0,.2,z),[(0,w,w*.92),(.16,w*.86,w*.8),(.3,w*.52,w*.5)],10,.022,smooth=False,wob=lambda i,j:1+.09*(i%2)*(j<1))
  for i in range(3+2*n):a=2*pi*i/(3+2*n)+.5;sac(R,(cos(a)*1.72,.15+sin(a)*1.55,.8+.12*(i%3)),.22+.05*(i%2))
  for i in range(2+n):a=pi*(i+.5)/(2+n);horn(R,cos(a)*1.5,.3+sin(a)*1.2,1.1,1.1+.26*n+.2*(i%2),.16)
  for s in (-1,1):horn(R,s*1.55,-1.2,.2,1.35+.25*n,.17,.2);
  if n>=2:eggs(R,[(-2.05,-1.35,1.1),(-1.75,-1.75,.9),(2.1,-1.3,1.0)])
  if n>=3:
   for s in (-1,1):lat('Komin','ChitinB',R,(s*1.75,.95,0),[(0,.55),(.7,.42),(1.5,.3),(1.75,.38),(1.8,.26)],11,.022);lat('Żar','Amber',R,(s*1.75,.95,1.78),[(0,.25),(.05,.22)],10,0);horn(R,s*1.95,1.2,1.2,.9,.12)
   eggs(R,[(1.72,-1.75,.9),(2.35,-.8,.8)])
  if n==4:
   # Wieniec kos nad kopcem
   for i in range(7):a=pi*(i+.5)/7;path(R,[(cos(a)*.5,.3,top-.3+sin(a)*.2),(cos(a)*1.15,.36,top+sin(a)*.62),(cos(a)*1.25,.2,top+.25+sin(a)*1.05)],'Chitin' if i%2 else 'Team',.12,.02,.017,7)
   sac(R,(0,-.42,top-.25),.34)
  else:horn(R,.0,.2,top-.35,.7+.1*n,.16,0)
 model('Zamek-%s-%s'%(K,NUM[n-1]),f)
def barracks(n):
 def f(R):
  ground(R,1.95+.08*n,1.45+.05*n,'Slime',n*2)
  lat('Kopiec','ChitinB',R,(0,.2,0),[(0,1.25+.08*n,1.0),(.3,1.15+.08*n,.95),(.7,.85+.06*n,.75),(.95+.1*n,.5,.45)],15,.026,wob=lambda i,j:1+.06*sin(i*2.2+j));mawgate(R,-.76,.44,.38)
  lat('Pancerz','Team',R,(0,.28,.72+.06*n),[(0,.95+.05*n,.82),(.16,.78,.68),(.34+.06*n,.3,.28)],10,.02,smooth=False,wob=lambda i,j:1+.1*(i%2)*(j<1))
  for i in range(2+n):a=pi*(i+.5)/(2+n);horn(R,cos(a)*(1.05+.05*n),.3+sin(a)*.7,.3,.7+.2*n,.1)
  for i in range(1+n):s=-1 if i%2 else 1;sac(R,(s*(.98+.06*(i//2)),-.1+.4*(i//2),.52+.1*(i//2)),.2)
  eggs(R,[(-1.35,-.75,.95),(1.3,-.8,1.05),(1.65,-.35,.8),(-1.7,-.3,.85)][:n])
  if n>=3:
   for s in (-1,1):horn(R,s*.62,-.72,.1,1.15,.11,.15)
   sac(R,(0,.2,1.62),.26)
  if n==4:
   for i in range(5):a=pi*(i+.5)/5;path(R,[(cos(a)*.4,.3,1.35),(cos(a)*.85,.32,1.6+sin(a)*.4),(cos(a)*.85,.2,1.8+sin(a)*.7)],'Chitin',.09,.015,.014,7)
 model('Koszary-%s-%s'%(K,NUM[n-1]),f)
for n in (1,2,3,4):castle(n);barracks(n)
def tower(R):
 lat('Trzon','ChitinB',R,(0,0,0),[(0,.62),(.25,.5),(1.0,.32),(1.9,.28),(2.25,.42),(2.4,.36)],12,.024);lat('Kołnierz','Team',R,(0,0,1.75),[(0,.46),(.12,.42),(.36,.24)],10,.018,smooth=False,wob=lambda i,j:1+.12*(i%2)*(j<1));sac(R,(0,0,2.6),.36,.02)
 for i in range(5):a=2*pi*i/5-pi/2+.6;path(R,[(cos(a)*.34,sin(a)*.34,2.2),(cos(a)*.5,sin(a)*.5,2.6),(cos(a)*.22,sin(a)*.22,3.1)],'Chitin',.08,.012,.015,7)
 for i in range(4):a=i*pi/2+.4;horn(R,cos(a)*.45,sin(a)*.45,0,.7,.1,.4)
model('Wieza-'+K,tower)
def hut(R):
 ground(R,1.2,1.05,'Slime');lat('Gniazdo','ChitinB',R,(0,.1,0),[(0,.85,.75),(.35,.75,.68),(.75,.42,.4),(.9,.14)],12,.022);lat('Pancerz','Team',R,(0,.12,.52),[(0,.72,.66),(.14,.56,.5),(.34,.18)],9,.018,smooth=False,wob=lambda i,j:1+.12*(i%2)*(j<1));mawgate(R,-.6,.3,.22);eggs(R,[(-.75,-.5,.8),(.8,-.4,.95),(.95,.15,.7)]);horn(R,.5,.5,.3,.8,.09);horn(R,-.55,.45,.3,.65,.09)
model('Chata-'+K,hut)
def ruin(R):
 lat('Kałuża','Slime',R,(0,0,0),[(0,2.9,2.5),(.03,2.8,2.4)],26,0,wob=lambda i,j:1+.07*sin(i*pi*3/13)+.05*sin(i*pi*7/13));lat('Resztki','ChitinB',R,(0,.2,0),[(0,1.9,1.7),(.3,1.6,1.45),(.42,1.1,1.0),(.2,.9,.8)],17,.024,wob=lambda i,j:1+.12*sin(i*2.7+j))
 ribs(R,9,1.95,.7,1.1,w=.09,skip=(0,3,6));sac(R,(-.5,.1,.35),.26);rubble(R,[(1.6,-1.2,.3),(-1.7,-1.1,.35),(.6,-1.7,.22),(2.0,.4,.25)],5,('Chitin','Meat','ChitinB'));path(R,[(-.3,-1.2,.1),(.4,-1.0,.5),(1.0,-1.2,.2)],'Fang',.1,.02,.015)
model('Ruiny-Zamek-'+K,ruin)
def ruin2(R):
 lat('Kałuża','Slime',R,(0,0,0),[(0,1.8,1.4),(.03,1.7,1.35)],24,0,wob=lambda i,j:1+.07*sin(i*pi/4)+.05*sin(i*pi*7/12));lat('Resztki','ChitinB',R,(0,.1,0),[(0,1.1,.9),(.25,.9,.75),(.3,.6,.5),(.14,.5,.42)],14,.02,wob=lambda i,j:1+.14*sin(i*2.4+j));ribs(R,7,1.1,.4,.75,w=.06,skip=(0,4));rubble(R,[(1.1,-.6,.2),(-1.2,-.5,.24),(1.3,.4,.18)],6,('Chitin','Meat'));sac(R,(.2,.1,.24),.17)
model('Ruiny-Koszary-'+K,ruin2)
def spit(R):
 ball('Kwas','Amber',R,(0,0,0),(.15,.18,.15),.018,9);ball('Blask','Light',R,(-.05,-.13,.06),(.04,.03,.045),0,6)
 for x,y,z,s in ((.04,.26,.02,.09),(-.03,.4,-.02,.06),(.01,.51,.02,.035)):ball('Kropla','Amber',R,(x,y,z),s,.011,7)
model('Pocisk-Kwas',spit)
