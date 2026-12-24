# Jednostki demonów:  blender -b -P Art/Blender/Demony/jednostki.py -- [nazwy małymi literami; bez nazw robi wszystkie]
# Klatki 1–24 to marsz, od 31 atak, trafienie w klatce 41. Barwa drużyny leży na naramiennikach, pasach i skrzydłach, widać ją z góry.
import sys,os
D=os.path.dirname(os.path.abspath(__file__));sys.path.insert(0,os.path.join(D,'..'))
import ls_model as L
from ls_model import *
WHO=sys.argv[sys.argv.index('--')+1:] if '--' in sys.argv else []
END,HIT=56,41
FR=[*range(1,25),*range(31,END+1)]
def bones(o):
 yield o
 for c in o.children:
  if c.type=='EMPTY':yield from bones(c)
def ease(f,keys):
 for (x,u),(y,w) in zip(keys,keys[1:]):
  if x<=f<=y:q=(f-x)/(y-x);q=q*q*(3-2*q);return u+(w-u)*q
 return 0
def unit(name,build,pose):
 if WHO and name.lower() not in WHO:return
 L.fresh();r=root(name);build(r);nodes=list(bones(r));N={o.name:o for o in nodes}
 rest=[(o.location.copy(),o.rotation_euler.copy(),o.scale.copy()) for o in nodes];s=b.context.scene;s.frame_start=1;s.frame_end=END
 for f in FR:
  for o,(p,a,c) in zip(nodes,rest):o.location=p;o.rotation_euler=a;o.scale=c
  hit=f>30;pose(N,0 if hit else (f-1)*pi/12,ease(f,[(31,0),(37,-.7),(HIT,1),(44,1),(END,0)]) if hit else 0,hit)
  for o in nodes:
   for z in ('location','rotation_euler','scale'):o.keyframe_insert(data_path=z,frame=f)
 animated(r,nodes,name,FR,24,FR.index(HIT))
 b.context.preferences.filepaths.save_version=0;s.frame_set(1);b.ops.wm.save_as_mainfile(filepath=os.path.join(D,name+'-01.blend'))

# ── Części wspólne ────────────────────────────────────────────────────────
def spike(o,p,l,w,rot=(0,0,0),k='Horn',line=.012,N=6):lat('Kolec',k,o,p,[(0,w),(l*.5,w*.62),(l,.006)],N,line,rot)
def horn(o,p,s,size=1,k='Horn',up=.42,out=.24,w=.085):
 # Róg wygięty w górę: trzy coraz cieńsze odcinki.
 a=V(p);q=[a,a+V((s*out*.75,0,up*.3))*size,a+V((s*out,-.03,up*.68))*size,a+V((s*out*.7,-.07,up))*size];r=[w,w*.8,w*.52,.008]
 for i in range(3):rod('Róg',k,o,q[i],q[i+1],r[i]*size,.013,7,r[i+1]*size)
def eyes(o,x,y,z,s=.05,k='Lava',tilt=.45):
 for q in (-1,1):ball('Oko',k,o,(q*x,y,z),(s*1.35,s*.6,s*.8),.0,7,(0,q*tilt,0));ball('Źrenica','Light',o,(q*x*.95,y-s*.5,z),(s*.4,s*.3,s*.45),0,5,rings=(-60,0,60))
def grin(o,y,z,w,k='Dark'):
 prism('Paszcza',k,o,[(-w,.03),(-w*.5,-.05),(w*.5,-.05),(w,.03),(w*.5,.02),(-w*.5,.02)],y-.02,y+.08,(0,0,z),line=0)
 for x in (-.6,-.2,.2,.6):lat('Kieł','Horn',o,(x*w,y-.03,z+.02),[(-.065,.004),(0,.024)],4,0,smooth=False)
def hoofs(r,x,s=(.12,.18,.1),k='Claw'):
 for q,n in ((-1,'P'),(1,'L')):
  g=root('Stopa.'+n,(q*x,0,s[2]*.85),r);ball('Kopyto',k,g,(0,-.03,0),s,.015,8);rod('Noga','Hide',g,(0,.02,.03),(0,.02,s[2]*2.4),s[0]*.72,.012,7,s[0]*.9)
def arm(c,n,at,l=.24,w=.085,s=.1,k='Hide',claw=True):
 g=root('Dłoń.'+n,at,c);q=-1 if n=='P' else 1
 rod('Ramię',k,g,(-q*l*.25,.05,l),(0,0,0),w,.014,7,w*.85);ball('Dłoń',k,g,(0,-.02,-.03),s,.014,8)
 if claw:
  for i in (-1,0,1):spike(g,(i*s*.5,-s*.8,-.05),s*.9,.028,(rad(105),0,0),'Claw',.007,5)
 return g
def cloth(o,z,r,l,k='Team',N=12):lat('Przepaska',k,o,(0,0,z),[(-l,r*1.18),(-l*.5,r*1.12),(0,r)],N,.016,smooth=False,wob=lambda i,j:1+.09*(i%2)*(j<2));lat('Pas','Gold',o,(0,0,z-.02),[(0,r*1.05),(.06,r*1.03)],N,.01,smooth=False)
def pads(o,x,z,s=.15):
 for q in (-1,1):ball('Naramiennik','Team',o,(q*x,.02,z),(s,s*1.05,s*.75),.016,9);spike(o,(q*(x+s*.45),.02,z+s*.4),s*1.05,s*.34,(0,q*.7,0))
def tail(c,l=.5,z=.3,y=.2):
 g=root('Ogon',(0,y,z),c);rod('Ogon','Hide',g,(0,0,0),(0,l*.55,-.08),.05,.011,6,.036);rod('Ogon','Hide',g,(0,l*.55,-.08),(0,l,.14),.036,.011,6,.02);spike(g,(0,l*.97,.1),.17,.07,(-.35,0,0),'Lava');return g
def body(c,rows,N=12,k='Hide'):return lat('Tułów',k,c,(0,0,0),rows,N,.02)

def step(N,t,hit,k,lift=.1,stride=.17,bob=.045):
 b0=N['Ciało'];b0.location.z+=bob*abs(sin(t));b0.rotation_euler.y+=.07*sin(t)*(not hit)
 for n,ph in (('P',0),('L',pi)):
  if 'Stopa.'+n not in N:continue
  g=N['Stopa.'+n]
  if not hit:g.location.y-=stride*sin(t+ph);g.location.z+=lift*max(0,cos(t+ph));g.rotation_euler.x=-.4*sin(t+ph)
  else:g.location.y-=(.13*k if n=='L' else -.08*k)
 if 'Ogon' in N:N['Ogon'].rotation_euler.z+=.35*sin(t if not hit else 3*k)
def swing(N,t,k,hit,power=1.3,both=False):
 c=N['Ciało'];p=N['Dłoń.P'];l=N['Dłoń.L'];u,q=max(-k,0),max(k,0)
 if hit:
  c.rotation_euler.x+=.26*k;c.rotation_euler.z+=(0 if both else .38*k);c.location.y-=.14*q
  for g in ([p,l] if both else [p]):g.location.y-=.32*q-.05*u;g.location.z+=.42*u+.03*q;g.rotation_euler.x+=power*q-1.1*u
  if not both:l.location.y+=.1*k
 else:p.location.y+=.09*sin(t);l.location.y-=.09*sin(t);p.rotation_euler.x+=.12*sin(t);l.rotation_euler.x-=.12*sin(t)

# ── Chochlik: mały, zwinny, z widłami ─────────────────────────────────────
def b_chochlik(r):
 c=root('Ciało',(0,0,0),r);body(c,[(.16,.14),(.26,.22),(.46,.24),(.64,.17)],10);cloth(c,.36,.24,.16);hoofs(r,.13,(.1,.15,.085));tail(c,.42,.28,.18)
 h=root('Głowa',(0,-.02,.82),c);ball('Głowa','Hide',h,(0,0,0),(.29,.27,.25),.019,11);eyes(h,.12,-.235,.02,.055);grin(h,-.235,-.11,.12)
 for s in (-1,1):horn(h,(s*.15,0,.17),s,.8);rod('Ucho','Hide',h,(s*.25,.02,.02),(s*.5,.06,.12),.075,.013,6,.01)
 lat('Opaska','Team',h,(0,0,.09),[(-.04,.292,.27),(.06,.272,.25)],11,.012,smooth=False);pads(c,.27,.58,.1)
 p=arm(c,'P',(-.33,-.1,.38),.18,.055,.075);p.rotation_euler.x=.35;rod('Drzewce','Wood',p,(0,0,-.35),(0,0,.45),.03,.011,6)
 rod('Poprzeczka','Gold',p,(-.13,0,.45),(.13,0,.45),.035,.01,6)
 for x in (-.12,0,.12):spike(p,(x,0,.44),.28 if x==0 else .22,.036,(0,0,0),'Steel',.01)
 arm(c,'L',(.33,-.12,.4),.17,.055,.075)
unit('Chochlik',b_chochlik,lambda N,t,k,hit:(step(N,t,hit,k,bob=.07),swing(N,t,k,hit,1.0)))

# ── Podpalacz: rzuca ogniem z obu dłoni ───────────────────────────────────
def flame(o,p,s,k='Lava'):
 lat('Płomień',k,o,p,[(-.5*s,.25*s),(0,.62*s),(.45*s,.42*s),(1.25*s,.01)],7,.013,smooth=False,wob=lambda i,j:1+.16*(i%2));lat('Żar','Light',o,(p[0],p[1]-.32*s,p[2]-.1*s),[(-.2*s,.12*s),(.05*s,.3*s),(.6*s,.01)],6,0)
def b_podpalacz(r):
 c=root('Ciało',(0,0,0),r);body(c,[(.14,.15),(.24,.21),(.5,.2),(.74,.15)],10);cloth(c,.42,.215,.24);hoofs(r,.12);tail(c,.38,.3,.17)
 h=root('Głowa',(0,-.01,.94),c);ball('Głowa','Hide',h,(0,0,0),(.23,.23,.26),.018,10);eyes(h,.095,-.205,.03,.05);grin(h,-.2,-.11,.09)
 for s in (-1,1):horn(h,(s*.11,.04,.19),s,.7,up=.5,out=.1)
 flame(h,(0,.07,.3),.24);lat('Kołnierz','Team',c,(0,0,.62),[(0,.33),(.05,.34),(.17,.19)],10,.015,smooth=False,wob=lambda i,j:1+.12*(i%2)*(j<2))
 p=arm(c,'P',(-.34,-.18,.52),.18,.05,.075);flame(p,(0,-.03,.17),.24);l=arm(c,'L',(.34,-.18,.52),.18,.05,.075);flame(l,(0,-.03,.17),.2)
unit('Podpalacz',b_podpalacz,lambda N,t,k,hit:(step(N,t,hit,k),swing(N,t,k,hit,.5,True)))

# ── Rogacz: ciężki, z łbem byka i toporem ─────────────────────────────────
def b_rogacz(r):
 c=root('Ciało',(0,0,0),r);body(c,[(.3,.27),(.42,.34),(.7,.42),(1.0,.45),(1.16,.28)],13);cloth(c,.52,.38,.26);hoofs(r,.22,(.17,.23,.14));tail(c,.5,.45,.32);pads(c,.5,1.08,.2)
 prism('Pas piersiowy','Boot',c,[(-.4,.18),(-.3,.26),(.36,-.22),(.28,-.3)],-.46,-.38,(0,0,.84),line=.01)
 h=root('Głowa',(0,-.24,1.2),c);ball('Łeb','Hide',h,(0,0,0),(.26,.26,.24),.02,10);ball('Pysk','Flesh',h,(0,-.24,-.1),(.17,.15,.13),.016,9);eyes(h,.13,-.215,.06,.05)
 for s in (-1,1):horn(h,(s*.19,.03,.08),s,1.25,up=.36,out=.44,w=.1);ball('Nozdrze','Dark',h,(s*.06,-.37,-.08),.028,0,6)
 lat('Kolczyk','Gold',h,(0,-.385,-.17),[(-.02,.055),(.02,.055)],8,.009,(rad(90),0,0),False)
 p=arm(c,'P',(-.6,-.16,.66),.36,.13,.15,claw=False);p.rotation_euler.x=.3;rod('Trzonek','Wood',p,(0,0,-.45),(0,0,.72),.045,.014,7)
 for s in (-1,1):prism('Ostrze','Steel',p,[(s*.04,-.1),(s*.3,-.24),(s*.38,0),(s*.3,.24),(s*.04,.1)],-.035,.035,(0,0,.56),line=.016)
 spike(p,(0,0,.7),.2,.055,(0,0,0),'Lava');arm(c,'L',(.6,-.12,.66),.36,.13,.15)
unit('Rogacz',b_rogacz,lambda N,t,k,hit:(step(N,t,hit,k,.09,.17,.05),swing(N,t,k,hit,1.4)))

# ── Czarnoksiężnik i przywoływacz: ludzie w szatach ───────────────────────
def robe(c,k,trim,h=.98):
 lat('Szata',k,c,(0,0,0),[(.05,.4),(.12,.39),(.45,.27),(h-.18,.24),(h,.17)],13,.02,smooth=False,wob=lambda i,j:1+.05*(i%2)*(j<2));lat('Rąbek',trim,c,(0,0,.05),[(0,.415),(.08,.405)],13,.01,smooth=False,wob=lambda i,j:1+.05*(i%2));lat('Pas','Gold',c,(0,0,.5),[(0,.278),(.07,.27)],13,.01,smooth=False)
def b_czarnoksieznik(r):
 c=root('Ciało',(0,0,0),r);robe(c,'Taint','Team')
 lat('Peleryna','Team',c,(0,.02,0),[(.62,.4),(.68,.41),(.86,.3),(.96,.19)],12,.017,smooth=False,wob=lambda i,j:1+.08*(i%2)*(j<2))
 h=root('Głowa',(0,-.02,1.14),c);ball('Twarz','Skin',h,(0,-.03,0),(.2,.19,.23),.015,10);ball('Kaptur','Team',h,(0,.06,.04),(.27,.25,.29),.019,11);ball('Cień','Dark',h,(0,-.13,-.0),(.19,.13,.2),0,9);eyes(h,.075,-.255,.02,.045,'Arcane',.3)
 for s in (-1,1):horn(h,(s*.16,.03,.2),s,.75)
 lat('Broda','Char',h,(0,-.2,-.12),[(-.32,.01),(-.12,.075),(0,.1)],7,.012)
 p=arm(c,'P',(-.38,-.17,.6),.22,.07,.08,'Taint',False);rod('Kostur','Root',p,(0,0,-.55),(0,0,.5),.035,.012,7)
 ball('Czaszka','Cream',p,(0,-.01,.6),(.1,.11,.11),.013,8);eyes(p,.04,-.105,.6,.026,'Arcane',0)
 for s in (-1,1):horn(p,(s*.06,.02,.64),s,.45)
 l=arm(c,'L',(.36,-.2,.6),.2,.07,.08,'Taint',False);ball('Czar','Arcane',l,(0,-.06,.17),.11,.014,8);ball('Blask','Light',l,(-.03,-.14,.21),.035,0,5)
def p_mage(N,t,k,hit):
 step(N,t,hit,k,bob=.03);c=N['Ciało'];p=N['Dłoń.P'];l=N['Dłoń.L'];u,q=max(-k,0),max(k,0)
 if hit:p.location.z+=.32*u+.12*q;p.location.y-=.26*q;p.rotation_euler.x+=.75*q-.35*u;l.location.z+=.26*abs(k);l.location.y-=.2*q;c.rotation_euler.x+=.18*k
 else:c.rotation_euler.x+=.04*sin(2*t);p.location.z+=.04*sin(2*t);p.rotation_euler.x+=.08*sin(t);l.location.y+=.07*sin(t)
unit('Czarnoksieznik',b_czarnoksieznik,p_mage)
def b_przywolywacz(r):
 c=root('Ciało',(0,0,0),r);robe(c,'White','Team',1.02)
 lat('Kołnierz','Team',c,(0,.04,.78),[(0,.36),(.06,.37),(.34,.42),(.35,.36),(.16,.2)],13,.017,smooth=False,wob=lambda i,j:1+.07*(i%2)*(j in (2,3)))
 h=root('Głowa',(0,-.04,1.2),c);ball('Głowa','Skin',h,(0,0,0),(.2,.2,.24),.017,10);eyes(h,.075,-.185,.03,.042,'Arcane',.35);lat('Broda','White',h,(0,-.15,-.1),[(-.42,.01),(-.15,.09),(0,.12)],8,.013)
 lat('Diadem','Gold',h,(0,0,.1),[(-.03,.2),(.05,.195)],10,.011,smooth=False)
 for i in range(5):a=-pi/2+(i-2)*.62;spike(h,(cos(a)*.19,sin(a)*.19,.13),.24 if i==2 else .17,.034,(0,0,0),'Gold',.009)
 # Łańcuch, na którym trzyma demona
 p=arm(c,'P',(-.38,-.2,.62),.22,.07,.08,'White',False);rod('Laska','Gold',p,(0,0,-.55),(0,0,.45),.032,.012,7);lat('Obręcz','Gold',p,(0,0,.62),[(-.03,.17),(.03,.17)],12,.013,(rad(90),0,0),False);lat('Wir','Arcane',p,(0,-.01,.62),[(-.02,.13),(.02,.13)],12,0,(rad(90),0,0),False)
 l=arm(c,'L',(.37,-.2,.6),.2,.07,.08,'White',False)
 for i in range(5):ball('Ogniwo','Steel',l,(.02*sin(i*2),-.06-.015*i,-.1-.085*i),(.05 if i%2 else .03,.03 if i%2 else .05,.05),.01,6)
unit('Przywolywacz',b_przywolywacz,p_mage)

# ── Gargulec: kamienny lotnik ─────────────────────────────────────────────
def wing(c,s,at,w=1.0,h=.62,k='Team'):
 g=root('Skrzydło.'+('P' if s<0 else 'L'),at,c);P=[(0,.0),(s*.42*w,.42*h),(s*w,.3*h),(s*.86*w,-.12*h),(s*.62*w,-.34*h),(s*.42*w,-.2*h),(s*.22*w,-.46*h),(0,-.25*h)]
 pts=[(x,-.02+.0,z) for x,z in P]+[(x,.02,z) for x,z in P];n=len(P)
 mk('Błona',mesh('Błona',pts,[tuple(range(n)),tuple(reversed(range(n,2*n)))]+[(i,(i+1)%n,(i+1)%n+n,i+n) for i in range(n)]),k,g,line=.016)
 q=[(0,0),(.42*w,.42*h),(w,.3*h)]
 for a,d in zip(q,q[1:]):rod('Kość','Hide',g,(s*a[0],-.03,a[1]),(s*d[0],-.03,d[1]),.05,.011,6,.035)
 for e in ((.86*w,-.12*h),(.62*w,-.34*h)):rod('Kość','Hide',g,(s*.42*w,-.03,.42*h),(s*e[0],-.03,e[1]),.028,.008,5,.012)
 spike(g,(s*.42*w,-.03,.42*h),.16,.04);g.rotation_euler.x=-.75;return g
def b_gargulec(r):
 c=root('Ciało',(0,0,.2),r);body(c,[(.0,.13),(.12,.22),(.42,.31),(.62,.27),(.74,.16)],11,'Flesh');cloth(c,.2,.24,.2);tail(c,.55,.1,.18)
 h=root('Głowa',(0,-.13,.84),c);ball('Głowa','Flesh',h,(0,0,0),(.23,.24,.21),.018,10);eyes(h,.1,-.21,.03,.05);grin(h,-.22,-.09,.11)
 for s in (-1,1):horn(h,(s*.13,.04,.14),s,.85);wing(c,s,(s*.17,.18,.5))
 for n,s in (('P',-1),('L',1)):arm(c,n,(s*.35,-.2,.28),.22,.075,.1,'Flesh')
 for s in (-1,1):rod('Łapa','Flesh',c,(s*.13,.05,.05),(s*.15,.16,-.18),.08,.013,7,.05);spike(c,(s*.15,.13,-.15),.13,.045,(rad(150),0,0),'Claw',.009)
def p_gargulec(N,t,k,hit):
 c=N['Ciało'];u=2*t if not hit else k*2
 c.rotation_euler.x+=.22+.35*max(k,0)-.2*max(-k,0);c.location.z+=.08*sin(u-.8)*(not hit)+.2*max(-k,0)-.2*max(k,0);c.location.y-=.2*max(k,0)
 for n,s in (('P',-1),('L',1)):
  N['Skrzydło.'+n].rotation_euler.y-=s*(.5*sin(u) if not hit else .7*max(-k,0)-.5*max(k,0));g=N['Dłoń.'+n];g.location.y-=.25*max(k,0);g.rotation_euler.x+=.9*max(k,0)-.9*max(-k,0)
 N['Ogon'].rotation_euler.z+=.25*sin(t)
unit('Gargulec',b_gargulec,p_gargulec)

# ── Azar: bohater walczący wręcz, z dwoma toporami kata ───────────────────
def b_azar(r):
 c=root('Ciało',(0,0,0),r);body(c,[(.3,.24),(.42,.31),(.7,.36),(1.0,.42),(1.2,.24)],13);cloth(c,.54,.35,.34);hoofs(r,.2,(.16,.23,.13));pads(c,.48,1.12,.22)
 prism('Napierśnik','Gold',c,[(-.28,.2),(0,.12),(.28,.2),(.2,-.12),(0,-.26),(-.2,-.12)],-.43,-.33,(0,0,.92),line=.014);ball('Serce','Lava',c,(0,-.44,.94),.07,.01,7)
 P=[(-.34,.0),(.34,.0),(.46,-.85),(.2,-.72),(0,-.92),(-.2,-.72),(-.46,-.85)];g=root('Płaszcz',(0,.3,1.12),c);prism('Płaszcz','Team',g,P,-.03,.03,line=.018);g.rotation_euler.x=-.22
 h=root('Głowa',(0,-.06,1.38),c);ball('Głowa','Hide',h,(0,0,0),(.23,.23,.25),.019,11);eyes(h,.1,-.2,.03,.055);grin(h,-.205,-.12,.11)
 for s in (-1,1):horn(h,(s*.16,.02,.13),s,1.35,up=.44,out=.3,w=.095)
 lat('Korona','Gold',h,(0,0,.12),[(-.03,.235),(.07,.225)],11,.012,smooth=False);flame(h,(0,.04,.32),.22)
 for n,s in (('P',-1),('L',1)):
  p=arm(c,n,(s*.58,-.16,.7),.36,.11,.13,claw=False);p.rotation_euler.x=.35;rod('Trzonek','Char',p,(0,0,-.3),(0,0,.6),.04,.013,7)
  prism('Ostrze','Steel',p,[(s*.03,-.13),(s*.34,-.28),(s*.44,.02),(s*.32,.3),(s*.03,.12)],-.035,.035,(0,0,.46),line=.016);prism('Żar','Lava',p,[(s*.34,-.28),(s*.44,.02),(s*.32,.3),(s*.35,.02)],-.045,.045,(0,0,.46),line=0);spike(p,(-s*.02,0,.46),.2,.05,(0,-s*rad(90),0),'Gold',.01)
unit('Azar',b_azar,lambda N,t,k,hit:(step(N,t,hit,k,.1,.18,.05),swing(N,t,k,hit,1.3,True)))

# ── Nerga: bohaterka wiedźma, leczy i miota ogniem ────────────────────────
def b_nerga(r):
 c=root('Ciało',(0,0,0),r);lat('Suknia','Taint',c,(0,0,0),[(.05,.42),(.12,.41),(.5,.23),(.72,.21),(.98,.24),(1.1,.13)],13,.02,smooth=False,wob=lambda i,j:1+.07*(i%2)*(j<2))
 lat('Rąbek','Lava',c,(0,0,.05),[(0,.435),(.07,.42)],13,.01,smooth=False,wob=lambda i,j:1+.07*(i%2));lat('Pas','Gold',c,(0,0,.6),[(0,.235),(.09,.225)],13,.011,smooth=False)
 lat('Kołnierz','Team',c,(0,.05,.9),[(0,.27),(.05,.3),(.36,.44),(.37,.38),(.12,.18)],13,.017,smooth=False,wob=lambda i,j:1+.12*(i%2)*(j in (2,3)))
 h=root('Głowa',(0,-.05,1.28),c);ball('Głowa','Flesh',h,(0,0,0),(.2,.19,.23),.017,10);eyes(h,.08,-.175,.02,.05);ball('Usta','PetalA' if 'PetalA' in PAL else 'PetalB',h,(0,-.19,-.1),(.05,.02,.02),0,6)
 ball('Włosy','Char',h,(0,.06,.05),(.24,.22,.25),.017,10)
 for s in (-1,1):horn(h,(s*.14,.04,.17),s,1.15,up=.5,out=.26);rod('Pukiel','Char',h,(s*.2,.02,.0),(s*.27,.0,-.42),.07,.013,7,.02)
 prism('Płaszcz','Team',c,[(-.25,0),(.25,0),(.42,-.88),(0,-.98),(-.42,-.88)],.24,.3,(0,0,1.02),line=.018)
 p=arm(c,'P',(-.37,-.2,.68),.24,.055,.075,'Flesh');rod('Berło','Gold',p,(0,0,-.5),(0,0,.42),.032,.012,7);flame(p,(0,0,.58),.27)
 for s in (-1,1):horn(p,(s*.03,0,.4),s,.6,'Gold')
 l=arm(c,'L',(.37,-.22,.7),.22,.055,.075,'Flesh');ball('Czar','Arcane',l,(0,-.04,.18),.1,.013,8)
unit('Nerga',b_nerga,p_mage)

# ── Demon z portalu: największy żołnierz gry ──────────────────────────────
def b_demon(r):
 c=root('Ciało',(0,0,0),r);body(c,[(.42,.3),(.56,.4),(.9,.52),(1.3,.6),(1.52,.36)],14);cloth(c,.72,.47,.34,'Boot');hoofs(r,.29,(.22,.3,.18));tail(c,.75,.6,.42)
 for z,x,w in ((1.22,.0,.2),(1.0,-.02,.15)):prism('Żar','Lava',c,[(-w,.05),(0,-.08),(w,.05),(0,.0)],-.62 if z>1.1 else -.57,-.45,(x,0,z),line=.0)
 for s in (-1,1):
  ball('Bark','Team',c,(s*.62,.02,1.4),(.27,.27,.2),.02,10);spike(c,(s*.66,.02,1.52),.38,.1,(0,s*.5,0));spike(c,(s*.82,.02,1.44),.28,.08,(0,s*1.0,0));wing(c,s,(s*.28,.42,1.25),1.15,.95,'Team')
  # Zerwane kajdany
  g=arm(c,'P' if s<0 else 'L',(s*.82,-.24,.86),.46,.17,.2);lat('Kajdany','Steel',g,(0,0,.1),[(0,.205),(.12,.205)],10,.014,smooth=False);ball('Ogniwo','Steel',g,(s*.12,-.05,-.0),(.06,.035,.07),.01,6)
 h=root('Głowa',(0,-.24,1.66),c);ball('Łeb','Hide',h,(0,0,0),(.31,.3,.29),.022,12);ball('Szczęka','Hide',h,(0,-.16,-.15),(.22,.2,.13),.018,9);eyes(h,.14,-.27,.05,.07);prism('Paszcza','Lava',h,[(-.17,.05),(-.1,-.05),(.1,-.05),(.17,.05)],-.375,-.3,(0,0,-.12),line=0)
 for x in (-.12,-.04,.04,.12):lat('Kieł','Horn',h,(x,-.385,-.06),[(-.09,.004),(0,.03)],4,0,smooth=False)
 for s in (-1,1):horn(h,(s*.22,.03,.14),s,1.9,up=.42,out=.34,w=.1)
 flame(h,(0,.08,.36),.34)
unit('Demon-Portalu',b_demon,lambda N,t,k,hit:(step(N,t,hit,k,.12,.22,.07),swing(N,t,k,hit,1.2,True),[N['Skrzydło.'+n].__setattr__('rotation_euler',(N['Skrzydło.'+n].rotation_euler.x,-s*(.12*sin(2*t)+.35*abs(k)),0)) for n,s in (('P',-1),('L',1))]))
