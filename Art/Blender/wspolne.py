# Wspólne części sześciu ras dodanych razem: Rój, Sieć, Łowcy Głów, Bezcieleśni, Paladyni Świtu i Księżycowe Elfy.
# Każda rasa ma swój folder z jednostki.py i budynki.py. Klatki 1–24 to marsz, od 31 atak, trafienie w klatce 41.
import sys,os,random
sys.path.insert(0,os.path.dirname(os.path.abspath(__file__)))
import ls_model as L
from ls_model import *
ARGS=sys.argv[sys.argv.index('--')+1:] if '--' in sys.argv else []
END,HIT=56,41
FR=[*range(1,25),*range(31,END+1)]
NUM=['I','II','III','IV']
HOME=''
def home(f):
 global HOME;HOME=os.path.dirname(os.path.abspath(f))
def wanted(n):return not ARGS or any(n.lower().startswith(a) for a in ARGS)
def keep(name):b.context.preferences.filepaths.save_version=0;b.ops.wm.save_as_mainfile(filepath=os.path.join(HOME,name+'-01.blend'),compress=True)
def bones(o):
 yield o
 for c in o.children:
  if c.type=='EMPTY':yield from bones(c)
def ease(f,keys):
 for (x,u),(y,w) in zip(keys,keys[1:]):
  if x<=f<=y:q=(f-x)/(y-x);q=q*q*(3-2*q);return u+(w-u)*q
 return 0
def unit(name,build,pose):
 if not wanted(name):return
 L.fresh();r=root(name);build(r);nodes=list(bones(r));N={o.name:o for o in nodes}
 rest=[(o.location.copy(),o.rotation_euler.copy(),o.scale.copy()) for o in nodes];s=b.context.scene;s.frame_start=1;s.frame_end=END
 for f in FR:
  for o,(p,a,c) in zip(nodes,rest):o.location=p;o.rotation_euler=a;o.scale=c
  hit=f>30;pose(N,0 if hit else (f-1)*pi/12,ease(f,[(31,0),(37,-.7),(HIT,1),(44,1),(END,0)]) if hit else 0,hit)
  for o in nodes:
   for z in ('location','rotation_euler','scale'):o.keyframe_insert(data_path=z,frame=f)
 animated(r,nodes,name,FR,24,FR.index(HIT));s.frame_set(1);keep(name)
def model(name,build):
 if not wanted(name):return
 L.fresh();r=root(name);build(r);static(r,name);keep(name)

# ── Bryły ─────────────────────────────────────────────────────────────────
def spike(o,p,l,w,rot=(0,0,0),k='Bone',line=.012,N=6):return lat('Kolec',k,o,p,[(0,w),(l*.5,w*.62),(l,.006)],N,line,rot)
def path(o,pts,k,w0,w1,line=.013,N=7):
 # Łamana o zwężającym się przekroju: macka, kabel, róg, konar. Kule zakrywają zgięcia.
 q=[V(p) for p in pts];n=len(q)-1
 for i in range(n):
  a=w0+(w1-w0)*i/n;c=w0+(w1-w0)*(i+1)/n;rod('Odcinek',k,o,q[i],q[i+1],a,line,N,c)
  if i:ball('Zgięcie',k,o,q[i],a*1.03,line,N)
def curve(a,d,sag=(0,0,0),n=5):
 a=V(a);d=V(d);s=V(sag);return [a.lerp(d,i/n)+s*(4*(i/n)*(1-i/n)) for i in range(n+1)]
def eyes(o,x,y,z,s=.05,k='Eye',shine='Light'):
 for q in (-1,1):
  ball('Oko',k,o,(q*x,y,z),(s,s*.6,s),0,7)
  if shine:ball('Źrenica',shine,o,(q*x*.95,y-s*.5,z+s*.2),(s*.36,s*.28,s*.36),0,5,rings=(-60,0,60))
def crystal(o,p,l,w,k,rot=(0,0,0),line=.012,N=5):return lat('Kryształ',k,o,p,[(0,w*.55),(l*.3,w),(l,.006)],N,line,rot,smooth=False)
def ring(o,p,R,w,k,line=.012,N=18,rot=(rad(90),0,0),h=None):
 # Obręcz z odcinków, leży w płaszczyźnie xy przed obrotem.
 g=root('Obręcz-pusta',p,o);g.rotation_euler=rot;h=h or w;pts=[];faces=[]
 for i in range(N):
  a=2*pi*i/N
  for r,z in ((R-w,-h),(R+w,-h),(R+w,h),(R-w,h)):pts.append((cos(a)*r,sin(a)*r,z))
 for i in range(N):
  j=(i+1)%N
  for q in range(4):faces.append((i*4+q,j*4+q,j*4+(q+1)%4,i*4+(q+1)%4))
 mk('Obręcz',mesh('Obręcz',pts,faces),k,g,line=line);return g
def crescent(o,p,R,k,rot=(0,0,0),line=.014,t=.05,cut=.72,open_=50):
 # Półksiężyc w płaszczyźnie xz, rogami do góry.
 A=[rad(90+open_+(360-2*open_)*i/14) for i in range(15)];out=[(cos(a)*R,sin(a)*R) for a in A]
 a0,a1=V(out[0]+(0,)),V(out[-1]+(0,));c=V((0,R*(1-cut)*.9));r=cut*R
 e=math.atan2(a0.y-c.y,a0.x-c.x);f=math.atan2(a1.y-c.y,a1.x-c.x)
 while f<e:f+=2*pi
 inn=[(c.x+math.cos(f+(e-f)*i/12)*r*(1+.0*i),c.y+math.sin(f+(e-f)*i/12)*r) for i in range(1,12)]
 return prism('Półksiężyc',k,o,out+inn,-t,t,p,rot,line)
def skull(o,s,p=(0,0,0),k='Ivory',lit=None,jaw=True,rot=(0,0,0)):
 g=root('Czaszka-pusta',p,o);g.rotation_euler=rot
 ball('Czaszka',k,g,(0,0,0),(s,s*.98,s*.94),.014,10)
 if jaw:box('Szczęka',k,g,(0,-s*.42,-s*.82),(s*1.05,s*.82,s*.44),line=.011,bev=s*.12)
 for q in (-1,1):
  ball('Oczodół','Dark',g,(q*s*.4,-s*.8,-s*.03),(s*.28,s*.21,s*.3),0,8)
  if lit:ball('Żar',lit,g,(q*s*.4,-s*.98,-s*.03),(s*.14,s*.08,s*.15),0,6)
 ball('Nos','Dark',g,(0,-s*.96,-s*.37),(s*.1,s*.07,s*.13),0,5);return g
def ribbon(o,x,y,z,w,h,k='Team',mark='Gold',rot=0,pole=None,line=.015):
 g=root('Chorągiew-pusta',(x,y,z),o);g.rotation_euler.z=rot
 prism('Chorągiew',k,g,[(-w/2,0),(-w/2,-h),(0,-h*.8),(w/2,-h),(w/2,0)],-.03,.02,line=line);rod('Drążek',pole or mark,g,(-w/2-.06,-.01,0),(w/2+.06,-.01,0),.028,.01,6)
 if mark:prism('Znak',mark,g,[(0,w*.24),(w*.16,0),(0,-w*.24),(-w*.16,0)],-.05,-.03,(0,0,-h*.38),line=0)
 return g
def banner(o,x,y,z=0,h=1.4,L_=.6,H=.32,k='Wood',top='Gold'):
 rod('Maszt',k,o,(x,y,z),(x,y,z+h),.034,.012,6);spike(o,(x,y,z+h),.16,.055,k=top,line=.01);f=flag('Flaga','Team',o,x+.02,z+h-.2,L_,H,.014);f.location.y=y
def ground(R,w,d,k,seed=0):lat('Ziemia',k,R,(0,0,0),[(0,w,d),(.04,w*.97,d*.97)],30,.0,wob=lambda i,j:1+.06*sin(i*pi/5+seed)+.035*sin(i*pi*7/15+seed))
def rubble(o,pts,seed,ks):
 q=random.Random(seed)
 for i,(x,y,s) in enumerate(pts):stone('Gruz',ks[i%len(ks)],o,(x,y,s*.25),(s,s*.85,s*.75),q,.016,q.random()*3)
def gothic(w,spring,h,n=4,bottom=0):
 r=w/2;R=[(r*(1-(i/n)**2),spring+h*sin(pi/2*i/n)) for i in range(n+1)]
 return [(-r,bottom),(r,bottom)]+R+[(-x,z) for x,z in R[-2::-1]]

# ── Postacie ──────────────────────────────────────────────────────────────
def feet(r,x,s=(.1,.16,.08),k='Boot',leg=None,h=.22,y=0):
 for q,n in ((-1,'P'),(1,'L')):
  g=root('Stopa.'+n,(q*x,y,s[2]*.9),r);ball('Stopa',k,g,(0,-.04,0),s,.013,8);rod('Noga',leg or k,g,(0,.02,.02),(0,.02,h),s[0]*.62,.011,7)
def arm(c,n,at,l=.24,w=.055,s=.08,k='Skin',sleeve=None):
 g=root('Dłoń.'+n,at,c);q=-1 if n=='P' else 1
 rod('Ramię',sleeve or k,g,(-q*l*.35,.06,l),(0,0,.02),w*(1.25 if sleeve else 1),.013,7,w*(1.8 if sleeve else 1.1));ball('Dłoń',k,g,(0,-.02,-.02),s,.013,8);return g
def torso(c,k,w=.3,z0=.26,z1=.86,trim=None,line=.019):
 h=z1-z0;lat('Tułów',k,c,(0,0,0),[(z0,w*.8,w*.7),(z0+h*.35,w*.92,w*.8),(z0+h*.75,w,w*.82),(z1,w*.55,w*.5)],12,line)
 if trim:lat('Pas',trim,c,(0,0,z0+h*.3),[(0,w*.95,w*.84),(.07,w*.97,w*.85)],12,.011,smooth=False)
def skirt(c,k,z,w,h,line=.015,wave=.1,N=12):return lat('Spódnica',k,c,(0,0,z),[(-h,w*1.12),(-h*.4,w*1.02),(.02,w*.88)],N,line,smooth=False,wob=lambda i,j:1+wave*(i%2)*(j<1))
def robe(c,k,trim,h=.98,w=.4):
 lat('Szata',k,c,(0,0,0),[(.05,w),(.12,w*.97),(.45,w*.68),(h-.18,w*.6),(h,w*.42)],13,.02,smooth=False,wob=lambda i,j:1+.09*(i%2)*(j<2));lat('Rąbek',trim,c,(0,0,.05),[(0,w*1.04),(.08,w*1.01)],13,.01,smooth=False,wob=lambda i,j:1+.09*(i%2))
def cape(c,z,w,l,y=.2,tilt=-.2,k='Team',torn=0):
 P=[(-w*.7,0),(w*.7,0),(w,-l*(.95-.1*torn)),(w*.6,-l*(1-.2*torn)),(w*.25,-l),(-w*.1,-l*(1-.2*torn)),(-w*.5,-l),(-w,-l*(.95-.15*torn))]
 g=root('Płaszcz',(0,y,z),c);prism('Płaszcz',k,g,P,-.025,.025,line=.017);g.rotation_euler.x=tilt;return g
def face(h,s,skin='Skin',hair=None,eye='Eye',shine='Light'):
 ball('Głowa',skin,h,(0,0,0),(s,s*.95,s*.98),.018,11);eyes(h,s*.38,-s*.88,.0,s*.17,eye,shine)
 if hair:ball('Włosy',hair,h,(0,s*.22,s*.28),(s*1.08,s*.95,s*.88),.016,10)
def ears(h,s,k='Skin',l=.2):
 for q in (-1,1):spike(h,(q*s*.86,.02,.0),l,.05,(rad(-18),q*rad(68),0),k,.011,5)
def hood(h,s,k='Team',up=.2,inside='Dark'):
 ball('Kaptur',k,h,(0,.06,.04),(s*1.22,s*1.15,s*1.25),.018,11);lat('Szpic',k,h,(0,.12,.04+s*.9),[(0,s*.75),(up*.6,s*.35),(up*1.4,.01)],8,.015,(-.5,0,0))
 if inside:ball('Cień',inside,h,(0,-s*.55,-.01),(s*.92,s*.62,s*.95),0,10)
def bow(g,k,w=.03,R=.42,string='Light',d=.2,line=.012):
 q=[(0,0,R),(0,-d*.85,R*.68),(0,-d,0),(0,-d*.85,-R*.68),(0,0,-R)]
 for a,e in zip(q,q[1:]):rod('Łuk',k,g,a,e,w*1.2,line,7,w)
 rod('Cięciwa',string,g,q[0],q[-1],.01,.004,4)
def wings(c,build,at,z):
 for n,q in (('P',-1),('L',1)):g=root('Skrzydło.'+n,(q*at,.04,z),c);build(g,q)

# ── Ruch ──────────────────────────────────────────────────────────────────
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
def thrust(N,t,k,hit):
 c=N['Ciało'];p=N['Dłoń.P'];l=N['Dłoń.L'];u,q=max(-k,0),max(k,0)
 if hit:c.rotation_euler.z+=-.4*u+.35*q;c.location.y-=.16*q;p.location.y+=.24*u-.42*q;p.location.z+=.12*u
 else:p.location.y+=.05*sin(t);l.location.y-=.07*sin(t)
def shoot(N,t,k,hit):
 p=N['Dłoń.P'];l=N['Dłoń.L'];u,q=max(-k,0),max(k,0)
 if hit:N['Ciało'].rotation_euler.z+=.45*max(u,q*.7);l.location.y-=.16*(u+q);l.location.x-=.12*(u+q);l.location.z+=.08*(u+q);p.location.y+=.24*u-.02*q;p.location.x+=.12*u-.14*q;p.location.z+=.08*u
 else:p.location.y+=.07*sin(t);l.location.y-=.05*sin(t)
def cast(N,t,k,hit):
 c=N['Ciało'];p=N['Dłoń.P'];l=N['Dłoń.L'];u,q=max(-k,0),max(k,0)
 if hit:p.location.z+=.32*u+.12*q;p.location.y-=.26*q;p.rotation_euler.x+=.75*q-.35*u;l.location.z+=.3*abs(k);l.location.y-=.2*q;c.rotation_euler.x+=.18*k
 else:c.rotation_euler.x+=.04*sin(2*t);p.location.z+=.04*sin(2*t);p.rotation_euler.x+=.08*sin(t);l.location.y+=.07*sin(t)
def crawl(N,t,k,hit,names,lift=.12,stride=.18):
 # Wiele nóg: sąsiednie idą na przemian.
 c=N['Ciało'];u,q=max(-k,0),max(k,0)
 for i,n in enumerate(names):
  g=N[n];ph=pi*((i//2+i)%2)+.5*(i//2)
  if not hit:g.location.y-=stride*sin(t+ph);g.location.z+=lift*max(0,cos(t+ph))
 if not hit:c.location.z+=.035*abs(sin(2*t));c.rotation_euler.y+=.05*sin(t)
 else:c.rotation_euler.x+=.24*q-.3*u;c.location.y-=.24*q-.08*u;c.location.z+=.08*u
def fly(N,t,k,hit,flap=.6,rate=2):
 c=N['Ciało'];u,q=max(-k,0),max(k,0)
 a=flap*sin(rate*t) if not hit else -.7*u+.6*q
 for n,s in (('P',1),('L',-1)):
  if 'Skrzydło.'+n in N:N['Skrzydło.'+n].rotation_euler.y+=s*a
 if not hit:c.location.z+=.07*sin(rate*t+1.4)
 else:c.rotation_euler.x+=.35*q-.3*u;c.location.y-=.25*q;c.location.z+=.15*u-.12*q
def both(*fs):return lambda N,t,k,hit:[f(N,t,k,hit) for f in fs]
def walk(lift=.1,stride=.17,bob=.045,roll=.07):return lambda N,t,k,hit:step(N,t,hit,k,lift,stride,bob,roll)
def hits(power=1.3,both_=False):return lambda N,t,k,hit:swing(N,t,k,hit,power,both_)
