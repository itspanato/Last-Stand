# Bezcieleśni:  blender -b -P Art/Blender/Bezcielesni/jednostki.py -- [początki nazw]
# Otchłań w kolorze nocy, macki, za dużo oczu i różowe pęknięcia. Barwa drużyny leży na strzępach materii, które ich okrywają.
# Każdy model pokazuje pełne ciało. Na niższych stopniach manifestacji gra rysuje go mniejszym i przygaszonym.
import sys,os
sys.path.insert(0,os.path.join(os.path.dirname(os.path.abspath(__file__)),'..'))
from wspolne import *
home(__file__)
def gaze(o,p,s,look=(0,-1,0),line=.008,lid='Void'):
 # Żółte oko z pionową źrenicą
 d=V(look).normalized();ball('Oko','Gaze',o,p,s,line,9);q=V(p)+d*s*.82
 g=root('Źrenica-pusta',q,o);g.rotation_euler=d.to_track_quat('-Y','Z').to_euler();ball('Źrenica','Dark',g,(0,0,0),(s*.2,s*.26,s*.6),0,7)
def maw(o,p,s,rot=(0,0,0),n=9,k='Rift'):
 # Okrągła paszcza z zębami dookoła
 g=root('Paszcza-pusta',p,o);g.rotation_euler=rot;lat('Wargi','VoidB',g,(0,0,0),[(-.02,s*1.12),(.05,s*1.1),(.09,s*.9)],12,.012);lat('Gardło',k,g,(0,0,.06),[(0,s*.9),(.035,s*.86)],12,0,smooth=False);ball('Czeluść','Dark',g,(0,0,.09),(s*.5,s*.5,.02),0,9)
 for i in range(n):a=2*pi*i/n;lat('Ząb','Fang',g,(cos(a)*s*.86,sin(a)*s*.86,.08),[(0,s*.13),(s*.42,.004)],4,.006,(sin(a)*.95,-cos(a)*.95,0),False)
def tentacle(o,pts,w=.09,k='Tentacle',cups=False,tip=.012):
 path(o,pts,k,w,tip,.013,7)
 if cups:
  for a,d in zip(pts,pts[1:]):m=V(a).lerp(V(d),.5);ball('Przyssawka','Rift',o,m+V((0,-w*.75,0)),(w*.35,w*.2,w*.35),0,6)
def crack(o,p,s,rot=(0,0,0),k='Rift'):prism('Pęknięcie',k,o,[(0,-s),(s*.22,-s*.3),(s*.06,-.02),(s*.3,s*.35),(.0,s),(-s*.12,s*.3),(-s*.3,.05),(-s*.05,-s*.35)],-.012,.012,p,rot,0)
def shroud(c,k,z,w,h,N=11,line=.017):return lat('Strzęp',k,c,(0,0,z),[(-h,w*1.05),(-h*.55,w*.98),(0,w*.72)],N,line,smooth=False,wob=lambda i,j:1+.2*(i%2)*(j<1))
def p_float(amp=.05,lean=.1):
 def f(N,t,k,hit):
  c=N['Ciało'];u,q=max(-k,0),max(k,0);c.rotation_euler.x+=lean+.25*q-.3*u;c.location.z+=amp*sin(2*t)*(not hit)+.12*u;c.location.y-=.2*q
  if not hit:c.rotation_euler.y+=.06*sin(t)
  for n,o in N.items():
   if n.startswith('Macka'):i=int(n[5:]);o.rotation_euler.x+=.22*sin(2*t+i*1.7)-.4*q+.25*u;o.rotation_euler.y+=.14*sin(t+i*2.3)
 return f

# ── Łaknący: głód na dwóch rękach ─────────────────────────────────────────
def b_laknacy(r):
 c=root('Ciało',(0,0,.06),r);lat('Ciało','Void',c,(0,0,0),[(.0,.09),(.14,.2),(.42,.25),(.7,.27),(.88,.18)],11,.019);shroud(c,'Team',.56,.29,.36);crack(c,(.08,-.265,.42),.13)
 maw(c,(0,-.2,.74),.19,(rad(72),0,0),8)
 for x,z,s in ((-.13,.95,.06),(.05,1.0,.075),(.17,.92,.045)):gaze(c,(x,-.09,z),s,(x*.8,-1,.25))
 for i in range(3):g=root('Macka%d'%i,((i-1)*.14,.12,.14),c);tentacle(g,[(0,0,0),((i-1)*.1,.2,-.04),((i-1)*.2,.4,.04),((i-1)*.16,.56,.0)],.07)
 for q,n in ((-1,'P'),(1,'L')):
  g=root('Dłoń.'+n,(q*.36,-.26,.42),c);path(g,[(-q*.14,.2,.24),(q*.06,.1,.12),(0,-.02,0)],'Void',.075,.055,.013,7)
  for i in (-1,0,1):spike(g,(i*.05,-.04,-.02),.26,.032,(rad(118),i*.25,0),'VoidB',.009,5)
unit('Laknacy',b_laknacy,both(p_float(.05,.16),hits(.7,True)))

# ── Szepczący: twarz z samych ust ─────────────────────────────────────────
def b_szepczacy(r):
 c=root('Ciało',(0,0,.14),r);shroud(c,'Void',.5,.26,.46);lat('Szal','Team',c,(0,0,.44),[(0,.33),(.1,.32),(.28,.2)],11,.016,smooth=False,wob=lambda i,j:1+.14*(i%2)*(j<1))
 h=root('Głowa',(0,-.03,.92),c);ball('Głowa','VoidB',h,(0,0,.02),(.18,.18,.25),.018,11);gaze(h,(0,-.13,.13),.075,(0,-1,.25))
 for z,w in ((-.02,.1),(-.12,.075)):prism('Usta','Rift',h,[(-w,.0),(0,.035),(w,.0),(0,-.035)],-.2,-.1,(0,0,z),line=.007);box('Szpara','Dark',h,(0,-.2,z),(w*1.3,.012,.014),line=0,bev=0)
 for i in range(5):a=(i-2)*.5;path(h,[(sin(a)*.13,.06,.2),(sin(a)*.3,.12,.36),(sin(a)*.34,.06,.52)],'Tentacle',.045,.008,.01,6)
 for q,n in ((-1,'P'),(1,'L')):
  g=root('Dłoń.'+n,(q*.3,-.28,.56),c);path(g,[(-q*.12,.2,.08),(q*.04,.08,-.04),(0,-.03,0)],'VoidB',.055,.04,.012,6)
  for i in (-1,0,1):spike(g,(i*.035,-.05,0),.17,.022,(rad(75),i*.4,0),'VoidB',.008,5)
 ball('Szept','Soul',c,(0,-.42,.66),.1,.012,8);ball('Żar','Light',c,(-.02,-.5,.68),(.04,.025,.045),0,6)
unit('Szepczacy',b_szepczacy,both(p_float(.06),cast))

# ── Bezkształtny: góra ciała, które nie może się zdecydować ───────────────
def b_bezksztaltny(r):
 c=root('Ciało',(0,0,0),r);q0=random.Random(11);lat('Bryła','Void',c,(0,0,0),[(0,.44,.4),(.12,.58,.52),(.5,.54,.5),(.9,.5,.44),(1.2,.3,.28),(1.28,.1)],13,.024,wob=lambda i,j:1+.09*sin(i*2.1+j*1.3));ball('Narośl','VoidB',c,(-.52,.06,1.0),(.28,.28,.26),.019,9);ball('Narośl','VoidB',c,(.36,.16,.8),(.3,.3,.3),.019,9)
 lat('Strzęp','Team',c,(0,.02,.98),[(-.42,.62,.56),(-.16,.55,.5),(.12,.44,.4),(.32,.2,.18)],13,.02,smooth=False,wob=lambda i,j:(1+.16*(i%2)*(j<1))*(1 if j else (.7 if i in (9,10) else 1)))
 maw(c,(0,-.47,.6),.27,(rad(84),0,0),11);maw(c,(-.42,-.2,1.06),.12,(rad(70),0,-.5),7)
 for x,y,z,s in ((.2,-.38,1.0,.09),(.0,-.4,1.08,.065),(.38,-.24,.94,.06),(-.2,-.42,.98,.05),(.3,-.44,.3,.055)):gaze(c,(x,y,z),s,(x*.7,-1,.2))
 for i,(x,y) in enumerate(((-.42,-.2),(.44,-.16),(-.38,.36),(.4,.38))):g=root('Macka%d'%i,(x,y,.14),c);q=1 if x>0 else -1;tentacle(g,[(0,0,0),(q*.2,-.08,.04),(q*.36,-.2,-.06),(q*.42,-.36,.02)],.12,cups=i<2)
 for q,n in ((-1,'P'),(1,'L')):
  g=root('Dłoń.'+n,(q*.7,-.3,.66),c);tentacle(g,[(-q*.26,.24,.3),(q*.0,.14,.3),(q*.06,.0,.06),(-q*.02,-.16,-.1)],.17,'VoidB',tip=.12);ball('Pięść','Void',g,(-q*.02,-.18,-.12),(.2,.2,.18),.018,9)
  for i in (-1,0,1):spike(g,(i*.1,-.32,-.12),.18,.05,(rad(95),0,0),'Fang',.01,5)
unit('Bezksztaltny',b_bezksztaltny,both(p_float(.02,.0),hits(.6,True)))

# ── Śniący: śpi, a jego sen bije za niego ─────────────────────────────────
def b_sniacy(r):
 c=root('Ciało',(0,0,.3),r);lat('Odwłok','VoidB',c,(0,.05,0),[(-.1,.1),(.06,.24),(.3,.26),(.5,.16)],11,.018);shroud(c,'Team',.4,.27,.3)
 h=root('Głowa',(0,-.05,.76),c);ball('Czaszka','Void',h,(0,.05,.14),(.33,.32,.31),.021,12);ball('Twarz','VoidB',h,(0,-.18,-.04),(.19,.14,.17),.014,9)
 for q in (-1,1):box('Powieka','Dark',h,(q*.075,-.315,-.02),(.1,.02,.022),(0,q*.25,0),0,0)
 gaze(h,(0,-.24,.24),.11,(0,-1,.35));crack(h,(.17,-.21,.28),.1,(0,0,.5))
 for i in range(6):x=(i-2.5)*.075;g=root('Macka%d'%i,(x,-.22,-.14),h);tentacle(g,[(0,0,0),(x*.5,-.05,-.14),(x*.8,.02,-.3)],.045)
 # Sen: trzy bryły krążące nad głową
 for i in range(3):a=i*2*pi/3+.6;g=root('Sen%d'%i,(cos(a)*.44,.04+sin(a)*.4,1.12+.08*i),c);crystal(g,(0,0,-.12),.26,.09,('Soul','Rift','Gaze')[i],(.3*i,.4,0));
 for q,n in ((-1,'P'),(1,'L')):
  g=root('Dłoń.'+n,(q*.36,-.22,.4),c);path(g,[(-q*.14,.18,.06),(q*.02,.06,-.04),(0,-.04,.04)],'VoidB',.06,.045,.012,6)
  for i in (-1,0,1):spike(g,(i*.035,-.06,.04),.16,.022,(rad(60),i*.4,0),'VoidB',.008,5)
def p_dream(N,t,k,hit):
 for i in range(3):g=N['Sen%d'%i];g.location.z+=.08*sin(2*t+i*2.1)+(.2*max(-k,0)-.3*max(k,0) if hit else 0);g.location.y-=.35*max(k,0);g.rotation_euler.z+=t
unit('Sniacy',b_sniacy,both(p_float(.06),cast,p_dream))

# ── Płaszcznik: latająca płachta oczu ─────────────────────────────────────
def b_plaszcznik(r):
 c=root('Ciało',(0,0,.34),r);ball('Grzbiet','Void',c,(0,0,.2),(.27,.42,.13),.019,12);maw(c,(0,-.36,.17),.13,(rad(80),0,0),8)
 for x,y,s in ((0,-.16,.1),(-.12,.06,.07),(.13,.08,.07),(0,.24,.055)):gaze(c,(x,y,.3),s,(x*.5,-.5,1))
 def w(g,q):
  P=[(0,.34),(q*.42,.4),(q*1.0,.12),(q*1.12,-.14),(q*.74,-.1),(q*.42,-.36),(0,-.38)];o=root('Płat-pusty',(0,0,0),g);o.rotation_euler.x=rad(-90)
  prism('Płat','Team',o,P if q>0 else P[::-1],-.03,.02,line=.018);prism('Podszycie','VoidB',o,[(0,.4),(q*.24,.42),(q*.16,-.42),(0,-.44)][::q],-.045,-.0,line=.01)
  for x,z in ((.52,.06),(.8,.0)):ball('Plama','Rift',o,(q*x,-.03,z),(.07,.015,.09),0,8)
 wings(c,w,.18,.2)
 for i in range(3):x=(i-1)*.12;g=root('Macka%d'%i,(x,.36,.16),c);tentacle(g,[(0,0,0),(x*.6,.24,.03),(x*1.2,.48,-.04),(x*1.0,.8+.1*(i==1),.02)],.07)
def p_ray(N,t,k,hit):
 fly(N,t,k,hit,.42,1)
 for i in range(3):N['Macka%d'%i].rotation_euler.z+=.2*sin(2*t+i);N['Macka%d'%i].rotation_euler.x+=.15*sin(t+i)
unit('Plaszcznik',b_plaszcznik,p_ray)

# ── Prastary z Pustki: bohater, wychodzi z pęknięcia i nie mieści się w nim
def b_prastary(r):
 c=root('Ciało',(0,0,.1),r)
 prism('Szczelina','Rift',c,[(0,-.72),(.2,-.4),(.14,-.1),(.4,.12),(.22,.4),(.1,.86),(-.06,.44),(-.36,.3),(-.2,-.02),(-.3,-.34)],-.02,.05,(0,.34,.86),(rad(-14),0,0),.016)
 lat('Trzon','Void',c,(0,.04,0),[(.1,.26),(.3,.4),(.7,.44),(1.06,.4),(1.34,.24),(1.42,.06)],13,.023,wob=lambda i,j:1+.06*sin(i*2.3+j));shroud(c,'Team',.62,.44,.46,13,.02)
 for q in (-1,1):prism('Płat','Team',c,[(0,0),(q*.36,.2),(q*.6,.02),(q*.5,-.34),(q*.36,-.16),(q*.22,-.4)][::q],-.02,.03,(q*.24,.16,1.14),(0,0,q*.25),.017)
 gaze(c,(0,-.32,1.06),.17,(0,-1,.2),.013)
 for x,z,s in ((-.24,1.22,.07),(.25,1.24,.075),(-.29,.98,.055),(.3,.96,.05),(-.1,1.32,.05),(.11,1.34,.045)):gaze(c,(x,-.27+.25*abs(x),z),s,(x*1.4,-1,.4))
 maw(c,(0,-.4,.7),.2,(rad(82),0,0),11)
 for i in range(6):
  a=pi*(i+.5)/6;x=cos(a);g=root('Macka%d'%i,(x*.3,.14,.98+.3*sin(a)),c);q=1 if x>0 else -1
  tentacle(g,[(0,0,0),(x*.34,.1,.24*sin(a)+.08),(x*.62,.0,.5*sin(a)+.04),(x*.74+q*.05,-.14,.74*sin(a)-.04)],.11,'Tentacle' if i%2 else 'VoidB')
 for i in range(6,10):x=(i-7.5)*.26;g=root('Macka%d'%i,(x,-.1,.18),c);tentacle(g,[(0,0,0),(x*.5,-.16,-.1),(x*.8,-.4,-.14),(x*1.3,-.5,-.02)],.1,cups=True)
 for q,n in ((-1,'P'),(1,'L')):
  g=root('Dłoń.'+n,(q*.6,-.3,.72),c);tentacle(g,[(-q*.26,.24,.26),(q*.02,.12,.24),(0,-.02,.02)],.13,'Void',tip=.08)
  for i in range(4):spike(g,((i-1.5)*.07,-.05,-.02),.3,.04,(rad(108),(i-1.5)*.22,0),'Fang',.01,5)
unit('Prastary-Z-Pustki',b_prastary,both(p_float(.05,.04),hits(.6,True)))

# ── Marionetkarz: porusza cudzymi ciałami ─────────────────────────────────
def b_marionetkarz(r):
 c=root('Ciało',(0,0,.2),r);shroud(c,'Void',.62,.27,.62,13);lat('Pelerynka','Team',c,(0,.02,.56),[(0,.38),(.1,.36),(.3,.18)],12,.017,smooth=False,wob=lambda i,j:1+.13*(i%2)*(j<1))
 h=root('Głowa',(0,-.05,1.04),c);ball('Maska','Soul',h,(0,-.06,.0),(.17,.14,.22),.016,10);ball('Kaptur','Void',h,(0,.05,.04),(.23,.2,.27),.018,10)
 for q in (-1,1):ball('Oczodół','Dark',h,(q*.065,-.185,.03),(.045,.03,.07),0,7);path(h,[(q*.1,.05,.24),(q*.26,.08,.42),(q*.2,.02,.6)],'Tentacle',.05,.01,.01,6)
 prism('Uśmiech','Rift',h,[(-.1,.03),(0,-.02),(.1,.03),(0,-.055)],-.205,-.15,(0,0,-.09),line=0)
 for q,n in ((-1,'P'),(1,'L')):
  g=root('Dłoń.'+n,(q*.46,-.24,.84),c);path(g,[(-q*.24,.2,-.02),(-q*.02,.1,.08),(0,-.02,.0)],'VoidB',.06,.045,.012,6)
  for e in (0,pi/2):box('Krzyżak','Trunk',g,(0,-.05,.0),(.34,.05,.05),(0,0,e+.4),.011,.01)
  for i in (-1,1):rod('Nić','Rift',g,(i*.13,-.05+i*.05,0),(i*.09,-.1,-.44),.009,0,4)
  k=root('Kukła.'+n,(0,-.1,-.6),g);ball('Kukła','Pale',k,(0,0,.18),(.075,.07,.08),.011,7);box('Kukła','Lath',k,(0,0,.04),(.11,.08,.16),line=.011,bev=.02)
  for i in (-1,1):rod('Kończyna','Lath',k,(i*.05,0,.1),(i*.13,-.02,.02),.02,.008,5);rod('Kończyna','Lath',k,(i*.03,0,-.03),(i*.05,-.02,-.16),.022,.008,5)
def p_puppet(N,t,k,hit):
 for n,s in (('P',1),('L',-1)):
  g=N['Kukła.'+n];g.rotation_euler.y+=.4*sin(2*t+s);g.location.z+=.05*sin(2*t+s)
unit('Marionetkarz',b_marionetkarz,both(p_float(.05),cast,p_puppet))

# ── Bestia: koszmar przywołany przez Prastarego ───────────────────────────
def b_bestia(r):
 c=root('Ciało',(0,0,0),r);ball('Zad','Void',c,(0,.4,.56),(.32,.36,.28),.021,11);ball('Barki','Void',c,(0,-.08,.7),(.4,.38,.34),.022,11);prism('Strzęp','Team',c,[(-.36,-.12),(-.24,.16),(.24,.16),(.36,-.12),(.14,-.05),(0,-.2),(-.14,-.05)][::-1],-.1,.3,(0,.08,.92),line=.017)
 for i in range(5):spike(c,(0,-.2+.2*i,.98-.06*i),.32-.03*i,.07,(rad(-30),0,0),'Rift',.013,5)
 h=root('Głowa',(0,-.46,.7),c);lat('Szczęki','VoidB',h,(0,.06,0),[(0,.24),(.2,.27),(.34,.24)],11,.018,(rad(88),0,0));maw(h,(0,-.27,.0),.21,(rad(90),0,0),11)
 for x,z,s in ((-.16,.2,.07),(.16,.2,.07),(0,.26,.055),(-.26,.08,.045),(.26,.08,.045)):gaze(h,(x,-.08,z),s,(x,-1,.6))
 for i in range(4):x=(i-1.5)*.14;g=root('Macka%d'%i,(x,.62,.56),c);tentacle(g,[(0,0,0),(x*.5,.2,.14),(x*1.2,.42,.1),(x*1.4,.62,.24)],.08)
 for i,y in enumerate((-.24,.42)):
  for q,n in ((-1,'P'),(1,'L')):
   g=root('Noga%d.%s'%(i,n),(q*.32,y,.05),r);path(g,[(-q*.06,.04,.54),(q*.12,.06,.34),(0,0,.02)],'VoidB',.12,.07,.015,7)
   for x in (-.06,.0,.06):spike(g,(x,-.03,.0),.17,.034,(rad(105),0,0),'Fang',.008,5)
def p_beast(N,t,k,hit):
 crawl(N,t,k,hit,['Noga0.P','Noga0.L','Noga1.P','Noga1.L'],.14,.22);N['Głowa'].rotation_euler.x+=.5*max(k,0)-.5*max(-k,0)
 for i in range(4):N['Macka%d'%i].rotation_euler.x+=.25*sin(2*t+i*1.6)
unit('Bestia',b_bestia,p_beast)
