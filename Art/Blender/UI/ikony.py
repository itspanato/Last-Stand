# Ikony interfejsu jako małe modele:  blender -b -P Art/Blender/UI/ikony.py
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
for r in made:static(r,r.name)
b.context.preferences.filepaths.save_version=0;b.ops.wm.save_as_mainfile(filepath=os.path.join(os.path.dirname(os.path.abspath(__file__)),'Ikony-01.blend'))
