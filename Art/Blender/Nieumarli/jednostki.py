# Jednostki nieumarłych:  blender -b -P Art/Blender/Nieumarli/jednostki.py -- [nazwy małymi literami; bez nazw robi wszystkie]
# Klatki 1–24 to marsz, od 31 atak, trafienie w klatce 41. Barwa drużyny leży na kapturach, płaszczach i tarczach.
# Każdy idzie inaczej: ghul na czworakach, plugawiec się kołysze, zjawa płynie, a szkielet sztywno podskakuje.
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
def spike(o,p,l,w,rot=(0,0,0),k='Bone',line=.012,N=6):lat('Kolec',k,o,p,[(0,w),(l*.5,w*.62),(l,.006)],N,line,rot)
def eyes(o,x,y,z,s=.05,k='Ghost'):
 for q in (-1,1):ball('Oko',k,o,(q*x,y,z),(s,s*.6,s),0,7);ball('Źrenica','Light',o,(q*x*.95,y-s*.5,z),(s*.4,s*.3,s*.4),0,5,rings=(-60,0,60))
def skull(o,s,k='Bone',jaw=True,p=(0,0,0),lit=True):
 ball('Czaszka',k,o,p,(s,s*.98,s*.95),.017,11)
 if jaw:box('Szczęka',k,o,(p[0],p[1]-s*.42,p[2]-s*.85),(s*1.1,s*.85,s*.42),line=.012,bev=s*.12)
 for q in (-1,1):
  ball('Oczodół','Dark',o,(p[0]+q*s*.4,p[1]-s*.8,p[2]-s*.02),(s*.29,s*.22,s*.31),0,8)
  if lit:ball('Żar','Ghost',o,(p[0]+q*s*.4,p[1]-s*1.0,p[2]-s*.02),(s*.14,s*.08,s*.15),0,6)
 ball('Nos','Dark',o,(p[0],p[1]-s*.96,p[2]-s*.36),(s*.1,s*.07,s*.13),0,5)
 if jaw:
  for i in (-1,0,1):box('Szpara','Dark',o,(p[0]+i*s*.28,p[1]-s*.86,p[2]-s*.72),(s*.05,s*.04,s*.24),line=0,bev=0)
def limb(o,a,d,w,k='Bone',line=.012):
 rod('Kość',k,o,a,d,w,line,7);ball('Staw',k,o,a,w*1.55,line,7);ball('Staw',k,o,d,w*1.55,line,7)
def ribs(c,z,w,d,n=3,step_=.1,k='Bone',line=.012,r=.03):
 for i in range(n):
  q=1-.12*i
  for s in (-1,1):
   P=[V((0,d*.8,z-i*step_)),V((s*w*q,d*.35,z-.01-i*step_)),V((s*w*q*.92,-d*.7,z-.035-i*step_)),V((s*w*.2,-d*1.05,z-.045-i*step_))]
   for a,e in zip(P,P[1:]):rod('Żebro',k,c,a,e,r,line,6)
def feet(r,x,s=(.09,.16,.07),k='Bone',leg=None,h=.2):
 for q,n in ((-1,'P'),(1,'L')):
  g=root('Stopa.'+n,(q*x,0,s[2]*.9),r);ball('Stopa',k,g,(0,-.04,0),s,.013,8);rod('Noga',leg or k,g,(0,.02,.02),(0,.02,h),s[0]*.55,.011,7)
def arm(c,n,at,l=.24,w=.05,s=.075,k='Bone',sleeve=None):
 g=root('Dłoń.'+n,at,c);q=-1 if n=='P' else 1
 rod('Ramię',sleeve or k,g,(-q*l*.3,.06,l),(0,0,.02),w*(1.5 if sleeve else 1),.013,7,w*(2.1 if sleeve else 1));ball('Dłoń',k,g,(0,-.02,-.03),s,.013,8);return g
def claws(g,s=.1,n=3):
 for i in range(n):spike(g,((i-(n-1)/2)*s*.55,-s*.6,-.05),s*1.3,.026,(rad(110),0,0),'Bone',.007,5)
def cape(c,z,w,l,y=.2,tilt=-.2):
 P=[(-w*.7,0),(w*.7,0),(w,-l*.88),(w*.6,-l*.74),(w*.25,-l),(-w*.1,-l*.8),(-w*.5,-l*.96),(-w,-l*.78)]
 g=root('Płaszcz',(0,y,z),c);prism('Płaszcz','Team',g,P,-.025,.025,line=.017);g.rotation_euler.x=tilt;return g
def hood(h,s,k='Team',up=.2):
 ball('Kaptur',k,h,(0,.06,.04),(s*1.22,s*1.15,s*1.25),.018,11);lat('Szpic',k,h,(0,.12,.04+s*.9),[(0,s*.75),(up*.6,s*.35),(up*1.4,.01)],8,.015,(-.5,0,0));ball('Cień','Dark',h,(0,-s*.55,-.01),(s*.92,s*.62,s*.95),0,10)
def step(N,t,hit,k,lift=.1,stride=.17,bob=.045,roll=.07):
 b0=N['Ciało'];b0.location.z+=bob*abs(sin(t));b0.rotation_euler.y+=roll*sin(t)*(not hit)
 for n,ph in (('P',0),('L',pi)):
  if 'Stopa.'+n not in N:continue
  g=N['Stopa.'+n]
  if not hit:g.location.y-=stride*sin(t+ph);g.location.z+=lift*max(0,cos(t+ph));g.rotation_euler.x=-.4*sin(t+ph)
  else:g.location.y-=(.13*k if n=='L' else -.08*k)
 if 'Płaszcz' in N:N['Płaszcz'].rotation_euler.x+=-.1-.09*sin(2*t)-.25*max(k,0)
def swing(N,t,k,hit,power=1.3,both=False):
 c=N['Ciało'];p=N['Dłoń.P'];l=N['Dłoń.L'];u,q=max(-k,0),max(k,0)
 if hit:
  c.rotation_euler.x+=.26*k;c.rotation_euler.z+=(0 if both else .38*k);c.location.y-=.14*q
  for g in ([p,l] if both else [p]):g.location.y-=.32*q-.05*u;g.location.z+=.42*u+.03*q;g.rotation_euler.x+=power*q-1.1*u
  if not both:l.location.y+=.1*k
 else:p.location.y+=.09*sin(t);l.location.y-=.09*sin(t);p.rotation_euler.x+=.12*sin(t);l.rotation_euler.x-=.12*sin(t)

# ── Ghul: garbaty, biegnie nisko na długich łapach ────────────────────────
def b_ghul(r):
 c=root('Ciało',(0,0,0),r);ball('Zad','Rot',c,(0,.22,.38),(.2,.23,.19),.019,10);ball('Grzbiet','Rot',c,(0,-.06,.52),(.27,.3,.21),.02,11)
 for i in range(4):spike(c,(0,.26-.14*i,.58+.05*i-.02*(i==3)),.15,.045,(-.35,0,0))
 lat('Łachman','Team',c,(0,.2,.3),[(-.17,.27),(-.05,.26),(.13,.21)],10,.015,smooth=False,wob=lambda i,j:1+.14*(i%2)*(j<1))
 lat('Obroża','Team',c,(0,-.24,.56),[(-.05,.19),(.05,.2)],10,.013,(rad(65),0,0),False)
 h=root('Głowa',(0,-.38,.62),c);ball('Głowa','Rot',h,(0,0,0),(.2,.21,.19),.018,10);ball('Pysk','Rot',h,(0,-.14,-.09),(.14,.12,.09),.014,8);eyes(h,.09,-.18,.04,.05);prism('Paszcza','Dark',h,[(-.1,.03),(-.05,-.05),(.05,-.05),(.1,.03)],-.262,-.2,(0,0,-.1),line=0)
 for x in (-.06,0,.06):lat('Kieł','Bone',h,(x,-.27,-.08),[(-.05,.004),(0,.022)],4,0,smooth=False)
 for s in (-1,1):spike(h,(s*.17,.02,.05),.26,.06,(.3,s*1.0,0),'Rot',.013)
 for q,n in ((-1,'P'),(1,'L')):
  g=root('Dłoń.'+n,(q*.3,-.36,.1),c);rod('Ramię','Rot',g,(-q*.06,.24,.42),(q*.04,.04,.2),.065,.013,7);rod('Łapa','Rot',g,(q*.04,.04,.2),(0,-.03,0),.055,.013,7,.07);ball('Dłoń','Rot',g,(0,-.03,-.01),(.09,.1,.06),.013,8);claws(g,.12)
  f=root('Stopa.'+n,(q*.18,.26,.06),r);ball('Stopa','Rot',f,(0,-.05,0),(.09,.15,.06),.013,8);rod('Noga','Rot',f,(0,.03,.02),(0,0,.28),.06,.012,7,.08)
def p_ghul(N,t,k,hit):
 c=N['Ciało'];u,q=max(-k,0),max(k,0)
 if not hit:
  c.location.z+=.08*sin(2*t);c.rotation_euler.x+=.12*sin(2*t+.8)
  for n,ph in (('P',0),('L',.7)):g=N['Dłoń.'+n];g.location.y-=.2*sin(t+ph);g.location.z+=.14*max(0,cos(t+ph));f=N['Stopa.'+n];f.location.y-=.18*sin(t+ph+pi);f.location.z+=.1*max(0,cos(t+ph+pi))
  N['Głowa'].rotation_euler.x-=.1*sin(2*t)
 else:
  c.rotation_euler.x+=.3*q-.55*u;c.location.y-=.22*q;c.location.z+=.12*u
  for n in 'PL':g=N['Dłoń.'+n];g.location.y-=.26*q;g.location.z+=.5*u+.2*q;g.rotation_euler.x+=.7*q-.9*u
unit('Ghul',b_ghul,p_ghul)

# ── Kościany łucznik i kościotrup ─────────────────────────────────────────
def skeleton(r,s=.21,hz=.98):
 c=root('Ciało',(0,0,0),r);ball('Miednica','Bone',c,(0,0,.36),(.16,.11,.08),.014,9);rod('Kręgosłup','Bone',c,(0,.03,.36),(0,.03,.82),.045,.012,7);ribs(c,.72,.19,.14);rod('Obojczyk','Bone',c,(-.23,.02,.77),(.23,.02,.77),.036,.012,6);feet(r,.12,h=.3)
 h=root('Głowa',(0,-.02,hz),c);skull(h,s);return c,h
def b_lucznik(r):
 c,h=skeleton(r);hood(h,.2);ball('Czaszka','Bone',h,(0,-.06,0),(.17,.17,.18),0,10)
 for q in (-1,1):ball('Oczodół','Dark',h,(q*.075,-.215,0),(.055,.035,.06),0,7);ball('Żar','Ghost',h,(q*.075,-.245,0),(.026,.015,.03),0,5)
 cape(c,.84,.27,.55,.15);lat('Pas','Boot',c,(0,0,.38),[(0,.17),(.06,.17)],10,.011,smooth=False);rod('Kołczan','Boot',c,(.14,.24,.5),(.24,.24,.9),.08,.013,8)
 for i in range(3):rod('Strzała','Bone',c,(.2+.03*i,.24,.9),(.24+.05*i,.24,1.06),.014,.007,5);ball('Lotka','Ghost',c,(.24+.05*i,.24,1.06),.032,.008,5)
 l=arm(c,'L',(.3,-.3,.62),.2);q=[(0,0,.42),(0,-.17,.3),(0,-.2,0),(0,-.17,-.3),(0,0,-.42)]
 for a,d,w in zip(q,q[1:],(.03,.04,.04,.03)):rod('Łuk','Bone',l,a,d,w,.012,7)
 for z in (-1,1):spike(l,(0,-.15,z*.3),.13,.03,(rad(90),0,0),line=.009)
 rod('Cięciwa','Ghost',l,q[0],q[-1],.01,.004,4)
 p=arm(c,'P',(-.26,-.2,.62),.2);rod('Strzała','Ghost',p,(.06,.1,.02),(.3,-.5,.02),.016,.007,5)
def p_lucznik(N,t,k,hit):
 step(N,t,hit,k,.12,.17,.06,.05);p=N['Dłoń.P'];l=N['Dłoń.L'];u,q=max(-k,0),max(k,0)
 if hit:N['Ciało'].rotation_euler.z+=.45*max(u,q*.7);l.location.y-=.16*(u+q);l.location.x-=.12*(u+q);l.location.z+=.08*(u+q);p.location.y+=.24*u-.02*q;p.location.x+=.12*u-.14*q;p.location.z+=.08*u
 else:p.location.y+=.07*sin(t);l.location.y-=.05*sin(t)
unit('Kosciany-Lucznik',b_lucznik,p_lucznik)
def b_kosciotrup(r):
 c,h=skeleton(r,.24,1.0);lat('Hełm','Steel',h,(0,.01,.07),[(0,.26),(.12,.23),(.21,.12),(.24,.01)],9,.016,smooth=False);spike(h,(0,.01,.28),.12,.04,k='Steel');lat('Opaska','Team',h,(0,.01,.06),[(-.03,.272),(.05,.268)],9,.011,smooth=False)
 lat('Łachman','Team',c,(0,0,.4),[(-.2,.23),(-.08,.21),(0,.17)],10,.014,smooth=False,wob=lambda i,j:1+.16*(i%2)*(j<1))
 p=arm(c,'P',(-.33,-.16,.52),.24);p.rotation_euler.x=.4;rod('Rękojeść','Boot',p,(0,0,-.1),(0,0,.08),.03,.01,6);box('Jelec','Gold',p,(0,0,.09),(.2,.06,.05),line=.01,bev=.01);prism('Miecz','Steel',p,[(-.05,0),(.05,0),(.055,.34),(.02,.4),(.045,.46),(0,.58),(-.05,.5)],-.02,.02,(0,0,.1),line=.013)
 l=arm(c,'L',(.33,-.2,.52),.24);prism('Tarcza','Team',l,[(-.2,.2),(0,.25),(.2,.2),(.19,-.02),(.08,-.1),(.05,-.24),(-.1,-.2),(-.2,0)],-.12,-.07,line=.016);ball('Umbo','Bone',l,(0,-.13,.04),(.07,.05,.07),.011,8)
def p_kosci(N,t,k,hit):
 step(N,t,hit,k,.15,.18,.08,.14);swing(N,t,k,hit,1.3)
 if not hit:N['Głowa'].rotation_euler.y+=.16*sin(t+.6)
unit('Kosciotrup',b_kosciotrup,p_kosci)

# ── Plugawiec: zszyty olbrzym z hakiem ────────────────────────────────────
def b_plugawiec(r):
 c=root('Ciało',(0,0,0),r);lat('Brzuch','Rot',c,(0,0,0),[(.22,.28),(.34,.46),(.62,.56),(.92,.5),(1.12,.3)],14,.022);feet(r,.24,(.17,.22,.13),'Rot',h=.32)
 ball('Garb','Flesh',c,(.2,.26,.98),(.34,.3,.28),.02,10)
 prism('Rozprucie','Dark',c,[(-.13,.24),(.1,.2),(.16,-.1),(.02,-.26),(-.15,-.12)],-.58,-.42,(.08,0,.62),line=.012)
 for i in range(3):rod('Żebro','Bone',c,(-.08,-.565,.74-.11*i),(.22,-.555,.71-.11*i),.028,.009,6)
 for i in range(4):x=-.36+.045*i;rod('Szew','Boot',c,(x-.04,-.43-.03*i,.98-.1*i),(x+.07,-.45-.03*i,.95-.1*i),.016,.006,5)
 lat('Fartuch','Team',c,(0,0,.4),[(-.26,.55),(-.1,.55),(.03,.52)],14,.017,smooth=False,wob=lambda i,j:1+.1*(i%2)*(j<1));lat('Pas','Boot',c,(0,0,.38),[(0,.545),(.09,.56)],14,.012,smooth=False);ball('Klamra','Gold',c,(0,-.56,.42),(.09,.04,.08),.011,8)
 ball('Naramiennik','Team',c,(-.46,.02,1.02),(.24,.24,.18),.019,10)
 for i in (-1,0,1):spike(c,(-.5+.1*i,.02,1.15),.2,.05,(0,-.35+.2*i,0))
 h=root('Głowa',(-.06,-.26,1.2),c);ball('Głowa','Rot',h,(0,0,0),(.21,.21,.2),.018,10);ball('Szczęka','Flesh',h,(0,-.09,-.12),(.17,.14,.09),.014,8);ball('Oko','Ghost',h,(-.08,-.185,.04),(.065,.035,.065),0,8);ball('Oko','Ghost',h,(.09,-.19,.02),(.035,.025,.035),0,6)
 for x in (-.08,.06):spike(h,(x,-.2,-.1),.09,.024)
 for i in range(3):rod('Szew','Boot',h,(-.03+.05*i,-.14+.04*i,.17),(.03+.05*i,-.13+.04*i,.21-.02*i),.014,.005,4)
 p=arm(c,'P',(-.62,-.16,.6),.36,.13,.16,'Rot');rod('Trzonek','Wood',p,(0,0,-.2),(0,0,.42),.045,.013,7);prism('Tasak','Steel',p,[(-.05,0),(.32,.02),(.36,.3),(.28,.42),(.2,.36),(.1,.44),(-.05,.4)],-.03,.03,(0,0,.36),line=.017)
 l=arm(c,'L',(.62,-.18,.56),.4,.12,.13,'Flesh')
 for i in range(3):ball('Ogniwo','Steel',l,(0,-.04,-.13-.09*i),(.05 if i%2 else .03,.03 if i%2 else .05,.055),.01,6)
 q=[(0,-.04,-.38),(0,-.14,-.46),(0,-.24,-.4),(0,-.25,-.28)]
 for i in range(3):rod('Hak','Steel',l,q[i],q[i+1],.035-.008*i,.011,6,.027-.01*i)
def p_plugawiec(N,t,k,hit):
 step(N,t,hit,k,.09,.15,.05,.16);swing(N,t,k,hit,1.4)
 if not hit:N['Dłoń.L'].rotation_euler.x+=.35*sin(t);N['Głowa'].rotation_euler.y-=.12*sin(t)
unit('Plugawiec',b_plugawiec,p_plugawiec)

# ── Nekromanta i lisz ─────────────────────────────────────────────────────
def robe(c,k,trim,h=.98,w=.4):
 lat('Szata',k,c,(0,0,0),[(.05,w),(.12,w*.97),(.45,w*.68),(h-.18,w*.6),(h,w*.42)],13,.02,smooth=False,wob=lambda i,j:1+.09*(i%2)*(j<2));lat('Rąbek',trim,c,(0,0,.05),[(0,w*1.04),(.08,w*1.01)],13,.01,smooth=False,wob=lambda i,j:1+.09*(i%2))
def ghostfire(o,p,s):
 lat('Płomień','Ghost',o,p,[(-.5*s,.25*s),(0,.62*s),(.45*s,.42*s),(1.3*s,.01)],7,.012,smooth=False,wob=lambda i,j:1+.16*(i%2));ball('Żar','Light',o,(p[0],p[1]-.5*s,p[2]),(.22*s,.12*s,.25*s),0,6)
def b_nekromanta(r):
 c=root('Ciało',(0,0,0),r);robe(c,'Shroud','Ghost');lat('Peleryna','Team',c,(0,.02,0),[(.58,.42),(.64,.43),(.86,.31),(.97,.19)],12,.017,smooth=False,wob=lambda i,j:1+.13*(i%2)*(j<2))
 rod('Sznur','Bone',c,(-.2,-.2,.48),(.2,-.2,.48),.025,.009,6);skull(c,.075,jaw=False,p=(0,-.27,.45),lit=False)
 h=root('Głowa',(0,-.02,1.12),c);hood(h,.21,'Team',.26);eyes(h,.075,-.25,.0,.045)
 p=arm(c,'P',(-.4,-.18,.6),.22,.05,.07,'Bone','Shroud')
 # Kosa zamiast kostura
 rod('Drzewce','Wood',p,(0,0,-.55),(0,0,.72),.033,.012,7);prism('Kosa','Steel',p,[(-.04,.0),(.12,.06),(.32,.02),(.52,-.14),(.6,-.3),(.42,-.17),(.2,-.1),(-.04,-.1)],-.02,.02,(0,0,.68),line=.015);ball('Węzeł','Bone',p,(0,0,.66),.06,.011,7)
 l=arm(c,'L',(.38,-.24,.62),.2,.05,.07,'Bone','Shroud');ghostfire(l,(0,-.05,.17),.2)
def p_mage(N,t,k,hit):
 step(N,t,hit,k,bob=.03);c=N['Ciało'];p=N['Dłoń.P'];l=N['Dłoń.L'];u,q=max(-k,0),max(k,0)
 if hit:p.location.z+=.32*u+.12*q;p.location.y-=.26*q;p.rotation_euler.x+=.75*q-.35*u;l.location.z+=.3*abs(k);l.location.y-=.2*q;c.rotation_euler.x+=.18*k
 else:c.rotation_euler.x+=.04*sin(2*t);p.location.z+=.04*sin(2*t);p.rotation_euler.x+=.08*sin(t);l.location.y+=.07*sin(t)
unit('Nekromanta',b_nekromanta,p_mage)
def b_lisz(r):
 c=root('Ciało',(0,0,.1),r);robe(c,'Team','Gold',1.02,.38);prism('Stuła','Bone',c,[(-.09,0),(.09,0),(.11,-.55),(0,-.64),(-.11,-.55)],-.3,-.24,(0,-.04,.86),(rad(-9),0,0),.012)
 lat('Kołnierz','Shroud',c,(0,.05,.78),[(0,.32),(.06,.34),(.36,.46),(.37,.4),(.16,.2)],13,.017,smooth=False,wob=lambda i,j:1+.12*(i%2)*(j in (2,3)))
 h=root('Głowa',(0,-.05,1.22),c);skull(h,.22);lat('Korona','Gold',h,(0,0,.1),[(-.03,.225),(.07,.215)],10,.012,smooth=False)
 for i in range(7):a=2*pi*i/7-pi/2;spike(h,(cos(a)*.2,sin(a)*.2,.14),.3 if i==0 else .2,.036,k='Gold',line=.01)
 for i in range(3):a=2*pi*i/3+.5;ghostfire(c,(cos(a)*.52,.05+sin(a)*.42,.42+.12*i),.12)
 p=arm(c,'P',(-.4,-.2,.64),.22,.05,.07,'Bone','Shroud');rod('Laska','Gold',p,(0,0,-.55),(0,0,.45),.032,.012,7);ghostfire(p,(0,0,.64),.26)
 for s in (-1,1):spike(p,(s*.05,0,.44),.36,.04,(0,s*.5,0),line=.011)
 l=arm(c,'L',(.4,-.24,.66),.2,.05,.07,'Bone','Shroud');box('Księga','Boot',l,(0,-.06,.06),(.26,.2,.07),(rad(25),0,0),.013,.01);box('Karty','Light',l,(0,-.075,.1),(.22,.16,.03),(rad(25),0,0),0,0)
def p_lisz(N,t,k,hit):
 p_mage(N,t,k,hit);N['Ciało'].location.z+=.05*sin(2*t)*(not hit)
unit('Lisz',b_lisz,p_lisz)

# ── Zjawa: lotnik z poszarpanego całunu ───────────────────────────────────
def b_zjawa(r):
 c=root('Ciało',(0,0,.28),r);lat('Całun','Team',c,(0,.0,0),[(-.2,.36),(-.05,.33),(.25,.3),(.5,.31),(.72,.18)],12,.019,smooth=False,wob=lambda i,j:1+.17*(i%2)*(j<2))
 for i in range(3):
  g=root('Smuga.%d'%i,((i-1)*.17,.16,-.05),c);l=.55 if i==1 else .4;rod('Smuga','Ghost',g,(0,0,.1),(0,l*.5,-.1),.12,.013,7,.08);rod('Smuga','Ghost',g,(0,l*.5,-.1),(0,l,-.06),.08,.012,7,.01)
 h=root('Głowa',(0,-.1,.82),c);ball('Kaptur','Team',h,(0,.05,.03),(.27,.26,.28),.019,11);ball('Cień','Dark',h,(0,-.12,-.01),(.2,.15,.21),0,10);ball('Twarz','Ghost',h,(0,-.16,-.02),(.15,.12,.17),0,9)
 for q in (-1,1):ball('Oczodół','Dark',h,(q*.06,-.27,.02),(.036,.025,.05),0,6)
 ball('Krzyk','Dark',h,(0,-.265,-.1),(.035,.025,.055),0,7)
 for n,s in (('P',-1),('L',1)):
  g=root('Dłoń.'+n,(s*.42,-.3,.42),c);rod('Rękaw','Team',g,(-s*.2,.24,.18),(0,.04,.02),.09,.015,7,.14);ball('Dłoń','Ghost',g,(0,-.03,-.01),(.09,.1,.06),.013,8)
  for i in (-1,0,1):spike(g,(i*.055,-.1,-.01),.2,.026,(rad(100),0,0),'Ghost',.008,5)
def p_zjawa(N,t,k,hit):
 c=N['Ciało'];u,q=max(-k,0),max(k,0);c.rotation_euler.x+=.24+.3*q-.35*u;c.location.z+=.09*sin(2*t)*(not hit)+.18*u-.14*q;c.location.y-=.24*q
 if not hit:c.rotation_euler.y+=.1*sin(t)
 for i in range(3):N['Smuga.%d'%i].rotation_euler.z+=.35*sin(2*t+i*1.6) if not hit else .3*k*(i-1);N['Smuga.%d'%i].rotation_euler.x+=.15*sin(2*t+i)
 for n,s in (('P',-1),('L',1)):g=N['Dłoń.'+n];g.location.z+=.06*sin(2*t+s)*(not hit)+.42*u;g.location.y-=.28*q;g.location.x-=s*.16*q;g.rotation_euler.x+=.6*q-.9*u
unit('Zjawa',b_zjawa,p_zjawa)

# ── Dzwonnik: bohater, garbus niosący dzwon na łańcuchu ───────────────────
def b_dzwonnik(r):
 c=root('Ciało',(0,0,0),r);lat('Tułów','Shroud',c,(0,0,0),[(.26,.28),(.38,.36),(.7,.42),(.98,.4),(1.12,.24)],13,.021);feet(r,.21,(.16,.23,.12),'Boot','Shroud',.34)
 ball('Garb','Team',c,(.12,.26,1.06),(.42,.36,.33),.022,12);lat('Kaftan','Team',c,(0,0,.5),[(-.24,.45),(-.1,.43),(.04,.4)],13,.017,smooth=False,wob=lambda i,j:1+.09*(i%2)*(j<1));lat('Pas','Gold',c,(0,0,.5),[(0,.41),(.09,.425)],13,.012,smooth=False)
 for i in range(3):rod('Łańcuch','Steel',c,(-.34+.2*i,-.38-.04*(i==1),1.0-.13*i),(-.2+.2*i,-.4-.03*(i<2),.92-.13*i),.042,.011,6)
 for x,y,z in ((.0,.36,1.36),(.2,.4,1.33),(.32,.24,1.3)):rod('Świeca','Bone',c,(x,y,z-.08),(x,y,z+.1),.04,.01,6);ghostfire(c,(x,y,z+.16),.075)
 h=root('Głowa',(-.08,-.3,1.16),c);ball('Głowa','Rot',h,(0,0,0),(.24,.24,.24),.019,11);ball('Szczęka','Rot',h,(0,-.11,-.13),(.19,.15,.1),.015,9);ball('Oko','Ghost',h,(-.09,-.21,.04),(.055,.03,.055),0,7);ball('Oko','Ghost',h,(.1,-.215,.0),(.075,.035,.08),0,8);prism('Usta','Dark',h,[(-.11,.02),(.02,-.03),(.12,.03),(.02,.0)],-.265,-.2,(0,0,-.13),line=0)
 ball('Włosy','Boot',h,(0,.07,.1),(.25,.22,.2),.017,9);lat('Obręcz','Gold',h,(0,0,.1),[(-.02,.246),(.04,.24)],11,.011,smooth=False)
 # Wielki dzwon jako broń: wisi na drągu jak młot
 p=arm(c,'P',(-.6,-.2,.72),.34,.12,.14,'Rot','Shroud');p.rotation_euler.x=.25;rod('Drąg','Wood',p,(0,0,-.45),(0,0,.52),.05,.014,8)
 g=root('Dzwon',(0,0,.5),p);lat('Dzwon','Gold',g,(0,0,-.02),[(0,.33),(.05,.34),(.12,.27),(.34,.2),(.5,.16),(.57,.03)],14,.02);lat('Pas','Team',g,(0,0,.18),[(0,.255),(.08,.235)],14,.01,smooth=False);ball('Serce','Char',g,(0,-.02,-.05),.09,.012,8)
 l=arm(c,'L',(.56,-.22,.68),.36,.12,.15,'Rot','Shroud');rod('Pochodnia','Bone',l,(0,-.02,-.12),(0,-.02,.2),.04,.011,6);ghostfire(l,(0,-.02,.33),.2)
def p_dzwonnik(N,t,k,hit):
 step(N,t,hit,k,.1,.17,.05,.13);swing(N,t,k,hit,1.45)
 N['Dzwon'].rotation_euler.y+=.22*sin(t) if not hit else 0
unit('Dzwonnik',b_dzwonnik,p_dzwonnik)

# ── Wieczny strażnik: rycerz w dawnej zbroi ───────────────────────────────
def b_wieczny(r):
 c=root('Ciało',(0,0,0),r);lat('Zbroja','Steel',c,(0,0,0),[(.34,.2),(.44,.27),(.7,.33),(.92,.32),(1.02,.18)],12,.019);feet(r,.16,(.12,.19,.1),'Steel','Shroud',.36);cape(c,1.0,.34,.8,.26,-.16)
 lat('Spódnica','Team',c,(0,0,.44),[(-.24,.35),(-.1,.32),(.02,.28)],12,.016,smooth=False,wob=lambda i,j:1+.1*(i%2)*(j<1));lat('Pas','Gold',c,(0,0,.43),[(0,.29),(.07,.3)],12,.011,smooth=False);prism('Krzyż','Team',c,[(-.05,-.17),(.05,-.17),(.05,.0),(.14,.0),(.14,.09),(.05,.09),(.05,.17),(-.05,.17),(-.05,.09),(-.14,.09),(-.14,.0),(-.05,.0)],-.355,-.28,(0,0,.76),line=.01)
 for s in (-1,1):ball('Naramiennik','Steel',c,(s*.38,.02,.95),(.18,.19,.14),.017,10);spike(c,(s*.42,.02,1.05),.2,.05,(0,s*.5,0),'Gold')
 h=root('Głowa',(0,-.02,1.2),c);lat('Hełm','Steel',h,(0,0,-.2),[(0,.2),(.1,.235),(.32,.23),(.44,.13),(.47,.02)],11,.018,smooth=False);box('Szczelina','Dark',h,(0,-.215,.02),(.3,.06,.075),line=0,bev=.01);eyes(h,.075,-.25,.02,.036);box('Nosal','Gold',h,(0,-.235,-.06),(.045,.05,.24),line=.009,bev=.01)
 for s in (-1,1):spike(h,(s*.16,.02,.16),.34,.055,(0,s*.6,0),'Bone')
 p=arm(c,'P',(-.46,-.18,.6),.32,.075,.1,'Steel');p.rotation_euler.x=.35;rod('Rękojeść','Boot',p,(0,0,-.18),(0,0,.1),.036,.011,6);ball('Głowica','Gold',p,(0,0,-.2),.055,.01,7);box('Jelec','Gold',p,(0,0,.12),(.32,.08,.06),line=.012,bev=.015);prism('Klinga','Ghost',p,[(-.075,0),(.075,0),(.06,.68),(0,.86),(-.06,.68)],-.022,.022,(0,0,.15),line=.016)
 l=arm(c,'L',(.46,-.22,.6),.32,.075,.1,'Steel');prism('Tarcza','Team',l,[(-.27,.3),(0,.38),(.27,.3),(.25,-.08),(0,-.42),(-.25,-.08)],-.14,-.08,line=.019);prism('Brzeg','Gold',l,[(-.2,.23),(0,.29),(.2,.23),(.18,-.05),(0,-.31),(-.18,-.05)],-.155,-.13,line=0);prism('Pole','Team',l,[(-.16,.19),(0,.24),(.16,.19),(.145,-.04),(0,-.24),(-.145,-.04)],-.17,-.14,line=0);skull(l,.085,jaw=False,p=(0,-.18,.03),lit=False)
unit('Wieczny-Straznik',b_wieczny,lambda N,t,k,hit:(step(N,t,hit,k,.09,.16,.04),swing(N,t,k,hit,1.35)))

# ── Kościany olbrzym: siedem ciał w jednym ────────────────────────────────
def b_olbrzym(r):
 c=root('Ciało',(0,0,0),r);ball('Miednica','Bone',c,(0,0,.72),(.36,.26,.17),.02,11);rod('Kręgosłup','Bone',c,(0,.1,.7),(0,.06,1.5),.12,.018,8);ribs(c,1.42,.52,.36,4,.17,line=.016,r=.062);ball('Serce','Ghost',c,(0,-.02,1.18),(.24,.2,.26),.016,9);ball('Blask','Light',c,(0,-.2,1.2),(.09,.05,.1),0,6)
 for q,n in ((-1,'P'),(1,'L')):
  g=root('Stopa.'+n,(q*.31,0,.14),r);ball('Stopa','Bone',g,(0,-.08,0),(.22,.3,.13),.018,9);limb(g,(0,.02,.08),(-q*.04,.02,.56),.1,line=.015)
  for i in (-1,0,1):spike(g,(i*.12,-.3,-.02),.14,.05,(rad(100),0,0))
  ball('Bark','Team',c,(q*.62,.04,1.52),(.29,.28,.2),.021,10)
  for i in (-1,0,1):spike(c,(q*(.62+.08*i),.04,1.66),.3,.07,(0,q*(.35+.25*i),0),line=.014)
  a=root('Dłoń.'+n,(q*.84,-.26,.8),c);limb(a,(-q*.16,.26,.68),(q*.03,.08,.36),.1,line=.015);limb(a,(q*.03,.08,.36),(0,0,.04),.095,line=.015);ball('Pięść','Bone',a,(0,-.05,-.08),(.22,.22,.19),.019,10)
  for i in (-1,0,1):spike(a,(i*.12,-.22,-.12),.2,.055,(rad(115),0,0))
 rod('Obojczyk','Bone',c,(-.58,.04,1.5),(.58,.04,1.5),.09,.016,8);lat('Przepaska','Team',c,(0,0,.66),[(-.36,.48),(-.14,.44),(.04,.37)],14,.018,smooth=False,wob=lambda i,j:1+.14*(i%2)*(j<1))
 # Dawne czaszki wrosły w barki
 skull(c,.13,p=(-.3,-.2,1.56),jaw=False);skull(c,.12,p=(.33,-.18,1.58),jaw=False)
 h=root('Głowa',(0,-.24,1.76),c);skull(h,.33)
 for s in (-1,1):
  q=[V((s*.22,.04,.16)),V((s*.52,.02,.24)),V((s*.66,-.06,.52))];rod('Róg','Bone',h,q[0],q[1],.09,.015,7,.07);rod('Róg','Bone',h,q[1],q[2],.07,.014,7,.01)
unit('Kosciany-Olbrzym',b_olbrzym,lambda N,t,k,hit:(step(N,t,hit,k,.13,.22,.07,.1),swing(N,t,k,hit,1.1,True)))
