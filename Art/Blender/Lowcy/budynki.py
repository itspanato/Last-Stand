# Budynki Łowców Głów:  blender -b -P Art/Blender/Lowcy/budynki.py -- [początki nazw]
# Zamek to największy drzewiec w puszczy: ma twarz, ramiona i poroże. Trofea stoją wokół niego jako osobne modele,
# a gra dostawia je, im więcej punktów zebrała ta strona. Same maski, hełmy i proporce, bez głów.
import sys,os
sys.path.insert(0,os.path.join(os.path.dirname(os.path.abspath(__file__)),'..'))
from wspolne import *
home(__file__)
K='Lowcy'
def roots(o,n,R,w,z=.7,seed=0,skip=()):
 q=random.Random(seed)
 for i in range(n):
  if i in skip:continue
  a=2*pi*(i+.5)/n-pi/2;r=R*q.uniform(.9,1.12);path(o,[(cos(a)*R*.4,sin(a)*R*.4,z),(cos(a)*R*.72,sin(a)*R*.7,z*.42),(cos(a+.12)*r,sin(a+.12)*r*.95,.03)],'DarkBark',w,w*.25,.017,7)
def branch(o,a,d,w,seed,twigs=3,k='DarkBark'):
 q=random.Random(seed);a=V(a);d=V(d);m=a.lerp(d,.5)+V((0,0,.12*(d-a).length));path(o,[a,m,d],k,w,w*.3,.017,7)
 for i in range(twigs):
  p=m.lerp(d,(i+.3)/twigs);e=p+V((q.uniform(-.3,.5)*(1 if d.x>a.x else -1),q.uniform(-.3,.2),q.uniform(.25,.6)));rod('Gałąź',k,o,p,e,w*.35,.012,6,.012)
def tuft(o,p,s,k='Shade',seed=0):
 q=random.Random(seed);lat('Liście',k,o,p,[(-.42*s,.3*s),(-.1*s,1.0*s),(.3*s,.78*s),(.62*s,.25*s)],10,.02,smooth=False,wob=lambda i,j:1+.16*(i%2)*(j in (1,2)))
def scare(o,z,s,y):
 # Skośne oczy i poszarpane usta wycięte w korze, w środku świeci
 for q in (-1,1):
  prism('Oczodół','Dark',o,[(q*s*.12,-s*.12),(q*s*.3,-s*.2),(q*s*.62,s*.06),(q*s*.56,s*.32)][::q],y-.03,y+.12,(0,0,z),line=.014);prism('Ślepie','Dusk',o,[(q*s*.2,-s*.06),(q*s*.34,-s*.1),(q*s*.52,s*.08),(q*s*.48,s*.18)][::q],y-.055,y,(0,0,z),line=0);ball('Błysk','Light',o,(q*s*.38,y-.06,z+s*.03),(s*.05,.02,s*.06),0,6)
  path(o,[(q*s*.08,y+.02,z+s*.3),(q*s*.42,y-.02,z+s*.44),(q*s*.78,y+.06,z+s*.62)],'DarkBarkB',s*.09,s*.03,.012,6)
 P=[(-.62,.12),(-.42,-.04),(-.28,.06),(-.12,-.08),(.04,.05),(.2,-.08),(.36,.05),(.6,.14),(.5,-.24),(.32,-.36),(.2,-.28),(.04,-.46),(-.14,-.3),(-.3,-.42),(-.48,-.22)]
 prism('Paszcza','Dark',o,[(x*s,zz*s) for x,zz in P][::-1],y-.04,y+.14,(0,0,z-s*.62),line=.014);prism('Żar','Dusk',o,[(x*s*.72,zz*s*.66-.03*s) for x,zz in P][::-1],y-.055,y,(0,0,z-s*.64),line=0)
def lantern(o,x,y,z,s=.12):
 rod('Sznur','Pelt',o,(x,y,z+.35),(x,y,z),.014,.006,4);ball('Latarnia','Dusk',o,(x,y,z-s*.6),(s,s,s*1.25),.012,8);ball('Żar','Light',o,(x,y-s*.85,z-s*.55),(s*.4,s*.2,s*.5),0,6)
def tuskgate(o,x,y,h,w=.13):
 for s in (-1,1):path(o,[(s*x,y,0),(s*(x+.18),y-.05,h*.5),(s*(x-.06),y-.05,h*.92),(s*(x-.34),y,h*1.12)],'Ivory',w,.02,.017,8)
def castle(n):
 def f(R):
  ground(R,2.8,2.55,'DarkBarkB',n);H=2.35+.28*n;roots(R,11,2.35,.2,.95,n,(0,))
  lat('Pień','DarkBark',R,(0,.15,0),[(0,1.55,1.45),(.4,1.18,1.1),(1.1,.92,.88),(1.8,.9,.86),(H-.1,.82,.78),(H+.25,.5,.48)],15,.032,wob=lambda i,j:1+.07*sin(i*2.5)+.03*sin(i*4.1+j))
  scare(R,1.86,.98,-.78);prism('Wrota','Dark',R,gothic(.62,.34,.34),-1.22,-1.0,line=.018);tuskgate(R,.5,-1.36,.95,.1)
  # Ramiona sięgają do przodu
  for s in (-1,1):
   path(R,[(s*.75,.1,1.75),(s*1.5,-.1,2.1+.1*n),(s*2.0,-.65,1.5),(s*1.85,-1.05,.95)],'DarkBark',.27,.13,.022,8);ball('Dłoń','DarkBark',R,(s*1.85,-1.08,.88),.17,.017,8)
   for i in range(4):a=(i-1.5)*.5;path(R,[(s*1.85,-1.1,.85),(s*1.85+sin(a)*.28,-1.38,.72),(s*1.85+sin(a)*.34,-1.5,.36)],'DarkBarkB',.06,.012,.012,6)
  c=V((0,.2,H+.15))
  N=3+n
  for i in range(N):
   a=pi*(i+.5)/N;L_=1.25+.14*n;e=c+V((cos(a)*L_*1.15,.25+.25*sin(a),.3+sin(a)*L_*.75));branch(R,c,e,.2,i+n);tuft(R,e+V((0,.05,.12)),.42+.05*(i%2)+.03*n,'Team' if i%2==0 else 'Shade',i)
  tuft(R,c+V((0,.35,.75+.12*n)),.62+.06*n,'Team',9)
  # Poroże
  for s in (-1,1):
   P=[(s*.5,-.32,H),(s*.98,-.42,H+.42),(s*1.12,-.5,H+.95),(s*.92,-.55,H+1.3+.1*n)];path(R,P,'Ivory',.12,.02,.017,8)
   for i,(p,d) in enumerate(((1,1.1),(2,.9),(2,-.4))):spike(R,P[p],.42,.07,(rad(12),s*d,0),'Ivory',.013,6)
  if n>=2:
   for s in (-1,1):lantern(R,s*1.45,-.35,1.55);ribbon(R,s*.95,-1.12,.92,.36,.62,mark='Ivory',rot=s*.3)
  if n>=3:
   for i in range(5):a=-pi/2+(i-2)*.5;path(R,[(cos(a)*1.55,.1+sin(a)*1.5,0),(cos(a)*1.85,.1+sin(a)*1.75,.5),(cos(a)*1.8,.1+sin(a)*1.7,1.0)],'Ivory',.08,.01,.013,6) if i!=2 else None
   for x,y,s in ((-1.8,1.15,.95),(1.85,1.1,1.05)):path(R,[(x,y,0),(x*1.02,y,.9),(x*.96,y,1.7*s)],'DarkBark',.17,.06,.017,7);tuft(R,(x*.96,y,1.8*s),.55*s,'Shade',3)
   crystal(R,(-1.35,-1.55,0),.55,.13,'Dusk',(.1,-.25,0));crystal(R,(1.4,-1.5,0),.5,.12,'Dusk',(.1,.25,0))
  if n==4:
   ball('Serce','Dusk',R,(0,-.78,2.72),(.2,.1,.24),.013,9)
   for i in range(6):a=2*pi*i/6+.3;crystal(R,(cos(a)*1.0,.2+sin(a)*.8,H+1.35+.12*(i%2)),.42,.09,'Dusk',(sin(a)*-.5,cos(a)*.5,0))
   for s in (-1,1):lantern(R,s*1.05,-.5,2.6,.14);skull(R,.17,(s*.62,-1.42,1.12),rot=(0,0,s*.2),lit='Dusk')
 model('Zamek-%s-%s'%(K,NUM[n-1]),f)
def barracks(n):
 def f(R):
  ground(R,1.95+.08*n,1.45+.05*n,'DarkBarkB',n*2);h=.95+.13*n;roots(R,9,1.45+.05*n,.12,.45,n*3,(0,8))
  lat('Pniak','DarkBark',R,(0,.25,0),[(0,1.15+.06*n,.95),(.25,.95+.05*n,.82),(h,.85+.05*n,.74),(h+.1,.75,.65)],14,.027,wob=lambda i,j:1+.07*sin(i*2.4+j*.6))
  lat('Dach','Team',R,(0,.25,h),[(-.12,1.22+.06*n,1.05),(.12,1.05,.9),(.62+.06*n,.42,.38),(.95+.1*n,.04)],11,.022,smooth=False,wob=lambda i,j:1+.12*(i%2)*(j<1))
  prism('Wejście','Dark',R,gothic(.56,.36,.32),-.86,-.6,line=.017);tuskgate(R,.46,-.95,.95+.08*n,.09)
  for s in (-1,1):prism('Okno','Dusk',R,[(s*.5,.62),(s*.74,.7),(s*.7,.54)][::s],-.66,-.5,line=.01)
  if n>=2:
   for s in (-1,1):rod('Słup','DarkBarkB',R,(s*1.35,-.7,0),(s*1.35,-.7,1.25),.07,.014,7);skull(R,.15,(s*1.35,-.74,1.32),jaw=False,lit='Dusk' if n>2 else None);ribbon(R,s*1.35,-.8,1.1,.3,.5,mark='Ivory')
  if n>=3:
   for s in (-1,1):branch(R,(s*.6,.4,h),(s*1.5,.5,h+.85),.12,n);tuft(R,(s*1.5,.5,h+.95),.4,'Shade');spike(R,(s*.35,.1,h+.55),.5,.07,(0,s*.7,0),'Ivory')
   lantern(R,-1.0,-.6,.95,.1);lantern(R,1.0,-.6,.95,.1)
  if n==4:
   for i in range(5):a=pi*(i+.5)/5;spike(R,(cos(a)*.36,.2,h+.75+sin(a)*.2),.6,.075,(0,pi/2-a,0),'Ivory')
   for s in (-1,1):crystal(R,(s*1.75,-.25,0),.6,.13,'Dusk',(0,s*.25,0))
 model('Koszary-%s-%s'%(K,NUM[n-1]),f)
for n in (1,2,3,4):castle(n);barracks(n)
def tower(R):
 roots(R,7,.8,.1,.35,3);lat('Pień','DarkBark',R,(0,0,0),[(0,.5),(.35,.34),(1.5,.27),(2.1,.36),(2.25,.3)],11,.024,wob=lambda i,j:1+.08*sin(i*2.3+j));lat('Pomost','DarkBarkB',R,(0,0,2.1),[(0,.5),(.1,.62),(.18,.6)],11,.018,smooth=False)
 for i in range(9):a=2*pi*i/9;spike(R,(cos(a)*.56,sin(a)*.56,2.24),.34,.05,(sin(a)*-.3,cos(a)*.3,0),'Ivory')
 lat('Daszek','Team',R,(0,0,2.75),[(0,.7),(.12,.6),(.75,.03)],9,.02,smooth=False,wob=lambda i,j:1+.14*(i%2)*(j<1))
 for s in (-1,1):rod('Słupek','DarkBark',R,(s*.36,.1,2.2),(s*.36,.1,2.8),.05,.012,6)
 lantern(R,0,-.3,2.62,.13);scare(R,1.35,.36,-.26)
model('Wieza-'+K,tower)
def hut(R):
 ground(R,1.2,1.05,'DarkBarkB');lat('Namiot','Pelt',R,(0,.1,0),[(0,.85,.75),(.5,.5,.45),(1.05,.12)],9,.022,smooth=False);lat('Skóra','Team',R,(0,.1,.5),[(0,.58,.52),(.55,.13)],9,.016,smooth=False,wob=lambda i,j:1+.14*(i%2)*(j<1))
 for i in range(4):a=i*pi/2+.5;rod('Tyczka','DarkBarkB',R,(cos(a)*.08,.1+sin(a)*.08,.95),(cos(a)*.24,.1+sin(a)*.24,1.4),.03,.011,5)
 prism('Wejście','Dark',R,[(-.2,0),(.2,0),(0,.56)],-.66,-.4,(0,0,0),(rad(-24),0,0),.012);skull(R,.13,(.75,-.5,.12),rot=(0,0,-.4));path(R,[(-.9,.3,0),(-.92,.3,.8),(-.85,.3,1.3)],'DarkBark',.1,.04,.014,6);tuft(R,(-.85,.3,1.35),.4)
model('Chata-'+K,hut)
def ruin(R):
 lat('Pogorzelisko','Char',R,(0,0,0),[(0,2.9,2.5),(.03,2.8,2.4)],26,0,wob=lambda i,j:1+.07*sin(i*pi*3/13)+.05*sin(i*pi*7/13));roots(R,11,2.3,.18,.6,2);lat('Pniak','DarkBark',R,(0,.15,0),[(0,1.4,1.3),(.4,1.05,1.0),(.8,.92,.88),(.5,.6,.58)],14,.026,wob=lambda i,j:1+(.2 if j==2 else .06)*sin(i*2.3))
 path(R,[(-.6,-1.3,.25),(.5,-1.55,.34),(1.5,-1.2,.28),(2.1,-.6,.2)],'DarkBark',.3,.16,.02,9);path(R,[(1.0,.9,.1),(1.4,1.0,.6),(1.2,1.0,1.1)],'Ivory',.1,.015,.015);tuft(R,(-1.7,-1.0,.25),.5,'Shade');rubble(R,[(1.7,.4,.25),(-1.9,.5,.3)],3,('DarkBark','DarkBarkB'))
model('Ruiny-Zamek-'+K,ruin)
def ruin2(R):
 lat('Pogorzelisko','Char',R,(0,0,0),[(0,1.8,1.4),(.03,1.7,1.35)],24,0,wob=lambda i,j:1+.07*sin(i*pi/4)+.05*sin(i*pi*7/12));roots(R,8,1.4,.1,.35,5);lat('Pniak','DarkBark',R,(0,.15,0),[(0,.95,.8),(.3,.78,.68),(.6,.72,.62),(.35,.5,.45)],13,.022,wob=lambda i,j:1+(.22 if j==2 else .06)*sin(i*2.4));path(R,[(-1.2,-.7,.1),(-.6,-.9,.4),(.1,-.9,.1)],'Ivory',.08,.015,.013);skull(R,.14,(.8,-.8,.13),rot=(0,0,.5));rubble(R,[(1.2,.3,.2)],3,('DarkBark',))
model('Ruiny-Koszary-'+K,ruin2)
def trophy(k):
 def f(R):
  roots(R,5,.3,.04,.12,k);path(R,[(0,0,0),(.03,0,.6),(0,0,1.25)],'DarkBarkB',.06,.04,.014,7)
  if k==0:mask=root('Maska',(0,-.02,1.3),R);prism('Maska','Ivory',mask,[(-.2,.2),(0,.27),(.2,.2),(.17,-.08),(0,-.3),(-.17,-.08)][::-1],-.08,.02,line=.015);[prism('Oko','Dusk',mask,[(q*.04,0),(q*.14,.06),(q*.13,-.03)][::q],-.1,-.07,line=0) for q in (-1,1)];[spike(mask,(q*.14,0,.18),.3,.04,(0,q*.5,0),'Ivory') for q in (-1,1)]
  elif k==1:lat('Hełm','Steel',R,(0,0,1.18),[(0,.22),(.16,.21),(.3,.11),(.34,.02)],10,.016,smooth=False);box('Szpara','Dark',R,(0,-.2,1.27),(.2,.05,.06),line=0,bev=0);spike(R,(0,0,1.5),.16,.04,k='Gold')
  else:rod('Poprzeczka','DarkBarkB',R,(-.28,0,1.2),(.28,0,1.2),.03,.011,6);prism('Proporzec','Autumn',R,[(-.24,0),(.24,0),(.24,-.5),(.1,-.42),(.0,-.6),(-.12,-.44),(-.24,-.55)][::-1],-.02,.02,(0,-.03,1.18),line=.014);prism('Znak','Ivory',R,[(0,.1),(.08,0),(0,-.1),(-.08,0)][::-1],-.035,-.02,(0,-.03,.96),line=0)
 return f
for i in range(3):model('Trofeum-Lowcy-'+NUM[i],trophy(i))
def bolt(R):
 rod('Drzewce','DarkBarkB',R,(0,.32,0),(0,-.28,0),.022,.01,6);spike(R,(0,-.26,0),.24,.06,(rad(90),0,0),'Ivory');ball('Ślad','Dusk',R,(0,.34,0),(.07,.12,.07),.01,7);ball('Ślad','Dusk',R,(0,.54,0),(.04,.08,.04),.008,6)
model('Pocisk-Kosc',bolt)
def b_kruk(r):
 c=root('Ciało',(0,0,.3),r);ball('Tułów','DarkBarkB',c,(0,0,0),(.13,.24,.12),.016,9);h=root('Głowa',(0,-.24,.08),c);ball('Łeb','DarkBarkB',h,(0,0,0),(.1,.11,.1),.014,9);lat('Dziób','Ivory',h,(0,-.08,-.01),[(0,.05),(.2,.005)],6,.01,(rad(100),0,0),False);eyes(h,.05,-.07,.04,.028,'Dusk',None)
 def w(g,q):
  P=[(0,.12),(q*.36,.16),(q*.72,.04),(q*.62,-.06),(q*.5,-.04),(q*.42,-.16),(q*.3,-.1),(q*.2,-.2),(0,-.12)];o=root('Pióra-puste',(0,0,0),g);o.rotation_euler.x=rad(-84);prism('Skrzydło','DarkBarkB',o,P if q<0 else P[::-1],-.014,.014,line=.013);prism('Lotki','Team',o,[(0,.05),(q*.4,.09),(q*.36,-.02),(0,-.03)][::-q],-.03,-.012,line=0)
 wings(c,w,.09,.05);prism('Ogon','DarkBarkB',c,[(-.05,0),(.05,0),(.12,-.26),(-.12,-.26)],-.012,.012,(0,.2,.02),(rad(80),0,0),.012)
unit('Kruk',b_kruk,lambda N,t,k,hit:fly(N,t,k,hit,.7,2))
