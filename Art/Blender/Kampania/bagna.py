# Bagna kampanii:  blender -b -P Art/Blender/Kampania/bagna.py
import sys,os
sys.path.insert(0,os.path.dirname(os.path.abspath(__file__)))
from wspolne import *
start()

# ── Drzewa ────────────────────────────────────────────────────────────────
def roots(o,n,r,q,k='Kora',up=.55):
 for i in range(n):
  a=i*2*pi/n+q.uniform(-.25,.25);e=r*q.uniform(.8,1.15);m=(cos(a)*e*.5,sin(a)*e*.5,up*.42)
  rod('Korzeń',k,o,(cos(a)*.08,sin(a)*.08,up),m,.13,.016,6,.1);rod('Korzeń',k,o,m,(cos(a)*e,sin(a)*e,-.04),.1,.016,6,.045)
def moss(o,x,y,z,n,q,r=.4,lo=.35,hi=.75):
 # Porost zwisa z gałęzi pasmami zwężonymi ku dołowi.
 for i in range(n):
  h=q.uniform(lo,hi);a=-pi/2+(i+.5-n/2)*2.7/n+q.uniform(-.15,.15);u=x+cos(a)*r;v=y+sin(a)*r*.7
  lat('Porost','Porost',o,(u,v,z-h),[(0,.015),(h*.35,.07),(h,.085)],5,.01,smooth=False)
def cypress(name,seed,h,layers,big):
 o=asset(name);q=rn(seed);roots(o,6,.82*big,q,up=.7)
 lat('Pień','Kora',o,(0,0,0),[(0,.32*big),(.25,.27*big),(.8,.19*big),(h,.13*big)],10,.022,wob=lambda i,j:1+(.18 if i%2 else -.12)*(1-j*.3))
 for i,(z,x,y,s) in enumerate(layers):
  rod('Konar','Kora',o,(0,0,z-.35),(x*.8,y*.8,z),.08,.014,6,.05)
  ball('Korona','Olsza',o,(x,y,z+.1),(s*1.3,s*.95,s*.34),.028,9,(0,0,i*1.7),(-55,-10,28,68))
  moss(o,x,y,z+.06,6,q,s*1.08,.5,1.05)
cypress('Bagno-Cyprys-A',2,2.5,[(1.85,-.62,-.1,.62),(2.1,.66,.05,.66),(2.6,-.05,.1,.8),(1.6,.1,-.5,.45)],1)
cypress('Bagno-Cyprys-B',7,3.1,[(1.95,.7,-.1,.6),(2.35,-.68,.1,.7),(2.8,.45,.15,.62),(3.2,-.1,0,.72)],1.12)
o=asset('Bagno-Wierzba');q=rn(12);trunk(o,1.25,.24,'Kora',(0,.08,0));crown(o,[(0,0,1.75,.72),(.6,0,1.55,.52),(-.55,-.1,1.55,.54),(.05,-.4,1.45,.46)],'Mech',.028,9,.72)
for i in range(16):
 a=i*2*pi/16;h=q.uniform(.75,1.15);lat('Witki','Mech' if i%3 else 'Porost',o,(cos(a)*.95,sin(a)*.74-.08,1.62-h),[(0,.02),(h*.4,.1),(h,.13)],5,.014,smooth=False)
o=asset('Bagno-Martwe-Drzewo');q=rn(21);roots(o,5,.7,q,up=.45)
for i,(p,d) in enumerate([((0,0,0),(.12,0,.9)),((.12,0,.9),(-.06,.02,1.7)),((-.06,.02,1.7),(.16,0,2.45))]):rod('Pień','Kora',o,p,d,.22-.055*i,.02,7,.17-.055*i)
for p,m,d in [((.1,0,.85),(.62,-.1,1.25),(.72,-.12,1.8)),((-.02,0,1.5),(-.58,-.06,1.75),(-.92,-.1,1.62)),((0,0,1.8),(.42,.06,2.1),(.85,0,2.15)),((.62,-.1,1.25),(.95,-.16,1.32),(1.15,-.18,1.18))]:
 rod('Konar','Kora',o,p,m,.09,.014,6,.065);rod('Konar','Kora',o,m,d,.065,.014,6,.018)
moss(o,-.62,-.06,1.72,3,q,.16);moss(o,.62,.04,2.12,2,q,.14)
o=asset('Bagno-Kloda');q=rn(25);rod('Kłoda','Kora',o,(-1.15,.1,.22),(1.1,-.14,.24),.27,.022,9,.23);rod('Słoje','Coat',o,(1.09,-.14,.24),(1.13,-.144,.24),.18,.006,9);rod('Sęk','Kora',o,(-.3,0,.35),(-.42,-.05,.82),.08,.014,6,.05)
for x,s in [(-.7,.3),(.05,.36),(.62,.22)]:ball('Mech','Mech',o,(x,0-x*.1,.45),(s,.2,.09),.014,9,rings=(-40,0,40,75))
for x,z in [(-.5,.2),(-.34,.28),(.3,.22),(.46,.3)]:lat('Huba','Dachowka',o,(x,-.27-x*.1,z),[(0,.05),(.03,.12),(.06,.1)],8,.01)
o=asset('Bagno-Korzenie');q=rn(27)
for i in range(7):
 x=-.9+i*.3;y=q.uniform(-.25,.25);h=q.uniform(.4,.8);m=(x+q.uniform(-.1,.25),y+.05,h);rod('Korzeń','Kora',o,(x-.25,y-.2,-.03),m,.1,.016,6,.085);rod('Korzeń','Kora',o,m,(x+.42,y+q.uniform(-.1,.3),-.03),.085,.016,6,.06)

# ── Rośliny i podmokły grunt ──────────────────────────────────────────────
def tuft(o,x,y,s,q,k='Szuwar',n=9,line=.006):
 blades(o,k,[(x+q.uniform(-.2,.2)*s,y+q.uniform(-.12,.12)*s,(i-n/2+.5)*.11*s,0,q.uniform(.4,.72)*s) for i in range(n)],.045*s,line)
o=asset('Bagno-Kepa-A');q=rn(31);ball('Kępa','Mech',o,(0,0,.0),(.5,.4,.26),.02,10,rings=(-5,25,55,80));tuft(o,0,.0,1.0,q)
o=asset('Bagno-Kepa-B');q=rn(33)
for x,y,s in [(-.35,.05,.44),(.36,-.12,.36),(.1,.32,.3)]:ball('Kępa','Mech' if x<0 else 'Torf',o,(x,y,0),(s,s*.8,s*.5),.02,10,rings=(-5,25,55,80));tuft(o,x,y,s*1.9,q,n=6)
o=asset('Bagno-Tatarak');q=rn(35);tuft(o,0,0,1.75,q,'Szuwar',11,.008);tuft(o,.3,-.12,1.2,q,'Reed',6,.008)
for x,h in [(-.32,1.05),(-.05,1.42),(.2,1.2),(.45,.95)]:rod('Łodyga','Szuwar',o,(x,.04,0),(x*1.25,.04,h),.02,.006,5);lat('Pałka','Cattail',o,(x*1.25,.04,h-.32),[(0,.025),(.03,.072),(.29,.072),(.33,.02)],7,.012)
def pads(o,q,items,flowers):
 for x,y,r in items:lat('Liść','Mech' if r<.24 else 'Olsza',o,(x,y,.03),[(0,r),(.022,r)],11,.01,(0,0,q.uniform(0,6)),wob=lambda i,j:.3 if i==2 else 1)
 for x,y in flowers:
  lat('Kwiat','Lilia',o,(x,y,.055),[(0,.06),(.1,.17)],12,.01,smooth=False,wob=lambda i,j:1.12 if i%2 else .62);ball('Środek','Platki',o,(x,y,.12),(.055,.055,.045),0,6,rings=(-60,0,60))
o=asset('Bagno-Lilie');pads(o,rn(37),[(0,0,.32),(.56,.16,.24),(.2,-.38,.2),(-.44,-.2,.22),(-.32,.32,.17)],[(.05,.02),(.55,.16)])
o=asset('Bagno-Oczko');q=rn(39)   # sadzawka do ustawienia na lądzie
patch(o,'Torf',0,0,1.75,1.2,q,.006,18,.012,0,.1);patch(o,'Ton',0,0,1.52,1.0,q,.02,18,.01,0,.09);patch(o,'Polysk',-.35,.2,.6,.24,q,.032,12,.004,0,.12)
pads(o,q,[(.5,-.2,.24),(.86,.1,.17),(-.7,-.34,.2)],[(.5,-.2)]);tuft(o,-1.35,.45,1.0,q,n=7);tuft(o,1.35,.5,.85,q,n=6)
o=asset('Bagno-Oczko-Male');q=rn(40);patch(o,'Torf',0,0,.95,.66,q,.006,14,.012,0,.12);patch(o,'Ton',0,0,.78,.52,q,.02,14,.01,0,.1);patch(o,'Polysk',.15,.1,.28,.12,q,.032,10,.004,0,.12)
o=asset('Bagno-Bable');q=rn(41)
for x,y,s in [(0,0,.17),(.3,-.08,.11),(-.24,-.12,.09),(.12,.24,.08),(-.14,.2,.06)]:ball('Bąbel','Ognik',o,(x,y,s*.3),(s,s,s*.85),.012,8);ball('Błysk','Light',o,(x-s*.3,y-s*.4,s*.85),s*.2,0,5,rings=(-60,0,60))
o=asset('Bagno-Grzyby');q=rn(43)
for x,y,s in [(0,0,1),(.28,-.1,.72),(-.24,-.12,.6),(.06,.26,.5)]:rod('Nóżka','Kreda',o,(x,y,0),(x+.03,y,.3*s),.06*s,.01,6);lat('Kapelusz','Dachowka',o,(x+.03,y,.26*s),[(0,.22*s),(.05*s,.21*s),(.17*s,.06*s)],9,.014);ball('Plamka','Kreda',o,(x-.03,y-.08*s,.38*s),.045*s,0,5,rings=(-60,0,60))
o=asset('Bagno-Menhir');q=rn(45);block(o,0,0,.42,1.7,'Omszaly',q,'Mech',6,ry=.34,lean=.12,ch=.12);block(o,.62,-.18,.28,.7,'Omszaly',q,'Mech',6,lean=.16,ch=.1);tuft(o,-.5,-.25,.8,q,n=6)
o=asset('Bagno-Ruina');q=rn(47)   # zatopiona świątynia: kolumny i kawałek fryzu
for x,h,l in [(-1.1,1.5,.1),(0,1.05,-.14),(1.05,1.75,.06)]:
 a=root('Kolumna',(x,0,-.05),o);a.rotation_euler=(l*.5,l,0);box('Baza','Omszaly',a,(0,0,.1),(.72,.72,.24),line=.022);lat('Trzon','Omszaly',a,(0,0,.2),[(0,.27),(h*.5,.25),(h,.24)],9,.022,wob=lambda i,j:1.04 if i%2 else .95)
 ball('Mech','Mech',a,(.02,0,h+.2),(.26,.25,.1),.014,8,rings=(-30,0,40,75))
box('Fryz','Omszaly',o,(.35,-.7,.14),(1.3,.36,.32),(.06,-.1,.35),.022,.05);ball('Mech','Mech',o,(.1,-.76,.32),(.34,.17,.07),.012,8,rings=(-30,0,40,75))

# ── Ludzie bagien ─────────────────────────────────────────────────────────
o=asset('Bagno-Most');q=rn(51)   # rozmiar jak Most: jezdnia wzdłuż X, szerokość 5,7
planks(o,-2.15,2.15,5.7,['Stare','Stare','Kora'],q,tilt=.022)
for s in (-1,1):
 y=s*2.93;box('Belka','Kora',o,(0,y,0),(4.4,.16,.2),line=.018)
 for i in range(4):
  x=-2.03+i*1.353;h=q.uniform(.85,1.2);rod('Pal','Kora',o,(x,y,-.3),(x+q.uniform(-.07,.07),y+q.uniform(-.05,.05),h-.2),.12,.018,7,.1)
  ball('Mech','Mech',o,(x,y,h-.2),(.14,.14,.06),.01,7,rings=(-40,0,45,80))
 for i in range(3):
  x=-2.03+i*1.353;pts=[(x+1.353*t,y,.62-.34*sin(pi*t)*.6) for t in (0,.33,.67,1)]
  for p,d in zip(pts,pts[1:]):rod('Lina','Strzecha',o,p,d,.032,.01,5)
def pier(o,x0,x1,w,q,posts):
 planks(o,x0,x1,w,['Stare','Stare','Kora'],q,.24,size=.32,tilt=.025)
 for x in posts:
  for s in (-1,1):rod('Pal','Kora',o,(x,s*w*.46,-.1),(x,s*w*.46+.02,.5),.08,.014,6)
o=asset('Bagno-Pomost');pier(o,-1.5,1.5,1.35,rn(53),(-1.3,0,1.3))
o=asset('Bagno-Pomost-Koniec');q=rn(55);pier(o,-1.5,1.0,1.35,q,(-1.3,0));planks(o,.9,2.3,2.2,['Stare','Kora'],q,.24,size=.34,tilt=.02)
for x in (1.05,2.15):
 for s in (-1,1):rod('Pal','Kora',o,(x,s*1.05,-.1),(x,s*1.05,.62),.09,.014,6)
rod('Słup','Kora',o,(2.15,1.05,.5),(2.15,1.05,1.5),.06,.014,6);rod('Ramię','Kora',o,(2.15,1.05,1.45),(1.8,1.05,1.5),.04,.01,5);lantern(o,1.8,1.05,1.2,'Ognik',hood='Kora')
o=asset('Bagno-Chata');q=rn(57)
for x in (-1.0,0,1.0):
 for y in (-.8,.8):rod('Pal','Kora',o,(x*1.05,y*1.05,-.1),(x,y,.8),.1,.016,7)
planks(o,-1.45,1.45,2.35,['Stare','Kora'],q,.82,size=.34);box('Ściany','Stare',o,(0,.18,1.35),(2.0,1.45,1.0),line=.024)
for x in (-.98,-.33,.33,.98):box('Słup','Kora',o,(x,-.57,1.35),(.1,.08,1.0),line=.01)
prism('Szczyt','Stare',o,[(-1.0,0),(1.0,0),(0,.95)],-.53,.88,(0,0,1.84));gable(o,2.1,1.7,1.8,1.05,'Strzecha',.32,.2,(0,.12),.028)
for s,x in [(-1,-.6),(1,.72)]:ball('Mech','Mech',o,(x,-.3+.3*s,2.22+(.12 if s<0 else 0)),(.32,.4,.1),.014,8,(0,s*.7,0),(-40,0,40,75))
prism('Drzwi','Dark',o,arch(.5,.55,5),-.62,-.52,(-.05,0,.88),line=.014);box('Okno','Ognik',o,(.64,-.57,1.4),(.3,.06,.28),line=.016)
for s in (-1,1):rod('Drabina','Kora',o,(-.05+s*.2,-1.7,0),(-.05+s*.2,-1.15,.9),.04,.012,5)
for i in range(4):rod('Szczebel','Kora',o,(-.27,-1.6+i*.13,.17+i*.2),(.17,-1.6+i*.13,.17+i*.2),.03,.008,5)
lantern(o,1.25,-1.05,1.3,'Ognik',hood='Kora');rod('Słup','Kora',o,(1.4,-1.05,.8),(1.4,-1.05,1.6),.045,.012,6);rod('Ramię','Kora',o,(1.42,-1.05,1.56),(1.22,-1.05,1.56),.03,.008,5)
o=asset('Bagno-Lodka')
hull=[(-1.1,0),(-.72,.36),(0,.46),(.72,.36),(1.1,0)];P2=[]
for k,(sx,sz) in enumerate([(.86,.0),(1.0,.36),(.9,.36),(.78,.12)]):
 for x,y in hull+[(x,-y) for x,y in hull[3:0:-1]]:P2.append((x*sx,y*sx,sz+(.1*abs(x)**2 if k in(1,2) else 0)))
N=8;mk('Kadłub',mesh('Kadłub',P2,[(j*N+i,j*N+(i+1)%N,(j+1)*N+(i+1)%N,(j+1)*N+i) for j in range(3) for i in range(N)]+[tuple(range(N))[::-1],tuple(range(3*N,4*N))]),'Stare',o,line=.022)
for x in (-.42,.32):box('Ławka','Kora',o,(x,0,.27),(.2,.74,.06),line=.012)
rod('Wiosło','Wood',o,(-.7,-.5,.42),(.75,.22,.44),.03,.01,5);box('Pióro','Wood',o,(.86,.28,.44),(.34,.17,.04),(0,0,.46),.012)
o=asset('Bagno-Sieci')
for s in (-1,1):rod('Słup','Kora',o,(s*.95,0,0),(s*.9,0,1.35),.06,.014,6)
rod('Żerdź','Kora',o,(-1.05,0,1.25),(1.05,0,1.25),.045,.012,6)
for i in range(8):
 x=-.77+i*.22;rod('Sieć','Strzecha',o,(x,-.03,1.22),(x+.05,-.05,.32+.12*abs(sin(i*1.9))),.016,.004,4)
for z in (.55,.78,1.02):rod('Sieć','Strzecha',o,(-.78,-.05,z),(.8,-.05,z-.03),.014,.004,4)
for x in (-.45,.1,.6):ball('Ryba','Steel',o,(x,-.1,.92),(.07,.05,.18),.012,7)
o=asset('Bagno-Totem');rod('Pal','Kora',o,(0,0,0),(0,0,1.7),.13,.018,8,.1);rod('Poprzeczka','Kora',o,(-.55,0,1.3),(.55,0,1.36),.055,.014,6)
ball('Czaszka','Horn',o,(0,-.06,1.82),(.27,.25,.24),.02,9);box('Pysk','Horn',o,(0,-.27,1.68),(.2,.22,.17),line=.016,bev=.04)
for s in (-1,1):
 ball('Oczodół','Dark',o,(s*.1,-.27,1.84),(.055,.05,.06),0,6,rings=(-60,0,60));rod('Róg','Horn',o,(s*.2,0,1.93),(s*.5,0,2.12),.065,.014,6,.045);rod('Róg','Horn',o,(s*.5,0,2.12),(s*.55,0,2.4),.045,.014,6,.01)
 lat('Wstęga','Lilia' if s<0 else 'Strzecha',o,(s*.45,-.02,.78),[(0,.02),(.14,.07),(.5,.05)],5,.01,smooth=False)
o=asset('Bagno-Latarnia');rod('Słup','Kora',o,(0,0,-.05),(.08,0,1.25),.08,.016,6,.06);rod('Ramię','Kora',o,(.08,0,1.2),(.42,0,1.36),.045,.012,5);rod('Lina','Strzecha',o,(.4,0,1.35),(.4,0,1.14),.014,.004,4);lantern(o,.4,0,.9,'Ognik',1.3,'Kora');ball('Mech','Mech',o,(0,-.02,.04),(.24,.2,.13),.014,8)
finish('Bagna-01')
