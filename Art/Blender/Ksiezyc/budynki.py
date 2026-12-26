# Budynki Księżycowych Elfów:  blender -b -P Art/Blender/Ksiezyc/budynki.py -- [początki nazw]
# Smukłe wieże z białego kamienia, srebrne dachy, granatowe drzewa i nocne kwiaty. W środku zamku jest wielka studnia.
# Unoszące się półksiężyce (Polksiezyc) są osobnym modelem, żeby w grze mogły się kołysać.
import sys,os
sys.path.insert(0,os.path.join(os.path.dirname(os.path.abspath(__file__)),'..'))
from wspolne import *
home(__file__)
K='Ksiezyc'
def spire(o,x,y,h,r,roof='Silver',lit=2,band=True):
 lat('Wieża','Moonstone',o,(x,y,0),[(0,r*1.35),(.16,r*1.05),(h*.6,r*.84),(h,r*.8),(h+.1,r*1.12),(h+.22,r*1.15)],11,.02,smooth=False);lat('Dach',roof,o,(x,y,h+.2),[(0,r*1.38),(.1,r*1.2),(r*2.3,r*.42),(r*4.1,.015)],11,.02,smooth=False)
 if band:lat('Pas','Team',o,(x,y,h-.16),[(0,r*.9),(.16,r*.9)],11,.013,smooth=False)
 for i in range(lit):prism('Okno','Blask',o,gothic(r*.42,r*.7,r*.4),-.03,.03,(x,y-r*(.98-.1*i),h*(.3+.32*i)),line=.009)
def tree(o,x,y,h=1.3,s=1,seed=0):
 q=random.Random(seed);path(o,[(x,y,0),(x+q.uniform(-.1,.1),y,h*.4),(x,y,h*.7)],'NavyB',.1*s,.05*s,.014,7)
 for i,(dx,dz,r) in enumerate(((-.24,.72,.36),(.26,.78,.34),(0,1.0,.42))):lat('Korona','Navy' if i%2 else 'Night',o,(x+dx*s,y+.05*i,h*dz),[(-.7*r*s,.35*r*s),(-.2*r*s,1.0*r*s),(.35*r*s,.75*r*s),(.8*r*s,.1*r*s)],9,.017,smooth=False,wob=lambda i,j:1+.1*(i%2))
 for i in range(4):a=i*1.7+seed;ball('Owoc','Blask',o,(x+cos(a)*.34*s,y-.3*s,h*(.75+.09*i)),.045*s,.007,6)
def flower(o,x,y,s=1):
 rod('Łodyga','NavyB',o,(x,y,0),(x,y,.2*s),.02*s,.008,4)
 for i in range(5):a=i*2*pi/5+x;ball('Płatek','Blask' if i%2 else 'Moonstone',o,(x+cos(a)*.08*s,y+sin(a)*.08*s,.22*s),(.06*s,.06*s,.035*s),.007,6)
 ball('Środek','Light',o,(x,y,.25*s),.035*s,0,5)
def well(o,y,r,n):
 lat('Studnia','Moonstone',o,(0,y,0),[(0,r*1.25),(.14,r*1.2),(.18,r*1.05),(.62,r*1.0),(.7,r*1.12),(.82,r*1.12)],20,.026,smooth=False);lat('Obrąbek','Silver',o,(0,y,.8),[(0,r*1.15),(.07,r*1.12)],20,.014,smooth=False);lat('Woda','Blask',o,(0,y,.84),[(0,r*.94),(.05,r*.92)],20,0,smooth=False)
 for i in range(3):R_=r*(.75-.24*i);a0=i*1.3;prism('Wir','Light',o,[(cos(a0+t*.22)*R_,sin(a0+t*.22)*R_) for t in range(10)]+[(cos(a0+t*.22)*(R_-.06),sin(a0+t*.22)*(R_-.06)) for t in range(9,-1,-1)],-.008,.008,(0,y,.9),(rad(-90),0,0),0)
 for i in range(10):a=i*pi/5+.1;prism('Runa','Blask',o,[(0,-.13),(.07,0),(0,.13),(-.07,0)],-.02,.02,(cos(a)*r*1.02,y+sin(a)*r*1.02,.4),(0,0,a+pi/2),0)
 lat('Słup światła','Blask',o,(0,y,.88),[(0,r*.34),(.35+.1*n,r*.2),(.95+.28*n,.02)],9,.0);
def castle(n):
 def f(R):
  ground(R,2.8,2.55,'NavyB',n);lat('Taras','MoonstoneB',R,(0,.1,0),[(.03,2.2,2.0),(.16,2.1,1.92)],20,.018,smooth=False)
  for i in range(3):box('Stopień','Moonstone',R,(0,-1.9-.2*i,.13-.04*i),(1.0+.14*i,.22,.1),line=.011,bev=.02)
  well(R,-.35,.92+.05*n,n)
  # Główna wieża za studnią i para mniejszych
  spire(R,0,1.35,2.35+.3*n,.5,lit=3);crescent(R,(0,.8,2.2+.3*n),.3,'Silver',line=.013)
  for s in (-1,1):spire(R,s*.95,1.35,1.55+.24*n,.32);spire(R,s*1.85,-.95,1.15+.16*n,.29);path(R,[(s*.3,1.3,1.6),(s*.62,1.3,1.78),(s*.9,1.32,1.5)],'Moonstone',.07,.07,.013,6)
  prism('Mur','Moonstone',R,[(-1.0,0),(1.0,0),(1.0,.9),(.0,1.15),(-1.0,.9)],1.1,1.3,line=.02)
  for s in (-1,1):
   for j in range(3):lat('Kolumna','Moonstone',R,(s*1.72,-.35+.55*j,.14),[(0,.12),(.06,.08),(.7,.07),(.78,.13)],8,.013,smooth=False)
   rod('Belka','Silver',R,(s*1.72,-.45,.96),(s*1.72,.85,.96),.07,.014,7)
  tree(R,-2.2,.55,1.25,.9,1);tree(R,2.25,.6,1.35,.95,2)
  for x,y in ((-.85,-2.05),(.85,-2.05),(-1.3,-1.8),(1.35,-1.78),(-2.4,-.3),(2.4,-.3))[:2+n]:flower(R,x,y,1.15)
  if n>=2:
   for s in (-1,1):spire(R,s*1.7,1.2,1.75+.2*n,.3);ribbon(R,s*1.0,-1.42,.95,.32,.55,mark='Silver');rod('Słupek','Silver',R,(s*1.0,-1.38,.1),(s*1.0,-1.38,1.0),.04,.012,6)
  if n>=3:
   for s in (-1,1):path(R,[(s*1.8,-.9,1.5),(s*1.5,-.75,2.0),(s*.9,-.55,2.3),(s*.35,-.42,2.35)],'Silver',.07,.045,.014,7)
   crescent(R,(0,-.42,2.62),.5,'Silver',line=.017,t=.06);ball('Gwiazda','Blask',R,(0,-.42,2.66),.14,.012,9);tree(R,-1.5,1.95,1.6,.9,4);tree(R,1.55,1.95,1.5,.9,5)
  if n==4:
   g=root('Księżyc',(0,1.6,4.35),R);lat('Tarcza','Moonstone',g,(0,0,0),[(0,.78),(.1,.78)],24,.02,(rad(90),0,0),False);ring(g,(0,-.05,0),.86,.06,'Blask',.0,24)
   for x,z,s in ((-.25,.2,.17),(.28,-.08,.13),(-.05,-.35,.1)):lat('Krater','MoonstoneB',g,(x,-.1,z),[(0,s),(.02,s)],12,0,(rad(90),0,0),False)
 model('Zamek-%s-%s'%(K,NUM[n-1]),f)
model('Polksiezyc',lambda R:(crescent(R,(0,0,0),.34,'Moonstone',line=.015,t=.05),crescent(R,(0,-.045,.0),.27,'Blask',line=0,t=.012)))
def barracks(n):
 def f(R):
  ground(R,1.92+.08*n,1.42+.05*n,'NavyB',n*2);r=.88+.06*n;h=.85+.1*n
  lat('Taras','MoonstoneB',R,(0,.15,0),[(.02,r*1.5,r*1.2),(.14,r*1.45,r*1.16)],16,.016,smooth=False);lat('Pawilon','Moonstone',R,(0,.25,.1),[(0,r),(h,r*.96)],10,.024,(0,0,pi/10),False);lat('Pas','Team',R,(0,.25,h-.06),[(0,r*1.02),(.16,r*1.02)],10,.016,(0,0,pi/10),False)
  lat('Dach','Silver',R,(0,.25,h+.1),[(0,r*1.3),(.1,r*1.16),(.42,r*.62),(.8+.12*n,r*.22),(1.25+.2*n,.015)],10,.023,(0,0,pi/10),False)
  prism('Rama','Silver',R,gothic(.6,.44,.38),-.82,-.6,(0,0,.1),line=.015);prism('Wejście','Blask',R,gothic(.44,.42,.3),-.84,-.8,(0,0,.1),line=0);crescent(R,(0,-.92,1.02+.05*n),.2,'Silver',line=.012)
  for s in (-1,1):prism('Okno','Blask',R,gothic(.18,.24,.16),-.03,.03,(s*r*.66,.25-r*.76,.42),(0,0,s*.7),.01);flower(R,s*1.15,-.85,1.1)
  if n>=2:
   for s in (-1,1):spire(R,s*(r+.38),.2,.95+.16*n,.2,lit=1)
  if n>=3:tree(R,-1.75,-.25,1.1,.75,n);tree(R,1.75,-.2,1.15,.75,n+1);flower(R,-.75,-1.05);flower(R,.75,-1.05)
  if n==4:
   for s in (-1,1):spire(R,s*.7,.95,1.75,.2,lit=1);path(R,[(s*(r+.36),.15,1.6),(s*.8,-.1,2.1),(s*.3,-.2,2.2)],'Silver',.05,.03,.012,6)
   crescent(R,(0,-.22,2.42),.3,'Moonstone',line=.014);ball('Gwiazda','Blask',R,(0,-.24,2.45),.1,.01,8)
 model('Koszary-%s-%s'%(K,NUM[n-1]),f)
for n in (1,2,3,4):castle(n);barracks(n)
def tower(R):
 spire(R,0,0,2.0,.4,lit=2);lat('Taras','MoonstoneB',R,(0,0,0),[(0,.72),(.12,.66)],12,.016,smooth=False);crescent(R,(0,-.5,2.55),.26,'Moonstone',line=.013);ball('Gwiazda','Blask',R,(0,-.52,2.58),.09,.01,8)
model('Wieza-'+K,tower)
def hut(R):
 ground(R,1.2,1.05,'NavyB');lat('Dom','Moonstone',R,(-.1,.15,0),[(0,.62),(.65,.56)],9,.021,smooth=False);lat('Dach','Team',R,(-.1,.15,.62),[(0,.8),(.1,.7),(.55,.26),(.95,.01)],9,.02,smooth=False);prism('Drzwi','Blask',R,gothic(.3,.26,.2),-.52,-.4,(-.1,0,0),line=.012);crescent(R,(-.1,-.5,.66),.12,'Silver',line=.01,t=.025);tree(R,.85,.2,1.1,.7,3);flower(R,.55,-.6);flower(R,-.8,-.5,1.1)
model('Chata-'+K,hut)
def ruin(R):
 lat('Pogorzelisko','Night',R,(0,0,0),[(0,2.9,2.5),(.03,2.8,2.4)],26,0,wob=lambda i,j:1+.07*sin(i*pi*3/13)+.05*sin(i*pi*7/13));lat('Studnia','MoonstoneB',R,(0,-.35,0),[(0,1.15),(.35,1.05),(.55,1.05),(.3,.85)],18,.022,smooth=False,wob=lambda i,j:1+(.1*sin(i*2.1) if j==2 else 0));lat('Dno','NavyB',R,(0,-.35,.28),[(0,.86),(.05,.84)],16,0,smooth=False)
 lat('Wieża','Moonstone',R,(-.5,1.3,0),[(0,.6),(.2,.5),(1.0,.44),(1.3,.42)],10,.02,smooth=False,wob=lambda i,j:1+(.18*sin(i*2) if j==3 else 0));rod('Obalona wieża','Moonstone',R,(.5,1.2,.32),(2.0,.5,.3),.32,.02,10);lat('Dach','Silver',R,(2.1,.42,.3),[(0,.42),(.9,.02)],10,.018,(rad(90),0,rad(65)),False);crescent(R,(1.2,-1.6,.2),.36,'Silver',(rad(-62),0,.4),.015);rubble(R,[(-1.7,-.9,.3),(1.8,-.7,.26),(-1.9,.5,.25)],9,('Moonstone','MoonstoneB'))
model('Ruiny-Zamek-'+K,ruin)
def ruin2(R):
 lat('Pogorzelisko','Night',R,(0,0,0),[(0,1.8,1.4),(.03,1.7,1.35)],24,0,wob=lambda i,j:1+.07*sin(i*pi/4)+.05*sin(i*pi*7/12));lat('Pawilon','Moonstone',R,(0,.2,0),[(0,.95),(.45,.9),(.6,.9),(.3,.72)],10,.02,smooth=False,wob=lambda i,j:1+(.16*sin(i*2.2) if j==2 else 0));lat('Dach','Silver',R,(.75,-.7,.25),[(0,.55),(.1,.5),(.7,.02)],9,.018,(rad(55),rad(25),0),False);crescent(R,(-.8,-.8,.1),.2,'Silver',(rad(-65),0,-.4),.012);rubble(R,[(1.3,.4,.22),(-1.3,.2,.24)],4,('Moonstone','MoonstoneB'))
model('Ruiny-Koszary-'+K,ruin2)
def beam(R):
 lat('Strzała','Blask',R,(0,.3,0),[(0,.01),(.12,.05),(.5,.06),(.78,.004)],7,.012,(rad(90),0,0),False);prism('Skrzydełka','Moonstone',R,[(-.16,.0),(0,.05),(.16,.0),(0,-.05)],-.1,-.06,line=.009)
 for y,s in ((.42,.055),(.56,.04),(.68,.025)):ball('Ślad','Blask',R,(0,y,0),s,.007,6)
model('Pocisk-Ksiezyc',beam)
