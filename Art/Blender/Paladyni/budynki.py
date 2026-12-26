# Budynki Paladynów Świtu:  blender -b -P Art/Blender/Paladyni/budynki.py -- [początki nazw]
# Warowna świątynia słońca: biały marmur, złote kopuły, wielkie witraże i znicze, które płoną także w dzień.
import sys,os
sys.path.insert(0,os.path.join(os.path.dirname(os.path.abspath(__file__)),'..'))
from wspolne import *
home(__file__)
K='Paladyni'
GL=('GlassB','GlassR','Sun','GlassG')
def sun(o,p,s,n=12,rot=(0,0,0),line=.014):
 g=root('Słońce-puste',p,o);g.rotation_euler=rot;prism('Promienie','Gold',g,[(cos(pi*i/n)*s*(1 if i%2==0 else .66),sin(pi*i/n)*s*(1 if i%2==0 else .66)) for i in range(2*n)],-.03,.03,line=line);ball('Tarcza','Sun',g,(0,-.03,0),(s*.46,s*.2,s*.46),line*.7,12)
def dome(o,x,y,z,r,k='Gold',h=1.0,band='Team',N=16):
 lat('Bęben','Marble',o,(x,y,z),[(0,r*.96),(r*.32,r*.94)],N,.018,smooth=False);lat('Otok',band,o,(x,y,z+r*.3),[(0,r*1.04),(r*.13,r*1.03)],N,.015,smooth=False);z+=r*.4
 lat('Kopuła',k,o,(x,y,z),[(sin(a)*r*h,cos(a)*r) for a in map(rad,(0,22,44,62,78,88))],N,.022)
 lat('Latarnia','Marble',o,(x,y,z+r*h*.97),[(0,r*.2),(r*.28,r*.17)],8,.012,smooth=False);spike(o,(x,y,z+r*h*.97+r*.26),r*.6,r*.17,k='Gold',line=.013)
def stained(o,x,y,z,w,h,rot=0,seed=0):
 # Ostrołukowy witraż z kolorowych pasów i złotego szprosa
 g=root('Witraż-pusty',(x,y,z),o);g.rotation_euler.z=rot;prism('Rama','Gold',g,gothic(w+.1,h*.6,h*.44),-.03,.05,line=.013)
 for i in range(3):
  x0=-w/2+w*i/3;x1=x0+w/3
  for j in range(3):
   z0=.04+h*.6*j/3;z1=.04+h*.6*(j+1)/3;prism('Szkło',GL[(i+2*j+seed)%4],g,[(x0+.012,z0),(x1-.012,z0),(x1-.012,z1-.02),(x0+.012,z1-.02)],-.05,.0,line=0)
 prism('Łuk','Sun',g,[(-w/2+.02,h*.62),(w/2-.02,h*.62),(w*.3,h*.84),(0,h*.98),(-w*.3,h*.84)],-.05,.0,line=0)
def brazier(o,x,y,h=.55,s=1,z=0):
 lat('Znicz','Marble',o,(x,y,z),[(0,.15*s),(.07,.11*s),(h*.8,.08*s),(h,.2*s),(h+.09*s,.21*s)],9,.014,smooth=False);lat('Płomień','Flame',o,(x,y,z+h+.06*s),[(0,.13*s),(.12*s,.16*s),(.46*s,.006)],7,.012,smooth=False);lat('Żar','Sun',o,(x,y-.05*s,z+h+.07*s),[(0,.08*s),(.1*s,.1*s),(.28*s,.005)],6,0,smooth=False)
def wall(o,a,d,h,t=.3,k='Marble'):
 a=V(a);d=V(d);m=(a+d)/2;L_=(d-a).length;g=root('Mur-pusty',(m.x,m.y,0),o);g.rotation_euler.z=math.atan2(d.y-a.y,d.x-a.x);box('Mur',k,g,(0,0,h/2),(L_,t,h),line=.02,bev=.03);n=max(2,int(L_/.36))
 for i in range(n):box('Blanka',k,g,(-L_/2+L_*(i+.5)/n,0,h+.09),(L_/n*.55,t+.05,.2),line=.013,bev=.02)
 box('Gzyms','Gold',g,(0,-.0,h-.1),(L_,t+.07,.06),line=.009,bev=.01)
def turret(o,x,y,h,r,n):
 lat('Baszta','Marble',o,(x,y,0),[(0,r*1.2),(.18,r*1.05),(h,r*.95),(h+.08,r*1.15),(h+.22,r*1.15)],14,.022,smooth=False);dome(o,x,y,h+.16,r*.92,band='Team',N=14);stained(o,x,y-r*1.0,h*.42,.24,.62,0,int(x))
def castle(n):
 def f(R):
  ground(R,2.8,2.55,'MarbleB',n);H=1.3+.1*n
  for i,(x,y) in enumerate(((0,-2.0),(0,-2.24),(0,-2.45))):box('Stopień','Marble',R,(x,y,.12-.035*i),(1.1+.16*i,.24,.12),line=.011,bev=.02)
  # Mury z basztami
  h=.82+.08*n
  for s in (-1,1):wall(R,(s*.62,-1.72,0),(s*1.75,-1.72,0),h);wall(R,(s*1.85,-1.55,0),(s*1.85,1.35,0),h)
  wall(R,(-1.75,1.5,0),(1.75,1.5,0),h)
  for s in (-1,1):turret(R,s*1.85,-1.7,1.25+.16*n,.42,n)
  box('Brama','Marble',R,(0,-1.72,.72),(1.3,.46,1.44),line=.022,bev=.04);prism('Szczyt','Marble',R,[(-.68,0),(.68,0),(0,.5)],-1.97,-1.5,(0,0,1.42),line=.02);sun(R,(0,-2.0,1.6),.2,line=.01);prism('Rama','Gold',R,gothic(.72,.52,.4),-2.0,-1.9,line=.014);prism('Wrota','Team',R,gothic(.56,.5,.32),-2.03,-1.96,line=0);box('Szczelina','Gold',R,(0,-2.04,.4),(.03,.02,.78),line=0,bev=0)
  # Świątynia: rotunda z witrażami i kopułą
  r=1.05+.04*n;lat('Rotunda','Marble',R,(0,.15,0),[(0,r*1.08),(.3,r*1.02),(H+.55,r)],12,.026,(0,0,pi/12),False);lat('Gzyms','Gold',R,(0,.15,H+.5),[(0,r*1.08),(.1,r*1.08)],12,.014,(0,0,pi/12),False)
  for i in range(7):a=-pi/2+(i-3)*pi/6;stained(R,cos(a)*(r+.0),.15+sin(a)*(r+.0),H*.52+.1,.4,.98,a+pi/2,i)
  dome(R,0,.15,H+.58,r*.93,h=.92+.04*n,N=20);sun(R,(0,-.72,H+1.32),.28+.03*n,14,(rad(-24),0,0))
  for s in (-1,1):brazier(R,s*.95,-2.12,.5)
  if n>=2:
   for s in (-1,1):turret(R,s*1.8,1.45,1.6+.14*n,.38,n);ribbon(R,s*1.18,-1.92,.86,.4,.62)
  if n>=3:
   for s in (-1,1):
    path(R,[(s*1.7,.1,.95),(s*1.35,.12,1.62),(s*1.0,.15,1.85)],'Marble',.12,.1,.016,7);brazier(R,s*1.85,-.2,.35,.95,h);brazier(R,s*1.85,.75,.35,.95,h)
   lat('Wieniec','Marble',R,(0,.15,H+.58),[(0,r*1.2),(.1,r*1.22),(.13,r*1.1)],20,.015,smooth=False)
   for i in range(6):a=-pi/2+(i-2.5)*.62;brazier(R,cos(a)*r*1.12,.15+sin(a)*r*1.12,.16,.6,H+.68)
  if n==4:
   # Korona słońca za kopułą
   g=root('Korona',(0,.55,H+1.9),R)
   for i in range(9):a=pi*(i+.5)/9;prism('Promień','Gold' if i%2 else 'Sun',g,[(cos(a-.09)*1.05,sin(a-.09)*1.05),(cos(a+.09)*1.05,sin(a+.09)*1.05),(cos(a)*(1.75 if i%2==0 else 1.5),sin(a)*(1.75 if i%2==0 else 1.5))],-.04,.04,line=.016)
   P=[(cos(pi*i/12)*R_,sin(pi*i/12)*R_) for R_,I in ((1.12,range(13)),(.98,range(12,-1,-1))) for i in I];prism('Łuk','Gold',g,P,-.06,.06,line=.017)
 model('Zamek-%s-%s'%(K,NUM[n-1]),f)
def barracks(n):
 def f(R):
  ground(R,1.92+.08*n,1.42+.05*n,'MarbleB',n*2);h=.95+.1*n;w=.95+.07*n
  box('Podstawa','MarbleB',R,(0,.2,.1),(2*w+.3,1.75,.2),line=.018,bev=.03);box('Kaplica','Marble',R,(0,.2,h/2+.15),(2*w,1.45,h),line=.024,bev=.03)
  for s in (-1,1):
   P=[(0,.62),(0,.72),(s*(w+.12),.06),(s*(w+.12),-.03)];prism('Połać','Team',R,P if s<0 else P[::-1],-.62,1.02,(0,0,h+.15),line=.02)
   lat('Kolumna','Marble',R,(s*(w-.12),-.66,.18),[(0,.15),(.07,.1),(h-.1,.09),(h-.02,.16)],10,.015,smooth=False);lat('Kapitel','Gold',R,(s*(w-.12),-.66,.12+h),[(0,.17),(.06,.17)],10,.01,smooth=False)
  prism('Tympanon','Marble',R,[(-w-.02,0),(w+.02,0),(0,.6)],-.78,-.55,(0,0,h+.13),line=.02);sun(R,(0,-.8,h+.36),.19,10,line=.01);rod('Kalenica','Gold',R,(0,-.66,h+.88),(0,1.05,h+.88),.05,.013,7)
  prism('Rama','Gold',R,gothic(.6,.42,.34),-.6,-.5,(0,0,.18),line=.014);prism('Wrota','Dark',R,gothic(.46,.4,.28),-.62,-.58,(0,0,.18),line=0)
  for s in (-1,1):stained(R,s*w*.62,-.54,.42,.26,.6+.06*n,0,s+n);brazier(R,s*(w+.42),-.7,.42,.85)
  if n>=2:lat('Wieżyczka','Marble',R,(0,.55,h+.6),[(0,.36),(.42+.08*n,.33)],10,.018,smooth=False);dome(R,0,.55,h+1.0+.08*n,.34,N=12)
  if n>=3:
   for s in (-1,1):turret(R,s*(w+.3),.55,.95+.1*n,.28,n);ribbon(R,s*(w-.12),-.82,h,.3,.6)
  if n==4:
   for s in (-1,1):brazier(R,s*(w+.62),-.1,.42,.85)
   for i in range(7):a=pi*(i+.5)/7;spike(R,(cos(a)*.3,.72,h+1.62+sin(a)*.3),.46 if i%2 else .62,.06,(0,pi/2-a,0),'Gold',.013,5)
 model('Koszary-%s-%s'%(K,NUM[n-1]),f)
for n in (1,2,3,4):castle(n);barracks(n)
def tower(R):
 lat('Trzon','Marble',R,(0,0,0),[(0,.55),(.2,.45),(1.9,.36),(2.0,.52),(2.2,.52)],12,.024,smooth=False);lat('Pas','Team',R,(0,0,1.72),[(0,.42),(.16,.42)],12,.015,smooth=False);stained(R,0,-.4,.8,.24,.66)
 for i in range(6):a=i*pi/3+pi/6;rod('Kolumienka','Gold',R,(cos(a)*.4,sin(a)*.4,2.18),(cos(a)*.4,sin(a)*.4,2.72),.045,.011,6)
 lat('Ogień','Flame',R,(0,0,2.2),[(0,.2),(.14,.24),(.6,.01)],7,.013,smooth=False);dome(R,0,0,2.66,.46,N=12)
model('Wieza-'+K,tower)
def hut(R):
 ground(R,1.2,1.05,'MarbleB');lat('Dom','Marble',R,(-.1,.15,0),[(0,.7,.62),(.72,.66,.58)],10,.022,smooth=False);lat('Dach','Team',R,(-.1,.15,.7),[(0,.82,.74),(.12,.74,.66),(.55,.12)],10,.02,smooth=False);spike(R,(-.1,.15,1.22),.3,.07,k='Gold');prism('Drzwi','Wood',R,gothic(.34,.3,.24),-.56,-.4,(-.1,0,0),line=.013);stained(R,-.46,-.36,.3,.18,.36,-.4);stained(R,.26,-.36,.3,.18,.36,.4,1);brazier(R,.8,-.35,.4,.8)
model('Chata-'+K,hut)
def ruin(R):
 lat('Pogorzelisko','GraveB',R,(0,0,0),[(0,2.9,2.5),(.03,2.8,2.4)],26,0,wob=lambda i,j:1+.07*sin(i*pi*3/13)+.05*sin(i*pi*7/13));lat('Rotunda','Marble',R,(0,.15,0),[(0,1.2),(.5,1.12),(.75,1.1),(.4,.95)],14,.024,smooth=False,wob=lambda i,j:1+(.12*sin(i*2.7) if j==2 else 0))
 g=root('Kopuła',(1.15,-.85,.35),R);g.rotation_euler=(rad(52),rad(38),0);lat('Kopuła','Gold',g,(0,0,-.3),[(sin(a)*.8,cos(a)*.8) for a in map(rad,(0,22,44,62,78,88))],14,.022)
 wall(R,(-1.9,-1.5,0),(-1.1,-1.6,0),.6);wall(R,(-1.85,1.2,0),(-1.85,-.2,0),.45);rubble(R,[(1.8,.6,.32),(-.4,-1.7,.26),(.3,1.7,.3),(2.0,-.1,.2)],7,('Marble','MarbleB'));prism('Odłamek','GlassB',R,[(0,0),(.3,.05),(.12,.34)],-.02,.02,(-.6,-1.35,.03),(rad(-70),0,.3),.01);prism('Odłamek','GlassR',R,[(0,0),(.26,.1),(.05,.3)],-.02,.02,(.05,-1.45,.03),(rad(-75),0,-.5),.01);brazier(R,-1.35,-1.95,.35,.9)
model('Ruiny-Zamek-'+K,ruin)
def ruin2(R):
 lat('Pogorzelisko','GraveB',R,(0,0,0),[(0,1.8,1.4),(.03,1.7,1.35)],24,0,wob=lambda i,j:1+.07*sin(i*pi/4)+.05*sin(i*pi*7/12));box('Podstawa','MarbleB',R,(0,.2,.1),(2.0,1.5,.2),line=.018,bev=.03);prism('Ściana','Marble',R,[(-.9,0),(.85,0),(.8,.3),(.35,.45),(.1,.3),(-.4,.75),(-.9,.95)],.6,.78,(0,0,.2),line=.02);rod('Kolumna','Marble',R,(-.6,-.75,.14),(.7,-1.0,.14),.13,.017,9);sun(R,(.8,-.35,.24),.24,10,(rad(-80),0,.3));rubble(R,[(1.25,.4,.24),(-1.3,-.3,.22),(-.2,-.3,.16)],8,('Marble','MarbleB'))
model('Ruiny-Koszary-'+K,ruin2)
def ray(R):
 ball('Słońce','Sun',R,(0,0,0),(.13,.16,.13),.015,10);ball('Blask','Light',R,(-.03,-.11,.05),(.05,.04,.05),0,6)
 for i in range(6):a=i*pi/3;spike(R,(cos(a)*.1,.0,sin(a)*.1),.18,.045,(0,pi/2-a,0),'Gold',.009,4)
 for y,s in ((.24,.08),(.4,.055),(.54,.035)):ball('Ślad','Sun',R,(0,y,0),s,.009,7)
model('Pocisk-Slonce',ray)
