# Budynki Bogorobów:  blender -b -P Art/Blender/Bogoroby/budynki.py -- [zamki koszary reszta ziemia]
# Zamek to bóg w budowie na tronie z rusztowań. Poziomy dokładają części: nogi, tors z piecem, ręce, głowę.
# Głowa IV poziomu jest osobnym modelem, bo w grze obraca się za wrogami. Koszary to kuźnia, która udaje kaplicę.
import sys,os,random
D=os.path.dirname(os.path.abspath(__file__));sys.path.insert(0,D)
from czesci import *
PART=sys.argv[sys.argv.index('--')+1:] if '--' in sys.argv else ['zamki','koszary','reszta','ziemia']
NUM=['I','II','III','IV']
def new(n):L.fresh();return root(n)
def done(r,name):
 static(r,name);b.context.preferences.filepaths.save_version=0;b.ops.wm.save_as_mainfile(filepath=os.path.join(D,name+'-01.blend'))
def ground(R,w,d,seed=0):lat('Ziemia','Dust',R,(0,0,0),[(0,w,d),(.04,w*.97,d*.97)],30,.0,wob=lambda i,j:1+.06*sin(i*pi/5+seed)+.035*sin(i*pi*7/15+seed))
def crate(o,x,y,s=.36,rot=0,z=0):
 g=root('Skrzynia',(x,y,z+s/2),o);g.rotation_euler.z=rot;box('Skrzynia','Lath',g,(0,0,0),(s,s,s),line=.015)
 for q in (-1,1):box('Listwa','Wood',g,(q*s*.4,-s*.5,0),(s*.13,.03,s*1.02),line=.007,bev=.005);box('Listwa','Wood',g,(0,-s*.5,q*s*.4),(s*1.02,.03,s*.13),line=.007,bev=.005)
def planks(o,x,y,rot=0,n=4,l=1.0):
 g=root('Stos',(x,y,0),o);g.rotation_euler.z=rot
 for i in range(n):plank(g,(.03*(i%2),(i%2)*.17-.08,.05+.075*(i//2)),(l-.06*i,.16,.07),(0,0,.04*(i%3-1)))
def barrel(o,x,y,s=1):
 lat('Beczka','Lath',o,(x,y,0),[(0,.15*s),(.2*s,.2*s),(.42*s,.15*s)],10,.015)
 for z in (.1,.32):lat('Obręcz','Copper',o,(x,y,z*s),[(-.02*s,.185*s),(.02*s,.185*s)],10,.008,smooth=False)
def ladder(o,a,d,w=.24,n=6):
 a=V(a);d=V(d)
 for q in (-1,1):beam(o,a+V((q*w/2,0,0)),d+V((q*w/2,0,0)),.03,'Wood',.011)
 for i in range(n):p=a.lerp(d,(i+.6)/n);beam(o,p-V((w/2,0,0)),p+V((w/2,0,0)),.022,'Lath',.008)
def drape(o,x,y,z,w,h,rot=0):
 g=root('Chorągiew',(x,y,z),o);g.rotation_euler.z=rot;prism('Chorągiew','Team',g,[(-w/2,0),(-w/2,-h),(0,-h*.82),(w/2,-h),(w/2,0)],-.03,.02,line=.016);rod('Drążek','Gold',g,(-w/2-.06,0,0),(w/2+.06,0,0),.03,.01,6);cog(g,(0,-.05,-h*.4),w*.26,'Gold',.02,8,line=.008)
def banner(o,x,y,h=1.4,L_=.6,H=.34):
 rod('Maszt','Wood',o,(x,y,0),(x,y,h),.035,.012,6);cog(o,(x,y,h+.1),.11,'Gold',.03,8,line=.01);f=flag('Flaga','Team',o,x+.02,h-.2,L_,H,.014);f.location.y=y
def gable(o,w,y0,y1,z0,z1,k='Lath',t=.09,over=.16,line=.02,rows=1):
 # Dwuspadowy dach z desek
 for s in (-1,1):
  q=over/w;e=(s*(w+over),z0-(z1-z0)*q);P=[(0,z1),(0,z1+t*1.3),(e[0],e[1]+t),(e[0],e[1])];prism('Połać',k if s>0 else 'Team',o,P if s<0 else P[::-1],y0,y1,line=line)
 rod('Kalenica','Gold',o,(0,y0-.03,z1+t),(0,y1+.03,z1+t),.055,.013,7)
 # Listwy na deskach dachu
 for i in range(1,rows_:=max(3,round((y1-y0)/.38))):
  y=y0+(y1-y0)*i/rows_
  for s in (-1,1):q=over/w;rod('Listwa','Gold' if s<0 else 'Wood',o,(s*.05,y,z1+t*1.15),(s*(w+over*.9),y,z0-(z1-z0)*q*.9+t*1.05),.026,.006,5)

# ── Zamek ─────────────────────────────────────────────────────────────────
SEAT=1.28
def throne(R,n,H):
 # Kamienny podest i rusztowanie, które rośnie z bogiem
 box('Podest','Plinth',R,(0,.2,.15),(3.7,3.3,.3),line=.024,bev=.07);box('Podest','Stone',R,(0,.45,.4),(2.95,2.4,.24),line=.02,bev=.05)
 for i in range(3):box('Stopień','Stone',R,(0,-1.55-.17*i,.24-.08*i),(1.1+.12*i,.2,.1),line=.011,bev=.02)
 for s in (-1,1):
  for y in (-.55,.55,1.5):
   h=H if y>1 else H*.92 if y>0 else 1.75;beam(R,(s*1.3,y,.45),(s*1.3,y,h),.075,'Wood',.017);lat('Skuwka','Gold',R,(s*1.3,y,h),[(-.05,.105),(.06,.1)],7,.011,smooth=False)
  for z in [1.1,1.7]+[q for q in (2.55,3.35,4.1) if q<H-.1]:beam(R,(s*1.3,.45 if z>1.8 else -.65,z),(s*1.3,1.6,z),.05,'Wood',.013)
  beam(R,(s*1.36,.55,.55),(s*1.36,1.5,1.65),.04,'Lath',.012);beam(R,(s*1.36,1.5,1.8),(s*1.36,.55,min(H-.2,2.6)),.04,'Lath',.012)
  plank(R,(s*1.3,.98,1.76),(.52,1.25,.07));plank(R,(s*.98,-.15,1.62),(.36,1.35,.16),k='Wood',line=.018);ball('Gałka','Gold',R,(s*.98,-.86,1.66),.15,.015,10)
 for z in [1.1]+[q for q in (2.55,3.35,4.1) if q<H-.1]:beam(R,(-1.42,1.5,z),(1.42,1.5,z),.05,'Wood',.013)
 box('Siedzisko','Wood',R,(0,.55,SEAT-.16),(1.9,1.5,.2),line=.02,bev=.04)
 # Oparcie z desek różnej długości
 for i in range(7):x=-.84+.28*i;h=H-.75-.32*abs(i-3)/3-(.22 if i in (1,4) else 0);plank(R,(x,1.32,SEAT+(h-SEAT)/2),(.25,.1,h-SEAT),k='Lath' if i%2 else 'Wood',line=.016)
 cog(R,(0,1.24,H-.62),.38,'Gold',.07,12)
def seated_legs(R):
 for s in (-1,1):
  x=s*.46;limb(R,(x*.9,.5,SEAT+.16),(x,-.72,SEAT+.2),.24);limb(R,(x,-.76,SEAT+.12),(x*1.05,-.8,.62),.21)
  lat('Nakolannik','Gold',R,(x,-.93,SEAT+.17),[(-.2,.27,.18),(.18,.27,.18)],10,.018,smooth=False);box('Stopa','Lath',R,(x*1.05,-1.0,.44),(.46,.78,.28),line=.022,bev=.08)
  for i in range(4):box('Palec','Wood',R,(x*1.05-.165+.11*i,-1.42,.39),(.095,.16,.17),line=.011,bev=.035)
  lat('Bransoleta','Gold',R,(x*1.04,-.8,.72),[(-.05,.275),(.06,.27)],10,.013,smooth=False);bell(R,(s*.82,-.98,1.12),.2);lat('Pas','Team',R,(x*1.02,-.79,.98),[(-.09,.245),(.09,.25)],10,.013,smooth=False)
 box('Kobierzec','Team',R,(0,-.35,SEAT-.02),(.34,.95,.06),line=.012);prism('Kobierzec','Team',R,[(-.17,0),(.17,0),(.17,-.62),(0,-.78),(-.17,-.62)],-.88,-.83,(0,0,SEAT),line=.014)
def crane(R,x,y,h,load,side=1):
 beam(R,(x,y,.1),(x,y,h),.08,'Wood',.017);beam(R,(x,y,h-.05),(x-side*1.05,y-.25,h+.42),.06,'Wood',.014);beam(R,(x,y,h-.65),(x-side*.6,y-.14,h+.2),.045,'Lath',.012);cog(R,(x-side*1.05,y-.3,h+.4),.13,'Gold',.04,8);e=V((x-side*1.05,y-.32,h+.32));rod('Lina','Thatch',R,e,e-V((0,0,load)),.022,.007,5);return e-V((0,0,load))
def castle(n,god=True):
 R=new('Zamek-Bogoroby-'+NUM[n-1] if god else 'Tron-Bogoroby');ground(R,2.75,2.5,n);H=[2.95,3.7,4.05,4.35][n-1];throne(R,n,H)
 if god:
  seated_legs(R)
  if n>=2:
   T=root('Bóg',(0,.42,SEAT+.1),R);torso(T,1.12,True);bell(T,(-.84,-.05,1.02),.22);bell(T,(.84,-.05,1.02),.22)
   chimney(R,(-.5,1.0,2.55),1.0+.1*n,.13);chimney(R,(.5,1.0,2.55),.8+.1*n,.1,n>2)
   if n<4:rod('Szyja','Wood',T,(0,.02,1.4),(0,.02,1.62),.13,.015,8)
  if n>=3:
   for s in (-1,1):
    a=V((s*.97,.44,2.82));ball('Bark','Team',R,a+V((0,0,.05)),(.33,.31,.25),.022,11);nails(R,[a+V((s*.1*i,-.29,.09)) for i in (-1,0,1)],.035)
    if s<0:e=V((-1.33,.02,2.12));limb(R,a,e,.16);h=V((-1.0,-.62,1.88));limb(R,e,h,.16);fist(R,h+V((0,-.1,-.02)),1.45)
    else:
     # Prawa ręka wzniesiona: na dłoni skacze iskra, która broni zamku
     e=V((1.5,.12,2.5));limb(R,a,e,.16);h=V((1.42,-.32,3.18));limb(R,e,h,.15);fist(R,h+V((0,-.03,.2)),1.45,True);ball('Iskra','Light',R,h+V((0,-.12,.86)),.13,.013,8)
     for i in range(6):q=i*pi/3;lat('Promień','Gold',R,h+V((cos(q)*.16,-.12,.86+sin(q)*.16)),[(0,.045),(.16,.005)],4,.008,(0,pi/2-q,0),False)
  # Na budowie zawsze czeka następna część
  if n==1:
   p=crane(R,1.95,.9,3.0,.95);T=root('Tors',tuple(p-V((0,0,1.0))),R);T.scale=(.72,)*3;lat('Klepki','Lath',T,(0,0,0),[(0,.4),(.5,.56),(1.0,.58),(1.25,.4)],14,.018,smooth=False,wob=lambda i,j:1+.035*(i%2))
   for z in (.2,.95):lat('Obręcz','Gold',T,(0,0,z),[(-.05,.6 if z>.5 else .48),(.05,.6 if z>.5 else .49)],14,.011,smooth=False)
  if n==2:p=crane(R,2.0,.8,3.3,.5);limb(R,p,p-V((.05,0,.5)),.13);fist(R,p-V((.05,.0,.72)),1.25)
  if n==3:p=crane(R,-1.55,1.75,4.3,.35);g=mask(R,.8,tuple(p-V((0,0,.36))),False)
  if n==4:
   rod('Szyja','Wood',R,(0,.42,2.9),(0,.42,3.12),.19,.018,9)
   for s in (-1,1):bell(R,(s*1.3,1.5,H+.1+.0),.3);cog(R,(s*1.3,.55,H*.92+.2),.2,'Gold',.05,10)
 else:
  # Pusty tron w Dniu Stworzenia: zerwane sznury, odcisk siedzenia i ani śladu obrony
  box('Poduszka','Team',R,(0,.45,SEAT),(1.3,1.1,.12),line=.017,bev=.05)
  for s in (-1,1):rod('Sznur','Thatch',R,(s*1.3,.55,3.2),(s*.75,.3,2.2),.035,.01,6);bell(R,(s*1.3,1.5,H),.3)
 drape(R,-1.3,-.62,1.55,.42,.85);drape(R,1.3,-.62,1.55,.42,.85)
 ladder(R,(-1.72,-.75,.05),(-1.42,.35,1.75))
 crate(R,1.8,-1.35,.4,.2);crate(R,2.1,-.85,.3,-.3);barrel(R,-1.95,-1.15);barrel(R,-1.6,-1.5,.85);planks(R,1.95,.1 if n!=2 else -.1,1.3)
 if n>=2:banner(R,-2.15,-.35,1.5+.1*n);cog(R,(2.05,-1.75,.24),.24,'Copper',.05,10,(-.35,0,.3))
 if n>=3:banner(R,2.25,-.35,1.5+.1*n,-.6)
 done(R,R.name)
if 'zamki' in PART:
 for n in (1,2,3,4):castle(n)
 castle(4,False)
 R=new('Glowa-Bogoroby');mask(R,1.28,(0,0,.52));done(R,R.name)

# ── Koszary: kuźnia, która udaje kaplicę ──────────────────────────────────
def anvil(o,x,y,s=1):
 g=root('Kowadło',(x,y,0),o);g.scale=(s,)*3;lat('Pniak','Wood',g,(0,0,0),[(0,.2),(.26,.18)],9,.014);prism('Kowadło','Steel',g,[(-.12,0),(.12,0),(.08,.1),(.24,.16),(.24,.27),(-.38,.27),(-.1,.14)],-.09,.09,(0,0,.26),line=.016)
def rosette(o,p,r,lit=True):
 cog(o,p,r,'Gold',.05,12,hole=None);lat('Szkło','Flame' if lit else 'Dark',o,(p[0],p[1]-.05,p[2]),[(-.02,r*.6),(.02,r*.6)],14,0,(rad(90),0,0),False)
 for i in range(6):a=i*pi/3;rod('Szpros','Wood',o,(p[0],p[1]-.085,p[2]),(p[0]+cos(a)*r*.62,p[1]-.085,p[2]+sin(a)*r*.62),.022,0,5)
def turret(o,x,y,z,s=1,spire=.7):
 for qx in (-1,1):
  for qy in (-1,1):beam(o,(x+qx*.2*s,y+qy*.2*s,z),(x+qx*.18*s,y+qy*.18*s,z+.6*s),.04*s,'Wood',.012)
 bell(o,(x,y,z+.6*s),.27*s);lat('Daszek','Team',o,(x,y,z+.6*s),[(0,.4*s),(spire*s,.02)],4,.018,(0,0,pi/4),False);ball('Gałka','Gold',o,(x,y,z+(.62+spire)*s),.06*s,.01,7)
def hearth(o,x,y,s=1):
 g=root('Palenisko',(x,y,0),o);g.scale=(s,)*3;box('Palenisko','Stone',g,(0,0,.22),(.6,.5,.44),line=.018,bev=.05);box('Żar','Char',g,(0,0,.45),(.44,.36,.05),line=0,bev=0);fire(g,(0,-.02,.46),.22)
def barracks(n):
 R=new('Koszary-Bogoroby-'+NUM[n-1]);ground(R,1.95+.08*n,1.45+.05*n,n*2)
 if n==1:
  # Wiata z desek, jeden dzwonek i kowadło
  for s in (-1,1):
   for y in (-.35,.85):beam(R,(s*.8,y,0),(s*.8,y,1.15),.07,'Wood',.016)
  gable(R,.85,-.5,1.0,1.1,1.75);prism('Szczyt','Lath',R,[(-.6,0),(.6,0),(0,.48)],-.42,-.34,(0,0,1.18),line=.016);cog(R,(0,-.46,1.38),.16,'Gold',.03,10)
  for i in range(5):plank(R,(-.64+.32*i,.88,.52),(.29,.08,1.0-.1*(i%2)),k='Lath' if i%2 else 'Wood')
  hearth(R,-.35,.45);anvil(R,.35,-.05);bell(R,(0,-.52,1.18),.2);barrel(R,1.25,.35);planks(R,-1.35,.2,1.4,4,.8);crate(R,1.2,-.4,.3,.3)
 else:
  w=.86+.1*(n-2);H=1.05+.15*(n-2);stone_=n>=3
  box('Podmurówka','Plinth',R,(0,.25,.12),(2*w+.22,1.75,.24),line=.022,bev=.05);box('Kuźnia','Stone' if stone_ else 'Lath',R,(0,.25,.2+H/2),(2*w-.1,1.45,H),line=.024,bev=.04)
  for s in (-1,1):
   for y in (-.5,1.0):beam(R,(s*(w-.05),y,.15),(s*(w-.05),y,.25+H),.085,'Wood',.017)
   beam(R,(s*(w-.05),-.52,.35),(s*.36,-.52,H*.95),.04,'Wood',.011)
  prism('Szczyt','Lath',R,[(-w,0),(w,0),(0,.86)],-.52,-.42,(0,0,H+.16),line=.018);gable(R,w,-.72,1.12,H+.16,H+1.0)
  prism('Portal','Gold',R,arch(.66,H*.5,8),-.6,-.46,(0,0,.18),line=.016);prism('Wrota','Dark',R,arch(.5,H*.48,8),-.63,-.56,(0,0,.18),line=0);fire(R,(0,-.63,.26),.22,.0)
  for i in range(2):box('Stopień','Plinth',R,(0,-.72-.16*i,.13-.06*i),(.9+.1*i,.2,.12),line=.011,bev=.02)
  rosette(R,(0,-.56,H+.5),.21+.03*n);turret(R,0,-.15 if n<4 else .0,H+.88,.75+.12*(n-2),.75+.15*(n-2));chimney(R,(w*.62,.75,H+.35),.8,.12)
  anvil(R,1.35+.05*n,-.62,.9);barrel(R,-1.4,-.5);crate(R,-1.45,.05,.34,.2)
  if n>=3:
   chimney(R,(-w*.62,.75,H+.35),.65,.1,False)
   for s in (-1,1):
    box('Nawa','Lath',R,(s*(w+.3),.35,.45),(.62,1.15,.9),line=.02,bev=.03);prism('Daszek','Team' if s<0 else 'Lath',R,[(s*-.02,.42),(s*.72,0),(s*.72,-.09),(s*-.02,.3)][::s],-.36,1.02,(s*w,0,.95),line=.018);prism('Okno','Flame',R,arch(.22,.2,6),-.26,-.22,(s*(w+.32),0,.35),line=.013)
    drape(R,s*(w-.2),-.62,H+.02,.3,.62)
  if n==4:
   # Dwie drewniane dłonie trzymają dach, a na kalenicy obraca się wielkie koło
   for s in (-1,1):
    x=s*(w+.62);limb(R,(x+s*.12,-.55,.1),(x,-.55,1.05),.13);fist(R,(x-s*.05,-.55,1.3),1.35,True);banner(R,s*2.0,-.95,1.7,-s*.5)
   cog(R,(0,.72,H+1.32),.46,'Gold',.07,14);hearth(R,-1.75,-.35,.7)
  else:banner(R,-1.75,-.75,1.25+.1*n,.45,.28)
 done(R,R.name)
if 'koszary' in PART:
 for n in (1,2,3,4):barracks(n)

if 'reszta' in PART:
 # Wieża: drewniana ambona z nitownicą na obrotnicy
 R=new('Wieza-Bogoroby');ground(R,1.05,1.0)
 box('Cokół','Plinth',R,(0,0,.12),(1.35,1.35,.24),line=.022,bev=.05)
 for qx in (-1,1):
  for qy in (-1,1):beam(R,(qx*.52,qy*.52,.2),(qx*.38,qy*.38,2.0),.075,'Wood',.017)
 for z,x in ((.75,.5),(1.4,.45)):
  for q in (-1,1):beam(R,(-x,q*x,z),(x,q*x,z),.04,'Lath',.012);beam(R,(q*x,-x,z),(q*x,x,z),.04,'Lath',.012)
 beam(R,(-.5,-.5,.75),(.44,-.44,1.4),.035,'Lath',.011);box('Ambona','Wood',R,(0,0,2.02),(1.15,1.15,.13),line=.02,bev=.03)
 for i in range(8):a=i*pi/4+pi/8;plank(R,(cos(a)*.52,sin(a)*.52,2.27),(.36,.07,.4),(0,0,a+pi/2),'Lath' if i%2 else 'Wood')
 drape(R,0,-.62,2.2,.42,.8);rod('Obrotnica','Gold',R,(0,0,2.05),(0,0,2.45),.13,.014,9);rod('Nitownica','Copper',R,(0,.42,2.55),(0,-.75,2.62),.17,.02,10,.12);lat('Wylot','Gold',R,(0,-.78,2.62),[(-.07,.19),(.07,.19)],10,.014,(rad(90),0,0),False);ball('Otwór','Dark',R,(0,-.88,2.62),(.11,.03,.11),0,8);ball('Zbiornik','Copper',R,(0,.2,2.78),(.17,.22,.17),.016,10);cog(R,(.24,.1,2.56),.17,'Gold',.04,9,(0,0,pi/2))
 rod('Maszt','Wood',R,(.0,.5,2.05),(.0,.5,3.3),.04,.012,6);bell(R,(-.22,.46,3.2),.24);beam(R,(-.3,.5,3.24),(.12,.5,3.24),.035,'Wood',.01);lat('Daszek','Team',R,(0,.5,3.28),[(0,.3),(.35,.02)],6,.015,smooth=False);done(R,R.name)
 # Chata: warsztat na kołach
 R=new('Chata-Bogoroby');ground(R,1.25,1.1)
 for x in (-.5,.45):
  for y in (-.38,.55):lat('Koło','Wood',R,(x,y,.24),[(-.05,.24),(.05,.24)],12,.016,(rad(90),0,0),False);lat('Piasta','Gold',R,(x,y,.24),[(-.07,.08),(.07,.08)],8,.009,(rad(90),0,0),False)
 g=root('Wóz',(-.02,.08,.3),R);box('Buda','Lath',g,(0,0,.42),(1.35,.85,.75),line=.022,bev=.04);
 h=root('Dach',(0,0,.78),g);h.rotation_euler.z=pi/2;gable(h,.46,-.78,.78,0,.42);prism('Drzwi','Dark',g,arch(.34,.32,6),-.46,-.42,(.25,0,.08),line=.013);cog(g,(-.3,-.46,.5),.17,'Gold',.03,10);chimney(g,(-.42,.1,1.0),.45,.08);bell(g,(.72,-.3,.8),.17);crate(R,.95,-.5,.28,.3);anvil(R,-.85,-.65,.75);done(R,R.name)
 # Pociski
 R=new('Pocisk-Nit');rod('Trzpień','Steel',R,(0,.2,0),(0,-.12,0),.055,.014,7);lat('Łeb','Gold',R,(0,.2,0),[(-.03,.12),(.05,.1)],9,.014,(rad(-90),0,0),False);lat('Czubek','Steel',R,(0,-.12,0),[(0,.055),(.12,.005)],7,.012,(rad(90),0,0));done(R,R.name)
 R=new('Pocisk-Plan');prism('Plan','Paper',R,[(-.2,.05),(0,-.03),(.2,.05),(.0,.02)],-.26,.2,line=.014);prism('Dziób','Verdi',R,[(-.1,.02),(0,-.04),(.1,.02),(0,.03)],-.36,-.22,line=.01);ball('Iskra','Light',R,(0,.3,0),.06,.01,7);ball('Iskra','Flame',R,(.03,.45,.02),.045,.008,6);done(R,R.name)
 R=new('Pocisk-Bomba');ball('Bomba','Char',R,(0,0,0),.17,.02,11);lat('Pas','Gold',R,(0,0,0),[(-.03,.175),(.03,.175)],11,.01,smooth=False);rod('Lont','Thatch',R,(0,0,.15),(.05,0,.26),.025,.008,5);fire(R,(.05,0,.26),.08,.008);done(R,R.name)
 # Plac budowy przed zamkiem: krąg z desek, na którym rośnie prototyp
 R=new('Plac-Bogoroby');lat('Trociny','DustB',R,(0,0,0),[(0,1.45,1.3),(.02,1.42,1.27)],22,0,wob=lambda i,j:1+.05*sin(i*pi*3/11));lat('Pomost','Lath',R,(0,0,0),[(0,.98),(.09,.96)],14,.018,smooth=False)
 for i in range(5):box('Szpara','Wood',R,(-.6+.3*i,0,.095),(.03,1.5-.25*abs(i-2),.01),line=0,bev=0)
 for s in (-1,1):beam(R,(s*1.05,.45,0),(s*1.05,.45,1.9),.06,'Wood',.015);lat('Skuwka','Gold',R,(s*1.05,.45,1.9),[(-.04,.09),(.05,.085)],7,.01,smooth=False);beam(R,(s*1.05,.45,.9),(s*.75,.62,0),.035,'Lath',.01)
 beam(R,(-1.2,.45,1.78),(1.2,.45,1.78),.05,'Wood',.013);barrel(R,1.15,-.35,.75);crate(R,-1.15,-.3,.28,.3);done(R,R.name)
 # Ruiny
 R=new('Ruiny-Zamek-Bogoroby');lat('Pogorzelisko','DustB',R,(0,0,0),[(0,3.0,2.6),(.03,2.9,2.5)],26,0,wob=lambda i,j:1+.07*sin(i*pi*3/13)+.05*sin(i*pi*7/13))
 box('Podest','Plinth',R,(0,.3,.12),(3.3,2.8,.24),line=.022,bev=.06)
 for s,h in ((-1,1.9),(1,.9)):
  for y in (-.4,1.3):beam(R,(s*1.3,y,.2),(s*(1.3+.1*(y>0)),y,h*(1 if y>0 else .6)),.075,'Wood',.017)
 beam(R,(-1.3,1.3,1.5),(.6,1.0,.3),.06,'Wood',.015);beam(R,(1.5,.9,.3),(-.3,-.5,.3),.07,'Wood',.016)
 g=root('Głowa',(-.55,-.75,.5),R);g.rotation_euler=(rad(-38),rad(28),.5);mask(g,1.15,(0,0,0),False)
 T=root('Tors',(.75,.55,.5),R);T.rotation_euler=(rad(75),0,.6);torso(T,.95,False)
 fist(R,(1.45,-.95,.4),1.4,True);bell(R,(-1.7,-.7,.5),.4);planks(R,-1.6,.6,.5,5,1.1);cog(R,(.45,-1.45,.2),.32,'Gold',.05,10,(-.9,.2,.2));chimney(R,(-.2,1.1,.2),.5,.11);done(R,R.name)
 R=new('Ruiny-Koszary-Bogoroby');lat('Pogorzelisko','DustB',R,(0,0,0),[(0,1.85,1.45),(.03,1.8,1.4)],24,0,wob=lambda i,j:1+.07*sin(i*pi/4)+.05*sin(i*pi*7/12))
 box('Podmurówka','Plinth',R,(0,.2,.11),(1.9,1.4,.22),line=.02,bev=.05)
 for i,h in enumerate((.9,.6,1.05,.35,.5)):plank(R,(-.74+.36*i,.75,.2+h/2),(.32,.1,h),k='Lath' if i%2 else 'Wood')
 beam(R,(-.8,-.35,.2),(-.72,-.35,.95),.08,'Wood',.016);beam(R,(.9,.4,.2),(-.2,-.5,.3),.07,'Wood',.015);bell(R,(.35,-.65,.42),.34);anvil(R,-1.25,-.45,.9);cog(R,(1.2,-.35,.2),.27,'Gold',.05,10,(-.8,.3,0));crate(R,1.35,.45,.3,.4);done(R,R.name)

# ── Ziemia: plac budowy z trocinami, przerwa na trzy drogi ────────────────
if 'ziemia' in PART:
 R=new('Ziemia-Bogoroby');q=random.Random(5);N=64;r=9.5;ph=[q.uniform(0,6) for _ in range(3)];w=lambda a:1+.035*sin(3*a+ph[0])+.03*sin(7*a+ph[1])+.02*sin(13*a+ph[2])
 def blot(k,rr,z,cx=0,cy=0,m=N,sh=0):mk('Plama',mesh('Plama',[(cx+cos(2*pi*i/m)*rr*w(2*pi*i/m+sh),cy+sin(2*pi*i/m)*rr*w(2*pi*i/m+sh),z) for i in range(m)]+[(cx,cy,z)],[(i,(i+1)%m,m) for i in range(m)],False),k,R,line=0)
 blot('DustB',r*.97,.006);blot('Dust',r*.88,.009)
 for i in range(30):a=q.uniform(0,2*pi);u=q.uniform(.28,.82)*r;blot('DustB',q.uniform(.03,.08)*r,.012,cos(a)*u,sin(a)*u,14,i)
 # Drogi wychodzą pod kątem 0, 45 i 90 stopni, więc składy materiałów stoją tylko po drugiej stronie.
 def thing(i,x,y):
  k=i%6
  if k==0:planks(R,x,y,q.uniform(0,3),6,1.2)
  elif k==1:crate(R,x,y,.42,q.uniform(0,1));crate(R,x+.35,y-.3,.3,q.uniform(0,1))
  elif k==2:barrel(R,x,y,1.1);barrel(R,x+.42,y+.1,.9)
  elif k==3:cog(R,(x,y,.3),.42,'Copper',.06,10,(-.5,0,q.uniform(-.5,.5)))
  elif k==4:beam(R,(x,y,0),(x,y,1.3),.06,'Wood',.015);beam(R,(x-.35,y,1.2),(x+.35,y,1.2),.045,'Wood',.013);bell(R,(x-.2,y,1.15),.2);bell(R,(x+.2,y,1.15),.16)
  else:lat('Pień','Lath',R,(x-.5,y,.18),[(0,.18),(1.1,.17)],9,.018,(0,rad(90),0));lat('Pień','Lath',R,(x-.45,y+.33,.18),[(0,.17),(1.0,.16)],9,.018,(0,rad(90),0))
 for i in range(24):a=rad(116+218*(i+q.uniform(.15,.85))/24);u=r*q.uniform(.79,.92);thing(i,cos(a)*u,sin(a)*u)
 for a in (22,68):
  for d in (.72,.86):thing(int(d*100)+a,cos(rad(a))*r*d,sin(rad(a))*r*d)
 done(R,R.name)
