# Wspólne części Bogorobów: bóg z drewna, dzwonów i złoconej blachy, gnomy oraz narzędzia.
# Zamek, prototyp i ruiny składają się z tych samych części, więc wszędzie widać tego samego boga.
import sys,os
sys.path.insert(0,os.path.join(os.path.dirname(os.path.abspath(__file__)),'..'))
import ls_model as L
from ls_model import *
def cog(o,p,r,k='Gold',t=.05,n=10,rot=(0,0,0),hole='Dark',line=.013):
 g=root('Koło',p,o);g.rotation_euler=rot;P=[]
 for i in range(n):
  for d,q in ((-.32,.8),(-.2,1),(.2,1),(.32,.8)):a=2*pi*(i+d)/n;P.append((cos(a)*r*q,sin(a)*r*q))
 prism('Zębatka',k,g,P,-t,t,line=line)
 if hole:lat('Otwór',hole,g,(0,0,0),[(-t*1.25,r*.34),(t*1.25,r*.34)],9,0,(rad(90),0,0),False)
 return g
def bell(o,p,s,k='Gold',line=.012):
 g=root('Dzwonek',p,o);lat('Dzwonek',k,g,(0,0,-s*1.1),[(0,s*.62),(s*.12,s*.64),(s*.28,s*.46),(s*.72,s*.33),(s*.95,s*.16),(s*1.02,s*.03)],10,line);ball('Serce','Char',g,(0,0,-s*1.16),s*.16,line*.6,6);return g
def nails(o,pts,s=.03,k='Gold'):
 for p in pts:ball('Nit',k,o,p,s,.006,6,rings=(-60,0,60))
def fire(o,p,s,line=.012):
 lat('Płomień','Flame',o,p,[(-.1*s,.4*s),(.25*s,.62*s),(.7*s,.4*s),(1.5*s,.01)],7,line,smooth=False,wob=lambda i,j:1+.18*(i%2));lat('Żar','Light',o,(p[0],p[1]-.3*s,p[2]),[(0,.2*s),(.25*s,.3*s),(.85*s,.01)],6,0)
def beam(o,a,d,w,k='Wood',line=.015):rod('Belka',k,o,a,d,w,line,6)
def plank(o,p,s,rot=(0,0,0),k='Lath',line=.013):box('Deska',k,o,p,s,rot,line,.015)
def chain(o,a,d,n=5,s=.045,k='Steel'):
 a=V(a);d=V(d)
 for i in range(n):
  q=a.lerp(d,(i+.5)/n)-V((0,0,.25*(d-a).length*sin(pi*(i+.5)/n)*.35));ball('Ogniwo',k,o,q,(s,s*.55,s) if i%2 else (s*.55,s,s),.008,6,rings=(-55,0,55))

# ── Bóg ───────────────────────────────────────────────────────────────────
# Każda część ma początek tam, gdzie łączy się z resztą, a s to skala: 1 daje tors wysoki na 1,3.
def torso(o,s=1,furnace=False,team=True):
 g=root('Tors',(0,0,0),o);g.scale=(s,)*3
 lat('Klepki','Lath',g,(0,0,0),[(0,.36,.32),(.12,.44,.4),(.55,.58,.5),(.95,.62,.52),(1.22,.44,.38),(1.3,.2)],16,.02,smooth=False,wob=lambda i,j:1+.035*(i%2))
 for z,x,y in ((.14,.465,.425),(.62,.62,.535),(1.02,.625,.535)):lat('Obręcz','Gold',g,(0,0,z),[(-.045,x,y),(.045,x,y)],16,.011,smooth=False)
 beam(g,(-.8,.02,1.14),(.8,.02,1.14),.12,'Wood',.018)
 for q in (-1,1):lat('Okucie','Gold',g,(q*.8,.02,1.14),[(-.07,.155),(.07,.155)],9,.012,(0,rad(90),0),False)
 if team:
  prism('Szarfa','Team',g,[(-.5,.5),(-.34,.62),(.56,-.3),(.4,-.42)],-.02,.03,(0,-.55,.62),line=.013) if not furnace else lat('Szarfa','Team',g,(0,0,.3),[(-.16,.56,.5),(-.08,.55,.5),(.06,.53,.47)],16,.013,smooth=False,wob=lambda i,j:1+.05*(i%2)*(j<1))
 if furnace:furn(g)
 else:
  # Łata z desek w miejscu, gdzie kiedyś będzie piec
  plank(g,(.12,-.53,.8),(.4,.05,.12),(0,.12,0),'Wood');plank(g,(.1,-.545,.6),(.36,.05,.12),(0,-.16,0),'Wood');nails(g,[(-.04,-.57,.82),(.28,-.57,.78),(-.04,-.58,.58),(.25,-.58,.62)],.026,'Steel')
 return g
def furn(g,p=(0,0,0)):
 q=root('Piec',p,g)
 prism('Rama','Copper',q,arch(.66,.32,8),-.64,-.42,(0,0,.34),line=.018);prism('Czeluść','Dark',q,arch(.5,.28,8),-.66,-.6,(0,0,.4),line=0);fire(q,(0,-.64,.44),.24,.0)
 for x in (-.12,.0,.12):beam(q,(x,-.71,.4),(x,-.71,.86),.018,'Char',.006)
 nails(q,[(cos(a)*.29,-.655,.66+sin(a)*.29) for a in (0,pi/4,pi/2,3*pi/4,pi)],.03)
 return q
def chimney(o,p,h=.5,r=.09,smoke=True):
 rod('Komin','Copper',o,p,(p[0],p[1],p[2]+h),r,.014,8);lat('Kołnierz','Gold',o,(p[0],p[1],p[2]+h),[(-.04,r*1.35),(.04,r*1.35)],8,.01,smooth=False)
 if smoke:ball('Dym','Paper',o,(p[0]+.05,p[1],p[2]+h+.16),r*1.35,.01,7);ball('Dym','Paper',o,(p[0]+.16,p[1]+.02,p[2]+h+.36),r*1.7,.01,7)
def mask(o,s=1,p=(0,0,0),halo=True):
 # Głowa bez twarzy: gładka złocona maska, aureola z obręczy i dzwonki.
 g=root('Głowa',p,o);g.scale=(s,)*3
 rod('Szyja','Wood',g,(0,.03,-.45),(0,.03,-.1),.13,.014,8);ball('Drewno','Lath',g,(0,.1,.06),(.35,.3,.44),.018,12)
 ball('Maska','Gold',g,(0,-.08,.06),(.34,.27,.45),.02,14);prism('Grzbiet','Gold',g,[(-.03,-.38),(.03,-.38),(.05,.0),(.03,.42),(-.03,.42),(-.05,.0)],-.385,-.3,(0,0,.06),line=.008)
 lat('Czepiec','Team',g,(0,.05,.26),[(-.04,.39,.35),(.08,.35,.32),(.2,.22,.2),(.26,.03)],12,.015,smooth=False)
 if halo:
  h=root('Aureola',(0,.24,.2),g)
  for i in range(16):a=2*pi*i/16;c=2*pi*(i+1)/16;beam(h,(cos(a)*.66,0,sin(a)*.66),(cos(c)*.66,0,sin(c)*.66),.045,'Gold',.01)
  for i in range(9):
   a=rad(-20+27.5*i);beam(h,(cos(a)*.3,.02,sin(a)*.3),(cos(a)*.84,.02,sin(a)*.84),.026,'Wood',.009);bell(h,(cos(a)*.9,-.02,sin(a)*.9+.06),.13,line=.009)
 return g
def fist(o,p,s=1,open_=False):
 g=root('Pięść',p,o);g.scale=(s,)*3;box('Dłoń','Lath',g,(0,0,0),(.3,.26,.26),line=.016,bev=.06)
 for i in range(4):
  x=-.12+.08*i
  if open_:rod('Palec','Wood',g,(x,-.05,.1),(x*1.5,-.1,.38),.045,.01,6,.035)
  else:box('Palec','Wood',g,(x,-.15,-.03),(.072,.12,.22),line=.01,bev=.025)
 rod('Kciuk','Wood',g,(.14,-.05,.0),(.2,-.18,.06),.045,.01,6);lat('Mankiet','Gold',g,(0,.02,.18) if not open_ else (0,.0,-.17),[(-.05,.17),(.05,.17)],9,.011,smooth=False);return g
def limb(o,a,d,w,k='Wood',cap='Gold',line=.016):
 rod('Belka',k,o,a,d,w,line,8,w*.88);ball('Przegub',cap,o,a,w*1.45,line*.9,9);v=(V(a)+V(d))/2;t=(V(d)-V(a)).normalized()*w*.35
 rod('Sznur','Thatch',o,v-t,v+t,w*1.12,.009,8)

# ── Gnomy ─────────────────────────────────────────────────────────────────
def cap(h,s=1,k='Team',lean=.35,top=True):
 # Spiczasta czapka z dzwonkiem na przekrzywionym końcu
 a=V((0,.03,.12))*s;q=a+V((lean*.25,.04,.26))*s;e=q+V((lean*.62,.05,.14))*s
 lat('Rondo',k,h,a-V((0,0,.05*s)),[(0,.31*s,.3*s),(.08*s,.29*s,.28*s)],12,.014,smooth=False);rod('Czapka',k,h,a,q,.26*s,.017,10,.15*s);rod('Czapka',k,h,q,e,.15*s,.015,9,.035*s)
 if top:bell(h,e+V((0,-.01,.03*s)),.1*s,line=.009)
def head(c,p,s=1,beard='White',goggles=True,k='Skin',hat='Team',lean=.35,mouth=False):
 h=root('Głowa',p,c);ball('Głowa',k,h,(0,0,0),(.26*s,.25*s,.23*s),.018,11);ball('Nos','PetalB' if k=='Skin' else k,h,(0,-.27*s,-.03*s),(.075*s,.09*s,.07*s),.012,8)
 for q in (-1,1):
  rod('Ucho',k,h,(q*.22*s,.02,.0),(q*.42*s,.06,.09*s),.07*s,.012,6,.012)
  if goggles:lat('Gogle','Gold',h,(q*.1*s,-.235*s,.06*s),[(-.03*s,.085*s),(.03*s,.085*s)],9,.01,(rad(90),0,0),False);ball('Szkło','Verdi',h,(q*.1*s,-.265*s,.06*s),(.058*s,.02*s,.058*s),0,8);ball('Blask','Light',h,(q*.1*s-.02*s,-.285*s,.08*s),.016*s,0,5)
  else:ball('Oko','Dark',h,(q*.09*s,-.235*s,.05*s),(.035*s,.02*s,.05*s),0,7);ball('Blask','Light',h,(q*.09*s-.01,-.255*s,.07*s),.013*s,0,5)
 if beard:lat('Broda',beard,h,(0,-.13*s,-.08*s),[(-.34*s,.02*s),(-.2*s,.13*s,.09*s),(-.04*s,.21*s,.14*s),(.02*s,.16*s,.1*s)],9,.015,smooth=False,wob=lambda i,j:1+.1*(i%2)*(j==1))
 if hat:cap(h,s,hat,lean)
 return h
