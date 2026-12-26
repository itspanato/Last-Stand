# Rozdarcie, mapa Last Stand:  blender -b -P Art/Blender/Kampania/rozdarcie.py
import sys,os
sys.path.insert(0,os.path.dirname(os.path.abspath(__file__)))
from wspolne import *
start()
L.PAL.update(Lupek='2c2838 4a4460 756d8e',LupekB='3a3040 5f5068 8d7c94',Jasny='6a5f78 9a8dab cbbfd6',Fiolet='6a1fa8 a944e6 e09aff',Rdzen='b04cf0 e6a4ff ffffff',Roza='a8226e e6489e ff9ed0',Czern='120a1c 1e1230 33204c',Blade='7a7088 aea3b8 ded6e4',Lisc='8a2a6e c2479a f08cc8',LiscB='5a2f8a 8650bc b98ae6',Trawa='4f4a6a 7a7396 a9a2c4')

def ribbon(o,pts,w,z,k):
 P2=[]
 for i,p in enumerate(pts):
  a=V(pts[max(0,i-1)]);d=V(pts[min(len(pts)-1,i+1)]);n=(d-a).normalized();t=w*(1 if 0<i<len(pts)-1 else .1);c=V(p);P2+=[V((c.x+n.y*t,c.y-n.x*t,z)),V((c.x-n.y*t,c.y+n.x*t,z))]
 mk('Pęknięcie',mesh('Pęknięcie',P2,[(i*2,i*2+2,i*2+3,i*2+1) for i in range(len(pts)-1)],False),k,o,line=0)
def seam(o,pts,w):
 ribbon(o,pts,w*1.7,.018,'Czern');ribbon(o,pts,w,.03,'Fiolet');ribbon(o,pts,w*.4,.042,'Rdzen')
def crystal(o,x,y,h,r,lean=0,turn=0,k='Fiolet',z=-.05):
 lat('Kryształ',k,o,(x,y,z),[(0,r*.72),(h*.62,r),(h,r*.05)],6,.022,(0,lean,turn),False)
 lat('Rdzeń','Rdzen',o,(x-r*.1,y-r*.62,z+h*.18),[(0,r*.18),(h*.3,r*.3),(h*.52,r*.04)],5,0,(0,lean,turn),False)
o=asset('Rozdarcie-Krysztal-A');q=rn(3)
for x,y,h,r,l in [(0,.1,2.5,.34,.05),(.5,-.05,1.65,.25,.42),(-.48,0,1.8,.27,-.38),(.18,-.42,1.0,.19,.2),(-.25,-.46,.8,.17,-.3)]:crystal(o,x,y,h,r,l,q.random()*2)
patch(o,'Czern',0,-.05,1.0,.7,q,.004,12)
o=asset('Rozdarcie-Krysztal-B');q=rn(5)
for x,y,h,r,l in [(.1,0,1.7,.28,.28),(-.34,-.05,1.25,.23,-.35),(.42,-.3,.75,.16,.5)]:crystal(o,x,y,h,r,l,q.random()*2,'Roza')
patch(o,'Czern',0,-.05,.75,.5,q,.004,12)
o=asset('Rozdarcie-Krysztal-Maly');q=rn(7)
for x,y,h,r,l in [(0,0,.75,.15,.12),(.24,-.08,.5,.11,.5),(-.22,-.05,.45,.11,-.45)]:crystal(o,x,y,h,r,l,q.random()*2)
# Skała wyrwana z ziemi: wisi nad krawędzią, a pod nią świeci szczelina.
def isle(name,seed,r,z,tall):
 o=asset(name);q=rn(seed);N=11;w=[[q.uniform(.85,1.14) for _ in range(N)] for _ in range(5)]
 lat('Wyspa','Lupek',o,(0,0,z),[(-r*1.35,r*.08),(-r*.8,r*.42),(-r*.3,r*.82),(0,r)],N,.034,smooth=False,wob=lambda i,j:w[j][i])
 lat('Darń','Trawa',o,(0,0,z-.02),[(0,r*1.02),(.12,r*.98),(.2,r*.8)],N,.024,smooth=False,wob=lambda i,j:w[3][i])
 for x,y,h,c in [(-.3*r,.1*r,tall,.2),(.22*r,-.1*r,tall*.7,.16),(.45*r,.25*r,tall*.45,.12)]:crystal(o,x,y,h,c,q.uniform(-.25,.25),q.random()*2,z=z+.12)
 seam(o,[(-r*.9,-.1,0),(-r*.3,.12,0),(r*.25,-.08,0),(r*.9,.1,0)],.13)
isle('Rozdarcie-Wyspa-A',11,1.35,2.5,1.3);isle('Rozdarcie-Wyspa-B',13,.85,1.7,.8)
def cracks(name,seed,arms,r):
 o=asset(name);q=rn(seed)
 for i in range(arms):
  a=2*pi*i/arms+q.uniform(-.35,.35);p=[(0,0,0)]
  for j in range(1,5):a+=q.uniform(-.6,.6);l=p[-1];s=r/4*q.uniform(.8,1.15);p.append((l[0]+cos(a)*s,l[1]+sin(a)*s*.8,0))
  seam(o,p,.075*r/1.3)
cracks('Rozdarcie-Szczelina-A',17,4,1.7);cracks('Rozdarcie-Szczelina-B',19,3,1.15)
o=asset('Rozdarcie-Plyta');q=rn(23)   # płyta gruntu wypchnięta przez wstrząs
for x,y,r,h,k in [(-.55,.2,.75,1.15,'LupekB'),(.35,.05,.82,.8,'Lupek'),(1.15,-.2,.5,.45,'LupekB'),(-1.2,-.15,.5,.5,'Lupek')]:block(o,x,y,r,h,k,q,'Trawa',7,ry=r*.8,lean=.22)
seam(o,[(-1.7,-.75,0),(-.7,-.62,0),(.3,-.8,0),(1.6,-.68,0)],.09)
o=asset('Rozdarcie-Iglica');q=rn(29)
for x,y,r,h,l in [(0,.1,.55,2.7,.12),(.55,-.15,.4,1.6,.2),(-.5,-.1,.38,1.35,.2)]:block(o,x,y,r,h,'Lupek' if h>2 else 'LupekB',q,None,6,lean=l)
seam(o,[(-.7,-.6,0),(0,-.5,0),(.75,-.62,0)],.07)
o=asset('Rozdarcie-Glazy');q=rn(31)
for x,y,a,c,h in [(0,.1,.66,.54,.6),(.74,-.18,.4,.35,.38),(-.64,-.22,.42,.36,.4),(.18,-.62,.24,.2,.2)]:stone('Głaz','Lupek' if a>.5 else 'LupekB',o,(x,y,h*.24),(a,c,h),q,.026,q.random()*3)
# Ruiny dawnej osady, którą ziemia już pochłonęła.
o=asset('Rozdarcie-Luk');q=rn(37)
for s,h in ((-1,2.6),(1,1.7)):
 box('Cokół','Jasny',o,(s*1.35,0,.18),(.95,.85,.4),line=.026)
 for i in range(int(h/.45)):box('Blok','Jasny' if i%2 else 'Blade',o,(s*1.35+q.uniform(-.05,.05),q.uniform(-.03,.03),.58+i*.45),(.66,.6,.42),(0,0,q.uniform(-.07,.07)),.022,.04)
 box('Runa','Fiolet',o,(s*1.35,-.34,1.05),(.14,.05,.5),line=0)
for x,z,a in ((-1.05,3.05,-.5),(-.5,3.42,-.2)):box('Łuk','Blade',o,(x,0,z),(.62,.56,.42),(0,a,0),.022,.04)
for x,z,a in ((.2,2.9,.5),(.75,2.35,1.0)):box('Odłamek','Jasny',o,(x,.05,z),(.5,.5,.36),(.3,a,.2),.02,.04)
o=asset('Rozdarcie-Kolumna');q=rn(41)
box('Cokół','Jasny',o,(0,0,.14),(1.05,.95,.3),line=.024);lat('Trzon','Blade',o,(0,0,.28),[(0,.36),(.9,.32),(1.7,.33)],10,.024,(0,.09,0),False,lambda i,j:1+(.18*(i%3-1) if j==2 else 0))
lat('Trzon','Blade',o,(.95,-.4,.3),[(0,.3),(1.1,.3)],10,.022,(0,1.5,.5),False);seam(o,[(-.8,-.55,0),(0,-.62,0),(.7,-.85,0)],.07)
o=asset('Rozdarcie-Ruina');q=rn(43)
for x,h,l in ((-1.4,1.9,-.06),(-.7,1.3,.04),(0,.7,-.05),(.75,1.1,.08),(1.45,2.2,.1)):box('Mur','Blade' if h>1.2 else 'Jasny',o,(x,.1,h/2),(.72,.5,h),(0,l,0),.026,.05)
for x,y in ((.2,-.65),(-.9,-.6),(1.1,-.7)):stone('Gruz','Jasny',o,(x,y,.1),(.3,.24,.22),q,.02,q.random()*3)
box('Belka','Trunk',o,(-.3,-.35,.75),(2.0,.16,.16),(0,.55,.2),.02);seam(o,[(-1.8,-.95,0),(-.6,-.85,0),(.4,-1.05,0),(1.8,-.9,0)],.09)
def tree(name,h,seed,k,blobs):
 o=asset(name);q=rn(seed);p=[V((0,0,0)),V((.14,0,h*.34)),V((-.12,.03,h*.62)),V((.12,0,h*.86))]
 for i,(a,d) in enumerate(zip(p,p[1:])):rod('Pień','Blade',o,a,d,.17-.035*i,.02,7,.135-.035*i)
 crown(o,blobs,k)
tree('Rozdarcie-Drzewo-A',2.7,3,'Lisc',[(0,0,2.5,.74),(.6,-.1,2.05,.52),(-.6,0,2.1,.55)]);tree('Rozdarcie-Drzewo-B',2.3,5,'LiscB',[(.05,0,2.1,.68),(-.48,-.1,1.7,.46)])
o=asset('Rozdarcie-Kikut');p=[V((0,0,0)),V((.12,0,.7)),V((-.05,0,1.3))]
for i,(a,d) in enumerate(zip(p,p[1:])):rod('Pień','Blade',o,a,d,.19-.05*i,.022,7,.14-.05*i)
for s,z in ((1,.8),(-1,1.05)):rod('Konar','Blade',o,V((0,0,z)),V((s*.55,-.1,z+.45)),.07,.018,5,.03)
o=asset('Rozdarcie-Trawa')
for i in range(9):a=2*pi*i/9;blades(o,'Trawa' if i%3 else 'Lisc',[(cos(a)*.06,sin(a)*.06,cos(a)*.38,sin(a)*.32,.24+.15*(i%2))],.065)
def wall(name,seed,h):
 o=asset(name);q=rn(seed)
 for x,y,r,t in [(-1.65,.1,.62,.95),(-.95,-.2,.56,.72),(-.35,.16,.68,1.08),(.4,-.18,.6,.8),(1.0,.14,.66,1.0),(1.7,-.08,.58,.86)]:block(o,x,y,r,h*t,'Lupek' if q.random()>.35 else 'LupekB',q,'Trawa',7,ry=r*.95,ch=.1)
 if seed%2:crystal(o,-.62,-.5,h*.7,.2,-.2);crystal(o,.72,-.6,h*.5,.16,.3)
wall('Rozdarcie-Urwisko',47,1.9);wall('Rozdarcie-Urwisko-B',48,2.2)
massif(asset('Rozdarcie-Grzbiet'),[(-3.0,0,1.9,2.7),(-1.0,.2,2.0,3.9),(1.2,-.1,1.9,2.9),(3.2,.1,1.8,3.4)],61,None,'Lupek')
# Popękane dno skrzyżowania, promień 1. Gra rozciąga je po każdym trzęsieniu.
o=asset('Rozdarcie-Otchlan');q=rn(53);N=34;w=[1+.05*sin(i*1.7)+.05*sin(i*3.1+1) for i in range(N)]
for k,r,z in (('Czern',1.05,0),('Fiolet',.985,.004),('Rdzen',.55,.0065)):lat('Dno',k,o,(0,0,z),[(0,r),(.0025,r*.995)],N,0,wob=lambda i,j:w[i])
for i in range(46):
 # Kry skalne z jasnymi szparami między nimi.
 a=i*2.39996;r=.93*math.sqrt((i+.5)/46);s=.118*(1.1-.12*r);wob=[q.uniform(.84,1.1) for _ in range(6)];lat('Kra','Czern' if i%4==0 else 'Lupek' if i%2 else 'LupekB',o,(cos(a)*r,sin(a)*r,.0095),[(0,s),(.012,s*.9)],6,.003,(0,0,a),False,lambda i,j:wob[i])
finish('Rozdarcie-01')
