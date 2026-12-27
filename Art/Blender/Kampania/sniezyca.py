# Śnieżyca, mapa Last Stand:  blender -b -P Art/Blender/Kampania/sniezyca.py
import sys,os
sys.path.insert(0,os.path.dirname(os.path.abspath(__file__)))
from wspolne import *
start()
L.PAL.update(Puch='93aed0 d6e4f2 ffffff',Kra='4f93c4 93cde9 e2f8ff',Glebia='2a6296 5aa0cc b0e2f7',Mroz='3c4a62 66788f 9fb1c4',MrozB='47506a 74809a adb9cc',Szron='16404e 2a6470 5c98a0',
 Wrak='43302c 6d5145 a07f69',WrakB='34262a 56423e 836a5c',Zagiel='8d8fa0 c6c9d4 f2f2f4',Kosc='9a9488 d8d2c2 fbf8ee',Blask='f08a1e ffc445 fff0a6',Sukno='7c2f35 b34a48 dd7d6c',Sucha='8f8668 bcb089 ded5b0')

def ice(o,x,y,h,r,lean=0,turn=0,k='Kra',z=-.05):
 # Bryła lodu: ścięty szczyt i jaśniejsza ściana od strony kamery.
 lat('Lód',k,o,(x,y,z),[(0,r*1.1),(h*.55,r*.92),(h*.9,r*.5),(h,r*.12)],6,.024,(0,lean,turn),False)
 lat('Lód','Kra' if k=='Glebia' else 'Glebia',o,(x+r*.3,y-r*.55,z),[(0,r*.55),(h*.4,r*.46),(h*.58,r*.08)],5,.016,(0,lean,turn+.4),False)
def drift(o,x,y,rx,ry,h,q,line=.018):
 # Zaspa usypana wiatrem: długi grzbiet i ostrzejsza krawędź z jednej strony.
 a=root('Zaspa',(x,y,0),o);a.scale=(1,ry/rx,1)
 w=[1+q.uniform(-.09,.09) for _ in range(14)]
 lat('Zaspa','Puch',a,(0,0,-.03),[(0,rx),(h*.4,rx*.86),(h*.8,rx*.5),(h,rx*.12)],14,line,(0,0,q.random()),True,lambda i,j:w[i])
def cap(o,x,y,z,rx,ry,h=.12):ball('Śnieg','Puch',o,(x,y,z),(rx,ry,h),.014,9,rings=(-35,5,45,78))

o=asset('Sniezyca-Lod-A');q=rn(3)
for x,y,h,r,l,k in [(0,.12,2.6,.42,.05,'Kra'),(.6,0,1.7,.32,.32,'Glebia'),(-.58,.02,1.9,.34,-.28,'Kra'),(.22,-.42,.95,.22,.2,'Kra'),(-.32,-.46,.8,.2,-.24,'Glebia')]:ice(o,x,y,h,r,l,q.random()*2,k)
drift(o,-.1,-.3,1.15,.6,.22,q)
o=asset('Sniezyca-Lod-B');q=rn(5)
for x,y,h,r,l,k in [(.05,.05,1.6,.36,.22,'Glebia'),(-.42,-.02,1.15,.28,-.3,'Kra'),(.5,-.2,.8,.22,.45,'Kra')]:ice(o,x,y,h,r,l,q.random()*2,k)
drift(o,.1,-.32,.85,.42,.18,q)
o=asset('Sniezyca-Kry');q=rn(7)       # popękane kry wypchnięte na brzeg
for x,y,r,h,t in [(-.7,.1,.7,.24,.22),(.35,.2,.8,.28,-.12),(1.1,-.25,.5,.22,.3),(-.1,-.5,.5,.2,-.2)]:
 w=[q.uniform(.82,1.14) for _ in range(6)]
 lat('Kra','Kra',o,(x,y,.02),[(0,r*.92),(h*.5,r),(h,r*.94)],6,.024,(t,t*.7,q.random()*3),False,lambda i,j:w[i])
 lat('Śnieg','Puch',o,(x,y,.02+h*.92),[(0,r*.78),(.06,r*.66)],6,.012,(t,t*.7,q.random()*3),False,lambda i,j:w[i])
o=asset('Sniezyca-Zaspa-A');q=rn(9);drift(o,0,.05,1.5,.72,.42,q);drift(o,.75,-.35,.85,.4,.24,q);drift(o,-.95,-.3,.6,.32,.17,q)
o=asset('Sniezyca-Zaspa-B');q=rn(11);drift(o,0,0,.95,.5,.3,q);drift(o,.55,-.25,.5,.27,.16,q)
o=asset('Sniezyca-Glaz');q=rn(13)
for x,y,a,c,h in [(0,.1,.78,.6,.8),(.82,-.18,.44,.36,.42),(-.7,-.26,.4,.34,.36)]:
 stone('Głaz','Mroz' if a>.5 else 'MrozB',o,(x,y,h*.24),(a,c,h),q,.026,q.random()*3);cap(o,x-.05,y+.05,h*1.0,a*.74,c*.72,.2)
drift(o,-.2,-.5,.9,.34,.17,q)

def spruce(name,tiers,h,r,seed,lean):
 # Świerk przygnieciony śniegiem i przechylony przez wiatr. Każde piętro sypie się w tę samą stronę.
 base=asset(name);q=rn(seed);o=root('Drzewo',(0,0,0),base);o.rotation_euler=(0,lean,0);trunk(o,.5,.14)
 for j in range(tiers):
  t=j/tiers;z=.32+h*t*.82;rr=r*(1-t*.7);hh=h*(.64-.13*t);turn=j*.6+seed;x=.05*j
  lat('Gałęzie','Szron',o,(x,0,z),[(0,rr*.72),(.05,rr),(hh*.5,rr*.5),(hh,.03)],14,.026,(0,0,turn),False,lambda i,jj:1+(.13 if i%2 else -.11)*(1 if jj<2 else .5))
  w=[q.uniform(.95,1.22) for _ in range(7)];g=.12
  lat('Śnieg','Puch',o,(x-.03,0,z+.04),[(hh*g,rr*.94),(hh*.3,rr*.82),(hh*.62,rr*.44),(hh*1.05,.06)],14,.014,(0,0,turn),False,lambda i,jj:w[i//2]*(1.02 if i%2 else .78) if jj==0 else 1+(.05 if i%2 else -.05))
 drift(base,0,-.12,.62,.4,.16,q,.014)
spruce('Sniezyca-Swierk-A',3,2.5,.92,1,.07);spruce('Sniezyca-Swierk-B',4,3.1,.96,2,.1);spruce('Sniezyca-Swierk-Maly',2,1.35,.64,4,.12)
o=asset('Sniezyca-Martwe-Drzewo');q=rn(17);p=[V((0,0,0)),V((.12,0,.8)),V((.02,.02,1.5)),V((.3,0,2.15))]
for i,(a,d) in enumerate(zip(p,p[1:])):rod('Pień','WrakB',o,a,d,.17-.04*i,.02,7,.13-.04*i)
for a,d,w in [((.1,0,.85),(.72,-.1,1.35),.07),((.05,0,1.2),(-.58,-.05,1.75),.065),((.5,-.06,1.17),(.62,-.1,1.7),.045),((-.32,-.03,1.5),(-.72,0,1.55),.04)]:rod('Konar','WrakB',o,V(a),V(d),w,.016,5,w*.45)
for x,y,z,s in [(.48,-.06,1.24,.17),(-.36,-.02,1.62,.16),(.2,0,2.0,.11)]:cap(o,x,y,z,s,.09,.06)
drift(o,0,-.1,.55,.36,.16,q,.014)

# Statek uwięziony w lodzie: rozcięty kadłub, złamany maszt i podarty żagiel.
o=asset('Sniezyca-Wrak');q=rn(19);h=root('Kadłub',(0,0,.05),o);h.rotation_euler=(.2,-.09,0)
def side(t):return .95*(1-abs(t)**2.6*(.96 if t>0 else .55))
N=13
for s in (-1,1):
 for r in range(4):
  z0=.02+r*.33;P=[];F=[]
  for i in range(N+1):
   t=-1+2*i/N;w=side(t)*(.55+.45*min(1,(r+.2)/3))+.02;w2=side(t)*(.55+.45*min(1,(r+1.2)/3))+.02;up=.5*abs(t)**2.4
   P+=[V((t*2.9,s*w,z0+up)),V((t*2.98,s*w2,z0+.33+up))]
  for i in range(N):
   if s<0 and r>0 and 5<=i<=7+(r>1):continue      # wyrwa w burcie
   f=(i*2,i*2+2,i*2+3,i*2+1);F.append(f if s<0 else f[::-1])
  mk('Burta',mesh('Burta',P,F,False),'Wrak' if r%2 else 'WrakB',h,line=.02)
  mk('Wnętrze',mesh('Wnętrze',P,[f[::-1] for f in F],False),'WrakB',h,line=0)
for t in (-.55,-.2,.02,.24,.55):
 w=side(t);rod('Wręga','Wrak',h,(t*2.9,-w*.95,.45),(t*2.95,-w*1.0,1.62),.055,.014,6);rod('Wręga','Wrak',h,(t*2.9,w*.95,.45),(t*2.95,w*1.0,1.55),.055,.014,6)
planks(h,-2.2,-.75,1.35,['Wrak','WrakB'],q,1.12);planks(h,.75,2.0,1.3,['Wrak','WrakB'],q,1.1)
rod('Maszt','Wrak',h,(-.5,.1,.3),(-.25,.15,3.3),.13,.022,8,.1);rod('Złamany maszt','Wrak',h,(1.25,0,.5),(1.4,0,1.75),.13,.02,8,.11);rod('Złamany maszt','Wrak',h,(1.45,-.1,1.65),(3.1,-1.15,.2),.1,.018,7,.06)
rod('Reja','WrakB',h,(-1.35,.1,2.72),(.75,.1,2.95),.06,.016,6);rod('Bukszpryt','WrakB',h,(2.75,0,1.6),(3.9,0,2.15),.09,.018,7,.05)
P=[V((-1.25,.02,2.7)),V((-.75,-.03,2.75)),V((-.25,-.03,2.82)),V((.15,-.02,2.86)),V((.62,.02,2.9)),V((-1.2,-.2,1.95)),V((-.8,-.3,1.55)),V((-.3,-.32,1.85)),V((.12,-.26,1.35)),V((.55,-.18,2.05))]
F=[(i,i+5,i+6,i+1) for i in range(4)];mk('Żagiel',mesh('Żagiel',P,F,False),'Zagiel',h,line=.018);mk('Żagiel',mesh('Żagiel',P,[f[::-1] for f in F],False),'Zagiel',h,line=0)
for x,y,z,a,c in [(-1.5,.1,1.22,.6,.45),(1.35,.25,1.2,.5,.4),(-.3,.1,3.0,.5,.08),(-2.55,0,1.75,.3,.2)]:cap(h,x,y,z,a,c,.13)
drift(o,-1.5,-.95,1.7,.6,.42,q);drift(o,1.6,-1.0,1.5,.55,.34,q);drift(o,.2,1.0,2.4,.6,.4,q)
for x,y,hh,r,l in [(-3.0,-.5,.9,.3,-.3),(2.95,-.75,.75,.27,.35),(.2,-1.35,.5,.24,.1)]:ice(o,x,y,hh,r,l,q.random()*2,'Kra')

o=asset('Sniezyca-Iglo');q=rn(23)
for j,(z,r) in enumerate([(0,1.18),(.33,1.09),(.64,.9),(.92,.6)]):
 r2=[1.09,.9,.6,.2][j];lat('Bloki','Puch' if j%2 else 'Kra',o,(0,.1,z),[(0,r),(.02,r*1.02),(.3,r2*1.03),(.33,r2)],14-j*2,.02,(0,0,j*.22),False)
prism('Wejście','Puch',o,arch(1.0,.4,6),-1.5,-.8,line=.02);prism('Wnętrze','Blask',o,arch(.66,.32,6),-1.53,-1.44,line=.012);prism('Skóra','WrakB',o,arch(.4,.24,6),-1.56,-1.5,(-.1,0,0),line=.01)
rod('Kij','Wrak',o,(1.15,-.7,0),(1.25,-.65,1.5),.04,.012,6);flag('Proporzec','Sukno',o,1.24,1.32,.55,.26);drift(o,-1.0,-.6,.7,.4,.26,q);drift(o,1.0,.2,.7,.5,.24,q)
o=asset('Sniezyca-Latarnia');q=rn(29)   # znak drogi w zamieci
rod('Słup','Wrak',o,(0,0,0),(.04,0,1.9),.08,.016,7,.06);rod('Ramię','Wrak',o,(-.06,0,1.72),(.55,0,1.86),.045,.014,6);lantern(o,.47,0,1.36,'Blask',1.15,'WrakB');rod('Linka','WrakB',o,(.47,0,1.68),(.47,0,1.84),.02,.008,4)
cap(o,.2,0,1.88,.34,.1,.08);drift(o,0,-.04,.46,.32,.18,q,.014)
for x,y in [(-.2,-.2),(.22,-.24)]:stone('Kamień','Mroz',o,(x,y,.06),(.18,.15,.14),q,.018,x*9)
o=asset('Sniezyca-Sanie');q=rn(31)
for s in (-1,1):
 rod('Płoza','WrakB',o,(-1.0,s*.38,.07),(.85,s*.38,.07),.05,.014,6);rod('Płoza','WrakB',o,(.85,s*.38,.07),(1.2,s*.38,.42),.05,.014,6)
 for x in (-.7,0,.6):rod('Wspornik','Wrak',o,(x,s*.38,.07),(x,s*.34,.36),.035,.01,5)
planks(o,-1.0,.85,.82,['Wrak','WrakB'],q,.4);box('Skrzynia','Wood',o,(-.5,.02,.68),(.62,.6,.5),(0,0,.1),.02);box('Pakunek','Sukno',o,(.2,.04,.62),(.6,.55,.38),(0,0,-.12),.02,.09)
rod('Lina','Sucha',o,(-.08,-.26,.62),(.5,-.28,.62),.025,.008,5);cap(o,-.5,.04,.95,.34,.3,.1);cap(o,.2,.06,.83,.32,.26,.09);drift(o,-.3,-.45,1.0,.3,.17,q)
# Szkielet mamuta wystający ze śniegu.
o=asset('Sniezyca-Kosci');q=rn(37)
for i in range(5):
 x=-1.1+i*.46;hh=.95+.35*sin(i*.8+.5)
 for s in (-1,1):
  P=[V((x,s*.55,-.05)),V((x+.05,s*.72,hh*.45)),V((x+.02,s*.55,hh*.85)),V((x,s*.1,hh*1.08))]
  for a,(u,v) in enumerate(zip(P,P[1:])):rod('Żebro','Kosc',o,u,v,.075-.012*a,.014,6,.063-.012*a)
rod('Kręgosłup','Kosc',o,(-1.4,0,1.0),(.9,0,1.28),.09,.016,7)
stone('Czaszka','Kosc',o,(1.5,-.05,.45),(.5,.42,.5),q,.024,.4);ball('Oczodół','WrakB',o,(1.62,-.42,.52),(.12,.06,.13),0,8)
for s in (-1,1):
 P=[V((1.75,s*.28-.05,.35)),V((2.3,s*.42-.05,.22)),V((2.75,s*.36-.05,.5)),V((2.85,s*.2-.05,.95))]
 for a,(u,v) in enumerate(zip(P,P[1:])):rod('Cios','Kosc',o,u,v,.11-.026*a,.016,7,.084-.026*a)
drift(o,-.4,-.35,1.6,.55,.26,q);drift(o,1.6,-.45,.8,.32,.18,q)
o=asset('Sniezyca-Kopiec');q=rn(41)   # kamienny znak w kształcie człowieka
for x,y,z,a,c,hh in [(-.3,0,.3,.17,.18,.34),(.3,0,.3,.17,.18,.34),(0,0,.78,.56,.24,.17),(0,0,1.08,.24,.2,.2),(0,0,1.36,.66,.24,.14),(0,0,1.62,.2,.18,.18)]:stone('Kamień','Mroz' if z<1 else 'MrozB',o,(x,y,z),(a,c,hh),q,.022,0)
cap(o,0,0,1.8,.18,.15,.08);cap(o,-.38,0,1.49,.2,.16,.06);cap(o,.38,0,1.49,.2,.16,.06);drift(o,0,-.12,.7,.36,.16,q,.014)
o=asset('Sniezyca-Trawa')
for i in range(9):a=2*pi*i/9;blades(o,'Sucha' if i%3 else 'Puch',[(cos(a)*.06,sin(a)*.06,cos(a)*.34+.12,sin(a)*.28,.26+.14*(i%2))],.05)
def wall(name,seed,h,deep):
 o=asset(name);q=rn(seed)
 for x,y,r,t in [(-1.65,.1,.62,.95),(-.95,-.2,.56,.72),(-.35,.16,.68,1.08),(.4,-.18,.6,.8),(1.0,.14,.66,1.0),(1.7,-.08,.58,.86)]:block(o,x,y,r,h*t,deep if q.random()>.3 else ('Kra' if deep=='Glebia' else 'MrozB'),q,'Puch',7,ry=r*.95,ch=.2)
 drift(o,-.9,-.75,1.0,.35,.3,q);drift(o,1.0,-.7,.9,.32,.24,q)
wall('Sniezyca-Urwisko',43,1.9,'Mroz');wall('Sniezyca-Urwisko-Lod',44,2.1,'Glebia')
massif(asset('Sniezyca-Grzbiet'),[(-3.0,0,2.0,2.7),(-1.0,.2,2.1,4.1),(1.2,-.1,2.0,3.0),(3.2,.1,1.9,3.5)],61,1.0,'Mroz')
finish('Sniezyca-01')
