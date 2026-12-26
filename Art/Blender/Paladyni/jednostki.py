# Paladyni Świtu:  blender -b -P Art/Blender/Paladyni/jednostki.py -- [początki nazw]
# Białe zbroje, złote słońca i kolorowe szkło. Barwa drużyny leży na tunikach, płaszczach i polach tarcz.
import sys,os
sys.path.insert(0,os.path.join(os.path.dirname(os.path.abspath(__file__)),'..'))
from wspolne import *
home(__file__)
def sun(o,p,s,k='Gold',n=8,rot=(0,0,0),core='Sun',line=.011):
 # Słońce w płaszczyźnie xz: tarcza i promienie
 g=root('Słońce-puste',p,o);g.rotation_euler=rot
 prism('Promienie',k,g,[(cos(pi*i/n)*s*(1 if i%2==0 else .62),sin(pi*i/n)*s*(1 if i%2==0 else .62)) for i in range(2*n)],-.02,.02,line=line);ball('Tarcza',core,g,(0,-.02,0),(s*.44,s*.22,s*.44),line*.6,10);return g
def knight(r,w=.27,hz=1.04,s=.2,leg=.14,z1=.9,cloak=True,fs=(.1,.16,.08)):
 c=root('Ciało',(0,0,0),r);feet(r,leg,fs,'Gold','White',.32);torso(c,'White',w,.34,z1,'Gold');skirt(c,'Team',.54,w*.98,.28,wave=.08);sun(c,(0,-w*.86,.74),w*.42)
 for q in (-1,1):ball('Naramiennik','White',c,(q*(w+.06),.01,z1-.06),(w*.46,w*.5,w*.36),.016,10);lat('Obrąbek','Gold',c,(q*(w+.06),.01,z1-.1),[(0,w*.47),(.03,w*.46)],10,.008,smooth=False)
 if cloak:cape(c,z1,w*1.02,z1-.2,w*.72,-.14)
 h=root('Głowa',(0,-.02,hz),c);return c,h
def helm(h,s,plume=True,wing=False,open_=False):
 if open_:face(h,s*.92,'Skin');lat('Hełm','White',h,(0,.03,s*.25),[(0,s*1.12),(s*.45,s*.98),(s*.85,s*.4),(s*.92,s*.05)],11,.016)
 else:
  lat('Hełm','White',h,(0,0,-s*.8),[(0,s*.86),(s*.4,s*1.04),(s*1.3,s*1.02),(s*1.8,s*.6),(s*1.95,s*.06)],11,.018);box('Szpara','Dark',h,(0,-s*.98,s*.08),(s*1.2,s*.2,s*.2),line=0,bev=.01)
  for q in (-1,1):ball('Blask','Sun',h,(q*s*.32,-s*1.08,s*.08),(s*.13,s*.06,s*.09),0,6)
  box('Nosal','Gold',h,(0,-s*1.05,-s*.2),(s*.16,s*.16,s*1.0),line=.008,bev=.01)
 lat('Otok','Gold',h,(0,.02 if open_ else 0,s*.3),[(0,s*1.12),(s*.16,s*1.1)],11,.009,smooth=False)
 if plume:prism('Grzebień','Team',h,[(-.02,0),(.08,.18),(.24,.2),(.36,.06),(.34,-.14),(.24,.02)],-.03,.03,(0,.0,s*.95),(0,0,rad(90)),.013)
 if wing:
  for q in (-1,1):
   for i in range(3):spike(h,(q*s*1.0,.03,s*(.1+.25*i)),.26+.05*i,.045,(rad(-20),q*(.9-.22*i),0),'Gold',.01,5)
def shield(l,w=.22,h=.3,big=False):
 P=[(-w,h),(0,h*1.18),(w,h),(w*.96,-h*.2),(0,-h*1.2),(-w*.96,-h*.2)]
 prism('Obręcz','Gold',l,P,-.12,-.06,line=.017);prism('Pole','Team',l,[(x*.82,z*.84) for x,z in P],-.14,-.1,line=0);sun(l,(0,-.15,h*.12),w*.55)
 if big:
  for q in (-1,1):prism('Szkło','GlassB',l,[(q*w*.2,h*.6),(q*w*.62,h*.62),(q*w*.6,h*.2)][::q],-.15,-.13,line=0);prism('Szkło','GlassR',l,[(q*w*.18,-h*.4),(q*w*.56,-h*.12),(q*w*.2,-h*.8)][::q],-.15,-.13,line=0)
def sword(p,l=.6,w=.06):
 rod('Rękojeść','Boot',p,(0,0,-.13),(0,0,.07),.03,.01,6);ball('Głowica','Gold',p,(0,0,-.15),.045,.009,7);box('Jelec','Gold',p,(0,0,.09),(.26,.07,.05),line=.01,bev=.01);prism('Klinga','White',p,[(-w,0),(w,0),(w*.85,l*.82),(0,l),(-w*.85,l*.82)],-.02,.02,(0,0,.11),line=.013);prism('Zbrocze','Sun',p,[(-w*.25,.04),(w*.25,.04),(0,l*.8)],-.028,.028,(0,0,.11),line=0)

# ── Giermek ───────────────────────────────────────────────────────────────
def b_giermek(r):
 c,h=knight(r,.23,.98,.19,.12,.84,False);helm(h,.185,False,open_=True)
 p=arm(c,'P',(-.33,-.18,.54),.22,.055,.07,'White');p.rotation_euler.x=.4;sword(p,.5,.05);l=arm(c,'L',(.32,-.2,.54),.22,.055,.07,'White');shield(l,.17,.21)
unit('Giermek',b_giermek,both(walk(.12,.18,.06),hits(1.35)))

# ── Oszczepniczka ─────────────────────────────────────────────────────────
def javelin(p,k='Gold',l=1.1):
 rod('Drzewce','Wood',p,(0,l*.5,0),(0,-l*.45,0),.028,.011,6);lat('Grot',k,p,(0,-l*.43,0),[(0,.035),(.06,.07),(.3,.004)],5,.012,(rad(90),0,0),False);ball('Obciążnik','Gold',p,(0,-l*.36,0),.05,.009,7)
def b_oszczep(r):
 c,h=knight(r,.22,1.0,.19,.12,.84);face(h,.18,'Skin','Thatch');lat('Diadem','Gold',h,(0,0,.06),[(-.015,.187),(.035,.183)],11,.009,smooth=False);sun(h,(0,-.18,.12),.075,line=.007);path(h,[(0,.16,.06),(0,.3,-.06),(0,.34,-.3),(0,.3,-.5)],'Thatch',.09,.03,.013,7)
 p=arm(c,'P',(-.34,-.1,.82),.18,.055,.068,'White');javelin(p);p.rotation_euler.x=.08
 for i in (-1,0,1):rod('Zapas','Wood',c,(.1+.05*i,.24,.3),(.22+.08*i,.27,1.22),.02,.009,5);spike(c,(.22+.08*i,.27,1.2),.18,.035,(rad(0),.1,0),'Gold',.009,5)
 l=arm(c,'L',(.31,-.2,.54),.22,.052,.066,'White');lat('Puklerz','Gold',l,(0,-.08,0),[(0,.17),(.03,.16),(.06,.05)],12,.013,(rad(90),0,0),False);lat('Pole','Team',l,(0,-.1,0),[(0,.13),(.025,.11)],12,0,(rad(90),0,0),False)
def throw(N,t,k,hit):
 p=N['Dłoń.P'];u,q=max(-k,0),max(k,0)
 if hit:N['Ciało'].rotation_euler.z+=-.5*u+.4*q;p.location.y+=.3*u-.4*q;p.location.z+=.12*u;p.rotation_euler.x+=-.2*u+.25*q
 else:p.location.y+=.05*sin(t);N['Dłoń.L'].location.y-=.06*sin(t)
unit('Oszczepniczka',b_oszczep,both(walk(.12,.17,.06),throw))

# ── Brat Młotnik ──────────────────────────────────────────────────────────
def b_mlotnik(r):
 c,h=knight(r,.38,1.24,.22,.21,1.08,True,(.15,.22,.12));helm(h,.21)
 for q in (-1,1):sun(c,(q*.46,-.18,1.03),.09,line=.008)
 p=arm(c,'P',(-.52,-.22,.72),.34,.1,.11,'White');p.rotation_euler.x=.25;rod('Trzonek','Wood',p,(0,0,-.5),(0,0,.66),.045,.014,7);box('Obuch','White',p,(0,0,.76),(.62,.32,.34),line=.021,bev=.06)
 for q in (-1,1):box('Okucie','Gold',p,(q*.25,0,.76),(.09,.36,.38),line=.013,bev=.02)
 sun(p,(0,-.17,.76),.13);spike(p,(0,0,.92),.16,.05,k='Gold');arm(c,'L',(.46,-.24,.7),.34,.1,.11,'White')
unit('Mlotnik',b_mlotnik,both(walk(.09,.16,.05,.1),hits(1.35)))

# ── Kantorka: śpiewa z księgi, nad nią świeci witraż ──────────────────────
def b_kantorka(r):
 c=root('Ciało',(0,0,0),r);robe(c,'White','Gold',.96,.38);prism('Stuła','Team',c,[(-.1,0),(.1,0),(.12,-.6),(0,-.7),(-.12,-.6)],-.3,-.24,(0,-.03,.84),(rad(-10),0,0),.012);sun(c,(0,-.36,.4),.085,rot=(rad(-10),0,0),line=.007)
 lat('Pelerynka','Team',c,(0,.02,0),[(.62,.35),(.68,.35),(.84,.27),(.94,.16)],12,.016,smooth=False)
 h=root('Głowa',(0,-.03,1.08),c);face(h,.18,'Skin','PetalB');ball('Usta','Dark',h,(0,-.17,-.08),(.04,.025,.045),0,7)
 # Witrażowa aureola
 for i in range(8):a=i*pi/4+pi/8;w=.3;k=('GlassR','GlassB','Sun','GlassG')[i%4];prism('Szkło',k,h,[(cos(a+q*w)*R,sin(a+q*w)*R) for q,R in ((-1,.24),(1,.24),(1,.42),(-1,.42))],-.015,.015,(0,.14,.08),line=.012)
 ring(h,(0,.14,.08),.44,.02,'Gold',.01,16);ring(h,(0,.14,.08),.23,.015,'Gold',.008,14)
 p=arm(c,'P',(-.38,-.2,.62),.2,.05,.065,'Skin','White');rod('Berło','Gold',p,(0,0,-.4),(0,0,.4),.028,.011,6);sun(p,(0,0,.54),.17);
 l=arm(c,'L',(.34,-.28,.62),.2,.05,.065,'Skin','White')
 for q in (-1,1):box('Karta','Light',l,(q*.1,-.07,.07),(.2,.24,.03),(rad(28),q*.22,0),.011,.005)
 box('Okładka','Team',l,(0,-.06,.035),(.44,.27,.025),(rad(28),0,0),.012,.005)
unit('Kantorka',b_kantorka,both(walk(bob=.03),cast))

# ── Witrażowy Lew ─────────────────────────────────────────────────────────
def b_lew(r):
 c=root('Ciało',(0,0,.2),r);ball('Zad','Gold',c,(0,.4,.4),(.21,.26,.21),.02,11);ball('Pierś','Gold',c,(0,-.06,.44),(.25,.32,.26),.021,11);lat('Napierśnik','Team',c,(0,-.2,.42),[(0,.24),(.1,.22),(.18,.1)],11,.014,(rad(84),0,0),False);sun(c,(0,-.41,.42),.09,line=.007)
 h=root('Głowa',(0,-.4,.66),c)
 for i in range(10):a=i*pi/5;k=('GlassR','Sun','GlassB','Sun')[i%4];prism('Grzywa',k,h,[(cos(a-.3)*.17,sin(a-.3)*.17),(cos(a+.3)*.17,sin(a+.3)*.17),(cos(a)*.4,sin(a)*.4)],-.03,.05,(0,.06,.02),line=.012)
 ball('Łeb','Gold',h,(0,-.02,0),(.19,.18,.18),.018,11);ball('Pysk','Lion',h,(0,-.17,-.06),(.11,.09,.08),.013,9);ball('Nos','Dark',h,(0,-.26,-.03),(.04,.02,.03),0,6);eyes(h,.08,-.17,.05,.035)
 def w(g,q):
  o=root('Szkło-puste',(0,0,0),g);o.rotation_euler=(rad(-74),0,q*.12)
  K=('GlassB','GlassR','Team','Sun','GlassB')
  for i in range(5):
   a0=.62-.24*i;a1=.62-.24*(i+1)+.02;R=1.12-.09*i;P=[(q*.1*cos(a0),.1*sin(a0)),(q*R*cos(a0),R*sin(a0)),(q*R*.97*cos((a0+a1)/2),R*1.03*sin((a0+a1)/2)),(q*R*cos(a1),R*sin(a1)),(q*.1*cos(a1),.1*sin(a1))]
   prism('Szkło',K[i],o,P if q<0 else P[::-1],-.014,.014,line=.013)
  rod('Rama','Gold',o,(0,0,.02),(q*1.12*cos(.63),0,1.12*sin(.63)),.034,.011,6,.018)
 wings(c,w,.16,.56)
 path(c,[(0,.6,.44),(0,.82,.5),(0,.98,.7)],'Gold',.045,.03,.012,6);prism('Kita','GlassR',c,[(0,0),(.09,.1),(0,.28),(-.09,.1)],-.03,.03,(0,.98,.68),line=.012)
 for i,y in enumerate((-.18,.46)):
  for q,n in ((-1,'P'),(1,'L')):g=root('Łapa%d.%s'%(i,n),(q*.15,y,.24),c);rod('Łapa','Gold',g,(0,.02,.06),(0,-.06,-.18),.075,.014,7);ball('Łapa','Lion',g,(0,-.1,-.2),(.085,.11,.06),.012,7)
def p_lion(N,t,k,hit):
 fly(N,t,k,hit,.5,2)
 for i in range(2):
  for n in 'PL':g=N['Łapa%d.%s'%(i,n)];g.rotation_euler.x+=.3*sin(t+i*2+(n=='L'))-(1.0*max(k,0) if i==0 else 0);g.location.y-=.14*max(k,0)*(i==0)
unit('Witrazowy-Lew',b_lew,p_lion)

# ── Brat Seweryn: bohater z tarczą jak brama ──────────────────────────────
def b_seweryn(r):
 c,h=knight(r,.36,1.24,.22,.19,1.08,True,(.14,.21,.11));helm(h,.215,True,True);sun(c,(0,.3,1.4),.46,n=12,line=.013)
 p=arm(c,'P',(-.5,-.2,.7),.32,.085,.1,'White');p.rotation_euler.x=.35;sword(p,.82,.075);l=arm(c,'L',(.36,-.34,.62),.32,.085,.1,'White');shield(l,.36,.48,True)
unit('Seweryn',b_seweryn,both(walk(.09,.16,.05),hits(1.35)))

# ── Siostra Mira: bohaterka z łukiem słońca ───────────────────────────────
def b_mira(r):
 c=root('Ciało',(0,0,0),r);feet(r,.13,(.095,.16,.08),'Gold','White',.34);torso(c,'White',.26,.36,.98,'Gold');skirt(c,'Team',.6,.27,.42,wave=.1);sun(c,(0,-.235,.8),.12)
 for q in (-1,1):spike(c,(q*.28,.02,.88),.24,.09,(0,q*1.0,0),'Gold',.012,5)
 cape(c,.96,.28,.8,.19,-.18);h=root('Głowa',(0,-.03,1.16),c);face(h,.19,'Skin','Flame');sun(h,(0,.12,.12),.36,n=10,core='Gold');path(h,[(0,.18,.06),(.04,.34,-.12),(-.04,.38,-.4),(.03,.32,-.62)],'Flame',.1,.02,.014,7);lat('Diadem','Gold',h,(0,0,.07),[(-.015,.197),(.04,.193)],11,.009,smooth=False)
 l=arm(c,'L',(.34,-.32,.74),.24,.055,.07,'Skin','White');bow(l,'Gold',.038,.56,'Sun',.24,.013)
 for z in (-1,1):ball('Szkło','GlassR' if z>0 else 'GlassB',l,(0,-.2,z*.34),.055,.009,8)
 p=arm(c,'P',(-.28,-.2,.74),.24,.055,.07,'Skin','White');rod('Promień','Sun',p,(.06,.1,.02),(.34,-.6,.02),.022,.008,6);ball('Grot','Light',p,(.35,-.62,.02),(.05,.08,.05),.009,6)
unit('SiostraMira',b_mira,both(walk(.11,.17,.05,.05),shoot))
