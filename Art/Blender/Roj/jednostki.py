# Potwory Roju:  blender -b -P Art/Blender/Roj/jednostki.py -- [początki nazw]
# Mięso, chityna i bursztynowe worki. Barwa drużyny leży na płytach pancerza, żeby było widać z góry, czyj to rój.
import sys,os
sys.path.insert(0,os.path.join(os.path.dirname(os.path.abspath(__file__)),'..'))
from wspolne import *
home(__file__)
def leg(r,n,x,y,s=1,k='Chitin',foot='Fang',out=.2,high=.34):
 # Noga owada: udo w górę, goleń w dół, na końcu szpon.
 q=-1 if x<0 else 1;g=root(n,(x+q*out*s,y,.03),r)
 rod('Udo',k,g,(-q*out*s,.0,.24*s),(-q*.02*s,.0,high*s),.045*s,.012,7,.055*s);rod('Goleń',k,g,(-q*.02*s,.0,high*s),(q*.03*s,-.04*s,.04*s),.05*s,.012,7,.028*s);ball('Kolano',k,g,(-q*.02*s,0,high*s),.062*s,.012,7);spike(g,(q*.03*s,-.03*s,.06*s),.13*s,.032*s,(rad(115),0,0),foot,.009,5);return g
def plates(c,pts,k='Team',line=.016):
 # Zachodzące na siebie łuski grzbietu: (y, z, szerokość)
 for i,(y,z,w) in enumerate(pts):lat('Płyta',k,c,(0,y,z),[(0,w,w*.62),(w*.3,w*.8,w*.5),(w*.5,w*.3,w*.2)],9,line,(rad(-24),0,0),smooth=False)
def sac(o,p,s,line=.013):ball('Worek','Amber',o,p,s,line,9)
def jaws(h,y,z,l,w,k='Fang',gap=.09):
 for q in (-1,1):path(h,[(q*gap,y,z),(q*(gap+l*.4),y-l*.55,z-.01),(q*gap*.4,y-l,z-.02)],k,w,.006,.011,6)
def bugeyes(h,x,y,z,s):
 for q in (-1,1):
  ball('Oko','Amber',h,(q*x,y,z),(s,s*.7,s),.007,7);ball('Oko','Amber',h,(q*(x+s*1.1),y+s*.8,z+s*.8),s*.6,.006,6)
def bite(N,t,k,hit):
 u,q=max(-k,0),max(k,0);h=N['Głowa']
 if hit:h.rotation_euler.x+=.5*q-.6*u;h.location.y-=.16*q
 else:h.rotation_euler.x+=.1*sin(2*t)

# ── Szczekacz: mały, biegnie na czterech łapach, cały jest paszczą ────────
def b_szczekacz(r):
 c=root('Ciało',(0,0,0),r);ball('Odwłok','Meat',c,(0,.24,.36),(.17,.24,.17),.018,10);ball('Pierś','Chitin',c,(0,-.06,.4),(.2,.21,.18),.018,10);plates(c,[(.36,.42,.15),(.18,.47,.2),(-.02,.5,.22)]);spike(c,(0,.42,.4),.36,.06,(rad(-75),0,0),'Chitin')
 h=root('Głowa',(0,-.26,.42),c);ball('Łeb','Chitin',h,(0,-.02,.05),(.19,.2,.13),.018,10);ball('Paszcza','Meat',h,(0,-.1,-.06),(.14,.15,.07),.012,8);bugeyes(h,.1,-.17,.09,.045);jaws(h,-.16,-.02,.24,.042)
 for x in (-.07,0,.07):spike(h,(x,-.2,-.02),.09,.02,(rad(170),0,0),'Fang',.007,4)
 for q in (-1,1):spike(h,(q*.1,.08,.14),.24,.045,(rad(-50),q*.3,0),'Team')
 for i,(y,o) in enumerate(((-.12,.16),(.24,.15))):
  for q,n in ((-1,'P'),(1,'L')):leg(r,'Noga%d.%s'%(i,n),q*.14,y,.95,out=o)
LEGS4=['Noga0.P','Noga0.L','Noga1.P','Noga1.L'];LEGS6=LEGS4+['Noga2.P','Noga2.L']
unit('Szczekacz',b_szczekacz,both(lambda N,t,k,hit:crawl(N,t,k,hit,LEGS4,.13,.2),bite))

# ── Plujka: niski robal z workiem kwasu zamiast grzbietu ──────────────────
def b_plujka(r):
 c=root('Ciało',(0,0,0),r);lat('Odwłok','ChitinB',c,(0,.2,.3),[(-.1,.16),(0,.27),(.14,.25),(.22,.15)],10,.018);sac(c,(0,.24,.56),(.23,.25,.2))
 for i in range(5):a=i*2*pi/5+.3;path(c,[(cos(a)*.24,.24+sin(a)*.26,.44),(cos(a)*.22,.24+sin(a)*.24,.62),(cos(a)*.08,.24+sin(a)*.08,.76)],'Chitin',.035,.018,.01,6)
 ball('Pierś','Chitin',c,(0,-.1,.4),(.19,.2,.17),.018,10);plates(c,[(-.06,.5,.2)])
 h=root('Głowa',(0,-.28,.5),c);ball('Łeb','Chitin',h,(0,0,.02),(.15,.17,.13),.017,9);bugeyes(h,.08,-.12,.07,.042);lat('Ryj','Meat',h,(0,-.1,-.02),[(0,.1),(.16,.075),(.24,.1),(.25,.06)],9,.013,(rad(100),0,0));ball('Kropla','Amber',h,(0,-.35,-.05),(.055,.04,.055),0,7)
 for q in (-1,1):spike(h,(q*.12,.02,.1),.22,.035,(rad(-30),q*.7,0),'Team')
 for i,y in enumerate((-.16,.12,.36)):
  for q,n in ((-1,'P'),(1,'L')):leg(r,'Noga%d.%s'%(i,n),q*.17,y,.85)
def spit(N,t,k,hit):
 u,q=max(-k,0),max(k,0);h=N['Głowa']
 if hit:h.rotation_euler.x+=-.7*u+.25*q;h.location.y+=.08*u-.18*q;N['Ciało'].location.z+=.03*u
unit('Plujka',b_plujka,both(lambda N,t,k,hit:crawl(N,t,k*.4,hit,LEGS6,.08,.13),spit))

# ── Taranik: opancerzony, z kostnym czołem jak brama ──────────────────────
def b_taranik(r):
 c=root('Ciało',(0,0,0),r);ball('Tułów','Meat',c,(0,.12,.62),(.42,.5,.36),.022,12);ball('Brzuch','ChitinB',c,(0,.1,.44),(.36,.42,.22),.018,10);plates(c,[(.5,.68,.3),(.28,.82,.42),(.0,.88,.48)],line=.02)
 for i,(x,y) in enumerate(((-.3,.3),(.3,.3),(-.36,.0),(.36,.0))):spike(c,(x,y,.92),.26,.07,(rad(-25),(-1 if x<0 else 1)*.6,0),'Fang')
 for q in (-1,1):sac(c,(q*.38,.3,.62),.12)
 h=root('Głowa',(0,-.46,.6),c);ball('Kark','Chitin',h,(0,.12,.04),(.3,.24,.27),.02,10);prism('Czoło','Fang',h,[(-.42,.26),(-.2,.36),(.2,.36),(.42,.26),(.34,-.12),(.14,-.3),(-.14,-.3),(-.34,-.12)][::-1],-.24,-.08,line=.022);prism('Płyta czoła','Team',h,[(-.24,.2),(.24,.2),(.14,-.14),(0,-.22),(-.14,-.14)][::-1],-.28,-.22,line=.012)
 for q in (-1,1):path(h,[(q*.36,-.1,.18),(q*.56,-.24,.3),(q*.54,-.5,.4)],'Fang',.09,.01,.015);ball('Oko','Amber',h,(q*.2,-.25,-.1),(.05,.04,.045),0,7)
 jaws(h,-.2,-.24,.22,.05)
 for i,y in enumerate((-.22,.36)):
  for q,n in ((-1,'P'),(1,'L')):
   g=root('Noga%d.%s'%(i,n),(q*.34,y,.08),r);rod('Słup','Chitin',g,(0,0,.0),(-q*.04,.02,.5),.12,.017,8,.15);ball('Stopa','ChitinB',g,(0,-.04,0),(.15,.18,.09),.015,8)
   for x in (-.08,0,.08):spike(g,(x,-.17,-.02),.1,.03,(rad(100),0,0),'Fang',.008,5)
def ram(N,t,k,hit):
 u,q=max(-k,0),max(k,0);h=N['Głowa']
 if hit:h.rotation_euler.x+=.35*u-.45*q;h.location.y+=.1*u-.2*q;N['Ciało'].location.y-=.12*q
unit('Taranik',b_taranik,both(lambda N,t,k,hit:crawl(N,t,k,hit,LEGS4,.09,.15),ram))

# ── Kwaśnica: pęcherz kwasu, który idzie na mackach ───────────────────────
def b_kwasnica(r):
 c=root('Ciało',(0,0,0),r);lat('Kielich','Meat',c,(0,0,.3),[(0,.2),(.14,.3),(.34,.34),(.46,.27)],12,.02);sac(c,(0,.04,.92),(.34,.32,.3),.018)
 for i in range(6):a=i*pi/3+.5;path(c,[(cos(a)*.32,.03+sin(a)*.3,.66),(cos(a)*.38,.03+sin(a)*.36,.92),(cos(a)*.2,.03+sin(a)*.19,1.2),(cos(a)*.24,.03+sin(a)*.24,1.34)],'Team' if i%2 else 'Chitin',.055,.012,.012,6)
 for x,z,s in ((-.12,.9,.05),(.1,1.02,.035),(.04,.82,.04)):ball('Bąbel','Light',c,(x,-.27,z),(s,s*.4,s),0,7)
 h=root('Głowa',(0,-.3,.6),c);ball('Łeb','Chitin',h,(0,.02,0),(.16,.15,.13),.016,9);bugeyes(h,.08,-.1,.05,.045);jaws(h,-.1,-.05,.18,.035)
 for i,(x,y) in enumerate(((-.2,-.2),(.2,-.2),(-.24,.14),(.24,.14))):
  g=root(LEGS4[i],(x*1.25,y*1.2,.04),r);path(g,[(-x*.7,-y*.6,.36),(x*.1,y*.1,.2),(0,-.02,.03),(x*.2,-.12,.02)],'Meat',.085,.02,.014,7)
 for q,n in ((-1,'P'),(1,'L')):
  g=root('Dłoń.'+n,(q*.4,-.22,.6),c);path(g,[(-q*.14,.18,-.02),(q*.06,.06,-.08),(q*.02,-.12,.04),(-q*.06,-.2,.14)],'Meat',.06,.022,.012,7);ball('Gruczoł','Amber',g,(-q*.06,-.22,.17),.07,.011,7)
unit('Kwasnica',b_kwasnica,both(lambda N,t,k,hit:crawl(N,t,k*.3,hit,LEGS4,.06,.11),cast))

# ── Szarańczak: lotnik na czterech błoniastych skrzydłach ─────────────────
def membrane(g,q,l,w,y=0,z=0,sweep=.2,k='Team'):
 P=[(0,.08),(q*l*.45,.2*w+.05),(q*l,.0),(q*l*.8,-.32*w),(q*l*.55,-.24*w),(q*l*.35,-.5*w),(q*l*.12,-.3*w),(0,-.12)]
 o=root('Błona-pusta',(0,y,z),g);o.rotation_euler=(rad(-78),0,q*sweep);prism('Błona',k,o,P if q<0 else P[::-1],-.014,.014,line=.013)
 for e in ((q*l,.0),(q*l*.8,-.32*w),(q*l*.35,-.5*w)):rod('Żyłka','Chitin',o,(0,0,0),(e[0],-.02,e[1]),.028,.009,5,.01)
def b_szaranczak(r):
 c=root('Ciało',(0,0,.32),r);ball('Pierś','Chitin',c,(0,0,.32),(.22,.27,.2),.019,10);path(c,[(0,.18,.32),(0,.44,.26),(0,.66,.12),(0,.74,-.06)],'Meat',.17,.05,.016,9);spike(c,(0,.74,-.04),.24,.05,(rad(165),0,0),'Fang');sac(c,(0,.42,.4),(.12,.17,.1));plates(c,[(.1,.42,.22),(-.1,.44,.2)])
 h=root('Głowa',(0,-.3,.36),c);ball('Łeb','Chitin',h,(0,0,0),(.16,.17,.13),.017,9);bugeyes(h,.09,-.1,.05,.055);jaws(h,-.12,-.05,.22,.038)
 for q in (-1,1):path(h,[(q*.07,.02,.1),(q*.16,.1,.3),(q*.3,.06,.42)],'Fang',.026,.006,.009,5)
 def w(g,q):membrane(g,q,.95,1.0,0,.06,.12);membrane(g,q,.72,.8,.22,.0,-.35,'ChitinB')
 wings(c,w,.14,.42)
 for q,n in ((-1,'P'),(1,'L')):
  g=root('Dłoń.'+n,(q*.2,-.2,.08),c);path(g,[(-q*.05,.08,.12),(q*.06,-.02,.0),(0,-.18,-.12)],'Chitin',.05,.02,.011,6);spike(g,(0,-.18,-.1),.22,.035,(rad(150),0,0),'Fang')
def p_szarancz(N,t,k,hit):
 fly(N,t,k,hit,.75,3);u,q=max(-k,0),max(k,0)
 for n in 'PL':N['Dłoń.'+n].rotation_euler.x+=.9*q-.8*u+.1*sin(2*t);N['Dłoń.'+n].location.y-=.14*q
unit('Szaranczak',b_szaranczak,p_szarancz)

# ── Matka Roju: bohaterka, wyprostowana królowa z workiem jaj ─────────────
def b_matka(r):
 c=root('Ciało',(0,0,0),r);path(c,[(0,.12,.62),(0,.42,.6),(0,.72,.5)],'Meat',.26,.34,.02,12);ball('Odwłok','Meat',c,(0,.78,.5),(.38,.42,.34),.022,12)
 for i,(x,y,z,s) in enumerate(((-.2,.66,.72,.13),(.2,.7,.74,.12),(0,.95,.74,.14),(-.28,.95,.56,.12),(.28,.98,.56,.12))):sac(c,(x,y,z),s)
 for y in (.5,.82):lat('Obręcz','Chitin',c,(0,y,.52),[(-.05,.36),(.05,.36)],12,.014,(rad(90),0,0),False)
 lat('Pierś','Chitin',c,(0,0,0),[(.5,.18),(.72,.26),(1.0,.27),(1.16,.14)],11,.02);prism('Napierśnik','Team',c,[(-.2,.2),(0,.28),(.2,.2),(.13,-.12),(0,-.24),(-.13,-.12)][::-1],-.3,-.2,(0,0,.92),line=.015)
 for q in (-1,1):
  for i in range(3):path(c,[(q*.16,.14,.98-.12*i),(q*(.44+.08*i),.24,1.32-.2*i),(q*(.66+.06*i),.16,1.6-.32*i)],'Team' if i==0 else 'Chitin',.07-.01*i,.008,.013,6)
 h=root('Głowa',(0,-.1,1.32),c);ball('Łeb','Chitin',h,(0,0,.0),(.18,.19,.2),.018,10);ball('Twarz','Meat',h,(0,-.1,-.03),(.13,.1,.15),.012,9);bugeyes(h,.07,-.18,.03,.045);jaws(h,-.14,-.12,.15,.03)
 path(h,[(0,.08,.12),(0,.34,.36),(0,.62,.42),(0,.82,.34)],'Team',.17,.03,.017,9)
 for q in (-1,1):path(h,[(q*.13,.02,.12),(q*.34,.12,.38),(q*.46,.02,.66)],'Fang',.06,.008,.012,6)
 for q,n in ((-1,'P'),(1,'L')):
  g=root('Dłoń.'+n,(q*.46,-.26,.86),c);path(g,[(-q*.24,.26,.2),(q*.02,.1,.16),(0,-.02,.0)],'Chitin',.075,.05,.013,7)
  prism('Kosa','Fang',g,[(-.03,.06),(.05,.05),(.07,-.3),(.0,-.66),(-.05,-.3)],-.03,.03,(0,-.03,0),(rad(-28),0,0),.015)
 for i,(x,y,s) in enumerate(((.2,-.1,1.25),(.22,.24,1.25),(.24,.56,1.2))):
  for q,n in ((-1,'P'),(1,'L')):leg(r,'Noga%d.%s'%(i,n),q*x,y,s,out=.24,high=.5)
unit('Matka-Roju',b_matka,both(lambda N,t,k,hit:crawl(N,t,k*.5,hit,LEGS6,.1,.15),hits(-.3,True)))

# ── Skoczek: następca Szczekacza, wielkie tylne nogi ──────────────────────
def b_skoczek(r):
 c=root('Ciało',(0,0,.06),r);ball('Tułów','Chitin',c,(0,.04,.46),(.2,.32,.19),.019,10);path(c,[(0,.3,.46),(0,.56,.56),(0,.78,.5)],'Meat',.11,.02,.014,8);plates(c,[(.26,.55,.18),(.06,.6,.22),(-.14,.58,.2)])
 h=root('Głowa',(0,-.32,.54),c);ball('Łeb','Chitin',h,(0,-.02,.03),(.16,.21,.13),.018,10);bugeyes(h,.09,-.16,.08,.048);jaws(h,-.18,-.04,.26,.042);path(h,[(0,.02,.12),(0,.2,.34),(0,.44,.4)],'Team',.075,.01,.013,7)
 for q,n in ((-1,'P'),(1,'L')):
  leg(r,'Noga0.'+n,q*.14,-.2,.85)
  g=root('Noga1.'+n,(q*.3,.3,.04),r);path(g,[(-q*.12,-.1,.44),(q*.05,.22,.68),(q*.04,.12,.2),(0,-.1,.02)],'Chitin',.1,.035,.015,8);prism('Łuska','Team',g,[(-.07,0),(.07,0),(0,.3)],-.03,.03,(q*.1,.14,.44),(rad(-24),0,0),.012);spike(g,(0,-.1,.02),.18,.045,(rad(95),0,0),'Fang',.009,5)
def hop(N,t,k,hit):
 c=N['Ciało']
 if not hit:
  c.location.z+=.16*max(0,sin(2*t));c.rotation_euler.x-=.16*sin(2*t+.4)
  for i,n in enumerate(LEGS4):g=N[n];g.location.z+=.14*max(0,sin(2*t-.3));g.location.y-=.2*sin(2*t+(0 if i<2 else pi*.8))
 else:
  u,q=max(-k,0),max(k,0);c.location.z+=.3*q-.1*u;c.location.y-=.35*q;c.rotation_euler.x+=.3*q-.25*u
  for n in LEGS4[:2]:N[n].location.z+=.3*q;N[n].location.y-=.4*q
unit('Skoczek',b_skoczek,both(hop,bite))

# ── Kolczak: grzbiet z kolców, którymi strzela ────────────────────────────
def b_kolczak(r):
 c=root('Ciało',(0,0,0),r);ball('Tułów','ChitinB',c,(0,.12,.42),(.31,.38,.27),.021,12);ball('Brzuch','Meat',c,(0,.06,.3),(.26,.3,.16),.014,9)
 g=root('Kolce',(0,.14,.5),c)
 for i in range(5):
  for j in range(3+i%2):a=(j-(2+i%2)/2)*.52;y=-.26+.15*i;spike(g,(sin(a)*.27,y,cos(a)*.2-.02),.44-.03*abs(i-2),.05,(rad(-38),a*.9,0),'Fang' if (i+j)%2 else 'Team',.011,5)
 h=root('Głowa',(0,-.36,.42),c);ball('Łeb','Chitin',h,(0,0,.02),(.18,.2,.15),.018,10);bugeyes(h,.1,-.14,.07,.05);jaws(h,-.14,-.05,.2,.04)
 for i,y in enumerate((-.2,.1,.38)):
  for q,n in ((-1,'P'),(1,'L')):leg(r,'Noga%d.%s'%(i,n),q*.22,y,.95)
def quills(N,t,k,hit):
 u,q=max(-k,0),max(k,0);g=N['Kolce']
 if hit:g.rotation_euler.x+=-.25*u+.6*q;g.location.z+=.05*q
 else:g.rotation_euler.x+=.05*sin(2*t)
unit('Kolczak',b_kolczak,both(lambda N,t,k,hit:crawl(N,t,k*.5,hit,LEGS6,.08,.13),quills))

# ── Rozpruwacz: następca Taranika, dwie wielkie kosy ──────────────────────
def b_rozpruwacz(r):
 c=root('Ciało',(0,0,0),r);ball('Odwłok','Meat',c,(0,.4,.66),(.34,.42,.3),.021,12);lat('Pierś','Chitin',c,(0,-.02,0),[(.52,.24),(.74,.36),(1.06,.38),(1.28,.2)],12,.022);plates(c,[(.62,.8,.28),(.4,.92,.36),(.18,1.14,.4)],line=.019)
 for q in (-1,1):sac(c,(q*.28,.5,.8),.13);ball('Bark','Team',c,(q*.42,.0,1.14),(.2,.22,.17),.018,10);spike(c,(q*.46,.04,1.24),.36,.075,(rad(-15),q*.5,0),'Fang')
 h=root('Głowa',(0,-.36,1.16),c);ball('Łeb','Chitin',h,(0,0,.02),(.21,.24,.17),.019,10);bugeyes(h,.11,-.18,.07,.055);jaws(h,-.18,-.08,.28,.05);path(h,[(0,.02,.14),(0,.24,.34),(0,.5,.38)],'Team',.1,.012,.014,7)
 for q,n in ((-1,'P'),(1,'L')):
  g=root('Dłoń.'+n,(q*.64,-.3,.96),c);path(g,[(-q*.24,.3,.14),(q*.06,.16,.34),(0,-.02,.1)],'Chitin',.11,.09,.016,8)
  prism('Kosa','Fang',g,[(-.06,.14),(.1,.12),(.16,-.3),(.06,-.76),(-.06,-1.0),(.0,-.5),(-.07,-.2)],-.045,.045,(0,-.04,0),(rad(-38),0,0),.02)
 for i,y in enumerate((-.12,.22,.56)):
  for q,n in ((-1,'P'),(1,'L')):leg(r,'Noga%d.%s'%(i,n),q*.28,y,1.4,out=.24,high=.44)
unit('Rozpruwacz',b_rozpruwacz,both(lambda N,t,k,hit:crawl(N,t,k*.5,hit,LEGS6,.1,.16),hits(-.25,True)))
