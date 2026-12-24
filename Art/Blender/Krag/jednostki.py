# Jednostki Kamiennego Kręgu:  blender -b -P Art/Blender/Krag/jednostki.py -- [nazwy małymi literami; bez nazw robi wszystkie]
# Nie mają nóg ani skóry: to luźne głazy, które trzyma razem świecąca runa. Części ciała unoszą się osobno.
# Barwa drużyny siedzi w kryształach na barkach i grzbiecie. Klatki jak u grzybów: 1–24 marsz, od 31 atak, trafienie w 41.
import sys,os,random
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
def crystal(o,p,r,h,k='Team',rot=(0,0,0),N=5,line=.017,low=.3):
 return lat('Kryształ',k,o,p,[(-h*low,.01),(-h*.05,r*.95),(h*.12,r),(h*(1-low),.01)],N,line,rot,False)
def block(o,p,s,k='Basalt',rot=(0,0,0),top=.8,low=.8,line=.02,seed=1,bev=.04):
 # Kanciasty głaz: osiem naroży z lekkim nieporządkiem, najszerszy w połowie.
 q=random.Random(seed);x,y,z=s;R=[]
 for h,m in ((-z,low),(-z*.1,1),(z,top)):
  for a,c in ((-1,-1),(1,-1),(1,1),(-1,1)):R.append((a*x*m*q.uniform(.93,1.05),c*y*m*q.uniform(.93,1.05),h*q.uniform(.93,1.0)))
 F=[(3,2,1,0),(8,9,10,11)]+[(4*j+i,4*j+(i+1)%4,4*j+4+(i+1)%4,4*j+4+i) for j in (0,1) for i in range(4)]
 return mk('Głaz',mesh('Głaz',R,F,bev=min(bev,min(s)*.35)),k,o,p,rot,line)
def eyes(o,x,y,z,s=.05,k='Rune',slant=.35):
 for q in (-1,1):box('Oko',k,o,(q*x,y,z),(s*2,.04,s*.95),(0,q*slant,0),0,0)
RUNES=[[((-.5,-1),(-.5,1)),((-.5,1),(.5,.35)),((.5,.35),(-.5,-.2))],[((0,-1),(0,1)),((0,1),(-.6,.4)),((0,1),(.6,.4))],
 [((-.5,-1),(.5,0)),((.5,0),(-.5,1))],[((-.5,-1),(-.5,1)),((.5,-1),(.5,1)),((-.5,.4),(.5,-.4))]]
def rune(g,i,x,y,z,s,w=.028,k='Rune'):
 for (a,c),(e,f) in RUNES[i%4]:rod('Runa',k,g,(x+a*s*.7,y,z+c*s),(x+e*s*.7,y,z+f*s),w,0,4)
def glow(o,p,r,k='Rune'):ball('Żar',k,o,p,r,0,7,rings=(-60,-20,20,60))
def fist(o,n,at,s=.13,seed=1,k='Basalt',cuff=True):
 g=root('Dłoń.'+n,at,o);block(g,(0,0,0),(s,s*1.05,s*.95),k,seed=seed,line=.017)
 if cuff:lat('Obręcz','Rune',g,(0,0,s*1.02),[(0,s*.6),(.035,s*.6)],6,0,smooth=False)
 return g
def march(N,t,hit,k,bob=.05,lean=.1):
 c=N['Ciało'];c.location.z+=bob*sin(2*t) if not hit else 0;c.rotation_euler.x+=lean*(not hit)
 for n,s in (('P',1),('L',-1)):
  g=N.get('Dłoń.'+n)
  if g and not hit:g.location.y+=.13*s*sin(t);g.location.z+=.05*cos(t*2+s)
def pebbles(N,t,hit,k,n=3,amp=.05):
 for i in range(n):
  g=N.get('Kamyk.%d'%i)
  if g:g.location.z+=amp*sin(t+i*2.1) if not hit else amp*2*abs(k);g.rotation_euler.z+=.25*sin(t+i)

# ── Okruch: pękaty głaz z pięściami ───────────────────────────────────────
def b_okruch(r):
 c=root('Ciało',(0,0,.52),r);block(c,(0,0,0),(.31,.27,.3),seed=3,top=.72,low=.62,bev=.06)
 prism('Szczelina','Dark',c,[(-.2,-.05),(.2,-.05),(.23,.03),(.18,.11),(-.18,.11),(-.23,.03)],-.30,-.2,(0,0,.02),line=.0);eyes(c,.1,-.31,.05,.05)
 for x,y,s,a in ((0,.04,.42,.0),(-.17,.08,.29,-.45),(.17,.08,.29,.45)):crystal(c,(x,y,.27),.1 if x==0 else .075,s,'Team',(-.15,a,0),low=.2)
 for i,(x,y) in enumerate([(-.13,-.02),(.14,.04)]):g=root('Kamyk.%d'%i,(x,y,.12),r);block(g,(0,0,0),(.1,.11,.08),'RockB',seed=i+5,line=.014)
 glow(c,(0,.0,-.3),.09);fist(r,'P',(-.43,-.1,.42),.13,4);fist(r,'L',(.43,-.1,.42),.13,8)
def p_okruch(N,t,k,hit):
 march(N,t,hit,k,.05);c=N['Ciało'];p=N['Dłoń.P'];l=N['Dłoń.L'];pebbles(N,t,hit,k,2,.03)
 if hit:c.rotation_euler.z+=.4*k;c.location.y-=.12*max(k,0);p.location.y-=.42*k;p.location.x+=.2*max(k,0);p.location.z+=.14*abs(k);l.location.y+=.1*k
unit('Okruch',b_okruch,p_okruch)

# ── Magnetyt: podkowa, która przyciąga echa poległych ─────────────────────
def b_magnetyt(r):
 c=root('Ciało',(0,0,.56),r);block(c,(0,0,-.04),(.33,.27,.25),'Char',seed=6,top=.95,low=.6,bev=.06);eyes(c,.12,-.3,.0,.055,'Flame')
 for s in (-1,1):
  rod('Róg','Char',c,(s*.24,.02,.14),(s*.36,.02,.38),.12,.019,6,.115);rod('Róg','Char',c,(s*.36,.02,.36),(s*.29,.02,.62),.115,.019,6,.11);rod('Biegun','Team',c,(s*.295,.02,.6),(s*.24,.02,.82),.122,.019,6,.1)
 for i in range(3):g=root('Kamyk.%d'%i,((i-1)*.12,.02,.98+.05*(i%2)),r);block(g,(0,0,0),(.055,.05,.05),'Steel',seed=i+2,line=.012)
 rod('Iskra','Rune',c,(-.2,.02,.72),(.2,.02,.72),.02,0,4);glow(c,(0,0,-.31),.1,'Flame')
 fist(r,'P',(-.5,-.1,.42),.16,3,'Char',False);fist(r,'L',(.5,-.1,.42),.16,5,'Char',False)
unit('Magnetyt',b_magnetyt,lambda N,t,k,hit:(p_okruch(N,t,k,hit),pebbles(N,t,hit,k,3,.05)))

# ── Miotacz: wysoki stos kamieni z głazem nad głową ───────────────────────
def b_miotacz(r):
 c=root('Ciało',(0,0,.0),r)
 for i,(z,s,k) in enumerate([(.2,(.2,.18,.12),'RockB'),(.45,(.17,.16,.12),'Basalt'),(.72,(.24,.18,.14),'Basalt')]):block(c,(0,0,z),s,k,(0,0,.3*i),seed=i+11,line=.017)
 for z in (.325,.585):glow(c,(0,0,z),.07)
 h=root('Głowa',(0,-.02,1.0),c);block(h,(0,0,0),(.15,.15,.12),'Basalt',seed=21,line=.017);eyes(h,.065,-.165,.0,.036);crystal(h,(0,.08,.1),.07,.32,'Team',(-.5,0,0),low=.2)
 for s in (-1,1):crystal(c,(s*.22,.04,.8),.07,.28,'Team',(0,s*.6,0),low=.2)
 fist(c,'P',(-.36,-.1,.72),.095,3);fist(c,'L',(.36,-.1,.72),.095,5)
 a=root('Pocisk',(0,.02,1.5),c);block(a,(0,0,0),(.17,.17,.15),'RockB',seed=8,line=.018);rune(a,2,0,-.19,0,.08)
def p_miotacz(N,t,k,hit):
 march(N,t,hit,k,.03,.06);c=N['Ciało'];a=N['Pocisk'];p=N['Dłoń.P'];l=N['Dłoń.L']
 if hit:
  c.rotation_euler.x+=.22*k;a.location.y-=.55*max(k,0)-.2*max(-k,0);a.location.z-=.25*max(k,0)
  if k>.85:a.scale=(.02,)*3
  for g in (p,l):g.location.z+=.55*max(-k,0)+.2*max(k,0);g.location.y-=.35*max(k,0)
 else:a.location.z+=.06*sin(2*t);a.rotation_euler.z+=.3*sin(t);N['Głowa'].rotation_euler.z+=.1*sin(t)
unit('Miotacz',b_miotacz,p_miotacz)

# ── Rezonator: kamienny kamerton ──────────────────────────────────────────
def b_rezonator(r):
 c=root('Ciało',(0,0,.0),r);block(c,(0,0,.24),(.19,.17,.13),'RockB',seed=2,line=.017);glow(c,(0,0,.4),.08);block(c,(0,0,.6),(.25,.19,.15),seed=9);eyes(c,.09,-.2,.62,.042)
 for s in (-1,1):block(c,(s*.21,.02,1.12),(.085,.1,.4),'Basalt',(0,s*.04,0),.8,.9,seed=14+s,line=.018);crystal(c,(s*.225,.02,1.52),.085,.24,'Team',low=.2)
 rune(c,3,-.21,-.1,1.1,.12,.02);rune(c,3,.21,-.1,1.1,.12,.02)
 h=root('Głowa',(0,.02,1.16),c);crystal(h,(0,0,-.06),.11,.46,'Rune',N=6,low=.42)
 fist(c,'P',(-.42,-.1,.58),.1,3);fist(c,'L',(.42,-.1,.58),.1,5)
def p_rezonator(N,t,k,hit):
 march(N,t,hit,k,.03,.05);h=N['Głowa'];c=N['Ciało']
 if hit:
  q=1+.35*max(-k,0)+.5*max(k,0);h.scale=(q,q,q);h.location.y-=.22*max(k,0);c.rotation_euler.x+=.2*k
  for n,s in (('P',-1),('L',1)):N['Dłoń.'+n].location.x-=s*.18*max(k,0);N['Dłoń.'+n].location.y-=.25*max(k,0);N['Dłoń.'+n].location.z+=.4*abs(k)
 else:h.rotation_euler.z+=t/3;h.location.z+=.04*sin(2*t)
unit('Rezonator',b_rezonator,p_rezonator)

# ── Głaz: szeroki strażnik na pięściach ───────────────────────────────────
def b_glaz(r):
 c=root('Ciało',(0,.04,.86),r);block(c,(0,0,.0),(.5,.33,.32),seed=5,top=.86,low=.55,line=.024,bev=.07);block(c,(0,.03,-.46),(.2,.17,.11),'RockB',seed=7);glow(c,(0,.02,-.32),.12)
 rune(c,0,0,-.36,.02,.17,.036)
 h=root('Głowa',(0,-.22,.36),c);block(h,(0,0,0),(.17,.16,.13),seed=12,line=.018);eyes(h,.075,-.175,.0,.042)
 for s in (-1,1):
  g=root('Bark.%s'%('P' if s<0 else 'L'),(s*.52,.02,.2),c);block(g,(0,0,0),(.21,.23,.19),'Basalt',(0,s*.25,0),seed=20+s)
  for y,u in ((-.02,.42),(.14,.3)):crystal(g,(s*.03,y,.16),.1,u,'Team',(0,s*.35,0),low=.2)
 fist(r,'P',(-.66,-.12,.3),.24,3);fist(r,'L',(.66,-.12,.3),.24,6)
def p_glaz(N,t,k,hit):
 c=N['Ciało'];p=N['Dłoń.P'];l=N['Dłoń.L']
 if hit:
  c.rotation_euler.x+=.3*k;c.location.z+=.12*max(-k,0)
  for g,s in ((p,1),(l,-1)):g.location.z+=1.1*max(-k,0)-.05*max(k,0);g.location.y-=.38*max(k,0);g.location.x+=s*.22*abs(k)
 else:
  c.location.z+=.04*sin(2*t);c.rotation_euler.y+=.06*sin(t);c.rotation_euler.x+=.1
  for g,q in ((p,0),(l,pi)):g.location.y-=.22*sin(t+q);g.location.z+=.2*max(0,cos(t+q))
unit('Glaz',b_glaz,p_glaz)

# ── Dolmen: chodzący ołtarz ───────────────────────────────────────────────
def b_dolmen(r):
 c=root('Ciało',(0,0,1.18),r);block(c,(0,0,0),(.72,.5,.17),seed=9,top=.88,low=.9,line=.026,bev=.07);ball('Mech','Moss',c,(.26,.12,.15),(.3,.24,.06),.013,8)
 for x,y,s in ((-.38,.02,.5),(-.05,.12,.72),(-.22,.26,.4)):crystal(c,(x,y,.14),.12,s,'Team',(0,x*.4,0),6,low=.18)
 h=root('Głowa',(0,-.05,-.42),c);crystal(h,(0,0,0),.17,.62,'Rune',N=6,line=.02,low=.5);prism('Twarz','Dark',c,[(-.3,-.07),(.3,-.07),(.34,.05),(-.34,.05)],-.53,-.4,(0,0,0),line=0);eyes(c,.14,-.545,-.005,.055)
 for n,x,y in (('A',-.46,-.22),('B',.46,-.22),('C',-.42,.26),('D',.42,.26)):g=root('Noga.'+n,(x,y,.44),r);block(g,(0,0,0),(.17,.16,.42),seed=ord(n),top=.8,low=.9,line=.02);y<0 and rune(g,ord(n),0,-.18,.05,.13,.028)
def p_dolmen(N,t,k,hit):
 c=N['Ciało'];h=N['Głowa']
 if hit:
  c.location.z+=.3*max(-k,0)-.14*max(k,0);c.rotation_euler.x+=.3*k;c.location.y-=.14*max(k,0);h.scale=(1+.4*abs(k),)*3
  for n in 'AB':N['Noga.'+n].location.z+=.3*max(-k,0);N['Noga.'+n].location.y-=.24*max(k,0)
 else:
  c.location.z+=.035*sin(2*t);c.rotation_euler.y+=.035*sin(t);h.rotation_euler.z+=t/3;h.location.z+=.03*sin(2*t+1)
  for n,q in (('A',0),('B',pi),('C',pi),('D',0)):g=N['Noga.'+n];g.location.y-=.15*sin(t+q);g.location.z+=.12*max(0,cos(t+q))
unit('Dolmen',b_dolmen,p_dolmen)

# ── Runiarz: stojąca tablica i krąg run ───────────────────────────────────
def orbit(o,n,r,z,name='Krąg',k='Rune',s=.075):
 g=root(name,(0,0,z),o)
 for i in range(n):
  a=2*pi*i/n;q=root('t',(0,0,0),None);b.data.objects.remove(q,do_unlink=True)
  m=block(g,(cos(a)*r,sin(a)*r,0),(s,s*.45,s*1.35),'RockB',(0,0,a+pi/2),seed=i,line=.012,bev=.02);u=(cos(a)*(r+s*.5),sin(a)*(r+s*.5))
  rod('Runa',k,g,(*u,-s*.8),(*u,s*.8),.022,0,4)
 return g
def b_runiarz(r):
 c=root('Ciało',(0,0,.72),r);block(c,(0,0,.02),(.24,.15,.46),seed=4,top=.7,low=.45,line=.021,bev=.05);eyes(c,.085,-.165,.26,.045);rune(c,1,0,-.17,-.04,.16,.032)
 for x,s,a in ((0,.44,0),(-.13,.3,-.35),(.13,.3,.35)):crystal(c,(x,.02,.44),.09,s,'Team',(-.1,a,0),low=.2)
 glow(c,(0,0,-.5),.08);orbit(c,6,.46,-.06)
def p_runiarz(N,t,k,hit):
 c=N['Ciało'];g=N['Krąg'];c.location.z+=.05*sin(2*t) if not hit else .14*abs(k)
 g.rotation_euler.z+=t/3 if not hit else 1.05*max(k,0);g.rotation_euler.x+=.16*sin(t) if not hit else 0
 if hit:q=1-.25*max(-k,0)+.35*max(k,0);g.scale=(q,q,1);c.rotation_euler.x+=.3*k;g.location.z+=.25*max(k,0)
 else:c.rotation_euler.x+=.1
unit('Runiarz',b_runiarz,p_runiarz)

# ── Gasiciel: czarny odwrócony ostrosłup z fioletowym okiem ───────────────
def b_gasiciel(r):
 c=root('Ciało',(0,0,.86),r);lat('Obsydian','Char',c,(0,0,0),[(-.66,.03),(-.1,.27),(.22,.34),(.34,.27)],5,.021,(0,0,rad(18)),False)
 ball('Oczodół','Dark',c,(0,-.23,.1),(.15,.09,.12),0,9);ball('Oko','Arcane',c,(0,-.29,.1),(.085,.05,.1),0,8);ball('Błysk','Light',c,(-.02,-.335,.14),.024,0,5,rings=(-60,0,60))
 lat('Kaptur','Team',c,(0,.03,.3),[(0,.33),(.1,.35),(.34,.2),(.62,.02)],5,.021,(-.18,0,rad(18)),False)
 for i in range(3):
  a=pi*2*i/3+.5;g=root('Kamyk.%d'%i,(cos(a)*.48,sin(a)*.42,.62),r);crystal(g,(0,0,0),.075,.42,'Arcane',(pi,0,0),4,.014,.3)
def p_gasiciel(N,t,k,hit):
 c=N['Ciało'];pebbles(N,t,hit,k,3,.07)
 if hit:c.location.z+=.12*max(-k,0);c.rotation_euler.x+=.35*k;c.location.y-=.12*max(k,0)
 else:c.location.z+=.06*sin(2*t);c.rotation_euler.y+=.07*sin(t);c.rotation_euler.x+=.1
 if hit:
  for i in range(3):N['Kamyk.%d'%i].location.y-=.35*max(k,0)
unit('Gasiciel',b_gasiciel,p_gasiciel)

# ── Kometa: latający kryształ z kamiennymi skrzydłami ─────────────────────
def b_kometa(r):
 c=root('Ciało',(0,0,.4),r);crystal(c,(0,-.1,0),.25,1.15,'Team',(rad(98),0,0),6,.022,.62);block(c,(0,-.02,.03),(.3,.17,.15),seed=3,top=.8,line=.02);block(c,(0,-.2,.12),(.16,.12,.1),'RockB',seed=4,line=.016);eyes(c,.075,-.335,.12,.042)
 for s in (-1,1):
  g=root('Skrzydło.%s'%('P' if s<0 else 'L'),(s*.32,.02,.08),c)
  for i,(x,w,h) in enumerate([(.17,.15,.3),(.45,.12,.24),(.68,.09,.17)]):block(g,(s*x,.05*i,.02*i),(w*.8,h,.045),'Basalt',(0,0,-s*.2*(i+1)),seed=i+30,line=.017,bev=.02);rod('Runa','Rune',g,(s*x,.05*i-h*.5,.02*i+.055),(s*x,.05*i+h*.5,.02*i+.055),.022,0,4)
 for i,(y,s) in enumerate([(.62,.08),(.85,.055),(1.03,.035)]):g=root('Kamyk.%d'%i,(0,y,.42),r);block(g,(0,0,0),(s,s,s),'RockB',seed=i+3,line=.012)
def p_kometa(N,t,k,hit):
 c=N['Ciało'];pebbles(N,2*t,hit,k,3,.06);u=.4*sin(2*t) if not hit else -.6*k
 for n,s in (('P',1),('L',-1)):N['Skrzydło.'+n].rotation_euler.y+=s*u
 c.location.z+=-.05*sin(2*t) if not hit else .25*max(-k,0)-.22*max(k,0)
 if hit:c.rotation_euler.x+=.5*k;c.location.y-=.3*max(k,0)
unit('Kometa',b_kometa,p_kometa)

# ── Serce Kręgu: bohater, który nie zadaje ciosów ─────────────────────────
def b_serce(r):
 c=root('Ciało',(0,0,1.02),r);crystal(c,(0,0,0),.38,1.5,'Team',(0,0,0),6,.028,.46);lat('Pas','Gold',c,(0,0,.05),[(-.06,.395),(.09,.4)],6,.016,smooth=False)
 block(c,(0,-.36,.12),(.21,.07,.17),'RockB',seed=5,line=.017,bev=.03);eyes(c,.085,-.45,.13,.052)
 for i in range(5):
  a=2*pi*i/5-pi/2+pi/5;crystal(c,(cos(a)*.3,sin(a)*.3,.56),.055,.36,'Gold',(sin(a)*-.35,cos(a)*.35,0),4,.014,.25)
 g=root('Krąg',(0,0,-.08),c)
 for i in range(6):
  a=2*pi*i/6;x,y=cos(a)*.82,sin(a)*.82;block(g,(x,y,0),(.2,.1,.3),'Basalt',(0,0,a+pi/2),seed=i+40,top=.72,line=.021)
  for s in (0,1):
   m=root('r',(0,0,0),None);b.data.objects.remove(m,do_unlink=True)
  u=(cos(a)*.93,sin(a)*.93);rod('Runa','Rune',g,(*u,-.15),(*u,.16),.03,0,4);rod('Runa','Rune',g,(*u,.14),(u[0]-sin(a)*.1,u[1]+cos(a)*.1,.02),.026,0,4)
 g=root('Pył',(0,0,-.72),c)
 for i in range(4):a=2*pi*i/4+.4;block(g,(cos(a)*.3,sin(a)*.3,.08*(i%2)),(.08,.07,.07),'RockB',seed=i+50,line=.013)
def p_serce(N,t,k,hit):
 c=N['Ciało'];g=N['Krąg'];d=N['Pył']
 if hit:
  q=1-.28*max(-k,0)+.42*max(k,0);g.scale=(q,q,1+.2*max(k,0));g.rotation_euler.z+=1.047*max(k,0);c.location.z+=.16*max(-k,0)-.08*max(k,0);d.scale=(q,q,1)
 else:g.rotation_euler.z+=t/6*1.0;g.rotation_euler.x+=.1*sin(t);c.location.z+=.06*sin(2*t);d.rotation_euler.z-=t/4
unit('Serce-Kregu',b_serce,p_serce)
