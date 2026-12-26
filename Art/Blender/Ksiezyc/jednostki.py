# Księżycowe Elfy:  blender -b -P Art/Blender/Ksiezyc/jednostki.py -- [początki nazw]
# Srebrne zbroje, granat i Blask. Wszystko z materiału Blask (oczy, runy, broń) gaśnie w grze razem z maną jednostki.
import sys,os
sys.path.insert(0,os.path.join(os.path.dirname(os.path.abspath(__file__)),'..'))
from wspolne import *
home(__file__)
def rune(o,p,s=.05,rot=(0,0,0),y=.012):prism('Runa','Blask',o,[(0,-s),(s*.55,0),(0,s),(-s*.55,0)],-y,y,p,rot,0)
def elf(h,s=.17,hair='Plume',l=.24):
 ball('Głowa','ElfSkin',h,(0,0,0),(s*.94,s*.92,s*1.02),.017,11)
 for q in (-1,1):ball('Oko','Blask',h,(q*s*.38,-s*.86,.0),(s*.27,s*.18,s*.21),0,7);spike(h,(q*s*.84,.02,.0),l,.046,(rad(-24),q*rad(66),0),'ElfSkin',.011,5)
 if hair:ball('Włosy',hair,h,(0,s*.24,s*.26),(s*1.08,s*.98,s*.9),.016,10);path(h,[(0,s*.9,s*.1),(0,s*1.5,-s*1.0),(0,s*1.4,-s*2.6)],hair,s*.62,s*.16,.013,7)
def lunar(r,w=.23,hz=1.04,leg=.12,z1=.88,cloak=True,fs=(.09,.15,.08)):
 c=root('Ciało',(0,0,0),r);feet(r,leg,fs,'Silver','NavyB',.34);torso(c,'Silver',w,.36,z1,'Navy');skirt(c,'Team',.56,w*.98,.34,wave=.16)
 rune(c,(0,-w*.94,.74),.12);lat('Pas run','Blask',c,(0,0,.555),[(0,w*.985,w*.9),(.045,w*.985,w*.9)],12,0,smooth=False)
 for q in (-1,1):rune(c,(q*w*.52,-w*.78,.7),.05,(0,q*.4,q*.4));prism('Naramiennik','Silver',c,[(0,0),(q*.24,.12),(q*.2,-.08),(q*.05,-.12)][::q],-.12,.12,(q*w*.86,.01,z1-.04),line=.015);rune(c,(q*(w*.86+.12),-.135,z1-.0),.075,(0,q*.4,0));prism('Krawędź','Blask',c,[(0,.0),(q*.25,.125),(q*.24,.155),(-q*.01,.035)][::q],-.125,.125,(q*w*.86,.01,z1-.035),line=0)
 if cloak:cape(c,z1,w*1.05,z1-.16,w*.74,-.16)
 h=root('Głowa',(0,-.02,hz),c);return c,h
def moonhelm(h,s,R=.2):
 lat('Hełm','Silver',h,(0,.03,s*.22),[(0,s*1.1),(s*.5,s*.94),(s*1.0,s*.4),(s*1.25,s*.05)],11,.016);crescent(h,(0,-.02,s*1.45),R,'Moonstone',line=.012,t=.028);rune(h,(0,-s*1.02,s*.52),.045)
def glaive(p,z=.6,s=1):
 crescent(p,(0,0,z),.24*s,'Silver',(0,rad(-90),0),.014,.03);crescent(p,(.03,0,z),.17*s,'Blask',(0,rad(-90),0),.0,.036)

# ── Strażnik Księżyca ─────────────────────────────────────────────────────
def b_straznik(r):
 c,h=lunar(r);elf(h,.17,None);moonhelm(h,.17,.17)
 p=arm(c,'P',(-.34,-.18,.56),.23,.05,.066,'Silver');p.rotation_euler.x=.4;rod('Rękojeść','NavyB',p,(0,0,-.12),(0,0,.1),.03,.01,6);prism('Klinga','Silver',p,[(-.05,0),(.05,0),(.12,.3),(.06,.64),(-.0,.34)],-.018,.018,(0,0,.1),line=.013);prism('Ostrze','Blask',p,[(.02,.06),(.055,.06),(.1,.3),(.06,.54),(.04,.3)],-.026,.026,(0,0,.1),line=0)
 l=arm(c,'L',(.33,-.22,.56),.23,.05,.066,'Silver');crescent(l,(0,-.1,.0),.27,'Silver',(0,0,0),.016,.035,.62,38);lat('Umbo','Team',l,(0,-.08,-.03),[(0,.16),(.05,.14),(.09,.04)],12,.013,(rad(90),0,0),False);ball('Kamień','Blask',l,(0,-.17,-.03),(.055,.035,.055),0,8)
unit('Straznik-Ksiezyca',b_straznik,both(walk(.11,.17,.05,.05),hits(1.35)))

# ── Łuczniczka ────────────────────────────────────────────────────────────
def b_lucznik(r):
 c,h=lunar(r,.2,1.0,.11,.84);elf(h,.17,'Plume');lat('Diadem','Silver',h,(0,0,.06),[(-.012,.172),(.03,.168)],11,.008,smooth=False);rune(h,(0,-.17,.09),.045)
 l=arm(c,'L',(.3,-.3,.64),.2,.046,.06,'ElfSkin');bow(l,'Silver',.03,.52,'Blask',.22);rune(l,(0,-.2,.2),.05);rune(l,(0,-.2,-.2),.05)
 p=arm(c,'P',(-.25,-.2,.64),.2,.046,.06,'ElfSkin');rod('Strzała','Blask',p,(.06,.1,.02),(.3,-.52,.02),.018,0,6);spike(p,(.3,-.5,.02),.16,.04,(rad(90),0,.4),'Blask',0,5)
 rod('Kołczan','NavyB',c,(.12,.22,.5),(.22,.25,.88),.07,.013,8)
 for i in range(3):spike(c,(.19+.04*i,.24,.86),.2,.026,(0,.2,0),'Blask' if i==1 else 'Silver',.008,5)
unit('Luczniczka',b_lucznik,both(walk(.13,.17,.06,.05),shoot))

# ── Rycerz Półksiężyca: ciężka zbroja i długa włócznia ────────────────────
def b_rycerz(r):
 c,h=lunar(r,.34,1.24,.18,1.08,True,(.13,.2,.11));ball('Głowa','NavyB',h,(0,0,0),(.18,.18,.2),.017,10);lat('Hełm','Silver',h,(0,.02,-.18),[(0,.19),(.12,.235),(.3,.22),(.44,.1),(.5,.01)],11,.018);prism('Wizjer','Blask',h,[(-.14,.05),(0,.0),(.14,.05),(.1,-.02),(0,-.055),(-.1,-.02)],-.25,-.2,(0,0,.02),line=0);crescent(h,(0,.0,.42),.27,'Moonstone',line=.014,t=.032)
 for q in (-1,1):ball('Bark','Silver',c,(q*.42,.02,1.0),(.2,.22,.17),.018,10);rune(c,(q*.44,-.215,1.0),.11)
 p=arm(c,'P',(-.52,-.2,.74),.34,.08,.095,'Silver');rod('Drzewce','NavyB',p,(0,0,-.68),(0,0,.86),.036,.013,7);prism('Grot','Silver',p,[(-.04,0),(.04,0),(.11,.18),(0,.56),(-.11,.18)],-.026,.026,(0,0,.84),line=.015);prism('Grot','Blask',p,[(0,.06),(.05,.19),(0,.42),(-.05,.19)],-.034,.034,(0,0,.84),line=0);crescent(p,(0,0,.88),.2,'Silver',line=.012,t=.024)
 l=arm(c,'L',(.48,-.26,.7),.32,.08,.095,'Silver');prism('Tarcza','Silver',l,[(-.2,.42),(0,.32),(.2,.42),(.27,.05),(.14,-.36),(0,-.54),(-.14,-.36),(-.27,.05)],-.12,-.06,line=.018);prism('Pole','Team',l,[(-.14,.3),(0,.22),(.14,.3),(.19,.04),(0,-.4),(-.19,.04)],-.14,-.1,line=0);crescent(l,(0,-.155,-.02),.13,'Blask',line=0,t=.012)
def p_lance(N,t,k,hit):
 thrust(N,t,k,hit);p=N['Dłoń.P'];p.rotation_euler.x+=1.25*max(k,0)+.35*max(-k,0)
unit('Rycerz-Polksiezyca',b_rycerz,both(walk(.08,.16,.05,.06),p_lance))

# ── Tkaczka Gwiazd ────────────────────────────────────────────────────────
def star(o,p,s,k='Blask',rot=(0,0,0),line=0):return prism('Gwiazda',k,o,[(cos(pi*i/4+pi/2)*s*(1 if i%2==0 else .36),sin(pi*i/4+pi/2)*s*(1 if i%2==0 else .36)) for i in range(8)],-s*.14,s*.14,p,rot,line)
def b_tkaczka(r):
 c=root('Ciało',(0,0,0),r);robe(c,'Navy','Silver',.96,.38);lat('Pelerynka','Team',c,(0,.02,0),[(.58,.38),(.64,.38),(.84,.28),(.95,.16)],12,.016,smooth=False,wob=lambda i,j:1+.14*(i%2)*(j<2))
 for x,z,s in ((-.12,.42,.05),(.1,.3,.06),(.0,.2,.045),(-.2,.18,.045),(.2,.46,.04)):star(c,(x,-.33+.12*z,z),s)
 h=root('Głowa',(0,-.02,1.08),c);elf(h,.175,'Night');ring(h,(0,.12,.12),.31,.018,'Silver',.01,18)
 for i in range(5):a=pi*(i+.5)/5;star(h,(cos(a)*.31,.1,.12+sin(a)*.31),.075,line=.006)
 for q,n in ((-1,'P'),(1,'L')):
  g=arm(c,n,(q*.38,-.26,.66),.22,.048,.06,'ElfSkin','Navy');star(g,(0,-.05,.18),.15,line=.009)
  path(g,[(0,-.05,.18),(-q*.14,-.1,.26),(-q*.27,-.12,.2)],'Blask',.012,.008,0,4)
unit('Tkaczka',b_tkaczka,both(walk(bob=.03),cast))

# ── Srebrna Sowa ──────────────────────────────────────────────────────────
def b_sowa(r):
 c=root('Ciało',(0,0,.24),r);lat('Tułów','Silver',c,(0,.06,0),[(-.02,.12),(.12,.26),(.38,.3),(.56,.22)],12,.02);lat('Pierś','Moonstone',c,(0,-.06,.06),[(0,.12),(.16,.21),(.34,.2),(.42,.1)],11,.012)
 for i in range(5):x=(i%3-1)*.1 if i<3 else (i-3.5)*.12;rune(c,(x,-.27,.34-.12*(i//3)),.045)
 h=root('Głowa',(0,-.08,.7),c);ball('Głowa','Silver',h,(0,0,0),(.25,.22,.21),.019,12)
 for q in (-1,1):lat('Szlara','Moonstone',h,(q*.1,-.16,.0),[(0,.125),(.04,.11)],11,.011,(rad(90),0,q*.25),False);ball('Oko','Blask',h,(q*.105,-.22,.0),(.075,.04,.075),0,9);ball('Źrenica','NavyB',h,(q*.105,-.256,.0),(.028,.015,.034),0,6);spike(h,(q*.15,.02,.14),.24,.06,(rad(-15),q*.5,0),'Silver',.012,5)
 lat('Dziób','Gold',h,(0,-.22,-.03),[(0,.045),(.12,.004)],5,.009,(rad(140),0,0),False);crescent(h,(0,-.1,.2),.12,'Moonstone',line=.01,t=.02)
 def w(g,q):
  o=root('Pióra-puste',(0,0,0),g);o.rotation_euler=(rad(-76),0,q*.08)
  for i in range(6):a=.5-.2*i;R=1.08-.1*i;s=root('Pióro-puste',(0,0,0),o);s.rotation_euler.y=-a if q>0 else pi+a;prism('Pióro','Team' if i%2==0 else 'Silver',s,[(.08,-.06),(R*.8,-.1),(R,.0),(R*.8,.08),(.08,.06)],-.012-.006*i,.012-.006*i,line=.012);rod('Stosina','Blask',s,(.3,-.03-.006*i,-.0),(R*.86,-.03-.006*i,-.0),.014,0,4)
 wings(c,w,.18,.42)
 prism('Ogon','Team',c,[(-.08,.0),(.08,.0),(.2,-.4),(0,-.34),(-.2,-.4)],-.02,.02,(0,.26,.06),(rad(62),0,0),.014)
 for q,n in ((-1,'P'),(1,'L')):
  g=root('Szpon.'+n,(q*.12,-.02,-.02),c)
  for i in (-1,0,1):spike(g,(i*.04,0,0),.17,.028,(rad(150),i*.3,0),'Gold',.008,5)
def p_owl(N,t,k,hit):
 fly(N,t,k,hit,.6,2)
 for n in 'PL':N['Szpon.'+n].location.y-=.3*max(k,0);N['Szpon.'+n].rotation_euler.x-=.8*max(k,0)
unit('Srebrna-Sowa',b_sowa,p_owl)

# ── Nalia, Opiekunka Studni: nosi dzban z energią ─────────────────────────
def b_nalia(r):
 c=root('Ciało',(0,0,0),r);robe(c,'Moonstone','Silver',1.08,.44);prism('Stuła','Team',c,[(-.13,0),(.13,0),(.16,-.7),(0,-.82),(-.16,-.7)],-.34,-.28,(0,-.02,.94),(rad(-10),0,0),.013)
 for z in (.66,.46,.26):rune(c,(0,-.405+.16*(z-.26),z),.085)
 lat('Kołnierz','Silver',c,(0,.04,.86),[(0,.3),(.06,.32),(.32,.44),(.33,.39),(.12,.18)],13,.016,smooth=False,wob=lambda i,j:1+.14*(i%2)*(j in (2,3)));cape(c,1.0,.36,.86,.26,-.16)
 h=root('Głowa',(0,-.05,1.28),c);elf(h,.19,'Plume',.28);crescent(h,(0,.04,.3),.26,'Silver',line=.013,t=.03);ball('Kamień','Blask',h,(0,.0,.28),.06,.008,8)
 p=arm(c,'P',(-.46,-.2,.7),.24,.055,.07,'ElfSkin','Moonstone');rod('Laska','Silver',p,(0,0,-.62),(0,0,.58),.034,.012,7);crescent(p,(0,0,.8),.24,'Silver',line=.014,t=.03);ball('Kula','Blask',p,(0,0,.82),.12,.012,10)
 l=arm(c,'L',(.42,-.28,.7),.24,.055,.07,'ElfSkin','Moonstone');lat('Dzban','Silver',l,(0,-.06,.0),[(0,.07),(.06,.15),(.18,.17),(.27,.1),(.33,.13)],11,.014);lat('Woda','Blask',l,(0,-.06,.31),[(0,.11),(.03,.11)],11,0);lat('Struga','Blask',l,(0,-.06,.34),[(0,.07),(.1,.08),(.26,.004)],7,.0,smooth=False)
unit('Nalia',b_nalia,both(walk(bob=.035),cast))

# ── Irian, Łowca Zaćmień: czarny łuk i czarne słońce za plecami ───────────
def b_irian(r):
 c,h=lunar(r,.27,1.16,.14,.98,True,(.11,.17,.09));hood(h,.19,'NavyB',.24,None);ball('Twarz','ElfSkin',h,(0,-.06,-.02),(.15,.15,.17),0,10)
 for q in (-1,1):ball('Oko','Blask',h,(q*.065,-.205,.0),(.05,.03,.042),0,7)
 lat('Zaćmienie','NavyB',c,(0,.3,1.24),[(0,.32),(.05,.32)],20,.016,(rad(90),0,0),False);ring(c,(0,.29,1.24),.37,.035,'Blask',.0,22)
 for i in range(8):a=i*pi/4;g=root('p-pusty',(0,.3,1.24),c);g.rotation_euler.y=a;prism('Promień','Blask' if i%2 else 'Silver',g,[(-.04,.43),(.04,.43),(0,.62)],-.012,.012,line=.0 if i%2 else .01)
 l=arm(c,'L',(.36,-.32,.76),.26,.055,.07,'Silver','NavyB');bow(l,'NavyB',.045,.62,'Blask',.26,.014)
 for z in (-1,1):crescent(l,(0,-.05,z*.62),.13,'Silver',(0,0 if z>0 else pi,0),.01,.02);rune(l,(0,-.25,z*.24),.06)
 p=arm(c,'P',(-.3,-.2,.76),.26,.055,.07,'Silver','NavyB');rod('Promień','Blask',p,(.06,.1,.02),(.36,-.66,.02),.028,0,6);spike(p,(.35,-.62,.02),.24,.06,(rad(90),0,.4),'Blask',0,5)
unit('Irian',b_irian,both(walk(.1,.17,.05,.04),shoot))
