# Jednostki Ludu Grzybni:  blender -b -P Art/Blender/Grzyby/jednostki.py -- [nazwy małymi literami; bez nazw robi wszystkie]
# Każda postać powstaje od zera. Klatki 1–24 to marsz, od 31 atak, trafienie w klatce 41 (jak u gryfa i rycerza).
# Barwa drużyny siedzi na kapeluszu, więc widać ją z góry. Gatunek poznaje się po kształcie kapelusza.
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
def cap(o,r,h,k='Team',N=14,z=0,line=.02,gill='Gill',lip=.07):
 # Kopuła z grubym brzegiem i blaszkami od spodu.
 lat('Kapelusz',k,o,(0,0,z),[(-lip,r*.9),(-lip*.3,r)]+[(h*sin(a),r*cos(a)) for a in (.22,.5,.8,1.12,1.4)],N,line)
 lat('Blaszki',gill,o,(0,0,z),[(-lip*1.9,r*.42),(-lip*.8,r*.9)],N,.008,smooth=False)
def spots(o,r,h,where,k='Cream',z=0,flat=.35):
 for az,el,s in where:
  a=rad(az);e=rad(el);p=(r*cos(e)*cos(a),r*cos(e)*sin(a),z+h*sin(e));n=V((cos(e)*cos(a)/r,cos(e)*sin(a)/r,sin(e)/h))
  lat('Kropka',k,o,p,[(-.02,s),(s*flat*.6,s*.86),(s*flat,s*.4)],7,.009,n.to_track_quat('Z','Y').to_euler())
def eyes(o,x,y,z,s=.045,k='Eye',tall=1.45):
 for q in (-1,1):
  ball('Oko',k,o,(q*x,y,z),(s,s*.6,s*tall),0,7)
  if k=='Eye':ball('Błysk','Light',o,(q*x-.012,y-s*.55,z+s*.55),s*.34,0,5,rings=(-60,0,60))
def cheeks(o,x,y,z,s=.045):
 for q in (-1,1):ball('Policzek','PetalB',o,(q*x,y,z),(s,s*.35,s*.7),0,6,rings=(-60,0,60))
def stem(o,rows,N=11,k='Stem',line=.019):return lat('Trzon',k,o,(0,0,0),rows,N,line)
def ring(o,z,r,drop=.09,k='Cream',N=11):lat('Pierścień',k,o,(0,0,z),[(-drop,r*1.28),(-drop*.6,r*1.32),(0,r*1.0),(.02,r*.8)],N,.012,smooth=False,wob=lambda i,j:1+.07*(i%2)*(j<2))
def feet(r,x,s=(.13,.19,.1),k='Root',y=0):
 for q,n in ((-1,'P'),(1,'L')):g=root('Stopa.'+n,(q*x,y,s[2]*.85),r);ball('Stopa',k,g,(0,-.03,0),s,.015,8)
def hand(p,n,at,s=.09,k='Stem'):
 g=root('Dłoń.'+n,at,p);ball('Dłoń',k,g,(0,0,0),s,.014,8);return g
def thorn(o,p,l,w,rot,k='Cream',line=.012):lat('Kolec',k,o,p,[(0,w),(l*.5,w*.62),(l,.006)],6,line,rot)

def step(N,t,hit,k,x=.0,lift=.1,stride=.17,bob=.045):
 b0=N['Ciało'];b0.location.z+=bob*abs(sin(t));b0.rotation_euler.y+=.07*sin(t)*(not hit)
 for n,ph in (('P',0),('L',pi)):
  g=N['Stopa.'+n]
  if not hit:g.location.y-=stride*sin(t+ph);g.location.z+=lift*max(0,cos(t+ph));g.rotation_euler.x=-.4*sin(t+ph)
  else:g.location.y-=(.13*k if n=='L' else -.08*k)
def sway(N,t,hit,k,n='Kapelusz',a=.09):
 g=N[n]
 if not hit:g.rotation_euler.x+=a*.7*sin(2*t-.9);g.rotation_euler.y-=a*sin(t-.5);g.location.z+=.02*sin(2*t-.7)
 else:g.rotation_euler.x+=-.24*k

# ── Opieńka: gęsty rój z cierniem i żołędziową tarczą ─────────────────────
def b_opienka(r):
 c=root('Ciało',(0,0,0),r);stem(c,[(.1,.17),(.17,.25),(.36,.27),(.6,.235),(.86,.22)]);ring(c,.44,.25)
 eyes(c,.1,-.225,.64);cheeks(c,.165,-.19,.55);feet(r,.13)
 h=root('Kapelusz',(0,.02,.84),c);h.rotation_euler.x=-.3;cap(h,.45,.4);lat('Czubek','Gold',h,(0,0,.33),[(0,.17),(.06,.12),(.1,.03)],9,.012)
 spots(h,.45,.4,[(a,34,.05) for a in (-150,-100,-50,0,60,120)],'Gold')
 p=hand(c,'P',(-.33,-.08,.4));p.rotation_euler.x=.35;rod('Kij','Wood',p,(0,0,-.3),(0,0,.42),.035,.013,7,.045);thorn(p,(0,0,.4),.4,.085,(0,0,0));lat('Oplot','Root',p,(0,0,.36),[(0,.07),(.08,.07)],7,.01,smooth=False)
 l=hand(c,'L',(.31,-.17,.4));t=root('Tarcza',(.02,-.09,.0),l);t.rotation_euler=(rad(90),0,.25);lat('Miseczka','Coat',t,(0,0,0),[(-.03,.25),(.03,.27),(.1,.2),(.15,.08)],10,.017);lat('Guz','Gold',t,(0,0,.13),[(0,.07),(.07,.02)],7,.01)
def p_opienka(N,t,k,hit):
 step(N,t,hit,k);sway(N,t,hit,k);c=N['Ciało'];p=N['Dłoń.P'];l=N['Dłoń.L']
 if hit:c.rotation_euler.x+=.26*k;c.rotation_euler.z+=.35*k;c.location.y-=.13*max(k,0);p.location.y-=.3*k;p.location.z+=.08*abs(k);p.rotation_euler.x+=1.0*max(k,0)-.5*max(-k,0)
 else:p.location.y+=.07*sin(t);l.location.y-=.05*sin(t);p.rotation_euler.x+=.1*sin(t)
unit('Opienka',b_opienka,p_opienka)

# ── Grzybek: młody odrost ─────────────────────────────────────────────────
def b_grzybek(r):
 c=root('Ciało',(0,0,0),r);stem(c,[(.08,.13),(.14,.2),(.32,.2),(.5,.17)],9);eyes(c,.075,-.185,.31,.042);cheeks(c,.13,-.15,.24,.035);feet(r,.09,(.09,.13,.075))
 h=root('Kapelusz',(0,.01,.48),c);h.rotation_euler.x=-.34;cap(h,.34,.3,N=11);spots(h,.35,.3,[(-110,38,.07),(-20,45,.06),(80,40,.07),(170,30,.055)])
def p_grzybek(N,t,k,hit):
 step(N,t,hit,k,lift=.08,stride=.12,bob=.07);sway(N,t,hit,k);c=N['Ciało']
 if hit:c.location.y-=.3*max(k,0);c.location.z+=.16*max(0,1-abs(k-.3)*2);c.rotation_euler.x+=.6*k
unit('Grzybek',b_grzybek,p_grzybek)

# ── Kurka: lejek, z którego strzelają zarodniki ───────────────────────────
def funnel(o,r,h,N=20):
 # Pofalowany brzeg z pięcioma płatami
 f=lambda i:sin(i*pi/2+.4)+.35*sin(i*pi/5)
 w=lambda i,j:1+(.0,.02,.07,.09,.07,.0,.0)[j]*f(i)
 lat('Lejek','Gold',o,(0,0,0),[(0,.17),(h*.4,.22),(h*.8,r*.74),(h*.93,r*.98)],N,.02,wob=w)
 lat('Kapelusz','Team',o,(0,0,0),[(h*.86,r*.94),(h*.95,r*1.04),(h*1.06,r*.96),(h*1.0,r*.6),(h*.72,r*.26)],N,.018,wob=lambda i,j:1+.09*f(i)*(j<4))
 for i in range(8):
  a=i*pi/4+.2;rod('Żyłka','Gill',o,(cos(a)*.21,sin(a)*.21,h*.42),(cos(a)*r*.8,sin(a)*r*.8,h*.84),.02,0,4)
def b_kurka(r):
 c=root('Ciało',(0,0,0),r);stem(c,[(.1,.15),(.17,.22),(.36,.235),(.62,.19),(.74,.18)],11,'Thatch');eyes(c,.085,-.2,.5);cheeks(c,.145,-.165,.42);feet(r,.12)
 h=root('Kapelusz',(0,.01,.68),c);funnel(h,.47,.56)
 for i in range(3):ball('Zarodnik','Venom',h,(.13*cos(i*2.1),.13*sin(i*2.1),.5),.085,.012,7)
 hand(c,'P',(-.27,-.12,.36),k='Thatch');hand(c,'L',(.27,-.12,.36),k='Thatch')
 lat('Pas','Root',c,(0,0,.24),[(0,.255),(.07,.255)],11,.01,smooth=False)
def p_kurka(N,t,k,hit):
 step(N,t,hit,k);h=N['Kapelusz'];c=N['Ciało']
 if hit:
  h.rotation_euler.x+=1.05*max(k,0)-.35*max(-k,0);h.location.y-=.1*max(k,0);h.scale=(1+.14*max(-k,0),1+.14*max(-k,0),1-.18*max(-k,0)+.12*max(k,0));c.rotation_euler.x+=.22*k
  for n in 'PL':N['Dłoń.'+n].location.z+=.16*max(k,0);N['Dłoń.'+n].location.y-=.1*k
 else:
  sway(N,t,hit,k)
  for n,s in (('P',1),('L',-1)):N['Dłoń.'+n].location.y+=.09*s*sin(t)
unit('Kurka',b_kurka,p_kurka)

# ── Smardz: strzelec z długą dmuchawką ────────────────────────────────────
def b_smardz(r):
 c=root('Ciało',(0,0,0),r);stem(c,[(.1,.17),(.17,.24),(.4,.235),(.66,.2),(.8,.2)]);eyes(c,.09,-.205,.6);feet(r,.13)
 lat('Peleryna','Leaf',c,(0,.0,0),[(.2,.34),(.26,.35),(.44,.25),(.5,.2)],11,.016,smooth=False,wob=lambda i,j:1+.1*(i%2)*(j<2))
 h=root('Kapelusz',(0,.02,.76),c);h.rotation_euler.x=-.24
 R=[(0,.3),(.1,.4),(.3,.415),(.52,.35),(.74,.22),(.88,.06)];lat('Kapelusz','Team',h,(0,0,0),R,14,.02)
 def at(z):
  for (a,u),(d,w) in zip(R,R[1:]):
   if a<=z<=d:return u+(w-u)*(z-a)/(d-a)
 for j,(z,n,s) in enumerate([(.13,8,.085),(.33,8,.085),(.52,7,.075),(.68,5,.06)]):
  for i in range(n):
   a=2*pi*(i+.5*(j%2))/n;q=at(z);ball('Jamka','Boot',h,(cos(a)*q*.95,sin(a)*q*.95,z),(s*.42,s*1.12,s*1.3),0,6,(0,0,a),(-60,0,60))
 p=hand(c,'P',(-.16,-.3,.5));l=hand(c,'L',(.2,-.36,.46))
 d=root('Dmuchawka',(.09,-.02,.02),p);d.rotation_euler.x=.62;rod('Rura','Wood',d,(0,.1,0),(0,-.92,0),.045,.014,8,.055)
 for y in (-.25,-.6):rod('Oplot','Gold',d,(0,y,0),(0,y-.07,0),.065,.009,8)
 lat('Wylot','Root',d,(0,-.88,0),[(0,.06),(.1,.095)],8,.013,(rad(90),0,0),False)
 q=root('Sakwa',(.24,.17,.34),c);ball('Sakwa','Coat',q,(0,0,0),(.12,.11,.14),.013,8);ball('Zarodnik','Venom',q,(0,0,.13),.07,.01,7)
def p_smardz(N,t,k,hit):
 step(N,t,hit,k);sway(N,t,hit,k,a=.06);d=N['Dmuchawka'];c=N['Ciało']
 if hit:u=min(1,abs(k)*1.6);d.rotation_euler.x-=.62*u;N['Dłoń.P'].location.z+=.08*u;N['Dłoń.L'].location.z+=.1*u;c.rotation_euler.x+=-.12*max(-k,0)+.1*max(k,0);c.location.y+=.07*max(k,0)
 else:d.rotation_euler.x+=.06*sin(2*t)
unit('Smardz',b_smardz,p_smardz)

# ── Huba: żywa kłoda z półkami na barkach ─────────────────────────────────
def shelf(o,p,r,az,k='Team',tilt=0,th=.13):
 # Półkole huby: barwny wierzch, jasny brzeg, płaski spód.
 g=root('Półka',p,None);g.parent=o;g.rotation_euler=(0,tilt,rad(az));n=9
 def half(q,z):return [(q*cos(pi*i/(n-1)-pi/2),q*sin(pi*i/(n-1)-pi/2),z) for i in range(n)]
 def slab(nm,k,a,z0,c,z1,line):
  P=half(a,z0)+half(c,z1);mk(nm,mesh(nm,P,[tuple(range(n)),tuple(range(n,2*n))]+[(i,(i+1)%n,(i+1)%n+n,i+n) for i in range(n)]),k,g,line=line)
 slab('Spód','Cream',r*.82,-th*.45,r*1.04,0,.014);slab('Wierzch',k,r,0,r*.62,th,.016);slab('Słój','Coat',r*.6,th*.95,r*.5,th*1.12,.0);slab('Słój','Team',r*.42,th*1.05,r*.34,th*1.22,.0)
 return g
def merge(o):
 # Półki są nieruchome: przepinamy ich bryły do kości nadrzędnej, żeby nie mnożyć kości.
 b.context.view_layer.update()
 for g in [g for g in o.children if g.name.startswith('Półka')]:
  for c in list(g.children):m=g.matrix_local@c.matrix_local;c.parent=o;c.matrix_parent_inverse=Matrix();c.matrix_local=m
  b.data.objects.remove(g,do_unlink=True)
def fist(c,n,x,z,s=.16):
 g=root('Dłoń.'+n,(x,-.1,z),c);rod('Ramię','Bark',g,(0,.04,.24),(0,0,0),.1,.016,8,.12);ball('Pięść','Bark',g,(0,-.03,-.1),(s,s*1.05,s),.018,8);lat('Oplot','Root',g,(0,0,.03),[(0,.145),(.07,.145)],8,.01,smooth=False);return g
def b_huba(r):
 c=root('Ciało',(0,0,0),r);lat('Kłoda','Bark',c,(0,0,0),[(.14,.33),(.24,.4),(.6,.37),(1.0,.37),(1.12,.34)],11,.022,smooth=False,wob=lambda i,j:1+.05*(i%2))
 lat('Słoje','Gill',c,(0,0,1.1),[(0,.31),(.03,.3)],11,.01,smooth=False)
 prism('Twarz','Stem',c,[(-.2,-.17),(.2,-.17),(.25,0),(.2,.16),(-.2,.16),(-.25,0)],-.40,-.3,(0,0,.78),line=.014);eyes(c,.1,-.405,.8,.045);box('Brew','Boot',c,(0,-.41,.92),(.4,.06,.06),line=.008)
 h=root('Kapelusz',(0,0,1.1),c)
 for p,rr,a in [((.0,-.08,.04),.52,-90),((0,.1,.02),.46,90)]:shelf(h,p,rr,a,th=.17)
 merge(h)
 for s in (-1,1):shelf(c,(s*.3,0,.94),.34,0 if s>0 else 180,tilt=-s*0+0,th=.13)
 shelf(c,(.2,.24,.5),.24,60);shelf(c,(-.2,.26,.62),.26,120);merge(c)
 fist(c,'P',-.5,.5);fist(c,'L',.5,.5);feet(r,.2,(.17,.22,.13),'Bark')
def p_huba(N,t,k,hit):
 step(N,t,hit,k,stride=.15,lift=.09,bob=.05);c=N['Ciało'];p=N['Dłoń.P'];l=N['Dłoń.L']
 if hit:
  c.rotation_euler.x+=.3*k;c.location.y-=.12*max(k,0)
  for g in (p,l):g.rotation_euler.x+=1.25*max(k,0)-2.3*max(-k,0);g.location.z+=.45*max(-k,0)+.05*max(k,0);g.location.y-=.28*max(k,0)-.05*max(-k,0)
 else:
  c.rotation_euler.y+=.05*sin(t)
  for g,s in ((p,1),(l,-1)):g.rotation_euler.x-=.45*s*sin(t);g.location.y+=.09*s*sin(t)
unit('Huba',b_huba,p_huba)

# ── Pniak: chodzący pień z korzeniami i konarem ───────────────────────────
def b_pniak(r):
 c=root('Ciało',(0,0,0),r);lat('Pień','Bark',c,(0,0,0),[(.12,.5),(.24,.47),(.55,.39),(.95,.4),(1.1,.47)],12,.024,smooth=False,wob=lambda i,j:1+.09*(i%2)*(1 if j in (0,1,4) else .5))
 lat('Słoje','Gill',c,(0,0,1.08),[(0,.41),(.05,.4)],12,.012,smooth=False);lat('Słój','Coat',c,(0,0,1.13),[(0,.27),(.012,.26)],10,0,smooth=False);lat('Słój','Gill',c,(0,0,1.14),[(0,.18),(.012,.17)],10,0,smooth=False)
 for s in (-1,1):ball('Oczodół','Dark',c,(s*.15,-.385,.74),(.1,.06,.09),.0,8);ball('Oko','Venom',c,(s*.15,-.43,.74),(.05,.03,.055),0,7)
 prism('Usta','Dark',c,[(-.18,.0),(-.09,-.06),(0,-.01),(.09,-.06),(.18,.0),(.1,.05),(-.1,.05)],-.43,-.3,(0,0,.52),line=.012)
 h=root('Kapelusz',(0,.02,1.1),c)
 for x,y,s in [(-.17,.1,1),(.17,.16,.82),(.09,-.17,.66)]:
  q=root('Półka',(x,y,0),h);q.scale=(s,)*3;lat('Trzonek','Stem',q,(0,0,0),[(0,.11),(.26,.09)],8,.014);cap(q,.3,.26,z=.27,N=11,line=.018);spots(q,.3,.26,[(-100,42,.06),(0,40,.05),(110,45,.06)],z=.27)
 merge(h);shelf(c,(.33,.12,.72),.27,20);shelf(c,(-.36,.05,.86),.24,170);merge(c)
 ball('Mech','Moss',c,(.1,.36,.95),(.24,.12,.13),.014,8);ball('Mech','Moss',c,(-.3,-.24,1.06),(.16,.13,.07),.012,7)
 p=fist(c,'P',-.58,.52,.19);l=fist(c,'L',.58,.52,.19)
 for g in (p,l):
  for a in (-.09,.09):thorn(g,(a,-.16,-.14),.16,.05,(rad(100),0,0),'Root')
 feet(r,.26,(.2,.26,.15),'Bark')
 for n in 'PL':
  g=b.data.objects['Stopa.'+n]
  for a in (-.12,0,.12):thorn(g,(a,-.2,-.03),.17,.055,(rad(96),0,a*3),'Bark')
unit('Pniak-Wojak',b_pniak,p_huba)

# ── Muchomor: mag z laską jadu ────────────────────────────────────────────
def staff(p,k='Venom'):
 rod('Laska','Root',p,(0,0,-.42),(.02,0,.42),.035,.013,7,.045);rod('Sęk','Root',p,(.02,0,.4),(-.1,0,.6),.04,.012,6,.025);rod('Sęk','Root',p,(.02,0,.4),(.14,0,.6),.04,.012,6,.025);ball('Jad',k,p,(.02,0,.6),.13,.016,9);ball('Blask','Light',p,(-.03,-.1,.66),.035,0,6)
def b_muchomor(r):
 c=root('Ciało',(0,0,0),r);lat('Pochwa','Cream',c,(0,0,0),[(.07,.27),(.15,.35),(.28,.32),(.34,.33),(.38,.27)],12,.018,smooth=False,wob=lambda i,j:1+.05*(i%2))
 stem(c,[(.3,.27),(.6,.25),(.86,.27),(1.04,.24)]);ring(c,.6,.26,.17,'Cream',12);eyes(c,.1,-.26,.79,.05);cheeks(c,.18,-.215,.7);feet(r,.14)
 h=root('Kapelusz',(0,.05,1.0),c);h.rotation_euler.x=-.4;cap(h,.56,.45,N=16);spots(h,.56,.45,[(-95,28,.09),(-140,42,.07),(-50,45,.08),(-5,25,.085),(45,45,.08),(95,28,.09),(140,48,.075),(185,24,.08),(0,82,.1)])
 p=hand(c,'P',(-.36,-.15,.5));staff(p);hand(c,'L',(.32,-.14,.48))
def p_mage(N,t,k,hit):
 step(N,t,hit,k,stride=.12,lift=.06,bob=.03);sway(N,t,hit,k,a=.07);c=N['Ciało'];p=N['Dłoń.P'];l=N['Dłoń.L']
 if hit:p.location.z+=.32*max(-k,0)+.12*max(k,0);p.location.y-=.26*max(k,0);p.rotation_euler.x+=.75*max(k,0)-.35*max(-k,0);l.location.z+=.2*abs(k);l.location.y-=.15*max(k,0);c.rotation_euler.x+=.18*k
 else:p.location.z+=.03*sin(2*t);p.rotation_euler.x+=.08*sin(t);l.location.y+=.07*sin(t)
unit('Muchomor',b_muchomor,p_mage)

# ── Sromotnik: zakapturzony truciciel ─────────────────────────────────────
def b_sromotnik(r):
 c=root('Ciało',(0,0,0),r);lat('Pochwa','Cream',c,(0,0,0),[(.06,.33),(.14,.42),(.3,.38),(.42,.4),(.43,.3)],9,.02,smooth=False,wob=lambda i,j:1+(.16*(i%2) if j==3 else 0))
 stem(c,[(.3,.27),(.62,.24),(.95,.27),(1.12,.24)],k='Cream');ring(c,.66,.26,.2,'Venom',12);ball('Cień','Dark',c,(0,-.14,.9),(.23,.16,.15),0,10);eyes(c,.095,-.29,.9,.05,'Venom',1.1);feet(r,.14)
 h=root('Kapelusz',(0,.05,1.12),c);h.rotation_euler.x=-.34
 lat('Kapelusz','Team',h,(0,0,0),[(-.17,.52),(-.12,.56),(.06,.48),(.24,.33),(.42,.19),(.64,.03)],15,.021,wob=lambda i,j:1+.05*(i%3==0)*(j<2));lat('Blaszki','Venom',h,(0,0,0),[(-.13,.28),(-.12,.5)],15,.0,smooth=False)
 for i in range(5):a=-2.6+i*1.27;ball('Kropla','Venom',h,(cos(a)*.53,sin(a)*.53,-.2),(.045,.045,.085),.011,7)
 for z,q in ((.12,.45),(.32,.275)):lat('Obręcz','Gold',h,(0,0,z),[(0,q),(.05,q*.93)],15,.009)
 p=hand(c,'P',(-.38,-.17,.55),k='Cream');staff(p)
 for a in (-.13,.17):thorn(p,(a,0,.6),.3,.035,(0,(.25 if a>0 else -.25),0),'Gold',.01)
 l=hand(c,'L',(.35,-.2,.52),k='Cream');lat('Flakon','Venom',l,(0,-.05,.06),[(0,.06),(.05,.1),(.13,.09),(.17,.04)],8,.013);rod('Korek','Wood',l,(0,-.05,.22),(0,-.05,.29),.04,.009,6)
unit('Sromotnik',b_sromotnik,p_mage)

# ── Kania: latający parasol ───────────────────────────────────────────────
def b_kania(r):
 c=root('Ciało',(0,0,.12),r);stem(c,[(-.12,.04),(.05,.14),(.3,.2),(.58,.22),(.84,.17)],10);ring(c,.34,.2,.1,'Coat',10);eyes(c,.085,-.21,.57,.05);cheeks(c,.15,-.17,.48,.04)
 h=root('Kapelusz',(0,.06,.82),c);h.rotation_euler.x=-.62;lat('Kapelusz','Team',h,(0,0,0),[(-.11,.56),(-.06,.63),(.05,.55),(.16,.38),(.24,.21),(.33,.15),(.39,.05)],16,.022,wob=lambda i,j:1+.045*(i%2)*(j<2))
 lat('Blaszki','Gill',h,(0,0,0),[(-.02,.2),(-.09,.56)],16,.0,smooth=False)
 for a,e,s in [(-90,.4,.075),(-35,.47,.07),(20,.4,.075),(75,.47,.075),(130,.4,.07),(185,.47,.075),(235,.44,.07)]:
  a=rad(a);ball('Łuska','Coat',h,(cos(a)*e,sin(a)*e,.145-.55*(e-.4)),(s,s,.03),.009,6,(0,0,a),(-60,0,60))
 lat('Guz','Coat',h,(0,0,.33),[(0,.17),(.07,.12),(.11,.03)],9,.012)
 hand(c,'P',(-.28,-.08,.36),.08);hand(c,'L',(.28,-.08,.36),.08)
 for i in range(3):a=i*2.1+.4;q=root('Nić.'+str(i),(cos(a)*.05,sin(a)*.05,.02),c);rod('Nić','Root',q,(0,0,.05),(cos(a)*.1,sin(a)*.1,-.25),.03,.01,5,.01)
 s=root('Ładunek',(0,-.06,-.15),c);ball('Jad','Venom',s,(0,0,-.05),.12,.014,8)
def p_kania(N,t,k,hit):
 c=N['Ciało'];h=N['Kapelusz'];u=2*t;q=.09*sin(u) if not hit else -.12*k
 c.location.z+=.08*sin(u-.8)*(not hit)+(.18*max(-k,0)-.12*max(k,0) if hit else 0);h.scale=(1-q,1-q,1+q*2.2);c.rotation_euler.x+=.12+.3*max(k,0)-.15*max(-k,0)
 if not hit:c.rotation_euler.y+=.08*sin(t)
 for i in range(3):N['Nić.'+str(i)].rotation_euler.x+=.25*sin(u-1.4-i)-.2
 for n,s in (('P',-1),('L',1)):N['Dłoń.'+n].location.z+=.05*sin(u+.5) if not hit else .2*abs(k)
 s=N['Ładunek'];s.location.z-=.25*max(k,0);s.location.y-=.2*max(k,0)
 if hit and k>.8:s.scale=(.02,)*3
unit('Kania',b_kania,p_kania)

# ── Purchawka: napęczniała kulka, która pęka ──────────────────────────────
def b_purchawka(r):
 c=root('Ciało',(0,0,.08),r);R,H=.4,.38
 ball('Kula','Cream',c,(0,0,.42),(R,R,H),.021,13,rings=(-80,-55,-28,0,28,52));g=root('Kapelusz',(0,0,.42),c)
 lat('Czapa','Team',g,(0,0,0),[(H*.42,R*.98),(H*.52,R*.98),(H*.86,R*.62),(H*1.06,R*.36)],13,.018,wob=lambda i,j:1+.05*(i%2)*(j<2))
 lat('Ujście','Root',g,(0,0,H*1.0),[(0,R*.42),(.1,R*.33),(.11,R*.2)],9,.014,smooth=False,wob=lambda i,j:1+.12*(i%2));lat('Zarodniki','Venom',g,(0,0,H*1.08),[(0,R*.26),(.09,R*.2),(.13,.02)],8,0)
 spots(c,R,H,[(a,e,.04) for a,e in [(-160,10),(-20,8),(20,-15),(60,12),(100,-12),(140,10),(180,-18),(-135,-28),(-45,-28)]],'Stem',z=.42,flat=.8)
 eyes(c,.13,-.375,.44,.055);cheeks(c,.23,-.33,.33,.055);feet(r,.17,(.13,.18,.1))
def p_purchawka(N,t,k,hit):
 step(N,t,hit,k,stride=.13,bob=.09);c=N['Ciało']
 if hit:q=max(-k,0);p=max(k,0);c.scale=(1+.16*q+.06*p,1+.16*q+.06*p,1-.2*q+.1*p);c.location.y-=.3*p;c.location.z+=.1*p;c.rotation_euler.x+=.3*p;N['Kapelusz'].scale=(1,1,1+.25*p)
 else:s=.06*sin(2*t);c.scale=(1-s,1-s,1+s)
unit('Purchawka',b_purchawka,p_purchawka)

# ── Król Borowik: bohater ─────────────────────────────────────────────────
def b_borowik(r):
 c=root('Ciało',(0,0,0),r);stem(c,[(.12,.3),(.22,.43),(.45,.45),(.8,.38),(1.0,.36),(1.24,.3)],14)
 lat('Pas','Root',c,(0,0,.4),[(0,.455),(.1,.445)],14,.013,smooth=False);box('Klamra','Gold',c,(0,-.455,.45),(.17,.06,.15),line=.012)
 eyes(c,.13,-.365,.98,.058);cheeks(c,.25,-.29,.87,.055)
 for s in (-1,1):ball('Wąs','White',c,(s*.13,-.38,.82),(.16,.08,.075),.013,8,(0,s*.35,0));box('Brew','White',c,(s*.13,-.36,1.1),(.15,.06,.05),(0,s*.25,0),.009)
 lat('Broda','White',c,(0,-.31,.8),[(0,.17,.12),(-.16,.14,.1),(-.34,.02,.02)][::-1],8,.014)
 # płaszcz z liści
 for i in range(5):
  a=rad(90+(i-2)*32);x,y=cos(a),sin(a);q=[(-.17,.0),(.17,.0),(.2,-.4),(0,-.68),(-.2,-.4)];prism('Liść','Leaf' if i%2 else 'LeafB',c,q,-.03,.03,(x*.4,y*.42,.86),(rad(12),0,a-pi/2+pi),.016)
 for s in (-1,1):ball('Naramiennik','Gold',c,(s*.36,.02,.8),(.15,.17,.12),.015,9)
 h=root('Kapelusz',(0,.08,1.2),c);h.rotation_euler.x=-.4;cap(h,.64,.5,N=18,line=.023,gill='Thatch',lip=.1)
 lat('Połysk','Cream',h,(0,0,0),[(-.09,.575),(-.035,.655),(.0,.645)],18,0)
 lat('Korona','Gold',h,(0,0,.36),[(0,.36),(.13,.385),(.13,.3)],14,.016,smooth=False)
 for i in range(7):
  a=2*pi*i/7-pi/2;lat('Ząb','Gold',h,(cos(a)*.36,sin(a)*.36,.47),[(0,.085),(.2,.012)],5,.013,(0,0,a),False);ball('Perła','Venom' if i%2 else 'PetalB',h,(cos(a)*.385,sin(a)*.385,.43),.042,.008,6)
 feet(r,.21,(.18,.25,.13))
 p=hand(c,'P',(-.5,-.16,.52),.125);p.rotation_euler.x=.3;rod('Trzonek','Wood',p,(0,0,-.35),(0,0,.62),.05,.015,8,.06)
 for z in (-.3,.3):rod('Okucie','Gold',p,(0,0,z),(0,0,z+.09),.075,.01,8)
 ball('Buława','Bark',p,(0,0,.78),(.22,.22,.25),.02,10);lat('Obręcz','Gold',p,(0,0,.74),[(0,.235),(.08,.235)],10,.011,smooth=False)
 for i in range(5):a=i*2*pi/5+.3;thorn(p,(cos(a)*.18,sin(a)*.18,.78),.2,.06,V((cos(a),sin(a),.25)).to_track_quat('Z','Y').to_euler(),'Gold',.011)
 thorn(p,(0,0,1.0),.18,.07,(0,0,0),'Gold',.012);hand(c,'L',(.49,-.14,.5),.125)
def p_borowik(N,t,k,hit):
 step(N,t,hit,k,stride=.18,lift=.1,bob=.05);sway(N,t,hit,k,a=.06);c=N['Ciało'];p=N['Dłoń.P'];l=N['Dłoń.L']
 if hit:c.rotation_euler.x+=.24*k;c.rotation_euler.z+=.4*k;c.location.y-=.14*max(k,0);p.location.z+=.42*max(-k,0)-.05*max(k,0);p.location.y-=.38*max(k,0);p.rotation_euler.x+=1.25*max(k,0)-.9*max(-k,0);l.location.y+=.12*k
 else:p.location.y+=.08*sin(t);l.location.y-=.1*sin(t);p.rotation_euler.x+=.08*sin(t)
unit('Borowik',b_borowik,p_borowik)
