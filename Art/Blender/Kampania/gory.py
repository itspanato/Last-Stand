# Góry kampanii:  blender -b -P Art/Blender/Kampania/gory.py
import sys,os
sys.path.insert(0,os.path.dirname(os.path.abspath(__file__)))
from wspolne import *
start()

# ── Szczyty i ściany, które zamykają mapę ─────────────────────────────────
massif(asset('Gory-Szczyt-A'),[(0,.3,3.1,6.2),(2.5,-.5,2.1,3.5),(-2.5,-.2,2.2,4.0),(.6,-1.7,1.5,1.9)],11,2.9)
massif(asset('Gory-Szczyt-B'),[(-.9,.2,2.6,4.8),(1.5,.5,2.7,5.5),(2.9,-.9,1.6,2.3),(-2.6,-.8,1.5,2.0)],23,2.7)
massif(asset('Gory-Grzbiet'),[(-3.2,0,2.0,2.7),(-1.1,.2,2.1,3.5),(1.1,-.1,2.0,2.9),(3.2,.1,2.0,3.2)],37,2.35)
massif(asset('Gory-Pagor'),[(0,0,2.2,1.7),(1.5,-.4,1.4,1.0)],41,None)

def cliff(name,line_,seed,cap,h=1.9):
 o=asset(name);q=rn(seed)
 for x,y,r,t in line_:block(o,x,y,r,h*t,'Granit' if q.random()>.3 else 'GranitB',q,cap,N=7,ry=r*.95,ch=.16)
 for x,y,r,t in line_[::2]:stone('Osyp','Granit',o,(x+q.uniform(-.3,.3),y-r*1.05,.04),(.24,.2,.2),q,.022,q.random()*3)
 return o
row=[(-1.65,.1,.62,.95),(-.95,-.22,.56,.72),(-.35,.16,.68,1.08),(.4,-.2,.6,.8),(1.0,.14,.66,1.0),(1.7,-.08,.58,.86)]
cliff('Gory-Urwisko',row,5,'Hala');cliff('Gory-Urwisko-Snieg',row,6,'Snieg',2.1)
bend=[(-1.7,.1,.62,.92),(-1.0,-.16,.58,.75),(-.3,.05,.7,1.1),(.15,.75,.6,.86),(-.05,1.45,.64,1.0),(.12,2.1,.56,.84)]
cliff('Gory-Urwisko-Rog',bend,8,'Hala');cliff('Gory-Urwisko-Rog-Snieg',bend,9,'Snieg',2.1)

o=asset('Gory-Iglica');q=rn(3)
for x,y,r,h in [(0,0,.62,3.1),(.62,-.18,.42,1.75),(-.52,-.28,.38,1.3),(.1,-.62,.34,.7)]:block(o,x,y,r,h,'Granit',q,'Snieg' if h>1 else None,6,lean=.06,ch=.14)
o=asset('Gory-Glazy');q=rn(14)
for x,y,a,c,h in [(0,.1,.66,.54,.6),(.72,-.2,.4,.36,.36),(-.62,-.22,.42,.36,.42),(.2,-.62,.26,.22,.2)]:stone('Głaz','GranitB' if a<.5 else 'Granit',o,(x,y,h*.24),(a,c,h),q,.026,q.random()*3)
o=asset('Gory-Glaz-Snieg');q=rn(17)
for x,y,a,c,h in [(0,0,.7,.55,.68),(.66,-.26,.36,.3,.32)]:
 stone('Głaz','Granit',o,(x,y,h*.24),(a,c,h),q,.026,q.random()*3);ball('Śnieg','Snieg',o,(x-.03,y+.04,h*1.02),(a*.62,c*.6,.13),.018,8,rings=(-40,0,40,75))
o=asset('Gory-Zaspa');q=rn(19)
patch(o,'Snieg',0,0,1.25,.8,q,.0,16,.05,.0,.16);ball('Zaspa','Snieg',o,(-.2,.1,.03),(.72,.42,.2),.016,10,rings=(-5,20,50,80));ball('Zaspa','Snieg',o,(.48,-.12,.02),(.46,.3,.13),.014,9,rings=(-5,25,60))

# ── Rośliny ───────────────────────────────────────────────────────────────
def pine(name,tiers,h,r,snow,seed):
 o=asset(name);q=rn(seed);trunk(o,.5,.14)
 for j in range(tiers):
  t=j/tiers;z=.36+h*t*.82;rr=r*(1-t*.72);hh=h*(.62-.13*t);turn=j*.6+seed
  lat('Gałęzie','Swierk',o,(0,0,z),[(0,rr*.72),(.05,rr),(hh*.5,rr*.5),(hh,.03)],14,.026,(0,0,turn),False,lambda i,jj:1+(.13 if i%2 else -.11)*(1 if jj<2 else .5))
  if snow:
   w=[q.uniform(.82,1.2) for _ in range(7)];g=.26
   lat('Śnieg','Snieg',o,(0,0,z+.035),[(hh*g,rr*(1-g*.86)*.98),(hh*.5,rr*.53),(hh*1.02,.05)],14,.014,(0,0,turn),False,lambda i,jj:w[i//2]*(1.02 if i%2 else .84) if jj==0 else 1+(.06 if i%2 else -.05))
pine('Gory-Swierk-A',3,2.4,.88,True,1);pine('Gory-Swierk-B',4,3.0,.92,True,2);pine('Gory-Swierk-Maly',2,1.35,.6,True,4);pine('Gory-Swierk-Hala',4,2.8,.84,False,5)
o=asset('Gory-Sosna-Wiatr')   # sosna wygięta przez wiatr
pts=[(0,0,0),(.1,0,.62),(.42,0,1.22),(.86,.02,1.62)]
for i,(p,d) in enumerate(zip(pts,pts[1:])):rod('Pień','Trunk',o,p,d,.17-.035*i,.02,7,.14-.035*i)
rod('Konar','Trunk',o,(.3,0,1.0),(-.22,-.1,1.42),.07,.016,6,.04);stone('Skała','Granit',o,(-.22,-.12,.06),(.4,.32,.26),rn(2),.022)
for x,y,z,s in [(1.0,0,1.78,.52),(.5,.12,1.74,.42),(1.5,-.06,1.72,.36),(-.26,-.1,1.52,.32)]:ball('Igliwie','Swierk',o,(x,y,z),(s*1.15,s*.85,s*.4),.026,9,(0,0,x),(-50,-8,30,70))
o=asset('Gory-Kosodrzewina')
for x,y,z,s in [(0,0,.24,.44),(.5,-.1,.17,.33),(-.46,-.05,.18,.35),(.1,-.36,.13,.26)]:ball('Igliwie','Swierk',o,(x,y,z),(s,s*.86,s*.62),.022,9,(0,0,x*3),(-60,-12,30,72))
o=asset('Gory-Szarotki')
for i,(x,y) in enumerate([(-.24,.05),(.04,-.13),(.27,.09),(.05,.22),(-.14,-.27)]):
 blades(o,'Hala',[(x,y,.02,0,.14)],.024);lat('Płatki','Snieg' if i%3 else 'Platki',o,(x+.02,y,.15),[(0,.05),(.03,.1)],10,.008,smooth=False,wob=lambda i,j:1.15 if i%2 else .7)

# ── Budowle i przeprawy ───────────────────────────────────────────────────
o=asset('Gory-Kopalnia');q=rn(31)
for x,y,r,h in [(-1.55,.1,.75,1.9),(1.5,.15,.8,2.1),(-.8,.95,.85,2.7),(.75,1.0,.9,3.0),(0,.75,.8,2.55),(-2.15,-.35,.45,.9),(2.15,-.3,.48,1.05)]:block(o,x,y,r,h,'Granit',q,'Snieg' if h>1.8 else 'Hala',7,ch=.16)
prism('Wnętrze','Dark',o,[(-.74,0),(.74,0),(.74,1.35),(-.74,1.35)],-.2,.4,line=.01)
for s in (-1,1):box('Stempel','Wood',o,(s*.8,-.3,.72),(.2,.22,1.45),(0,s*.05,0),.02)
box('Belka','Wood',o,(0,-.32,1.5),(2.05,.26,.24),(0,.02,0),.022);box('Belka','Coat',o,(0,-.42,1.76),(1.6,.18,.16),(0,-.03,0),.018)
prism('Szyld','Coat',o,[(-.36,-.16),(.36,-.16),(.36,.16),(-.36,.16)],-.52,-.47,(0,0,1.5),line=.014)
rod('Kilof','Boot',o,(-.2,-.55,1.4),(.2,-.55,1.62),.022,.008,5);rod('Kilof','Boot',o,(.2,-.55,1.4),(-.2,-.55,1.62),.022,.008,5)
lantern(o,.98,-.42,1.12)
for y in (-.55,-.95,-1.35):box('Podkład','Boot',o,(0,y,.03),(1.0,.16,.07),line=.01)
for s in (-1,1):box('Szyna','Steel',o,(s*.3,-.78,.1),(.06,1.55,.07),line=.01,bev=.01)
o=asset('Gory-Tory')
for i in range(5):box('Podkład','Boot',o,(-.8+i*.4,0,.03),(.16,1.0,.07),(0,0,.03*(i%3-1)),.01)
for s in (-1,1):box('Szyna','Steel',o,(0,s*.3,.1),(2.0,.06,.07),line=.01,bev=.01)
o=asset('Gory-Wozek');q=rn(8)
for x in (-.28,.28):
 for s in (-1,1):lat('Koło','Boot',o,(x,s*.36,.17),[(-.04,.15),(.04,.15)],9,.012,(rad(90),0,0))
box('Kosz','Wood',o,(0,0,.46),(.98,.66,.44),line=.022,bev=.05)
for x in (-.3,.3):box('Okucie','GranitB',o,(x,0,.46),(.09,.7,.47),line=.01)
box('Obręcz','GranitB',o,(0,0,.67),(1.04,.72,.07),line=.014)
for i in range(7):stone('Ruda','Gold' if i%3==0 else 'Granit',o,(-.33+.22*(i%4),(-.13 if i<4 else .14),.72+q.uniform(0,.08)),(.18,.16,.15),q,.014,i)
o=asset('Gory-Wodospad');q=rn(44)
for x,y,r,h in [(-1.5,.2,.8,2.7),(1.5,.25,.82,2.9),(-.75,1.05,.8,3.1),(.8,1.05,.85,3.2),(0,1.0,.7,2.5),(-2.2,-.25,.5,1.3),(2.2,-.2,.52,1.5)]:block(o,x,y,r,h,'Granit',q,'Hala' if h<2 else 'Snieg',7,ch=.16)
patch(o,'Lod',0,-.75,1.7,1.0,q,.01,16,.03,.012,.1);patch(o,'Water',0,-.78,1.42,.78,q,.045,16,.01,0,.1)
fall=[(1.0,2.62),(.42,2.6),(.16,2.3),(.05,1.2),(-.02,.05)]
def sheet(k,w,dy,ln,off=0):
 P2=[(s*w*(1+.12*i/4)+off,y-dy,z) for i,(y,z) in enumerate(fall) for s in (-1,1)]
 mk('Kaskada',mesh('Kaskada',P2,[(i*2,i*2+2,i*2+3,i*2+1) for i in range(4)],False),k,o,line=ln)
sheet('Water',.62,0,0);sheet('Lod',.13,.05,0,-.3);sheet('Lod',.1,.05,0,.25);sheet('Snieg',.045,.07,0,-.02)
for x,y,s in [(-.6,-.12,.24),(-.25,-.22,.3),(.2,-.2,.32),(.58,-.1,.25),(0,-.42,.2)]:ball('Piana','Snieg',o,(x,y,.08),(s,s*.8,s*.62),.012,8)
for x,y in [(-1.6,-1.15),(1.55,-1.3),(.4,-1.75)]:stone('Brzeg','GranitB',o,(x,y,.06),(.32,.27,.24),q,.022,x)
o=asset('Gory-Brama-Skalna');q=rn(52)   # łuk nad traktem o szerokości 5,5
for s in (-1,1):
 for x,y,r,h in [(3.7,0,.95,3.0),(4.5,-.4,.6,1.4),(3.55,-.75,.5,1.1),(4.3,.6,.65,2.1)]:block(o,s*x,y,r,h,'Granit',q,'Snieg' if h<2.5 else None,7,ch=.15)
for i in range(9):
 a=pi*(i+.5)/9;x=cos(a)*3.45;z=2.75+sin(a)*1.35;stone('Sklepienie','Granit' if i%2 else 'GranitB',o,(x,q.uniform(-.1,.1),z),(.74,.68,.6),q,.03,q.random()*3)
 if 1<i<7:ball('Śnieg','Snieg',o,(x,.05,z+.5),(.55,.48,.14),.018,8,rings=(-35,0,40,75))
o=asset('Gory-Most-Kamienny');q=rn(6)   # ten sam rozmiar co Most: jezdnia wzdłuż X, szerokość 5,7
box('Podbudowa','GranitB',o,(0,0,-.08),(4.3,5.8,.2),line=.02)
for i in range(6):
 for j in range(7):box('Płyta',['Slab','GranitB','Slab'][q.randrange(3)],o,(-1.79+i*.715,-2.4+j*.8+(.0 if i%2 else .0),.04),(.67,.75,.08),(0,0,q.uniform(-.02,.02)),.0,.03)
for s in (-1,1):
 for i in range(6):box('Balustrada','Granit',o,(-1.79+i*.715,s*2.98,.28),(.68,.34,.46+q.uniform(-.05,.05)),(0,0,q.uniform(-.03,.03)),.02,.05)
 for x in (-2.05,2.05):block(o,x,s*2.98,.34,.86,'Granit',q,'Snieg',6,ch=.12)
o=asset('Gory-Schronisko')
box('Podmurówka','Granit',o,(0,0,.14),(2.7,2.0,.3),line=.024)
for i in range(4):box('Bal','Wood' if i%2 else 'Coat',o,(0,0,.4+i*.24),(2.5,1.8,.22),line=.014,bev=.06)
prism('Szczyt','Coat',o,[(-1.25,0),(1.25,0),(0,1.15)],-.88,.88,(0,0,1.24));gable(o,2.6,1.9,1.18,1.25,'Boot',.26,.12,cap='Snieg')
prism('Drzwi','Boot',o,arch(.5,.55,5),-.98,-.88,(-.5,0,.3),line=.014)
for x in (.45,):box('Okno','Flame',o,(x,-.92,.86),(.42,.06,.34),line=.018);box('Szpros','Boot',o,(x,-.96,.86),(.05,.05,.36),line=0)
box('Komin','GranitB',o,(.75,.35,2.1),(.36,.36,1.1),line=.022);box('Śnieg','Snieg',o,(.75,.35,2.68),(.42,.42,.1),line=.012,bev=.03)
for i in range(3):rod('Polano','Trunk',o,(1.42,-.5+i*.24,.12),(1.95,-.5+i*.24,.12),.11,.014,7)
o=asset('Gory-Straznica');q=rn(60)   # strażnica przełęczy: niczyja, częściowo zburzona
lat('Wieża','GranitB',o,(0,0,0),[(0,1.12),(.35,1.0),(1.9,.9),(2.05,1.05),(2.35,1.05)],10,.03,smooth=False)
for i in range(10):
 if i in (2,3,6):continue
 a=i*2*pi/10;box('Blanka','Granit',o,(cos(a)*.88,sin(a)*.88,2.52),(.4,.3,.38),(0,0,a+pi/2),.02);box('Śnieg','Snieg',o,(cos(a)*.88,sin(a)*.88,2.74),(.4,.32,.08),(0,0,a+pi/2),.01,.03)
lat('Wnętrze','Dark',o,(0,0,2.3),[(0,.76),(.06,.76)],10,0)
for i,(z,a) in enumerate([(.6,-1.2),(.95,-2.0),(1.4,-1.35),(1.3,-.6),(1.7,-2.2)]):box('Kamień','Granit',o,(cos(a)*.95,sin(a)*.95,z),(.36,.14,.22),(0,0,a+pi/2),.014)
prism('Drzwi','Wood',o,arch(.52,.6,5),-1.12,-.9,(0,0,.05),line=.016)
for x,y in [(1.15,-.55),(1.4,.1),(-1.2,-.6),(.85,-1.0)]:stone('Gruz','Granit',o,(x,y,.06),(.27,.22,.22),q,.02,x)
o=asset('Gory-Kopczyk');q=rn(70)   # kopiec kamieni z proporcem wskazuje szlak
for i,(s,z) in enumerate([(.46,.1),(.36,.4),(.28,.66),(.2,.87)]):stone('Kamień','Granit' if i%2 else 'GranitB',o,(q.uniform(-.04,.04),0,z),(s,s*.85,.2),q,.02,i)
rod('Żerdź','Wood',o,(.05,.08,0),(.12,.08,1.75),.035,.012,6);flag('Proporzec','Canvas',o,.13,1.55,.62,.3)
finish('Gory-01')
