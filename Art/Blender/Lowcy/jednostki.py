# Łowcy Głów:  blender -b -P Art/Blender/Lowcy/jednostki.py -- [początki nazw]
# Ciemna kora, kość i fiolet. Trofea to maski, hełmy i proporce, a nie głowy. Barwa drużyny leży na płaszczach.
import sys,os
sys.path.insert(0,os.path.join(os.path.dirname(os.path.abspath(__file__)),'..'))
from wspolne import *
home(__file__)
hood_=hood
def hood(h,s,k='Team',up=.2):hood_(h,s,k,up,None)   # zamiast cienia w kapturze jest maska
def mask(h,s,horn=.0,k='Ivory',eye='Dusk',beak=False):
 # Kościana maska z wąskimi oczami.
 prism('Maska',k,h,[(-s*.72,s*.62),(0,s*.86),(s*.72,s*.62),(s*.66,-s*.2),(s*.22,-s*1.05),(-s*.22,-s*1.05),(-s*.66,-s*.2)][::-1],-s*1.12,-s*.6,line=.013)
 for q in (-1,1):prism('Oko',eye,h,[(q*s*.14,-s*.08),(q*s*.54,s*.16),(q*s*.5,-s*.12)][::-q],-s*1.17,-s*1.1,line=0);ball('Błysk','Light',h,(q*s*.34,-s*1.18,-s*.0),(s*.07,s*.04,s*.07),0,5)
 if beak:lat('Dziób',k,h,(0,-s*1.0,-s*.3),[(0,s*.3),(s*.7,s*.16),(s*1.2,.008)],6,.012,(rad(112),0,0),False)
 else:
  for i in (-1,0,1):box('Szpara','Dark',h,(i*s*.17,-s*1.13,-s*.72),(s*.06,s*.04,s*.34),line=0,bev=0)
 if horn:
  for q in (-1,1):path(h,[(q*s*.5,-s*.2,s*.7),(q*s*1.1,0,s*1.1+horn*.4),(q*s*1.0,-s*.1,s*1.3+horn),(q*s*1.5,-s*.2,s*1.4+horn*1.4)],'Ivory',.045,.008,.011,6);spike(h,(q*s*1.08,0,s*1.2+horn*.4),.16,.03,(0,q*.9,0),'Ivory',.009,5)
def antlers(h,s,x,z,k='Ivory',w=.05):
 for q in (-1,1):
  P=[V((q*x,.02,z)),V((q*(x+.22*s),.08,z+.24*s)),V((q*(x+.34*s),.04,z+.52*s)),V((q*(x+.3*s),-.04,z+.8*s))];path(h,P,k,w,.01,.012,6)
  for i,(d,l) in enumerate(((.5,.26),(1.1,.24),(-.3,.2))):spike(h,P[1+i%2]+V((0,0,.05*i)),l*s,w*.6,(rad(-14),q*d,0),k,.01,5)
def leafcape(c,z,w,l,k='Team',y=.2):return cape(c,z,w,l,y,-.2,k,1)
def ranger(r,cloak='Team',skin='Shade',body='DarkBark',hz=1.0,s=.19):
 c=root('Ciało',(0,0,0),r);feet(r,.12,(.09,.15,.07),'Pelt',h=.3);torso(c,body,.23,.32,.84,'Ivory');skirt(c,'Pelt',.52,.24,.22,wave=.14);leafcape(c,.86,.3,.66,cloak)
 lat('Kołnierz','Pelt',c,(0,.02,.78),[(0,.27),(.08,.25),(.13,.16)],11,.015,smooth=False,wob=lambda i,j:1+.14*(i%2)*(j<1));h=root('Głowa',(0,-.03,hz),c);return c,h
def axe(p,s=1,z=.4,k='Steel',haft='DarkBarkB'):
 rod('Trzonek',haft,p,(0,0,-.2*s),(0,0,z+.1),.034*s,.012,6)
 prism('Topór',k,p,[(-.03,-.1),(.05,-.1),(.2,-.2),(.3,-.02),(.24,.2),(.05,.1),(-.03,.1)] if 1 else [],-.025,.025,(0,0,z),line=.015).scale=(s,1,s)

# ── Tropiciel: dwa haki, biegnie nisko ────────────────────────────────────
def b_tropiciel(r):
 c,h=ranger(r);hood(h,.18,'Team',.18);mask(h,.2)
 for n,q in (('P',-1),('L',1)):
  g=arm(c,n,(q*.32,-.2,.54),.22,.05,.066,'Shade','Pelt');g.rotation_euler.x=.5;rod('Trzonek','DarkBarkB',g,(0,0,-.1),(0,0,.22),.028,.01,6);prism('Ostrze','Ivory',g,[(-.03,0),(.04,0),(.12,.12),(.1,.34),(.02,.44),(.03,.24),(-.02,.12)][::1],-.018,.018,(0,0,.2),line=.012)
def p_run(N,t,k,hit):
 step(N,t,hit,k,.14,.22,.06,.05);N['Ciało'].rotation_euler.x+=.16
unit('Tropiciel',b_tropiciel,both(p_run,hits(1.3,True)))

# ── Łucznik Kniei: długi łuk z żebra ──────────────────────────────────────
def quiver(c,k='Dusk'):
 rod('Kołczan','Pelt',c,(.12,.24,.5),(.24,.26,.9),.075,.013,8)
 for i in range(3):rod('Strzała','DarkBarkB',c,(.2+.03*i,.25,.88),(.25+.05*i,.26,1.06),.013,.007,5);ball('Lotka',k,c,(.25+.05*i,.26,1.07),(.03,.03,.05),.008,5)
def b_lucznik(r):
 c,h=ranger(r);hood(h,.18,'Team',.24);mask(h,.19,beak=True);quiver(c)
 l=arm(c,'L',(.3,-.3,.62),.2,.05,.066,'Shade','Pelt');bow(l,'Ivory',.032,.5,'Dusk');spike(l,(0,0,.48),.14,.03,(.4,0,0),'Ivory',.009);spike(l,(0,0,-.48),.14,.03,(pi-.4,0,0),'Ivory',.009)
 p=arm(c,'P',(-.26,-.2,.62),.2,.05,.066,'Shade','Pelt');rod('Strzała','DarkBarkB',p,(.06,.1,.02),(.3,-.5,.02),.014,.007,5);ball('Grot','Dusk',p,(.31,-.52,.02),(.035,.05,.035),.008,5)
unit('Lucznik-Kniei',b_lucznik,both(walk(.12,.17,.06,.05),shoot))

# ── Kat: olbrzym w masce, topór wielki jak drzwi ──────────────────────────
def b_kat(r):
 c=root('Ciało',(0,0,0),r);feet(r,.22,(.15,.22,.12),'Pelt','DarkBark',.36);lat('Brzuch','Shade',c,(0,0,0),[(.3,.3),(.48,.42),(.86,.46),(1.08,.4),(1.2,.2)],13,.022);skirt(c,'Team',.56,.45,.32,wave=.12);lat('Pas','Pelt',c,(0,0,.54),[(0,.44),(.1,.45)],13,.013,smooth=False)
 for i in (-1,0,1):skull(c,.075,(i*.2,-.45+.03*abs(i),.6),jaw=False)
 for q in (-1,1):ball('Naramiennik','DarkBark',c,(q*.45,.02,1.08),(.24,.25,.18),.019,10);spike(c,(q*.5,.02,1.2),.28,.06,(0,q*.5,0),'Ivory');spike(c,(q*.38,.04,1.22),.2,.05,(0,q*.15,0),'Ivory')
 leafcape(c,1.1,.4,.86,'Team',.3)
 h=root('Głowa',(0,-.14,1.26),c);ball('Głowa','Shade',h,(0,.02,0),(.2,.2,.21),.017,10);lat('Kaptur','DarkBarkB',h,(0,.05,-.1),[(0,.27),(.2,.25),(.34,.15),(.42,.01)],10,.017);mask(h,.2,.1)
 p=arm(c,'P',(-.6,-.2,.72),.36,.12,.13,'Shade');p.rotation_euler.x=.3;rod('Trzonek','DarkBarkB',p,(0,0,-.5),(0,0,.78),.05,.014,7)
 for q in (-1,1):prism('Ostrze','Steel',p,[(q*.02,-.16),(q*.16,-.2),(q*.4,-.34),(q*.48,.0),(q*.4,.34),(q*.16,.2),(q*.02,.16)][::q],-.03,.03,(0,0,.62),line=.019)
 spike(p,(0,0,.76),.24,.06,k='Ivory');ball('Oko','Dusk',p,(0,-.04,.62),(.07,.04,.07),.01,7);arm(c,'L',(.56,-.2,.7),.36,.12,.13,'Shade')
unit('Kat',b_kat,both(walk(.09,.16,.05,.12),hits(1.35)))

# ── Zaklinacz: szaman z ptasią maską i latarnią dusz drzew ────────────────
def b_zaklinacz(r):
 c=root('Ciało',(0,0,0),r);robe(c,'DarkBark','Dusk');lat('Peleryna','Team',c,(0,.02,0),[(.54,.44),(.62,.44),(.86,.31),(.98,.19)],12,.017,smooth=False,wob=lambda i,j:1+.16*(i%2)*(j<2))
 for i in range(4):x=-.21+.14*i;rod('Sznur','Pelt',c,(x,-.3,.66),(x,-.36,.46+.05*(i%2)),.012,.006,4);ball('Kostka','Ivory',c,(x,-.37,.44+.05*(i%2)),(.03,.025,.045),.008,6)
 h=root('Głowa',(0,-.03,1.12),c);hood(h,.2,'Team',.2);mask(h,.21,beak=True);antlers(h,.75,.12,.16,'DarkBark',.05)
 p=arm(c,'P',(-.4,-.18,.6),.22,.05,.07,'Shade','DarkBark');path(p,[(0,0,-.55),(.02,0,.1),(-.03,0,.5),(.08,0,.78),(.24,0,.8),(.28,0,.66)],'DarkBarkB',.045,.02,.012,7);ball('Latarnia','Dusk',p,(.28,0,.52),(.1,.1,.13),.014,8);ball('Żar','Light',p,(.28,-.085,.53),(.04,.03,.055),0,6)
 for i in range(4):a=i*pi/2;rod('Pręt','Ivory',p,(.28+cos(a)*.1,sin(a)*.1,.4),(.28+cos(a)*.1,sin(a)*.1,.64),.013,.007,4)
 l=arm(c,'L',(.38,-.24,.62),.2,.05,.07,'Shade','DarkBark');crystal(l,(0,-.06,.06),.26,.08,'Dusk')
unit('Zaklinacz',b_zaklinacz,both(walk(bob=.03),cast))

# ── Nocny Łowca: jeździec na wielkiej ćmie ────────────────────────────────
def b_nocny(r):
 c=root('Ciało',(0,0,.22),r);ball('Tułów','Pelt',c,(0,.06,.34),(.2,.38,.2),.02,11);path(c,[(0,.3,.34),(0,.6,.26),(0,.86,.12)],'DarkBark',.17,.04,.016,9);lat('Kryza','Ivory',c,(0,-.2,.36),[(0,.2),(.1,.26),(.14,.18)],11,.014,(rad(70),0,0),False,wob=lambda i,j:1+.16*(i%2))
 h=root('Głowa',(0,-.38,.38),c);ball('Łeb','Pelt',h,(0,0,0),(.15,.15,.14),.016,9);eyes(h,.09,-.09,.03,.065,'Dusk')
 for q in (-1,1):path(h,[(q*.05,-.05,.1),(q*.16,-.16,.3),(q*.34,-.14,.4)],'Ivory',.03,.012,.01,5)
 def w(g,q):
  P=[(0,.1),(q*.4,.38),(q*1.02,.5),(q*1.14,.28),(q*.86,-.04),(q*.66,-.12),(q*.6,-.42),(q*.3,-.52),(0,-.2)]
  o=root('Błona-pusta',(0,0,0),g);o.rotation_euler.x=rad(-80);prism('Skrzydło','Team',o,P if q<0 else P[::-1],-.018,.018,line=.016)
  for x,z,s in ((.74,.24,.13),(.36,-.24,.1)):ball('Oko skrzydła','Dusk',o,(q*x,-.02,z),(s,.02,s),.0,9);ball('Źrenica','Dark',o,(q*x,-.04,z),(s*.45,.012,s*.45),0,7)
  for e in ((1.02,.46),(.6,-.38)):rod('Żyłka','DarkBarkB',o,(0,-.01,0),(q*e[0],-.01,e[1]),.028,.009,5,.01)
 wings(c,w,.14,.42)
 j=root('Jeździec',(0,.1,.5),c);torso(j,'DarkBark',.16,0,.36);h2=root('Maska',(0,-.03,.48),j);hood(h2,.14,'Team',.14);mask(h2,.15)
 for q,n in ((-1,'P'),(1,'L')):rod('Noga','Pelt',j,(q*.1,0,.04),(q*.24,-.1,-.16),.055,.011,6)
 p=arm(j,'P',(-.24,-.16,.16),.16,.04,.05,'Shade','Pelt');rod('Włócznia','DarkBarkB',p,(0,.4,.08),(0,-.5,-.12),.022,.01,6);spike(p,(0,-.48,-.115),.22,.045,(rad(102),0,0),'Ivory');arm(j,'L',(.2,-.16,.14),.16,.04,.05,'Shade','Pelt')
def p_moth(N,t,k,hit):
 fly(N,t,k,hit,.6,2);u,q=max(-k,0),max(k,0);p=N['Dłoń.P'];p.location.y+=.16*u-.2*q;p.location.z+=.1*u;p.rotation_euler.x+=.3*q
unit('Nocny-Lowca',b_nocny,p_moth)

# ── Pan Łowów: bohater z porożem, włócznią i trofeami na plecach ──────────
def b_pan(r):
 c=root('Ciało',(0,0,0),r);feet(r,.18,(.13,.2,.1),'Pelt','DarkBark',.36);torso(c,'DarkBark',.36,.34,1.08,'Ivory',.021);skirt(c,'Team',.6,.36,.32,wave=.14)
 for i in range(3):
  for s in (-1,1):path(c,[(s*.04,-.33,.94-.12*i),(s*.2,-.3,.97-.12*i),(s*.3,-.14,1.0-.12*i)],'Ivory',.026,.018,.009,5)
 lat('Futro','Pelt',c,(0,.03,.94),[(0,.44),(.12,.42),(.22,.24)],13,.019,smooth=False,wob=lambda i,j:1+.16*(i%2)*(j<2));leafcape(c,1.06,.4,.98,'Team',.3)
 # Trofea: hełm, maska i proporzec na tyczkach
 for x,z,k in ((-.26,1.62,0),(.26,1.66,1)):
  rod('Tyczka','DarkBarkB',c,(x*.6,.34,.8),(x,.4,z),.026,.011,6)
  if k==0:lat('Hełm','Steel',c,(x,.4,z-.04),[(0,.13),(.1,.12),(.17,.05),(.19,.01)],9,.013,smooth=False)
  else:skull(c,.11,(x,.38,z+.06),jaw=False)
 h=root('Głowa',(0,-.08,1.24),c);ball('Głowa','DarkBarkB',h,(0,.02,.02),(.2,.2,.22),.018,10);mask(h,.2);antlers(h,1.05,.13,.16)
 p=arm(c,'P',(-.5,-.2,.7),.34,.08,.1,'Shade','Pelt');rod('Włócznia','DarkBarkB',p,(0,0,-.66),(0,0,.86),.038,.013,7);prism('Grot','Ivory',p,[(-.05,0),(.05,0),(.13,.14),(.05,.3),(0,.52),(-.05,.3),(-.13,.14)],-.028,.028,(0,0,.82),line=.016);ball('Klejnot','Dusk',p,(0,-.03,.94),(.05,.035,.07),.009,7)
 for i,k in enumerate(('Team','Dusk')):prism('Piórko',k,p,[(0,0),(.07,-.1),(.03,-.3),(-.03,-.2)],-.012,.012,(.05-.1*i,0,.8),line=.009)
 l=arm(c,'L',(.48,-.22,.7),.34,.08,.1,'Shade','Pelt');path(l,[(0,-.02,.02),(.14,-.12,.2),(.1,-.24,.4),(-.08,-.26,.46)],'Ivory',.075,.03,.014,7)
unit('Pan-Lowow',b_pan,both(walk(.1,.18,.05),hits(1.25)))

# ── Cichy Strzelec: kusza i płaszcz z liści, następca Łucznika ────────────
def b_cichy(r):
 c,h=ranger(r);hood(h,.18,'DarkBark',.1);mask(h,.19);lat('Pelerynka','Team',c,(0,.03,.6),[(0,.38),(.1,.37),(.24,.26),(.3,.15)],12,.016,smooth=False,wob=lambda i,j:1+.2*(i%2)*(j<2))
 for i in range(5):a=-2.6+i*1.3;prism('Liść','Dusk' if i%2 else 'Shade',c,[(-.05,0),(.05,0),(0,-.2)],-.012,.012,(cos(a)*.33,.04+sin(a)*.32,.66),(0,0,a+pi/2),.009)
 l=arm(c,'L',(.12,-.42,.66),.2,.048,.06,'Shade','Pelt');box('Łoże','DarkBarkB',l,(0,.02,.05),(.075,.62,.075),line=.012,bev=.02);path(l,[(-.4,-.12,.05),(-.22,-.24,.05),(0,-.28,.05),(.22,-.24,.05),(.4,-.12,.05)],'Ivory',.028,.028,.011,6);rod('Cięciwa','Dusk',l,(-.4,-.12,.06),(0,.1,.08),.009,.004,4);rod('Cięciwa','Dusk',l,(.4,-.12,.06),(0,.1,.08),.009,.004,4);rod('Bełt','Dusk',l,(0,.1,.1),(0,-.42,.1),.018,.008,5)
 arm(c,'P',(-.14,-.2,.62),.2,.048,.06,'Shade','Pelt')
def p_cross(N,t,k,hit):
 u,q=max(-k,0),max(k,0)
 for n in 'PL':g=N['Dłoń.'+n];g.location.y+=.14*q-.05*u if hit else .02*sin(t);g.location.z+=.06*u+.05*q
 if hit:N['Ciało'].rotation_euler.x-=.12*q
unit('Cichy-Strzelec',b_cichy,both(walk(.1,.17,.04,.04),p_cross))

# ── Wilczy Jeździec ───────────────────────────────────────────────────────
def b_wilk(r):
 c=root('Ciało',(0,0,0),r);ball('Zad','Pelt',c,(0,.42,.62),(.24,.28,.24),.02,11);ball('Pierś','Pelt',c,(0,-.06,.68),(.28,.34,.29),.021,11);lat('Kryza','DarkBark',c,(0,-.2,.74),[(-.06,.25),(.06,.34),(.18,.28),(.24,.16)],11,.018,(rad(64),0,0),False,wob=lambda i,j:1+.18*(i%2)*(j in (1,2)))
 path(c,[(0,.62,.7),(0,.86,.74),(0,1.1,.6)],'Pelt',.1,.03,.015,7);lat('Czaprak','Team',c,(0,.18,.6),[(0,.32,.3),(.2,.3,.28),(.33,.18,.2)],12,.016,smooth=False)
 h=root('Głowa',(0,-.46,.86),c);ball('Łeb','Pelt',h,(0,0,0),(.19,.2,.18),.018,10);lat('Pysk','Ivory',h,(0,-.12,-.03),[(0,.13),(.16,.09),(.28,.07),(.3,.04)],8,.014,(rad(98),0,0),False);eyes(h,.09,-.16,.07,.04,'Dusk')
 for q in (-1,1):spike(h,(q*.12,.04,.13),.24,.07,(rad(-10),q*.3,0),'Pelt',.013,5);spike(h,(q*.05,-.38,-.07),.09,.02,(pi,0,0),'Fang',.006,4)
 for i,y in enumerate((-.2,.46)):
  for q,n in ((-1,'P'),(1,'L')):g=root('Noga%d.%s'%(i,n),(q*.18,y,.06),r);path(g,[(0,.04,.5),(0,.08 if i else -.02,.28),(0,.03,.05)],'Pelt',.095,.05,.014,7);ball('Łapa','Pelt',g,(0,-.04,-.01),(.08,.12,.055),.012,7)
 j=root('Jeździec',(0,.16,.86),c);torso(j,'DarkBark',.19,0,.42,'Ivory');h2=root('Maska',(0,-.03,.56),j);hood(h2,.16,'Team',.18);mask(h2,.17);prism('Płaszczyk','Team',j,[(-.16,0),(.16,0),(.24,-.44),(.05,-.36),(-.08,-.46),(-.24,-.4)],.16,.2,(0,0,.4),(rad(-18),0,0),.014)
 for q in (-1,1):rod('Noga','Pelt',j,(q*.12,0,.02),(q*.3,-.12,-.26),.06,.012,6)
 p=arm(j,'P',(-.34,-.18,.2),.22,.05,.065,'Shade','Pelt');axe(p,.95,.42);arm(j,'L',(.24,-.22,.16),.2,.05,.065,'Shade','Pelt')
def p_wolf(N,t,k,hit):
 c=N['Ciało'];u,q=max(-k,0),max(k,0);W=['Noga0.P','Noga0.L','Noga1.P','Noga1.L']
 if not hit:
  c.location.z+=.08*sin(2*t);c.rotation_euler.x+=.08*sin(2*t+.7)
  for i,n in enumerate(W):g=N[n];ph=(0,.6,pi,pi+.6)[i];g.location.y-=.26*sin(t+ph);g.location.z+=.16*max(0,cos(t+ph))
 else:c.rotation_euler.x+=.14*q-.3*u;c.location.y-=.2*q;N['Głowa'].rotation_euler.x+=.4*q-.4*u
 p=N['Dłoń.P']
 if hit:p.location.y-=.3*q;p.location.z+=.36*u;p.rotation_euler.x+=1.4*q-1.0*u;N['Jeździec'].rotation_euler.z+=.4*k
unit('Wilczy-Jezdziec',b_wilk,p_wolf)

# ── Strażnik Kniei: niedźwiedź z porożem, cały z kory i fioletowego światła
def b_straznik(r):
 c=root('Ciało',(0,0,0),r);q0=random.Random(4)
 ball('Światło','Dusk',c,(0,.1,1.02),(.46,.7,.44),0,12);ball('Zad','DarkBark',c,(0,.66,.98),(.5,.46,.5),.028,11);ball('Barki','DarkBark',c,(0,-.26,1.2),(.62,.5,.56),.03,12);ball('Brzuch','DarkBarkB',c,(0,.18,.84),(.44,.6,.36),.02,10)
 # Żebra z konarów, między nimi świeci
 for i in range(4):
  for s in (-1,1):y=-.02+.2*i;path(c,[(s*.08,y,1.56-.04*i),(s*.5,y+.02,1.28),(s*.52,y+.04,.92),(s*.24,y,.6)],'DarkBark',.075,.04,.015,6)
 for i in range(7):a=q0.uniform(-1,1);y=-.5+.2*i;spike(c,(a*.3,y,1.62-.05*abs(i-2)),.36+.14*q0.random(),.08,(rad(-28),a*.7,0),'DarkBarkB' if i%2 else 'Dusk',.014,5)
 prism('Derka','Team',c,[(-.46,-.34),(-.3,.12),(.3,.12),(.46,-.34),(.2,-.24),(0,-.4),(-.2,-.24)][::-1],.0,.34,(0,-.02,1.6),line=.02)
 h=root('Głowa',(0,-.8,1.34),c);ball('Łeb','DarkBark',h,(0,.04,.02),(.34,.34,.31),.025,11);lat('Pysk','Ivory',h,(0,-.18,-.05),[(0,.24),(.2,.19),(.38,.15),(.42,.08)],9,.019,(rad(100),0,0),False);eyes(h,.16,-.27,.1,.07,'Dusk');antlers(h,1.45,.2,.22,'Ivory',.085)
 for s in (-1,1):spike(h,(s*.09,-.5,-.13),.18,.04,(pi,0,0),'Fang',.009,5)
 for i,y in enumerate((-.4,.76)):
  for q,n in ((-1,'P'),(1,'L')):
   g=root('Noga%d.%s'%(i,n),(q*.42,y,.12),r);path(g,[(-q*.06,.04,.9),(q*.04,.0,.5),(0,0,.04)],'DarkBark',.23,.17,.02,9);ball('Łapa','DarkBarkB',g,(0,-.08,-.01),(.21,.26,.12),.017,9);path(g,[(q*.12,-.12,.66),(q*.17,-.15,.4),(q*.1,-.16,.16)],'Dusk',.03,.012,0,5)
   for x in (-.11,0,.11):spike(g,(x,-.28,-.03),.16,.045,(rad(100),0,0),'Ivory',.01,5)
def p_bear(N,t,k,hit):
 c=N['Ciało'];u,q=max(-k,0),max(k,0);W=['Noga0.P','Noga0.L','Noga1.L','Noga1.P']
 if not hit:
  c.location.z+=.05*abs(sin(t));c.rotation_euler.y+=.06*sin(t);N['Głowa'].rotation_euler.z+=.1*sin(t)
  for i,n in enumerate(W):g=N[n];ph=pi*(i%2);g.location.y-=.26*sin(t+ph);g.location.z+=.17*max(0,cos(t+ph))
 else:
  c.rotation_euler.x-=.34*u-.16*q;c.location.z+=.3*u;c.location.y-=.24*q
  for n in W[:2]:N[n].location.z+=.8*u+.05*q;N[n].location.y-=.36*q+.1*u
  N['Głowa'].rotation_euler.x+=.35*q-.3*u
unit('Straznik-Kniei',b_straznik,p_bear)
