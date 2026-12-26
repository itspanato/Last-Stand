# Ikony interfejsu jako małe modele:  blender -b -P Art/Blender/UI/ikony.py
# Po -- można podać części nazw, np. Zaklecie Bron.
# Unity renderuje z nich obrazki: Last Stand › Assety › Narysuj ikony.
import sys,os
sys.path.insert(0,os.path.join(os.path.dirname(os.path.abspath(__file__)),'..'))
import ls_model as L
from ls_model import *
L.fresh();made=[]
def icon(n,tilt=0):
 r=root('Ikona-'+n,(len(made)%8*3,-(len(made)//8)*3,0));made.append(r);g=root('g',(0,0,0),r);g.rotation_euler.y=rad(tilt);return g
def disc(n,k,o,p,r,t,line=.04,N=22,e=None):return lat(n,k,o,p,[(-t,r*.94),(-t*.6,r),(t*.6,r),(t,r*.94)] ,N,line,(rad(90),0,0),False)
def plate(n,k,o,out,y0,y1,line=.04,p=(0,0,0),rot=(0,0,0)):return prism(n,k,o,out,y0,y1,p,rot,line)
def sword(o,s=1,x=0,rot=0):
 a=root('Miecz',(x,0,0),o);a.rotation_euler.y=rad(rot);a.scale=(s,s,s)
 plate('Ostrze','Steel',a,[(-.13,-.25),(.13,-.25),(.13,.78),(0,1.0),(-.13,.78)],-.05,.05);plate('Ostrze jasne','White',a,[(-.03,-.2),(.03,-.2),(.03,.76),(-.03,.76)],-.07,-.05,0)
 box('Jelec','Gold',a,(0,0,-.32),(.62,.18,.15),line=.035);rod('Rękojeść','Boot',a,(0,0,-.4),(0,0,-.75),.085,.03);ball('Gałka','Gold',a,(0,0,-.83),.13,.03,8);return a
def horseshoe(o,R,w,y,k='Gold',line=.03,z=0):
 q=[(cos(rad(a)),sin(rad(a))) for a in range(-50,231,20)];plate('Podkowa',k,o,[(c*(R+w),s*(R+w)+z) for c,s in q]+[(c*(R-w),s*(R-w)+z) for c,s in q[::-1]],y-.05,y,line)
o=icon('Zloto');disc('Moneta','Gold',o,(.16,.12,-.1),.62,.09);disc('Moneta','Gold',o,(-.1,-.1,.06),.72,.1);disc('Pole','Thatch',o,(-.1,-.22,.06),.55,.03,.02);g=root('p',(-.1,-.27,.06),o);horseshoe(g,.27,.08,0,'Gold',.03)
o=icon('Mana');plate('Kropla','Arcane',o,[(cos(rad(a))*.58,sin(rad(a))*.58-.2) for a in range(-210,31,20)]+[(.27,.42),(0,.98),(-.27,.42)],-.16,.16);ball('Blask','Light',o,(-.2,-.2,-.12),(.1,.05,.2),0,8)
o=icon('Wrecz');sword(o,.95,0,38);sword(o,.95,0,-38)
o=icon('Dystans')
q=[V((cos(rad(a))*.92-.35,0,sin(rad(a))*.92)) for a in range(-72,73,16)]
for a,c in zip(q,q[1:]):rod('Łuk','Wood',o,a,c,.075,.035,8)
rod('Cięciwa','Light',o,q[0],q[-1],.022,.015,6);rod('Strzała','Coat',o,(-.75,-.12,0),(.75,-.12,0),.04,.025,6);lat('Grot','Steel',o,(.7,-.12,0),[(0,.17),(.36,.01)],4,.035,(0,rad(90),0),False);plate('Lotka','PetalB',o,[(-.95,-.16),(-.55,-.03),(-.55,.03),(-.95,.16),(-.82,0)],-.16,-.08,.03)
o=icon('Magia',22);rod('Kostur','Wood',o,(0,0,-1),(0,0,.35),.075,.035);ball('Kula','Arcane',o,(0,0,.62),.32,.04,14);ball('Blask','Light',o,(-.1,-.27,.72),(.08,.05,.1),0,8)
for a in (-1,1):plate('Szpon','Gold',o,[(a*.08,.22),(a*.42,.45),(a*.46,.85),(a*.33,.6),(a*.06,.36)][::a],-.08,.08,.03)
def shield(o,k,s=1):
 P=[(-.7,.72),(0,.86),(.7,.72),(.68,.05),(.42,-.52),(0,-.9),(-.42,-.52),(-.68,.05)][::-1]
 plate('Obręcz','Gold',o,[(x*s,z*s) for x,z in P],-.06,.1,.045);plate('Pole',k,o,[(x*s*.82,z*s*.82) for x,z in P],-.12,-.05,.02)
o=icon('Pancerz');shield(o,'Team');g=root('p',(0,0,.08),o);horseshoe(g,.27,.085,-.15,'Gold',.03)
o=icon('Mury')
for r in range(3):
 for c in range(3 if r%2 else 2):
  w=.62;x=(c-.5)*w if r%2==0 else (c-1)*w;box('Cegła','Block' if (r+c)%2 else 'Stone',o,(x,0,-.6+r*.4),(w-.03 if not(r%2 and c!=1) else w*.98,.4,.37),line=.035,bev=.04)
for x in (-.62,0,.62):box('Blanka','Stone',o,(x,0,.62),(.36,.4,.36),line=.035,bev=.04)
o=icon('Targ')
for i in range(6):plate('Markiza','PetalB' if i%2 else 'White',o,[(-.9+i*.3,.25),(-.6+i*.3,.25),(-.5+i*.2,.8),(-.6+i*.2+ -.1+.0,.8)],-.32,.1,.025)
box('Lada','Wood',o,(0,0,-.55),(1.6,.4,.5),line=.04)
for x in (-.75,.75):rod('Słup','Coat',o,(x,.05,-.5),(x,.05,.4),.06,.03)
for x in (-.45,-.1,.28):ball('Moneta','Gold',o,(x,-.12,-.17),(.19,.12,.17),.03,9)
o=icon('Posilki')
for x,s,y in ((-.48,.8,.25),(.48,.8,.25),(0,1,-.1)):
 ball('Twarz','Skin',o,(x,y,-.15*s),(.36*s,.3*s,.33*s),.035,12);lat('Hełm','Team',o,(x,y,-.02*s),[(0,.42*s),(.2*s,.38*s),(.38*s,.22*s),(.46*s,.03)],14,.035);lat('Otok','Steel',o,(x,y,-.06*s),[(0,.45*s),(.12*s,.44*s)],14,.025);lat('Kaftan','Team',o,(x,y+.05,-.85*s),[(0,.42*s),(.45*s,.36*s),(.5*s,.2*s)],12,.035)
 for q in (-1,1):ball('Oko','Eye',o,(x+q*.13*s,y-.28*s,-.18*s),(.035,.03,.06),0,6)
o=icon('Okrzyk',-24)
pts=[(-.95,.12),(-.45,.2),(.1,.32),(.55,.52),(.8,.7)];lat('Róg','Thatch',o,(-.8,0,0),[(0,.1),(.5,.16),(1.0,.27),(1.4,.48),(1.5,.6)],14,.04,(0,rad(90),0))
lat('Wylot','Dark',o,(.71,0,0),[(0,.5),(.01,.5)],14,0,(0,rad(90),0));lat('Obręcz','Gold',o,(.0,0,0),[(0,.24),(.14,.27)],12,.025,(0,rad(90),0));rod('Ustnik','Gold',o,(-.98,0,0),(-.78,0,0),.13,.03)
for a in (-32,0,32):
 g=root('f',(.72,-.1,0),o);g.rotation_euler.y=rad(-a);box('Fala','Gold',g,(.5,0,0),(.3,.1,.1),line=.03)
o=icon('Leczenie');lim=[(sin(rad(a))**3*.92,(13*cos(rad(a))-5*cos(2*rad(a))-2*cos(3*rad(a))-cos(4*rad(a)))/15.5) for a in range(0,360,18)][::-1]
me=plate('Serce','PetalB',o,lim,-.16,.16);box('Krzyż','White',o,(0,-.2,.12),(.2,.08,.72),line=.02);box('Krzyż','White',o,(0,-.2,.16),(.62,.08,.2),line=.02)
o=icon('Mlot');rod('Trzonek','Wood',o,(-.6,0,-.75),(.25,0,.25),.09,.035);g=root('m',(.33,0,.35),o);g.rotation_euler.y=rad(40);box('Obuch','Steel',g,(0,0,0),(1.0,.42,.5),line=.04,bev=.07);box('Opaska','Gold',g,(0,0,0),(.22,.46,.54),line=.03)
o=icon('Czaszka');ball('Czaszka','White',o,(0,0,.18),(.7,.6,.62),.04,16);box('Szczęka','White',o,(0,-.05,-.5),(.68,.6,.42),line=.04,bev=.09)
for s in (-1,1):ball('Oczodół','Dark',o,(s*.27,-.5,.1),(.18,.13,.2),0,10);box('Ząb','Dark',o,(s*.12,-.37,-.58),(.05,.05,.26),line=0)
ball('Nos','Dark',o,(0,-.6,-.16),(.07,.05,.09),0,6)
o=icon('Korona');q=[(-.85,-.45),(.85,-.45),(.95,.5),(.45,.05),(0,.8),(-.45,.05),(-.95,.5)];plate('Korona','Gold',o,q,-.2,.2)
box('Pas','Gold',o,(0,-.05,-.42),(1.74,.5,.24),line=.035)
for x,z in ((-.95,.55),(0,.86),(.95,.55)):ball('Kula','PetalB',o,(x,0,z),.14,.03,9)
for x in (-.5,0,.5):ball('Klejnot','Arcane',o,(x,-.31,-.42),(.1,.05,.1),.02,8)
o=icon('Klepsydra')
for z in (-.85,.85):box('Ramka','Wood',o,(0,0,z),(1.1,.5,.18),line=.04)
lat('Szkło','Snow',o,(0,0,0),[(-.75,.42),(-.45,.4),(0,.07),(.45,.4),(.75,.42)],14,.035);lat('Piasek','Gold',o,(0,-.22,0),[(-.72,.36),(-.35,.2),(-.3,.02)],12,.0)
o=icon('Gwiazda');plate('Gwiazda','Gold',o,[(cos(rad(90+36*i))*(.95 if i%2==0 else .43),sin(rad(90+36*i))*(.95 if i%2==0 else .43)-.05) for i in range(10)],-.14,.14)
o=icon('Klodka');box('Korpus','Gold',o,(0,0,-.3),(1.1,.4,.85),line=.04,bev=.08)
q=[V((cos(rad(a))*.36,0,.2+sin(rad(a))*.36)) for a in range(0,181,30)]
for a,c in zip([V((.36,0,-.0))]+q,q+[V((-.36,0,-.0))]):rod('Kabłąk','Steel',o,a,c,.1,.035,8)
ball('Dziurka','Dark',o,(0,-.21,-.24),(.12,.05,.13),0,8);box('Dziurka','Dark',o,(0,-.215,-.44),(.1,.03,.24),line=0)
# ── Zaklęcia zamku i superbronie: cztery rasy. Superbroń spada też na mapę jako model ──────
def flames(o,k,n,r,h,z=0,y=0,tilt=0):
 for i in range(n):
  x=(i-(n-1)/2)*r;q=h*(1-.35*abs(i-(n-1)/2)/max(1,(n-1)/2));plate('Płomień',k,o,[(x-.5*r,z),(x+.5*r,z),(x+.42*r,z+q*.4),(x+.12*r+tilt,z+q),(x-.1*r,z+q*.62),(x-.45*r,z+q*.42)],y-.07,y+.07,.03)
def arrow(o,x,z,s=1,rot=0):
 a=root('Strzała',(x,0,z),o);a.rotation_euler.y=rad(180+rot);a.scale=(s,)*3;rod('Drzewce','Wood',a,(0,0,-.62),(0,0,.5),.055,.028,7);lat('Grot','Steel',a,(0,0,.48),[(0,.19),(.38,.01)],4,.035,(0,0,rad(45)),False)
 for q in (-1,1):plate('Lotka','PetalB',a,[(0,-.62),(q*.22,-.74),(q*.22,-.44),(0,-.3)][::q],-.03,.03,.028)
def boulder(o,p,s,k='Rock',seed=3):
 import random
 return stone('Głaz',k,o,p,s,random.Random(seed),.045,0,2)
o=icon('Zaklecie-Ludzie');plate('Tarcza','Team',o,[(-.95,-.98),(.95,-.98),(.95,-.8),(-.95,-.8)],-.1,.1,.03)
for x,z,s in ((-.56,.02,.85),(.56,.02,.85),(0,.12,1.05)):arrow(o,x,z,s,14)
o=icon('Zaklecie-Grzyby')
for x,y,z,s,k in ((-.48,.1,-.12,.44,'Venom'),(.5,.08,-.16,.42,'Venom'),(0,.12,.2,.52,'Venom'),(0,-.12,-.3,.5,'Venom')):ball('Chmura',k,o,(x,y,z),s,.04,12)
for x,z,s in ((-.62,.62,.1),(.66,.52,.12),(.32,.86,.08),(-.24,.9,.1)):ball('Zarodnik','Light',o,(x,-.1,z),s,.028,8)
for x,z in ((-.2,-.2),(.2,-.2)):ball('Oko','Dark',o,(x,-.6,z),(.08,.05,.13),0,8)
plate('Usta','Dark',o,[(-.18,-.45),(.18,-.45),(0,-.6)],-.66,-.6,0)
o=icon('Zaklecie-Krag')
for a in range(0,360,45):
 g=root('p',(0,0,0),o);g.rotation_euler.y=rad(a);plate('Odłamek','Slate' if a%90 else 'Basalt',g,[(-.17,.5),(.17,.5),(.1,.98 if a%90==0 else .82),(-.06,.92 if a%90==0 else .76)],-.12,.12,.035)
disc('Krąg','Basalt',o,(0,0,0),.52,.14,.045,18);disc('Fala','Rune',o,(0,-.12,0),.38,.05,.02,18);prism('Runa','Light',o,[(0,.26),(.12,0),(0,-.26),(-.12,0)],-.24,-.16,line=.02)
o=icon('Zaklecie-Demony');flames(o,'Lava',5,.38,1.35,-.55);flames(o,'Flame',3,.36,.9,-.55,-.14)
plate('Szczelina','Char',o,[(-.98,-.6),(-.5,-.42),(-.1,-.58),(.3,-.42),(.98,-.58),(.8,-.86),(.2,-.95),(-.3,-.85),(-.8,-.92)],-.3,-.1,.04);plate('Żar','Lava',o,[(-.7,-.68),(-.1,-.72),(.65,-.68),(.1,-.79),(-.3,-.75)],-.36,-.29,0)
o=icon('Bron-Ludzie');boulder(o,(0,0,-.2),(.66,.62,.66));
for p in ([(-.35,.1),(-.05,-.1),(-.18,-.4),(.05,-.12),(.4,.05),(.0,.0)],[(.1,-.5),(.32,-.32),(.5,-.38),(.33,-.42)]):prism('Żar','Lava',o,p,-.66,-.4,(0,0,-.1),line=0)
flames(o,'Lava',4,.32,.95,.2,.2);flames(o,'Flame',3,.26,.65,.25,.05)
o=icon('Bron-Grzyby');lat('Trzon','Stem',o,(0,0,-.95),[(0,.2),(.25,.32),(.75,.24)],12,.04);lat('Blaszki','Gill',o,(0,0,-.3),[(0,.3),(.12,.82)],16,.03);lat('Kapelusz','Team',o,(0,0,-.18),[(0,.88),(.2,.9),(.6,.66),(.86,.3),(.94,.02)],16,.045)
for x,y,z,s in ((-.4,-.62,.12,.17),(.28,-.6,.3,.2),(.62,-.45,.02,.13),(-.05,-.36,.62,.14)):ball('Kropka','Venom',o,(x,y,z),(s,s*.6,s),.022,9)
o=icon('Bron-Krag');lat('Menhir','Basalt',o,(0,0,-.95),[(0,.05),(.4,.36),(1.1,.5),(1.7,.44),(1.92,.2)],6,.05,smooth=False)
for z,s in ((.35,.2),(-.12,.15)):prism('Runa','Rune',o,[(0,s*1.3),(s*.8,0),(0,-s*1.3),(-s*.8,0)],-.56 if z>0 else -.5,-.3,(0,0,z),line=.02)
for x,z,s in ((-.72,.5,.14),(.74,.2,.17),(.62,.78,.11)):boulder(o,(x,0,z),(s,s,s),'Slate',int(z*50))
o=icon('Bron-Demony');flames(o,'Lava',5,.33,1.15,.05,.25);ball('Czaszka','White',o,(0,0,-.08),(.6,.52,.54),.04,14);box('Szczęka','White',o,(0,-.05,-.62),(.6,.5,.34),line=.035,bev=.07)
for s in (-1,1):
 ball('Oczodół','Lava',o,(s*.23,-.44,-.12),(.17,.12,.17),.0,9);ball('Żar','Light',o,(s*.23,-.55,-.12),(.07,.04,.07),0,6);box('Ząb','Dark',o,(s*.1,-.31,-.66),(.045,.05,.24),line=0)
 q=[V((s*.5,.05,.12)),V((s*.85,.03,.2)),V((s*.95,0,.55)),V((s*.82,-.03,.86))]
 for i in range(3):rod('Róg','Horn',o,q[i],q[i+1],.15-.04*i,.03,8,(.11,.07,.01)[i])
def ghost(o,x,z,s,y=0):
 lat('Widmo','Ghost',o,(x,y,z),[(-.62*s,.30*s),(-.5*s,.44*s),(.1*s,.42*s),(.42*s,.3*s),(.58*s,.05*s)],11,.035,wob=lambda i,j:1+.16*(i%2)*(j<1))
 for q in (-1,1):ball('Oko','Dark',o,(x+q*.15*s,y-.40*s,z+.1*s),(.075*s,.05*s,.11*s),0,7)
 ball('Usta','Dark',o,(x,y-.42*s,z-.14*s),(.075*s,.05*s,.12*s),0,7)
def bell(o,z=0,s=1,k='Gold'):lat('Dzwon',k,o,(0,0,z-.7*s),[(0,.78*s),(.12*s,.8*s),(.3*s,.6*s),(.8*s,.46*s),(1.15*s,.36*s),(1.3*s,.06*s)],18,.045);lat('Pas','Team',o,(0,0,z-.24*s),[(0,.575*s),(.16*s,.54*s)],18,.02,smooth=False);ball('Serce','Char',o,(0,-.05,z-.78*s),.2*s,.035,10)
o=icon('Dzwon',12);bell(o,-.05);lat('Ucho','Steel',o,(0,0,.68),[(-.08,.2),(.08,.2)],12,.03,(rad(90),0,0),False)
o=icon('Nekromancja');ghost(o,0,.35,1.0,.1)
for a,c in (((-.72,-.45),(.72,-.8)),((-.72,-.8),(.72,-.45))):
 rod('Kość','Bone',o,(a[0],-.2,a[1]),(c[0],-.2,c[1]),.11,.035,8)
 for x,z in (a,c):
  for d in (-1,1):ball('Główka','Bone',o,(x+.05*(1 if x>0 else -1),-.2,z+.09*d),.13,.03,8)
o=icon('Zaklecie-Nieumarli');ghost(o,-.52,.32,.78,.2);ghost(o,.52,.32,.78,.2);ghost(o,0,-.16,1.15,-.2)
o=icon('Bron-Nieumarli');bell(o,.22,.85)
for x,z,h in ((-.62,.55,.42),(0,1.0,.0),(.62,.55,.42)):
 if h:rod('Smuga','Ghost',o,(x,.1,z),(x,.1,z+h),.055,.02,6,.01)
for i in range(7):
 a=pi*i/6;plate('Odprysk','Ghost' if i%2 else 'GothicB',o,[(cos(a)*.62-.09*sin(a),sin(a)*.3-.72-.06),(cos(a)*1.0,sin(a)*.42-.72),(cos(a)*.62+.09*sin(a),sin(a)*.3-.72+.06)][::1],.1,.24,.025)
o=icon('Zaklecie-Bogoroby')
plate('Błyskawica','Gold',o,[(.18,1.0),(-.55,-.05),(-.08,-.05),(-.3,-1.0),(.58,.2),(.1,.2),(.5,1.0)][::-1],-.16,.1,.045);plate('Błyskawica jasna','Light',o,[(.2,.78),(-.24,.08),(.06,.08),(-.08,-.5),(.32,.1),(.0,.1),(.3,.78)][::-1],-.2,-.16,0)
for a in range(20,380,60):
 g=root('p',(0,.12,0),o);g.rotation_euler.y=rad(a);box('Promień','Thatch',g,(.82,0,0),(.24,.09,.1),line=.03)
o=icon('Bron-Bogoroby')
for i in range(12):
 a=i*pi/6;w=.13;plate('Promień','Gold' if i%2 else 'Thatch',o,[(cos(a)*.6-w*sin(a),sin(a)*.6+w*cos(a)+.12),(cos(a)*.6+w*sin(a),sin(a)*.6-w*cos(a)+.12),(cos(a)*(1.0 if i%2 else .88),sin(a)*(1.0 if i%2 else .88)+.12)],.1,.2,.03)
disc('Aureola','Gold',o,(0,.12,.12),.66,.06,.04,22);ball('Maska','Gold',o,(0,-.08,.08),(.42,.3,.54),.045,16);box('Szczelina','Dark',o,(0,-.37,.16),(.5,.05,.075),line=0);box('Szczelina','Dark',o,(0,-.34,-.1),(.06,.05,.34),line=0)
box('Kołnierz','Team',o,(0,-.02,-.62),(.95,.42,.26),line=.04,bev=.07);bell(o,-.62,.26);
for s in (-1,1):bell(root('d',(s*.66,-.05,-.22),o),0,.24)
# ── Rój, Sieć, Łowcy Głów, Bezcieleśni, Paladyni Świtu, Księżycowe Elfy ──
def drop(o,k,x,z,s,y=-.1):plate('Kropla',k,o,[(x+cos(rad(a))*.5*s,z+sin(rad(a))*.5*s) for a in range(-210,31,30)]+[(x,z+1.05*s)],y-.08,y+.08,.03)
def thorn(o,k,p,a,h,w=.12,y=0):g=root('c',(p[0],y,p[1]),o);g.rotation_euler.y=rad(a);lat('Cierń',k,g,(0,0,0),[(0,w),(h*.5,w*.62),(h,.01)],7,.03,(0,0,0),False)
def moonarc(o,k,p,r,y0,y1,cut=.42,line=.04):
 A=[(p[0]+cos(rad(a))*r,p[1]+sin(rad(a))*r) for a in range(50,311,20)];B=[(p[0]+r*cut+cos(rad(a))*r*.78,p[1]+sin(rad(a))*r*.78) for a in range(290,69,-20)];plate('Sierp',k,o,A+B,y0,y1,line)
o=icon('Zaklecie-Roj')
for x,z,r in ((-.42,.4,.38),(.42,.4,.38),(0,.56,.5)):ball('Chmura','Slime',o,(x,.05,z),(r*1.1,.3,r*.8),.045,12)
ball('Cień','ChitinB',o,(0,-.1,.28),(.62,.22,.14),.03,10)
for x,z,s in ((-.52,-.35,.3),(0,-.62,.42),(.52,-.3,.3)):drop(o,'Amber',x,z,s)
o=icon('Bron-Roj')
for a in (-75,-40,0,40,75):thorn(o,'Fang',(sin(rad(a))*.52,cos(rad(a))*.62-.05),a,.42)
ball('Zarodek','Chitin',o,(0,0,-.08),(.66,.5,.78),.05,14);ball('Szczelina','Amber',o,(0,-.36,-.08),(.28,.2,.52),.03,12);ball('Źrenica','ChitinB',o,(0,-.56,-.05),(.1,.05,.26),0,8);box('Pas','Team',o,(0,-.02,-.62),(.86,.8,.2),line=.035,bev=.07)
o=icon('Zaklecie-Siec')
for r,k in ((.95,'Cable'),(.7,'Team')):disc('Fala',k,o,(0,.12-(.95-r)*.4,0),r,.05,.04,24)
disc('Tło','Iron',o,(0,-.06,0),.55,.05,.03,20);plate('Impuls','Screen',o,[(.14,.62),(-.4,-.06),(-.06,-.06),(-.18,-.64),(.4,.1),(.06,.1),(.3,.62)][::-1],-.3,-.14,.04)
o=icon('Bron-Siec',-20)
ball('Rdzeń','Iron',o,(0,0,-.12),.66,.05,16);disc('Ekran','Screen',o,(0,-.6,-.1),.34,.05,.035,18);box('Szczelina','Cable',o,(0,-.67,-.1),(.4,.04,.07),line=0)
for a in (0,120,240):g=root('p',(0,0,-.12),o);g.rotation_euler.y=rad(a+60);box('Płyta','Rust' if a else 'Team',g,(0,0,.62),(.5,.6,.2),line=.035,bev=.05)
for x in (-.34,0,.34):plate('Smuga','Lead',o,[(x-.07,.62),(x+.07,.62),(x,1.05)],.0,.1,.025)
o=icon('Zaklecie-Lowcy')
for s in (-1,1):
 q=[V((s*.8,0,-.9)),V((s*.62,0,-.3)),V((s*.12,-.08,.02)),V((-s*.32,-.1,.42)),V((-s*.16,-.05,.9))]
 for i,(a,c) in enumerate(zip(q,q[1:])):rod('Korzeń','DarkBark',o,a,c,.17-.032*i,.04,8,.14-.032*i)
 for i,a in ((1,s*70),(2,-s*60),(3,-s*80)):thorn(o,'Ivory',(q[i].x,q[i].z),a,.36,.09,-.08)
ball('Ślepie','Dusk',o,(0,-.2,-.5),(.24,.12,.3),.035,10);ball('Błysk','Light',o,(-.05,-.32,-.42),(.06,.03,.09),0,6)
o=icon('Bron-Lowcy')
for s in (-1,1):
 q=[V((s*.2,.1,.3)),V((s*.62,.1,.52)),V((s*.8,.1,.95))]
 for i,(a,c) in enumerate(zip(q,q[1:])):rod('Róg','Ivory',o,a,c,.1-.03*i,.035,8,.08-.04*i)
 thorn(o,'Ivory',(s*.6,.5),s*15,.42,.07,.1)
plate('Maska','Ivory',o,[(-.5,.35),(0,.52),(.5,.35),(.42,-.25),(.0,-.92),(-.42,-.25)][::-1],-.16,.1,.05);plate('Pas','Team',o,[(-.08,.44),(.08,.44),(.05,-.7),(-.05,-.7)][::-1],-.2,-.16,0)
for s in (-1,1):plate('Oko','DarkBark',o,[(s*.1,-.02),(s*.42,.2),(s*.36,-.14)][::s],-.22,-.16,.02);ball('Żar','Dusk',o,(s*.29,-.24,.0),(.07,.04,.06),0,7)
o=icon('Zaklecie-Bezcielesni')
for i in range(8):a=i*pi/4+.2;q=[V((cos(a+t*.35)*(.5+t*.2),.1,sin(a+t*.35)*(.5+t*.2)*.9)) for t in range(3)];[rod('Macka','Tentacle' if i%2 else 'Rift',o,x,y,.11-.035*j,.035,7,.08-.035*j) for j,(x,y) in enumerate(zip(q,q[1:]))]
ball('Oko','Void',o,(0,-.02,0),(.66,.3,.56),.045,16);ball('Tęczówka','Gaze',o,(0,-.2,0),(.44,.2,.38),.025,14);ball('Źrenica','Dark',o,(0,-.37,0),(.09,.06,.3),0,8);ball('Błysk','Light',o,(-.16,-.39,.14),(.07,.03,.07),0,6)
o=icon('Bron-Bezcielesni')
def cube(o,s,k,w,line,r):
 g=root('k',(0,0,.02),o);g.rotation_euler=r;C=[V((x,y,z))*s for x in (-1,1) for y in (-1,1) for z in (-1,1)]
 for i in range(8):
  for j in range(i+1,8):
   if (C[i]-C[j]).length<2.01*s:rod('Krawędź',k,g,C[i],C[j],w,line,6)
  ball('Węzeł','Soul',g,C[i],w*1.5,line*.7,7)
cube(o,.58,'VoidB',.085,.035,(.5,.35,.6));cube(o,.27,'Team',.055,.025,(.2,.7,.1));ball('Serce','Rift',o,(0,-.05,.02),.2,.03,10)
o=icon('Zaklecie-Paladyni')
for i in range(7):
 a=pi*i/6;w=.11;plate('Promień','Gold' if i%2 else 'Sun',o,[(cos(a)*.62-w*sin(a),sin(a)*.62+w*cos(a)-.3),(cos(a)*.62+w*sin(a),sin(a)*.62-w*cos(a)-.3),(cos(a)*(1.0 if i%2 else 1.12),sin(a)*(1.0 if i%2 else 1.12)-.3)],-.02,.1,.03)
plate('Słońce','Sun',o,[(cos(pi*i/12)*.54,sin(pi*i/12)*.54-.3) for i in range(13)],-.1,.1,.045)
box('Widnokrąg','Marble',o,(0,0,-.42),(1.9,.4,.2),line=.04,bev=.05);box('Pas','Team',o,(0,.02,-.64),(1.5,.36,.2),line=.035,bev=.05)
o=icon('Bron-Paladyni')
rod('Trzonek','Gold',o,(0,0,-.98),(0,0,-.4),.09,.035);disc('Rama','Gold',o,(0,0,.2),.76,.11,.05,24);disc('Zwierciadło','GlassB',o,(0,-.12,.2),.58,.03,.025,22);disc('Słońce','Sun',o,(0,-.17,.2),.26,.03,.02,16)
for i in range(8):a=i*pi/4;plate('Promień','Sun',o,[(cos(a)*.32-.05*sin(a),sin(a)*.32+.05*cos(a)+.2),(cos(a)*.32+.05*sin(a),sin(a)*.32-.05*cos(a)+.2),(cos(a)*.5,sin(a)*.5+.2)],-.21,-.17,0)
for i in range(8):a=i*pi/4+pi/8;ball('Guz','Marble',o,(cos(a)*.76,-.06,sin(a)*.76+.2),.09,.025,8)
o=icon('Zaklecie-Ksiezyc')
disc('Tarcza','Blask',o,(0,.2,.3),.72,.04,.045,24);disc('Księżyc','Moonstone',o,(0,.12,.3),.6,.04,.025,22)
for x,z,r in ((-.24,.44,.12),(.26,.52,.09)):disc('Krater','MoonstoneB',o,(x,.05,z),r,.03,0,12)
lat('Wieża','Moonstone',o,(0,-.1,-.98),[(0,.3),(.7,.21),(.76,.29),(.9,.29)],10,.04,smooth=False);lat('Dach','Silver',o,(0,-.1,-.1),[(0,.36),(.6,.02)],10,.04,smooth=False);box('Pas','Team',o,(0,-.12,-.4),(.5,.46,.14),line=.03,bev=.03);box('Okno','Blask',o,(0,-.36,-.68),(.12,.06,.24),line=.02)
o=icon('Bron-Ksiezyc')
for i in range(14):
 a=i*pi/7;w=.09;R_=1.02 if i%2 else .9;plate('Korona','Blask' if i%2 else 'Silver',o,[(cos(a)*.62-w*sin(a),sin(a)*.62+w*cos(a)),(cos(a)*.62+w*sin(a),sin(a)*.62-w*cos(a)),(cos(a)*R_,sin(a)*R_)],.06,.16,.025)
disc('Zaćmienie','Night',o,(0,0,0),.66,.08,.05,26);moonarc(o,'Moonstone',(-.02,0),.56,-.18,-.1)
WHO=sys.argv[sys.argv.index('--')+1:] if '--' in sys.argv else []
for r in made:
 if not WHO or any(w in r.name for w in WHO):static(r,r.name)
b.context.preferences.filepaths.save_version=0;b.ops.wm.save_as_mainfile(filepath=os.path.join(os.path.dirname(os.path.abspath(__file__)),'Ikony-01.blend'))
