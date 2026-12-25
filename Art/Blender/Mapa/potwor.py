# Prastary, strażnik środka mapy:  blender -b -P Art/Blender/Mapa/potwor.py
# Kamienny olbrzym porośnięty mchem. Niczyi ma jasne płyty, a po stronie zwycięzcy przybierają jego barwę.
import sys,os
H=os.path.dirname(os.path.abspath(__file__));sys.path[:0]=[os.path.join(H,'..'),os.path.join(H,'../Demony')]
sys.argv=sys.argv[:1]+['--','prastary']  # generator demonów daje tylko narzędzia, sam niczego nie rysuje
import random,jednostki as J
from jednostki import *
J.D=H
R=random.Random(7)
def rock(n,o,p,s,k='Rock',line=.02):return stone(n,k,o,p,s,R,line,R.uniform(0,3),2)
def antler(h,s):
 a=V((s*.2,.05,.22));q=[a,a+V((s*.3,.05,.22)),a+V((s*.42,.02,.55)),a+V((s*.34,-.02,.86))]
 for i in range(3):rod('Poroże','Bark',h,q[i],q[i+1],.085-.02*i,.014,7,.065-.02*i)
 for i,d in ((1,(.3,-.04,.1)),(2,(.27,-.04,.2)),(2,(-.17,-.05,.24))):rod('Odnoga','Bark',h,q[i],q[i]+V((s*d[0],d[1],d[2])),.045,.011,6,.012)
 for i in (2,3):ball('Liście','Leaf',h,q[i]+V((s*.05,0,.04)),(.13,.12,.09),.012,7)
def b_prastary(r):
 c=root('Ciało',(0,0,0),r)
 rock('Brzuch',c,(0,.02,.78),(.52,.45,.5),'RockB');rock('Pierś',c,(0,.03,1.3),(.72,.52,.52))
 ball('Mech na grzbiecie','Moss',c,(0,.2,1.58),(.62,.42,.27),.018,11)
 for x,y,z,s in ((-.3,.34,1.8,.13),(.16,.42,1.78,.17),(.4,.24,1.72,.1)):lat('Grzyb','Stem',c,(x,y,z-.04),[(0,s*.35),(s,s*.3)],7,.009);lat('Kapelusz','PetalB',c,(x,y,z+s*.7),[(0,s),(s*.35,s*.8),(s*.7,.02)],9,.011)
 # Runa na piersi i pęknięcia świecą bursztynem.
 prism('Runa','Gold',c,[(0,.24),(.15,.0),(0,-.24),(-.15,.0)],-.56,-.42,(0,0,1.28),line=.012);prism('Rdzeń','Flame',c,[(0,.14),(.08,.0),(0,-.14),(-.08,.0)],-.59,-.5,(0,0,1.28),line=0)
 lat('Pnącza','Root',c,(0,.02,.88),[(-.05,.54,.47),(.05,.56,.49)],12,.014,(.12,.1,0),False,wob=lambda i,j:1+.05*(i%2))
 for i in range(6):a=-pi/2+(i-2.5)*.42;prism('Liść','Leaf',c,[(-.08,0),(0,.05),(.08,0),(0,-.27)],-.02,.02,(cos(a)*.57,sin(a)*.5+.02,.84),(0,0,a+pi/2),.01)
 for s in (-1,1):
  rock('Bark',c,(s*.74,.03,1.5),(.35,.34,.29));ball('Płyta','Team',c,(s*.79,.0,1.64),(.31,.32,.19),.02,9)
  for y in (-.13,.15):spike(c,(s*.86,y,1.75),.26,.085,(0,s*.55,0),'Stone')
  g=root('Dłoń.'+('P' if s<0 else 'L'),(s*.98,-.24,.62),c)
  rod('Ramię','RockB',g,(-s*.13,.2,.72),(0,.02,.22),.17,.018,8,.2);rock('Przedramię',g,(0,0,.16),(.26,.26,.3));lat('Obręcz','Team',g,(0,0,.24),[(0,.275),(.13,.28)],10,.014,smooth=False)
  rock('Pięść',g,(0,-.05,-.16),(.29,.3,.25),'RockB')
  for i in (-1,0,1):ball('Palec','Rock',g,(i*.15,-.3,-.2),(.085,.1,.1),.012,7)
  f=root('Stopa.'+('P' if s<0 else 'L'),(s*.34,0,.16),r);rock('Stopa',f,(0,-.05,0),(.27,.33,.2),'RockB');rod('Noga','Rock',f,(0,.02,.05),(-s*.05,.02,.42),.22,.016,8,.25);ball('Mech','Moss',f,(0,-.12,.13),(.18,.16,.07),.011,8)
 h=root('Głowa',(0,-.36,1.68),c);rock('Czerep',h,(0,0,.02),(.33,.31,.31));rock('Szczęka',h,(0,-.13,-.19),(.27,.22,.13),'RockB')
 box('Brew','RockB',h,(0,-.27,.12),(.5,.14,.1),(.25,0,0),.014);eyes(h,.13,-.3,.02,.066,'Flame',-.3)
 for s in (-1,1):antler(h,s);spike(h,(s*.14,-.3,-.16),.17,.04,(0,s*.1,0),'Cream')
 lat('Broda','Moss',h,(0,-.2,-.27),[(-.42,.02),(-.2,.13),(0,.17)],7,.014)
def p_prastary(N,t,k,hit):
 step(N,t,hit,k,.12,.2,.06);c=N['Ciało'];u,q=max(-k,0),max(k,0)
 for n,s in (('P',-1),('L',1)):
  g=N['Dłoń.'+n]
  # Obie pięści idą nad głowę i spadają przed siebie.
  if hit:g.location.z+=2.3*u-.28*q;g.location.y-=.15*u+.62*q;g.location.x-=s*(.45*u+.45*q);g.rotation_euler.x-=3.7*u+.75*q
  else:g.location.y+=-s*.13*sin(t);g.rotation_euler.x+=-s*.16*sin(t)
 if hit:c.rotation_euler.x+=.3*k;c.location.z+=.06*u-.1*q
unit('Prastary',b_prastary,p_prastary)
