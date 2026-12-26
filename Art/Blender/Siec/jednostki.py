# Wojsko Sieci:  blender -b -P Art/Blender/Siec/jednostki.py -- [początki nazw]
# Dwa rodzaje: bladzi, zmęczeni ludzie z kablami w plecach oraz maszyny z ołowiu i rdzy. Wszystko, co żyje, świeci zielenią ekranu.
import sys,os
sys.path.insert(0,os.path.join(os.path.dirname(os.path.abspath(__file__)),'..'))
from wspolne import *
home(__file__)
def cable(o,pts,w=.035,k='Cable'):path(o,pts,k,w,w,.01,6)
def plug(o,p,s=.06,rot=(0,0,0),k='Rust'):lat('Wtyk',k,o,p,[(0,s),(s*1.4,s),(s*1.5,s*.6),(s*2,s*.55)],8,.01,rot,smooth=False)
def lamp(o,p,s,k='Screen',line=.009):ball('Lampka',k,o,p,s,line,8)
def bolts(o,pts,s=.03,k='Iron'):
 for p in pts:ball('Nit',k,o,p,s,.006,6)
def pipe(o,a,d,w,k='Lead',line=.014):rod('Rura',k,o,a,d,w,line,9);ball('Kołnierz',k,o,d,w*1.25,line,8)
def tired(h,s=.2,hair=None):
 # Podkrążone oczy, jedno zastąpione ekranikiem.
 ball('Głowa','Pale',h,(0,0,0),(s,s*.95,s*1.04),.018,11)
 for q in (-1,1):ball('Sińce','Meat',h,(q*s*.38,-s*.84,-s*.08),(s*.24,s*.1,s*.17),0,8)
 ball('Oko','White',h,(-s*.38,-s*.9,.0),(s*.17,s*.1,s*.09),0,7);ball('Źrenica','Dark',h,(-s*.38,-s*.98,-.0),(s*.07,s*.05,s*.08),0,6)
 lat('Okular','Lead',h,(s*.38,-s*.78,0),[(0,s*.3),(s*.3,s*.27)],9,.01,(rad(90),0,0),False);ball('Szkło','Screen',h,(s*.38,-s*1.08,0),(s*.2,s*.06,s*.2),0,8)
 box('Usta','Dark',h,(0,-s*.93,-s*.5),(s*.4,s*.08,s*.07),line=0,bev=0)
def tail(c,z,l=.5):
 # Kable z karku wloką się po ziemi.
 for x in (-.09,0,.09):cable(c,[(x,.1,z),(x*2,.34,z*.75),(x*2.6,.42+l*.2,z*.3),(x*3.2,.42+l,.05)],.028)

# ── Podłączony: szpitalna koszula, pałka z klucza ─────────────────────────
def b_podlaczony(r):
 c=root('Ciało',(0,0,0),r);feet(r,.12,(.085,.15,.06),'Pale',h=.3);torso(c,'Pale',.2,.34,.84);skirt(c,'Team',.62,.25,.32,wave=.06);lat('Koszula','Team',c,(0,0,.6),[(0,.23),(.14,.24),(.25,.13)],11,.015);lat('Pas','Cable',c,(0,0,.52),[(0,.225),(.05,.23)],11,.009,smooth=False)
 plug(c,(0,.17,.78),.06,(rad(-90),0,0));tail(c,.76,.3);lamp(c,(.08,-.225,.7),.035)
 h=root('Głowa',(0,-.05,.98),c);tired(h,.2);lat('Obręcz','Iron',h,(0,0,.07),[(-.025,.205),(.035,.2)],10,.01,smooth=False)
 for x in (-.1,.0,.1):cable(h,[(x,.02,.18),(x*1.4,.12,.3),(x*1.1,.24,.12)],.022)
 p=arm(c,'P',(-.3,-.16,.52),.24,.05,.07,'Pale');p.rotation_euler.x=.45;rod('Klucz','Iron',p,(0,0,-.1),(0,0,.42),.034,.012,6);prism('Klucz','Iron',p,[(-.1,0),(.1,0),(.13,.16),(.05,.2),(.045,.08),(-.045,.08),(-.05,.2),(-.13,.16)],-.035,.035,(0,0,.4),line=.012)
 arm(c,'L',(.29,-.12,.5),.24,.05,.07,'Pale')
def p_tired(N,t,k,hit):
 step(N,t,hit,k,.07,.14,.03,.12);N['Głowa'].rotation_euler.y+=.12*sin(t+.8)*(not hit);N['Ciało'].rotation_euler.x+=.08
unit('Podlaczony',b_podlaczony,both(p_tired,hits(1.3)))

# ── Nadajnik: człowiek z masztem na plecach, strzela sygnałem ─────────────
def b_nadajnik(r):
 c=root('Ciało',(0,0,0),r);feet(r,.12,(.085,.15,.06),'Pale',h=.3);torso(c,'Pale',.19,.34,.82);skirt(c,'Team',.6,.24,.28,wave=.06);lat('Koszula','Team',c,(0,0,.58),[(0,.22),(.14,.23),(.25,.13)],11,.015)
 box('Skrzynka','Lead',c,(0,.24,.68),(.34,.18,.36),line=.016);lamp(c,(-.09,.13,.9),.04);lamp(c,(.09,.13,.9),.04,'Amber')
 rod('Maszt','Iron',c,(0,.26,.84),(0,.26,1.62),.03,.012,6,.018)
 for z,w in ((1.2,.26),(1.36,.2),(1.5,.13)):rod('Antena','Iron',c,(-w,.26,z),(w,.26,z),.018,.009,5)
 lamp(c,(0,.26,1.66),.06);tail(c,.6,.25)
 h=root('Głowa',(0,-.06,.96),c);tired(h,.19)
 for q in (-1,1):lat('Słuchawka','Rust',h,(q*.17,0,0),[(-.03,.09),(.05,.08)],9,.011,(0,q*rad(90),0),False)
 path(h,[(-.18,0,.04),(-.13,0,.19),(.13,0,.19),(.18,0,.04)],'Iron',.022,.022,.009,6)
 l=arm(c,'L',(.24,-.3,.62),.2,.048,.066,'Pale');lat('Talerz','Lead',l,(0,-.1,.04),[(0,.05),(.05,.16),(.12,.23),(.125,.2)],12,.013,(rad(90),0,0),False);lat('Pole','Screen',l,(0,-.17,.04),[(0,.15),(.01,.15)],12,0,(rad(90),0,0),False);rod('Igła','Iron',l,(0,-.12,.04),(0,-.34,.04),.016,.008,5);lamp(l,(0,-.35,.04),.035)
 arm(c,'P',(-.2,-.24,.56),.2,.048,.066,'Pale')
unit('Nadajnik',b_nadajnik,both(p_tired,shoot))

# ── Tłocznik: prasa na dwóch nogach, wali tłokiem ─────────────────────────
def machine_legs(r,x,k='Lead',s=1,h=.5):
 for q,n in ((-1,'P'),(1,'L')):
  g=root('Stopa.'+n,(q*x,0,.08*s),r);box('Stopa',k,g,(0,-.05*s,-.01),(.26*s,.42*s,.15*s),line=.018,bev=.04);rod('Siłownik','Iron',g,(0,.03,.04),(-q*.03,.02,h),.065*s,.014,7);rod('Osłona','Rust',g,(0,.03,.03),(0,.03,h*.55),.1*s,.014,8)
def b_tlocznik(r):
 c=root('Ciało',(0,0,0),r);machine_legs(r,.27);box('Kadłub','Lead',c,(0,.02,.82),(.84,.62,.66),line=.024,bev=.09);box('Pokrywa','Team',c,(0,.02,1.18),(.9,.66,.16),line=.02,bev=.05);box('Pas','Rust',c,(0,-.0,.56),(.88,.66,.1),line=.014,bev=.02)
 lat('Wizjer','Iron',c,(-.14,-.3,.92),[(0,.16),(.08,.15)],12,.013,(rad(90),0,0),False);lamp(c,(-.14,-.4,.92),(.11,.04,.11),line=0);bolts(c,[(x,-.33,z) for x in (-.36,.36) for z in (.62,1.04)])
 for i in range(3):box('Żebro','Dark',c,(.2,-.31,.8+.09*i),(.24,.03,.035),line=0,bev=0)
 for q in (-1,1):pipe(c,(q*.24,.26,1.16),(q*.24,.3,1.52),.075,'Rust');lat('Wydech','Dark',c,(q*.24,.3,1.58),[(0,.06),(.02,.06)],8,0)
 p=root('Dłoń.P',(-.62,-.2,.74),c);ball('Przegub','Iron',c,(-.5,.02,.96),.16,.016,9);rod('Cylinder','Rust',p,(.08,.24,.2),(0,-.04,.02),.13,.017,9);rod('Tłok','Iron',p,(0,-.02,.03),(-.01,-.22,-.06),.07,.013,8);box('Młot','Lead',p,(-.01,-.3,-.09),(.38,.22,.38),(rad(24),0,0),.02,.05);box('Zderzak','Team',p,(-.01,-.4,-.13),(.3,.05,.3),(rad(24),0,0),.012,.02)
 l=root('Dłoń.L',(.6,-.16,.7),c);ball('Przegub','Iron',c,(.5,.02,.96),.16,.016,9);rod('Ramię','Rust',l,(-.08,.2,.24),(0,0,.02),.1,.015,8)
 for q in (-1,1):path(l,[(q*.03,0,0),(q*.12,-.1,-.08),(q*.04,-.24,-.12)],'Iron',.05,.03,.012,6)
def p_machine(N,t,k,hit):
 step(N,t,hit,k,.1,.16,.05,.05);c=N['Ciało'];c.location.z+=.012*sin(6*t)*(not hit)
unit('Tlocznik',b_tlocznik,both(p_machine,hits(.5)))

# ── Miotacz Sieci: cewka na trójnogu, ciska siecią prądu ──────────────────
def b_miotacz(r):
 c=root('Ciało',(0,0,0),r);lat('Kadłub','Lead',c,(0,0,0),[(.34,.22),(.44,.34),(.66,.36),(.76,.24)],12,.02,smooth=False);lat('Pas','Team',c,(0,0,.5),[(0,.37),(.12,.375)],12,.014,smooth=False);lamp(c,(0,-.36,.56),(.09,.04,.09))
 lat('Rdzeń','Iron',c,(0,.02,.74),[(0,.12),(.62,.09)],9,.014)
 for i in range(5):lat('Zwój','Copper',c,(0,.02,.82+.1*i),[(-.03,.2-.02*i),(.03,.2-.02*i)],12,.011)
 ball('Kula','Screen',c,(0,.02,1.44),.17,.016,11);ball('Blask','Light',c,(-.05,-.12,1.5),(.05,.02,.06),0,6)
 for i in range(3):a=i*2*pi/3+pi/2;path(c,[(cos(a)*.18,.02+sin(a)*.18,1.24),(cos(a)*.34,.02+sin(a)*.34,1.42),(cos(a)*.22,.02+sin(a)*.22,1.64)],'Rust',.045,.012,.012,6)
 for i,(x,y) in enumerate(((-.3,-.24),(.3,-.24),(0,.36))):
  g=root('Noga%d'%i,(x*1.3,y*1.3,.05),r);path(g,[(-x*.75,-y*.75,.4),(x*.12,y*.12,.42),(0,0,0)],'Iron',.06,.04,.013,7);ball('Stopka','Lead',g,(0,-.02,-.01),(.09,.11,.05),.011,7)
 for q,n in ((-1,'P'),(1,'L')):
  g=root('Dłoń.'+n,(q*.44,-.24,.72),c);rod('Ramię','Iron',g,(-q*.12,.2,-.06),(0,0,0),.05,.012,7)
  for s in (-1,0,1):path(g,[(0,0,0),(s*.09,-.12,.05),(s*.05,-.24,.02)],'Rust',.03,.012,.009,5)
  lamp(g,(0,-.14,.02),.05)
def p_tripod(N,t,k,hit):
 for i in range(3):
  g=N['Noga%d'%i]
  if not hit:g.location.y-=.13*sin(t+i*2.1);g.location.z+=.09*max(0,cos(t+i*2.1))
 N['Ciało'].location.z+=.03*sin(2*t)
unit('Miotacz-Sieci',b_miotacz,both(p_tripod,cast))

# ── Oko: latająca kamera ──────────────────────────────────────────────────
def b_oko(r):
 c=root('Ciało',(0,0,.36),r);ball('Kula','Lead',c,(0,0,.3),(.34,.34,.33),.022,13);lat('Osłona','Team',c,(0,.03,.3),[(.0,.36),(.14,.33),(.27,.21),(.33,.05)],13,.017);lat('Obręcz','Rust',c,(0,-.2,.3),[(0,.26),(.1,.25)],14,.015,(rad(90),0,0),False)
 ball('Białko','White',c,(0,-.24,.3),(.22,.12,.22),.0,12);ball('Tęczówka','Screen',c,(0,-.33,.3),(.13,.05,.13),0,11);ball('Źrenica','Dark',c,(0,-.372,.3),(.055,.03,.075),0,8)
 for i in range(5):x=(i-2)*.11;g=root('Kabel%d'%i,(x,.06,.02),c);l=.5-.06*abs(i-2);cable(g,[(0,0,.04),(x*.4,.08,-l*.4),(x*.2,.02,-l*.75),(x*.6,.1,-l)],.026);lamp(g,(x*.6,.1,-l-.02),.034,'Screen' if i%2 else 'Amber')
 def w(g,q):
  rod('Wysięgnik','Iron',g,(0,0,0),(q*.32,0,.06),.035,.012,6);lat('Obręcz','Rust',g,(q*.52,0,.06),[(-.05,.27),(.05,.27)],14,.014,smooth=False);lat('Wnętrze','Dark',g,(q*.52,0,.075),[(0,.23),(.02,.23)],12,0)
  for a in (.4,.4+pi/2):box('Śmigło','Iron',g,(q*.52,0,.12),(.44,.07,.02),(0,0,a),.009,0)
  ball('Piasta','Team',g,(q*.52,0,.13),.055,.01,7)
 wings(c,w,.28,.36)
def p_eye(N,t,k,hit):
 fly(N,t,k*.7,hit,.12,2)
 for i in range(5):N['Kabel%d'%i].rotation_euler.x+=.25*sin(2*t+i*.9)-.3*max(k,0)
unit('Oko',b_oko,p_eye)

# ── Nadzorca: bohater, człowiek wrośnięty w pancerz sterowniczy ───────────
def b_nadzorca(r):
 c=root('Ciało',(0,0,0),r);machine_legs(r,.24,'Lead',.95,.46);lat('Kaftan','Team',c,(0,0,0),[(.32,.4),(.44,.38),(.74,.34),(1.0,.36),(1.14,.2)],12,.021,smooth=False,wob=lambda i,j:1+.06*(i%2)*(j<1));lat('Pas','Rust',c,(0,0,.58),[(0,.39),(.1,.385)],12,.013,smooth=False)
 prism('Pulpit','Lead',c,[(-.22,-.16),(.22,-.16),(.26,.14),(-.26,.14)],-.42,-.32,(0,0,.88),line=.015);box('Ekran','Screen',c,(0,-.43,.9),(.3,.02,.16),line=.008,bev=0);box('Kreska','Dark',c,(-.04,-.445,.91),(.14,.01,.025),line=0,bev=0)
 for q in (-1,1):ball('Naramiennik','Lead',c,(q*.42,.02,1.04),(.2,.22,.17),.018,10);lamp(c,(q*.46,-.16,1.06),.045,'Amber')
 # Wieniec kabli i trzy macki z oczami
 for i in range(3):x=(i-1)*.5;cable(c,[(x*.3,.22,1.0),(x*.9,.46,1.3),(x*1.1,.3,1.72-.1*abs(i-1)),(x*1.15,.06,1.7-.1*abs(i-1))],.045,'Cable');lat('Obiektyw','Lead',c,(x*1.15,.08,1.7-.1*abs(i-1)),[(0,.075),(.13,.09)],9,.012,(rad(90),0,0),False);lamp(c,(x*1.15,-.06,1.7-.1*abs(i-1)),(.065,.025,.065),line=0)
 h=root('Głowa',(0,-.08,1.28),c);tired(h,.22);lat('Hełm','Iron',h,(0,.04,.04),[(0,.24),(.12,.22),(.21,.11),(.24,.02)],11,.016,smooth=False);lat('Kryza','Rust',h,(0,.02,-.2),[(0,.2),(.07,.24)],11,.012,smooth=False)
 for a in range(5):q=(a-2)*.09;plug(h,(q,.06,.24-.03*abs(a-2)),.028,(0,q*3,0),'Copper')
 p=arm(c,'P',(-.52,-.2,.7),.34,.07,.09,'Pale','Lead');rod('Berło','Iron',p,(0,0,-.5),(0,0,.5),.04,.013,7);lat('Cewka','Copper',p,(0,0,.4),[(0,.1),(.05,.13),(.12,.13),(.18,.09)],10,.012);lamp(p,(0,0,.68),.13);
 for i in range(3):a=i*2*pi/3;path(p,[(cos(a)*.07,sin(a)*.07,.56),(cos(a)*.18,sin(a)*.18,.7),(cos(a)*.1,sin(a)*.1,.88)],'Iron',.03,.01,.01,5)
 l=arm(c,'L',(.52,-.24,.72),.34,.07,.09,'Pale','Lead');cable(l,[(.02,.04,.04),(.1,.2,-.2),(.02,.4,-.34)],.03)
unit('Nadzorca',b_nadzorca,both(p_machine,cast))

# ── Blaszak: puszka z nogami, następca Podłączonego ───────────────────────
def b_blaszak(r):
 c=root('Ciało',(0,0,0),r);machine_legs(r,.16,'Lead',.62,.32);lat('Puszka','Iron',c,(0,0,0),[(.28,.25),(.32,.28),(.84,.28),(.9,.24)],12,.02,smooth=False);lat('Etykieta','Team',c,(0,0,.44),[(0,.288),(.26,.288)],12,.012,smooth=False);bolts(c,[(cos(a)*.29,sin(a)*.29,.78) for a in (-2.4,-1.9,-1.2,-.7)])
 h=root('Głowa',(0,-.02,.92),c);lat('Kopuła','Lead',h,(0,0,0),[(0,.22),(.12,.2),(.2,.12),(.23,.02)],11,.017);box('Szczelina','Dark',h,(0,-.19,.07),(.26,.05,.07),line=0,bev=0);eyes(h,.06,-.215,.07,.035,'Screen',None);rod('Czułek','Iron',h,(0,0,.2),(.05,.02,.4),.012,.008,5);lamp(h,(.05,.02,.42),.04,'Amber')
 p=arm(c,'P',(-.36,-.18,.56),.2,.055,.07,'Iron','Rust');p.rotation_euler.x=.3;lat('Piła','Lead',p,(0,-.06,.3),[(-.025,.2),(.025,.2)],14,.013,(0,rad(90),0),False,wob=lambda i,j:1+.2*(i%2));rod('Drążek','Iron',p,(0,0,-.05),(0,-.04,.3),.032,.011,6)
 l=arm(c,'L',(.36,-.2,.56),.2,.055,.07,'Iron','Rust');box('Pokrywa','Team',l,(0,-.1,.04),(.34,.05,.42),line=.016,bev=.04);bolts(l,[(x,-.13,z) for x in (-.11,.11) for z in (-.1,.18)],.025)
unit('Blaszak',b_blaszak,both(p_machine,hits(1.2)))

# ── Automat: działko na czterech łapach, następca Nadajnika ───────────────
def b_automat(r):
 c=root('Ciało',(0,0,0),r);lat('Podstawa','Lead',c,(0,0,0),[(.36,.2),(.44,.3),(.54,.28)],10,.018,smooth=False)
 g=root('Wieżyczka',(0,0,.54),c);box('Wieżyczka','Lead',g,(0,.04,.18),(.46,.5,.32),line=.02,bev=.08);box('Pancerz','Team',g,(0,.05,.37),(.42,.44,.1),line=.015,bev=.04);lamp(g,(0,-.22,.26),(.07,.03,.07))
 for q in (-1,1):rod('Lufa','Iron',g,(q*.13,-.16,.12),(q*.13,-.66,.14),.06,.013,8);lat('Tłumik','Rust',g,(q*.13,-.6,.14),[(0,.08),(.14,.08)],8,.012,(rad(90),0,0),False);lat('Skrzynka','Rust',g,(q*.3,.06,.16),[(-.12,.11),(.12,.11)],8,.013,(rad(90),0,0),False)
 for i,(x,y) in enumerate(((-.3,-.26),(.3,-.26),(-.3,.3),(.3,.3))):
  k=root('Noga%d.%s'%(i//2,'PL'[i%2]),(x*1.25,y*1.25,.04),r);path(k,[(-x*.7,-y*.7,.4),(x*.1,y*.1,.46),(0,0,0)],'Iron',.06,.035,.013,7);ball('Stopka','Lead',k,(0,-.02,-.01),(.08,.1,.05),.01,7)
def p_gun(N,t,k,hit):
 crawl(N,t,k*.2,hit,['Noga0.P','Noga0.L','Noga1.P','Noga1.L'],.08,.13);g=N['Wieżyczka'];u,q=max(-k,0),max(k,0)
 if hit:g.location.y+=.16*q-.05*u;g.rotation_euler.x-=.14*q
 else:g.rotation_euler.z+=.18*sin(t)
unit('Automat',b_automat,p_gun)

# ── Kolos Sieci: maszyna złożona z maszyn ─────────────────────────────────
def b_kolos(r):
 c=root('Ciało',(0,0,0),r);machine_legs(r,.42,'Lead',1.5,.86);box('Miednica','Iron',c,(0,0,.92),(.8,.56,.26),line=.022,bev=.06);box('Kadłub','Lead',c,(0,.04,1.5),(1.2,.84,.86),line=.03,bev=.14);box('Pokrywa','Team',c,(0,.06,2.0),(1.28,.86,.2),line=.024,bev=.07);box('Pas','Rust',c,(0,.02,1.14),(1.24,.88,.13),line=.018,bev=.03)
 # Trzy oczy po trzech dawnych maszynach
 for x,z,s in ((-.3,1.62,.19),(.24,1.7,.14),(.06,1.36,.11)):lat('Wizjer','Iron',c,(x,-.36,z),[(0,s*1.3),(.1,s*1.2)],12,.015,(rad(90),0,0),False);lamp(c,(x,-.47,z),(s,.04,s),line=0)
 for q in (-1,1):
  pipe(c,(q*.38,.34,1.96),(q*.4,.4,2.5),.1,'Rust');lat('Wydech','Dark',c,(q*.4,.4,2.61),[(0,.08),(.02,.08)],8,0);ball('Bark','Iron',c,(q*.76,.04,1.72),(.28,.3,.27),.022,11);box('Naramiennik','Team',c,(q*.82,.04,1.98),(.5,.56,.14),(0,q*.25,0),.02,.05);cable(c,[(q*.6,.3,1.7),(q*.7,.6,1.4),(q*.3,.52,1.0)],.05)
 p=root('Dłoń.P',(-1.02,-.26,1.0),c);rod('Ramię','Rust',p,(.18,.3,.68),(.02,.02,.14),.17,.02,9);rod('Tłok','Iron',p,(.02,.02,.16),(0,-.04,-.04),.11,.016,8);box('Młot','Lead',p,(0,-.12,-.18),(.56,.5,.5),line=.027,bev=.08);box('Zderzak','Team',p,(0,-.38,-.18),(.42,.06,.36),line=.014,bev=.02)
 l=root('Dłoń.L',(1.0,-.26,.98),c);rod('Ramię','Rust',l,(-.18,.3,.7),(0,.02,.1),.16,.02,9);ball('Przegub','Iron',l,(0,0,.02),.18,.017,9)
 for i in range(3):a=i*2*pi/3+.5;path(l,[(cos(a)*.1,-.02,sin(a)*.1),(cos(a)*.3,-.26,sin(a)*.26-.05),(cos(a)*.1,-.52,sin(a)*.1-.08)],'Iron',.085,.03,.016,7)
unit('Kolos-Sieci',b_kolos,both(p_machine,hits(.45,True)))
