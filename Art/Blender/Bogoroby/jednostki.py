# Jednostki Bogorobów:  blender -b -P Art/Blender/Bogoroby/jednostki.py -- [nazwy małymi literami; bez nazw robi wszystkie]
# Klatki 1–24 to marsz, od 31 atak, trafienie w klatce 41. Barwa drużyny leży na czapkach, szarfach i skrzydłach.
# Prototyp składa się z kilku modeli o tym samym ruchu: gra rysuje jeden na drugim te części, które bóg już dostał.
import sys,os
D=os.path.dirname(os.path.abspath(__file__));sys.path.insert(0,D)
from czesci import *
WHO=sys.argv[sys.argv.index('--')+1:] if '--' in sys.argv else []
END,HIT=56,41
FR=[*range(1,25),*range(31,END+1)]
def bones(o,keep):
 yield o
 for c in o.children:
  if c.type=='EMPTY' and c.name in keep:yield from bones(c,keep)
def ease(f,keys):
 for (x,u),(y,w) in zip(keys,keys[1:]):
  if x<=f<=y:q=(f-x)/(y-x);q=q*q*(3-2*q);return u+(w-u)*q
 return 0
def unit(name,build,pose,keep):
 if WHO and name.lower() not in WHO:return
 L.fresh();r=root(name);build(r);nodes=list(bones(r,keep.split()));N={o.name:o for o in nodes}
 rest=[(o.location.copy(),o.rotation_euler.copy(),o.scale.copy()) for o in nodes];s=b.context.scene;s.frame_start=1;s.frame_end=END
 for f in FR:
  for o,(p,a,c) in zip(nodes,rest):o.location=p;o.rotation_euler=a;o.scale=c
  hit=f>30;pose(N,0 if hit else (f-1)*pi/12,ease(f,[(31,0),(37,-.7),(HIT,1),(44,1),(END,0)]) if hit else 0,hit)
  for o in nodes:
   for z in ('location','rotation_euler','scale'):o.keyframe_insert(data_path=z,frame=f)
 animated(r,nodes,name,FR,24,FR.index(HIT))
 b.context.preferences.filepaths.save_version=0;s.frame_set(1);b.ops.wm.save_as_mainfile(filepath=os.path.join(D,name+'-01.blend'))
BASE='Ciało Głowa Stopa.P Stopa.L Dłoń.P Dłoń.L '

def boots(r,x,s=(.11,.17,.09),k='Boot',leg='Char',h=.24):
 for q,n in ((-1,'P'),(1,'L')):
  g=root('Stopa.'+n,(q*x,0,s[2]*.85),r);ball('But',k,g,(0,-.04,0),s,.015,8);rod('Noga',leg,g,(0,.02,.02),(0,.02,h),s[0]*.75,.011,7)
def arm(c,n,at,l=.2,w=.07,s=.085,sleeve='Lath',k='Skin'):
 g=root('Dłoń.'+n,at,c);q=-1 if n=='P' else 1
 rod('Rękaw',sleeve,g,(-q*l*.35,.06,l),(0,0,.02),w*1.15,.013,7,w);ball('Dłoń',k,g,(0,-.02,-.03),s,.013,8);return g
def coat(c,k='Lath',apron='Boot',h=.62,w=.29):
 lat('Kaftan',k,c,(0,0,0),[(.16,w*1.08),(.24,w*1.1),(.42,w),(h,w*.72),(h+.05,w*.45)],12,.018,smooth=False,wob=lambda i,j:1+.05*(i%2)*(j<2));lat('Pas','Gold',c,(0,0,.38),[(-.03,w*1.06),(.04,w*1.04)],12,.01,smooth=False)
 if apron:prism('Fartuch',apron,c,[(-.17,.2),(.17,.2),(.14,h-.06),(-.14,h-.06)],-w*1.2,-w*.7,line=.013)
def step(N,t,hit,k,lift=.09,stride=.14,bob=.05,sway=.09):
 c=N['Ciało'];c.location.z+=bob*abs(sin(t));c.rotation_euler.y+=sway*sin(t)*(not hit)
 for n,ph in (('P',0),('L',pi)):
  if 'Stopa.'+n not in N:continue
  g=N['Stopa.'+n]
  if not hit:g.location.y-=stride*sin(t+ph);g.location.z+=lift*max(0,cos(t+ph));g.rotation_euler.x=-.4*sin(t+ph)
  else:g.location.y-=(.12*k if n=='L' else -.07*k)
 if 'Głowa' in N:N['Głowa'].rotation_euler.y-=.07*sin(t)
def swing(N,t,k,hit,power=1.3,both=False):
 c=N['Ciało'];p=N['Dłoń.P'];l=N['Dłoń.L'];u,q=max(-k,0),max(k,0)
 if hit:
  c.rotation_euler.x+=.26*k;c.rotation_euler.z+=(0 if both else .38*k);c.location.y-=.13*q
  for g in ([p,l] if both else [p]):g.location.y-=.3*q-.05*u;g.location.z+=.4*u+.03*q;g.rotation_euler.x+=power*q-1.1*u
  if not both:l.location.y+=.1*k
 else:p.location.y+=.08*sin(t);l.location.y-=.08*sin(t);p.rotation_euler.x+=.12*sin(t);l.rotation_euler.x-=.12*sin(t)
def wrench(p,h=.62,s=1):
 rod('Klucz','Steel',p,(0,0,-.2),(0,0,h),.045*s,.013,7)
 prism('Szczęki','Steel',p,[(-.1,0),(.1,0),(.2,.13),(.19,.32),(.09,.36),(.07,.18),(-.07,.18),(-.09,.36),(-.19,.32),(-.2,.13)],-.045,.045,(0,0,h-.04),line=.017);lat('Owijka','PetalB',p,(0,0,-.16),[(0,.06*s),(.16,.06*s)],7,.009,smooth=False)

# ── Pomagier: wielki klucz i skrzynka narzędzi ────────────────────────────
def b_pomagier(r):
 c=root('Ciało',(0,0,0),r);coat(c);boots(r,.14);h=head(c,(0,-.02,.84),1,None)
 lat('Wąsy','Autumn',h,(0,-.22,-.1),[(-.05,.02,.02),(0,.17,.06),(.04,.06,.04)],8,.011)
 box('Skrzynka','Wood',c,(0,.32,.48),(.4,.2,.26),line=.016);box('Okucie','Gold',c,(0,.32,.52),(.42,.22,.05),line=.009,bev=.01);rod('Piła','Steel',c,(.1,.32,.6),(.2,.32,.8),.035,.01,5)
 p=arm(c,'P',(-.36,-.14,.44));p.rotation_euler.x=.3;wrench(p);arm(c,'L',(.35,-.12,.44))
unit('Pomagier',b_pomagier,lambda N,t,k,hit:(step(N,t,hit,k),swing(N,t,k,hit)),BASE)

# ── Nitownik: nitownica na parę i butla na plecach ────────────────────────
def b_nitownik(r):
 c=root('Ciało',(0,0,0),r);coat(c,'Verdi','Boot');boots(r,.14)
 h=head(c,(0,-.02,.84),1,'Autumn',hat=None);lat('Hełm','Copper',h,(0,.02,.1),[(-.03,.34,.33),(.02,.35,.34),(.05,.27),(.2,.2),(.25,.05)],12,.016);lat('Pas hełmu','Team',h,(0,.02,.16),[(-.02,.275),(.05,.25)],12,.01,smooth=False);nails(h,[(cos(a)*.24,.02+sin(a)*.24,.24) for a in (-2.2,-1.57,-.94)],.025)
 for x in (-.13,.13):lat('Butla','Copper',c,(x,.33,.26),[(0,.09),(.05,.12),(.38,.12),(.48,.05)],9,.014)
 lat('Taśma','Team',c,(0,.1,.5),[(-.03,.3,.36),(.05,.3,.36)],12,.01,smooth=False)
 p=arm(c,'P',(-.16,-.33,.42),.24,sleeve='Verdi');arm(c,'L',(.2,-.42,.46),.24,sleeve='Verdi')
 rod('Lufa','Steel',p,(.1,.16,.05),(.1,-.5,.07),.08,.014,9,.065);lat('Wylot','Gold',p,(.1,-.5,.07),[(-.04,.1),(.05,.1)],9,.011,(rad(90),0,0),False);ball('Zbiornik','Copper',p,(.1,.08,.16),(.09,.13,.08),.012,8);ball('Komora','Dark',p,(.1,-.56,.07),(.055,.02,.055),0,7);rod('Wąż','Char',p,(.12,.16,.08),(.24,.5,.05),.03,.009,6)
def p_nitownik(N,t,k,hit):
 step(N,t,hit,k);p=N['Dłoń.P'];l=N['Dłoń.L'];c=N['Ciało'];u,q=max(-k,0),max(k,0)
 if hit:
  for g in (p,l):g.location.z+=.1*u+.08*q;g.location.y+=.05*u+.14*q
  c.rotation_euler.x-=.16*q
 else:p.rotation_euler.x+=.06*sin(2*t)
unit('Nitownik',b_nitownik,p_nitownik,BASE)

# ── Kroczący Kocioł: miedziany brzuch, komin i pilot w klapie ─────────────
def b_kociol(r):
 c=root('Ciało',(0,0,0),r)
 for q,n in ((-1,'P'),(1,'L')):
  g=root('Stopa.'+n,(q*.3,0,.11),r);box('Stopa','Steel',g,(0,-.05,0),(.3,.44,.17),line=.018,bev=.05);rod('Tłok','Steel',g,(0,.02,.05),(-q*.05,.02,.48),.085,.014,8);lat('Sprężyna','Gold',g,(0,.02,.14),[(0,.13),(.09,.13)],9,.011,smooth=False)
 lat('Kocioł','Copper',c,(0,0,0),[(.38,.2),(.48,.44,.42),(.78,.58,.54),(1.06,.52,.48),(1.24,.3),(1.28,.2)],14,.023)
 for z,x in ((.6,.545),(1.02,.57)):lat('Obręcz','Gold',c,(0,0,z),[(-.04,x,x*.94),(.04,x,x*.94)],14,.012,smooth=False)
 nails(c,[(sin(a)*.57,-cos(a)*.535,.82) for a in (-1.25,-.85,.85,1.25)],.04)
 prism('Drzwiczki','Char',c,arch(.42,.16,6),-.62,-.5,(0,0,.62),line=.015);prism('Ogień','Flame',c,arch(.3,.13,6),-.645,-.6,(0,0,.65),line=0)
 for x in (-.08,.0,.08):rod('Krata','Char',c,(x,-.67,.64),(x,-.67,.92),.016,0,5)
 lat('Szarfa','Team',c,(0,0,.5),[(-.14,.52,.49),(-.04,.51,.48),(.05,.49,.46)],14,.016,smooth=False,wob=lambda i,j:1+.07*(i%2)*(j<1))
 chimney(c,(.3,.28,1.05),.48,.1);lat('Klapa','Steel',c,(-.06,-.02,1.26),[(0,.26),(.07,.27)],11,.014,smooth=False)
 h=head(c,(-.06,-.03,1.46),.78,None);cog(c,(-.42,-.3,1.12),.13,'Steel',.03,8,(0,0,-.6))
 for n,s in (('P',-1),('L',1)):
  g=root('Dłoń.'+n,(s*.7,-.22,.66),c);rod('Tłok','Steel',g,(-s*.12,.2,.34),(0,0,.05),.085,.014,8);ball('Bark','Gold',g,(-s*.13,.21,.35),.14,.013,8);box('Młot','Steel',g,(0,-.04,-.06),(.25,.27,.3),line=.018,bev=.05);nails(g,[(-.07,-.18,-.02),(.07,-.18,-.02),(-.07,-.18,-.12),(.07,-.18,-.12)],.025)
unit('Kociol',b_kociol,lambda N,t,k,hit:(step(N,t,hit,k,.12,.16,.05,.11),swing(N,t,k,hit,.8)),BASE)

# ── Kaznodzieja Planów: rozwinięty rysunek i cyrkiel ──────────────────────
def b_kaznodzieja(r):
 c=root('Ciało',(0,0,0),r);lat('Szata','Paper',c,(0,0,0),[(.03,.35),(.1,.34),(.4,.25),(.66,.21),(.74,.12)],12,.019,smooth=False,wob=lambda i,j:1+.06*(i%2)*(j<2));lat('Rąbek','Team',c,(0,0,.04),[(0,.365),(.09,.35)],12,.01,smooth=False,wob=lambda i,j:1+.06*(i%2))
 prism('Stuła','Team',c,[(-.07,.05),(.07,.05),(.07,.66),(-.07,.66)],-.35,-.22,line=.012);cog(c,(0,-.34,.5),.085,'Gold',.02,8,line=.008)
 h=head(c,(0,-.02,.94),.95,'White',False,hat=None);lat('Nakrycie','Team',h,(0,.02,.12),[(-.02,.25),(.06,.25),(.34,.2),(.36,.1)],4,.017,(0,0,pi/4),False)
 # Na głowie wielki cyrkiel kreślarski
 for s in (-1,1):rod('Cyrkiel','Gold',h,(0,.02,.88),(s*.22,.02,.36),.035,.011,6,.016)
 ball('Główka','Gold',h,(0,.02,.9),.065,.012,8)
 p=arm(c,'P',(-.31,-.24,.52),.2,sleeve='Paper');rod('Wałek','Wood',p,(0,-.04,-.24),(0,-.04,.3),.04,.011,7)
 g=root('Plan',(.02,-.05,.03),p);prism('Plan','Paper',g,[(0,-.22),(.62,-.2),(.62,.26),(0,.24)],-.015,.015,line=.013);cog(g,(.31,-.025,.03),.13,'Verdi',.006,9,line=0,hole='Paper')
 for z in (-.14,.2):box('Kreska','Verdi',g,(.31,-.02,z),(.44,.01,.025),line=0,bev=0)
 arm(c,'L',(.33,-.26,.52),.2,sleeve='Paper')
def p_kaznodzieja(N,t,k,hit):
 step(N,t,hit,k,bob=.03);p=N['Dłoń.P'];l=N['Dłoń.L'];u,q=max(-k,0),max(k,0)
 if hit:
  for g in (p,l):g.location.z+=.24*u+.3*q;g.location.y-=.12*q
  N['Ciało'].rotation_euler.x+=.14*k;N['Głowa'].rotation_euler.x-=.25*q
 else:p.location.z+=.03*sin(2*t);l.location.z+=.03*sin(2*t);N['Głowa'].rotation_euler.z+=.12*sin(t)
unit('Kaznodzieja',b_kaznodzieja,p_kaznodzieja,BASE)

# ── Blaszany Anioł: domowe skrzydła, aureola na druciku i bomba ───────────
def tinwing(c,s):
 g=root('Skrzydło.'+('P' if s<0 else 'L'),(s*.16,.22,.6),c);beam(g,(0,0,0),(s*.92,0,.3),.04,'Wood',.012)
 for i in range(5):
  x=.2+.19*i;h=.52-.05*i;prism('Pióro','Team' if i%2==0 else 'Steel',g,[(s*(x-.1),.05+.3*x),(s*(x+.1),.08+.3*x),(s*(x+.16),.02+.3*x-h),(s*(x+.05),-.06+.3*x-h),(s*(x-.06),.03+.3*x-h)][::s],-.02+.008*i,.02+.008*i,line=.013)
  nails(g,[(s*x,-.05,.3*x)],.03)
 g.rotation_euler.x=-.85;return g
def b_aniol(r):
 c=root('Ciało',(0,0,.22),r);coat(c,'Lath',None,.6,.27);lat('Śmigło','Gold',c,(0,.3,.42),[(-.06,.09),(.06,.07)],8,.012,(rad(90),0,0),False)
 for s in (-1,1):tinwing(c,s);rod('Noga','Char',c,(s*.12,.05,.18),(s*.14,.2,-.06),.07,.012,7);ball('But','Boot',c,(s*.14,.21,-.1),(.09,.14,.08),.013,8)
 for a,d in (((-.2,-.2,.62),(.2,-.24,.34)),((.2,-.2,.62),(-.2,-.24,.34))):rod('Uprząż','Boot',c,a,d,.03,.008,5)
 h=head(c,(0,-.06,.84),1,None);wire=root('Drucik',(-.05,.18,.1),h);rod('Drucik','Steel',wire,(0,.04,0),(0,.0,.5),.016,.007,5)
 for i in range(12):a=2*pi*i/12;q=2*pi*(i+1)/12;rod('Aureola','Gold',wire,(cos(a)*.24,-.12+sin(a)*.2,.52),(cos(q)*.24,-.12+sin(q)*.2,.52),.032,.009,6)
 for n,s in (('P',-1),('L',1)):
  g=arm(c,n,(s*.17,-.3,.24),.22)
  if n=='P':ball('Bomba','Char',g,(.17,-.04,-.14),.19,.018,11);rod('Lont','Thatch',g,(.17,-.04,.04),(.22,-.06,.14),.022,.008,5);fire(g,(.22,-.06,.14),.07,.007);lat('Pas bomby','Team',g,(.17,-.04,-.14),[(-.03,.193),(.03,.193)],11,.008,smooth=False)
def p_aniol(N,t,k,hit):
 c=N['Ciało'];u=2*t if not hit else k*2;c.rotation_euler.x+=.24+.2*max(k,0);c.location.z+=.07*sin(u-.8)*(not hit)+.18*max(-k,0)-.12*max(k,0);c.rotation_euler.y+=.08*sin(t)*(not hit)
 for n,s in (('P',-1),('L',1)):
  N['Skrzydło.'+n].rotation_euler.y-=s*(.42*sin(u) if not hit else .6*max(-k,0)-.4*max(k,0));g=N['Dłoń.'+n];g.location.z+=.22*max(-k,0)-.16*max(k,0);g.location.y-=.12*max(k,0)
unit('Aniol',b_aniol,p_aniol,BASE+'Skrzydło.P Skrzydło.L')

# ── Fanatyk: łańcuch zamiast rozumu ───────────────────────────────────────
def b_fanatyk(r):
 c=root('Ciało',(0,0,0),r);lat('Wór','Thatch',c,(0,0,0),[(.14,.3),(.24,.31),(.44,.28),(.64,.22),(.7,.12)],10,.018,smooth=False,wob=lambda i,j:1+.09*(i%2)*(j<2));boots(r,.14,(.1,.15,.08),'Skin','Skin')
 lat('Pas','Team',c,(0,0,.4),[(-.07,.315),(.03,.3)],10,.012,smooth=False)
 for i in range(8):a=2*pi*i/8;ball('Ogniwo','Steel',c,(cos(a)*.31,sin(a)*.3,.56-.05*cos(a)),(.06,.06,.04) if i%2 else (.045,.045,.065),.009,6)
 h=root('Głowa',(0,-.02,.84),c);ball('Kaptur','Team',h,(0,.03,.03),(.28,.27,.29),.018,11);lat('Szpic','Team',h,(0,.06,.24),[(0,.17),(.2,.08),(.42,.01)],8,.015);ball('Cień','Dark',h,(0,-.14,-.01),(.2,.13,.19),0,9)
 for q in (-1,1):ball('Oko','Flame',h,(q*.08,-.27,.03),(.05,.025,.035),0,7,(0,q*.35,0))
 cog(h,(0,-.24,.19),.075,'Gold',.02,8,line=.008)
 # Na plecach drewniany bożek
 rod('Tyczka','Wood',c,(0,.3,.3),(0,.34,1.3),.035,.011,6);ball('Bożek','Gold',c,(0,.33,1.42),(.12,.1,.16),.013,9)
 for i in range(5):a=rad(20+35*i);rod('Promień','Wood',c,(cos(a)*.1,.36,1.42+sin(a)*.12),(cos(a)*.24,.36,1.42+sin(a)*.26),.02,.008,5)
 p=arm(c,'P',(-.36,-.16,.46),sleeve='Skin');chain(p,(0,0,.0),(-.02,-.1,.5),5);ball('Kula','Char',p,(-.02,-.12,.62),.15,.016,10)
 for a in range(6):q=a*pi/3;lat('Kolec','Steel',p,(-.02+cos(q)*.13,-.12,.62+sin(q)*.13),[(0,.04),(.12,.005)],5,.008,(0,pi/2-q,0))
 arm(c,'L',(.35,-.14,.46),sleeve='Skin')
unit('Fanatyk',b_fanatyk,lambda N,t,k,hit:(step(N,t,hit,k,.12,.17,.07,.12),swing(N,t,k,hit,1.5)),BASE)

# ── Matka Nit: fotel na czterech nogach ───────────────────────────────────
def b_matka(r):
 c=root('Ciało',(0,0,0),r)
 for i,(sx,sy) in enumerate(((-1,-1),(1,-1),(-1,1),(1,1))):
  g=root('Noga.%d'%i,(sx*.52,sy*.4,.1),r);k=V((sx*.1,sy*.06,.56));limb(g,(0,0,0),k,.055);limb(g,k,(-sx*.24,-sy*.2,.42),.06);ball('Stopa','Gold',g,(0,0,-.03),(.1,.12,.07),.013,8)
 box('Siedzisko','Wood',c,(0,.0,.56),(.84,.72,.16),line=.02,bev=.04);box('Poduszka','Team',c,(0,-.05,.69),(.68,.6,.14),line=.017,bev=.06)
 prism('Oparcie','Team',c,[(-.42,0),(.42,0),(.46,.62),(.24,.92),(-.24,.92),(-.46,.62)],.24,.42,(0,0,.62),line=.022);prism('Rama','Gold',c,[(-.48,0),(.48,0),(.52,.64),(.27,1.0),(-.27,1.0),(-.52,.64)],.36,.46,(0,0,.6),line=.018);nails(c,[(x,.23,z) for x in (-.2,0,.2) for z in (1.0,1.3)],.03)
 for s in (-1,1):box('Podłokietnik','Wood',c,(s*.43,-.03,.88),(.13,.62,.1),line=.015,bev=.035);cog(c,(s*.5,-.02,.62),.17,'Gold',.035,9,(0,0,pi/2));bell(c,(s*.34,.4,1.62),.15)
 lat('Suknia','Verdi',c,(0,-.06,.68),[(0,.3,.34),(.12,.31,.32),(.4,.22,.2),(.52,.12)],12,.018);lat('Szal','Paper',c,(0,-.05,1.0),[(-.1,.32,.3),(-.02,.31,.29),(.16,.14)],11,.014,smooth=False,wob=lambda i,j:1+.1*(i%2)*(j<1))
 h=root('Głowa',(0,-.1,1.34),c);ball('Głowa','Skin',h,(0,0,0),(.24,.23,.23),.018,11);ball('Nos','PetalB',h,(0,-.25,-.04),(.07,.09,.065),.011,8);ball('Włosy','White',h,(0,.07,.08),(.27,.25,.23),.017,11);ball('Kok','White',h,(0,.12,.34),(.15,.15,.13),.015,9);rod('Śrubokręt','PetalB',h,(-.2,.12,.42),(.16,.12,.3),.026,.009,6)
 for q in (-1,1):lat('Okular','Gold',h,(q*.095,-.225,.03),[(-.02,.085),(.02,.085)],9,.009,(rad(90),0,0),False);ball('Szkło','Light',h,(q*.095,-.245,.03),(.06,.015,.06),0,8);ball('Oko','Dark',h,(q*.09,-.26,.025),(.02,.01,.028),0,6);rod('Ucho','Skin',h,(q*.2,.02,0),(q*.36,.05,.06),.055,.011,6,.012)
 p=arm(c,'P',(-.3,-.4,.96),.18,sleeve='Verdi');arm(c,'L',(.24,-.36,.95),.18,sleeve='Verdi')
 rod('Nitownica','Copper',p,(.08,.18,.05),(.08,-.52,.08),.095,.015,9,.075);lat('Wylot','Gold',p,(.08,-.54,.08),[(-.05,.12),(.05,.12)],9,.012,(rad(90),0,0),False);ball('Otwór','Dark',p,(.08,-.61,.08),(.07,.02,.07),0,7);ball('Zbiornik','Verdi',p,(.08,.05,.2),(.09,.12,.09),.012,8)
def p_matka(N,t,k,hit):
 c=N['Ciało'];u,q=max(-k,0),max(k,0);c.location.z+=.035*abs(sin(2*t));c.rotation_euler.y+=.04*sin(t)*(not hit);N['Głowa'].rotation_euler.z+=.1*sin(t)
 for i in range(4):
  ph=0 if i in (0,3) else pi;g=N['Noga.%d'%i]
  if not hit:g.location.y-=.13*sin(t+ph);g.location.z+=.12*max(0,cos(t+ph))
 if hit:
  c.rotation_euler.x-=.12*q
  for n in 'PL':g=N['Dłoń.'+n];g.location.y+=.16*q+.04*u;g.location.z+=.06*u
unit('Matka-Nit',b_matka,p_matka,BASE+'Noga.0 Noga.1 Noga.2 Noga.3')

# ── Prototyp: rama i cztery rodzaje części ────────────────────────────────
# Wspólny szkielet: Ciało kołysze się tak samo we wszystkich modelach. Z nogami gra podnosi resztę o LIFT.
def p_bog(N,t,k,hit):
 u,q=max(-k,0),max(k,0)
 if 'Ciało' in N:
  c=N['Ciało'];c.location.z+=.05*abs(sin(t));c.rotation_euler.y+=.07*sin(t)*(not hit);c.rotation_euler.x+=.2*k;c.rotation_euler.z+=.22*k;c.location.y-=.12*q
 if 'Głowa' in N:N['Głowa'].rotation_euler.z+=.22*sin(t)-.25*k
 for n,ph,s in (('P',0,-1),('L',pi,1)):
  if 'Dłoń.'+n in N:
   g=N['Dłoń.'+n]
   if not hit:g.rotation_euler.x+=.28*sin(t+ph)
   elif n=='P':g.rotation_euler.x+=1.5*u-1.05*q;g.rotation_euler.z-=.2*k
   else:g.rotation_euler.x+=.3*k
  if 'Stopa.'+n in N:
   g=N['Stopa.'+n]
   if not hit:g.location.y-=.24*sin(t+ph);g.location.z+=.17*max(0,cos(t+ph));g.rotation_euler.x=-.25*sin(t+ph)
   else:g.location.y-=(.12*k if n=='L' else -.08*k)
 for i in range(4):
  if 'Kółko.%d'%i in N:N['Kółko.%d'%i].rotation_euler.x+=t if not hit else 0
def b_rama(r):
 c=root('Ciało',(0,0,.62),r);torso(c,1,False)
 # Kikuty czekające na części
 for s in (-1,1):rod('Kikut','Wood',c,(s*.86,.02,1.12),(s*.98,-.02,.94),.09,.014,7);chain(c,(s*.72,-.12,1.05),(s*.5,-.46,.7),4,.05)
 rod('Szyja','Wood',c,(0,.02,1.25),(0,.02,1.46),.12,.015,8);bell(c,(-.8,-.0,1.02),.2);bell(c,(.8,-.0,1.02),.2)
unit('Prototyp',b_rama,p_bog,'Ciało')
def b_woz(r):
 box('Podwozie','Wood',r,(0,0,.44),(1.02,1.0,.16),line=.02,bev=.04)
 for i,(x,y) in enumerate(((-1,-1),(1,-1),(-1,1),(1,1))):
  g=root('Kółko.%d'%i,(x*.58,y*.34,.27),r);lat('Koło','Lath',g,(0,0,0),[(-.06,.27),(.06,.27)],12,.017,(0,rad(90),0),False);lat('Obręcz','Gold',g,(0,0,0),[(-.075,.13),(.075,.13)],8,.01,(0,rad(90),0),False);box('Szprycha','Wood',g,(x*.065,0,0),(.03,.44,.06),line=.007,bev=.01)
 rod('Dyszel','Wood',r,(0,-.5,.4),(0,-.85,.3),.05,.013,7)
unit('Prototyp-Woz',b_woz,p_bog,'Kółko.0 Kółko.1 Kółko.2 Kółko.3')
def b_nogi(r):
 box('Miednica','Wood',r,(0,.02,1.16),(.86,.5,.2),line=.018,bev=.05);lat('Fartuch','Team',r,(0,0,1.12),[(-.3,.5,.4),(-.12,.47,.37),(.04,.42,.33)],12,.016,smooth=False,wob=lambda i,j:1+.09*(i%2)*(j<1))
 for q,n in ((-1,'P'),(1,'L')):
  g=root('Stopa.'+n,(q*.36,0,.14),r);box('Stopa','Lath',g,(0,-.1,0),(.38,.66,.24),line=.021,bev=.07)
  for i in range(4):box('Palec','Wood',g,(-.13+.087*i,-.45,-.03),(.075,.14,.15),line=.01,bev=.03)
  limb(g,(0,.04,.1),(q*.03,-.06,.52),.13);limb(g,(q*.03,-.06,.52),(-q*.04,.06,.98),.14);lat('Nakolannik','Gold',g,(q*.03,-.14,.52),[(-.12,.16,.12),(.12,.16,.12)],8,.014,smooth=False);bell(g,(q*.24,.02,.32),.17);lat('Bransoleta','Gold',g,(0,.03,.17),[(-.04,.185),(.05,.185)],9,.011,smooth=False)
unit('Prototyp-Nogi',b_nogi,p_bog,'Stopa.P Stopa.L')
def b_rece(r):
 c=root('Ciało',(0,0,.62),r)
 for q,n in ((-1,'P'),(1,'L')):
  g=root('Dłoń.'+n,(q*.86,.02,1.14),c);ball('Bark','Team',g,(0,0,.06),(.27,.26,.2),.02,11);e=(q*.24,.02,-.46);limb(g,(0,0,0),e,.12);limb(g,e,(q*.18,-.34,-.76),.13);fist(g,(q*.18,-.42,-.86),1.25);bell(g,(q*.3,-.1,-.62),.18)
unit('Prototyp-Rece',b_rece,p_bog,'Ciało Dłoń.P Dłoń.L')
def b_piec(r):
 c=root('Ciało',(0,0,.62),r);furn(c,(0,-.02,.05));chimney(c,(-.34,.4,.8),.85,.11,True);chimney(c,(.34,.4,.8),.6,.09,False);ball('Sadza','Char',c,(0,-.5,.98),(.3,.1,.1),0,9)
unit('Prototyp-Piec',b_piec,p_bog,'Ciało')
def b_glowa(r):
 c=root('Ciało',(0,0,.62),r);mask(c,1.05,(0,-.02,1.76))
unit('Prototyp-Glowa',b_glowa,p_bog,'Ciało Głowa')
