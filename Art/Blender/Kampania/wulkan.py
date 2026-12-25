# Wulkan, mapa Last Stand:  blender -b -P Art/Blender/Kampania/wulkan.py
import sys,os
sys.path.insert(0,os.path.dirname(os.path.abspath(__file__)))
from wspolne import *
start()

def seam(o,pts,w,z=.03,k='Zar',core=True):
 # Świecąca szczelina: wstążka przy ziemi, w środku jaśniejsza.
 for kk,ww,zz in ((k,w,z),(core if isinstance(core,str) else 'Flame',w*.42,z+.012)) if core else ((k,w,z),):
  P2=[]
  for i,p in enumerate(pts):
   a=V(pts[max(0,i-1)]);d=V(pts[min(len(pts)-1,i+1)]);n=(d-a).normalized();t=ww*(1 if 0<i<len(pts)-1 else .12);c=V(p);P2+=[V((c.x+n.y*t,c.y-n.x*t,zz)),V((c.x-n.y*t,c.y+n.x*t,zz))]
  mk('Żar',mesh('Żar',P2,[(i*2,i*2+2,i*2+3,i*2+1) for i in range(len(pts)-1)],False),kk,o,line=0)
def cone(o,r,h,mouth,seed,line=.05,streams=()):
 # Stożek z kraterem. Strumienie to ściany pokryte lawą.
 q=rn(seed);N=20;prof=[(0,r),(h*.22,r*.74),(h*.5,r*.48),(h*.78,r*.29),(h,mouth)];pts=[];w=[[q.uniform(.9,1.1) for _ in range(N)] for _ in prof]
 for j,(z,x) in enumerate(prof):
  for i in range(N):a=2*pi*i/N;s=x*w[j][i];pts.append(V((s*cos(a),s*sin(a)*.86,z+(q.uniform(-.14,.14)*h*.12 if j else 0)-(.0 if j else .05))))
 G={}
 for j in range(len(prof)-1):
  for i in range(N):
   a=j*N+i;c=j*N+(i+1)%N;hot=any((i==s or (i==s+1 and j<wide)) and j>=low for s,low,wide in streams)
   k='Magma' if hot else 'Bazalt' if (i+j)%5 else 'BazaltB';G.setdefault(k,[]).append((a,c,c+N,a+N))
 for k,fs in G.items():
  used=sorted({v for f in fs for v in f});at={v:i for i,v in enumerate(used)};mk('Stok '+k,mesh('Stok',[pts[v] for v in used],[tuple(at[v] for v in f) for f in fs],False),k,o,line=line if k!='Magma' else .02)
 lat('Krater','Magma',o,(0,0,h-.18),[(0,mouth*.95),(.05,mouth*.95)],N,.0);lat('Krater','Flame',o,(0,0,h-.1),[(0,mouth*.55),(.05,mouth*.5)],12,.0)
o=asset('Wulkan-Stozek-A');cone(o,4.4,5.6,1.05,3,streams=[(14,0,2),(17,2,0),(11,1,1)])
q=rn(5)
for x,y,r,h in [(-3.6,-1.4,.7,.9),(3.5,-1.6,.8,1.1),(1.6,-3.2,.5,.6)]:block(o,x,y,r,h,'Bazalt',q,None,6)
o=asset('Wulkan-Stozek-B');cone(o,3.0,3.5,.72,8,.045,streams=[(13,1,2),(16,2,0)])
massif(asset('Wulkan-Grzbiet'),[(-3.0,0,2.0,2.5),(-1.0,.2,2.1,3.3),(1.2,-.1,2.0,2.7),(3.2,.1,1.9,3.0)],61,None,'Bazalt')
o=asset('Wulkan-Slupy');q=rn(7)   # sześciokątne słupy bazaltu
for x,y,h in [(0,.35,2.6),(.52,.2,2.0),(-.5,.25,2.2),(.26,-.22,1.5),(-.26,-.2,1.75),(.78,-.25,.95),(-.78,-.2,1.1),(0,-.62,.8),(.5,-.64,.45),(-.52,-.62,.55)]:
 lat('Słup','Bazalt' if h>1 else 'BazaltB',o,(x,y,-.05),[(0,.31),(h,.29)],6,.024,(0,0,rad(30)),False)
o=asset('Wulkan-Glazy');q=rn(11)
for x,y,a,c,h in [(0,.1,.68,.56,.6),(.75,-.2,.42,.36,.38),(-.66,-.22,.44,.38,.42),(.2,-.64,.26,.22,.2)]:stone('Głaz','Bazalt' if a>.5 else 'BazaltB',o,(x,y,h*.24),(a,c,h),q,.026,q.random()*3)
o=asset('Wulkan-Glaz-Zar');q=rn(13)
patch(o,'Zar',0,-.05,1.0,.72,q,.004,14,.012,.0,.16);patch(o,'Magma',0,-.05,.86,.55,q,.012,14,.012,0,.16)
for x,y,a,c,h in [(0,.05,.62,.5,.66),(.6,-.2,.32,.28,.32),(-.55,-.18,.34,.3,.36)]:stone('Głaz','Skorupa',o,(x,y,h*.26),(a,c,h),q,.026,q.random()*3)
def cracks(name,seed,arms,r):
 o=asset(name);q=rn(seed);patch(o,'Skorupa',0,0,r*.8,r*.56,q,.002,15,.012,0,.2)
 for i in range(arms):
  a=2*pi*i/arms+q.uniform(-.3,.3);p=[(0,0,0)];
  for j in range(1,4):a+=q.uniform(-.5,.5);l=p[-1];s=r/3*q.uniform(.8,1.1);p.append((l[0]+cos(a)*s,l[1]+sin(a)*s*.75,0))
  seam(o,p,.1*r/1.4,.022,'Magma','Zar')
cracks('Wulkan-Szczelina-A',17,5,1.5);cracks('Wulkan-Szczelina-B',19,4,1.0)
o=asset('Wulkan-Obsydian');q=rn(23)
for x,y,h,l in [(0,.05,1.5,.08),(.36,-.05,1.0,.35),(-.34,0,1.1,-.32),(.12,-.32,.65,.15),(-.2,-.35,.5,-.25)]:lat('Odłamek','Obsydian',o,(x,y,-.05),[(0,.17),(h*.68,.2),(h,.02)],5,.02,(q.uniform(-.1,.15),l,q.random()*3),False)
o=asset('Wulkan-Komin');q=rn(29)   # wyziew siarki
lat('Komin','BazaltB',o,(0,0,0),[(0,.85),(.4,.55),(.95,.34),(1.05,.38)],9,.028,smooth=False,wob=lambda i,j:1+.1*sin(i*2.7+j));lat('Siarka','Siarka',o,(0,0,.86),[(0,.37),(.22,.42),(.27,.3)],9,.016,smooth=False,wob=lambda i,j:1+.1*sin(i*2.7+3));lat('Otwór','Dark',o,(0,0,1.1),[(0,.28),(.05,.28)],9,0)
patch(o,'Siarka',.6,-.55,.34,.22,q,.01,10,.02,.01,.2);patch(o,'Siarka',-.62,-.4,.26,.17,q,.01,10,.02,.01,.2)
def burnt(name,h,seed,n,ember):
 o=asset(name);q=rn(seed);p=[V((0,0,0)),V((.08,0,h*.4)),V((-.05,.02,h*.72)),V((.1,0,h))]
 for i,(a,d) in enumerate(zip(p,p[1:])):rod('Pień','Osmalone',o,a,d,.2-.045*i,.022,7,.155-.045*i)
 for i in range(n):
  t=.42+.5*i/n;a=p[1].lerp(p[3],t);s=-1 if i%2 else 1;d=a+V((s*q.uniform(.45,.8),q.uniform(-.3,.2),q.uniform(.3,.6)))*h/2.4;rod('Konar','Osmalone',o,a,d,.075,.018,5,.045);rod('Konar','Osmalone',o,d,d+V((s*.16,-.05,.36))*h/2.4,.045,.014,5,.015)
  if ember:ball('Żar','Zar',o,d,.07,0,6)
 if ember:seam(o,[(-.1,-.2,0),(.1,-.35,0),(.32,-.4,0)],.05)
burnt('Wulkan-Drzewo-A',2.7,3,5,True);burnt('Wulkan-Drzewo-B',2.1,6,4,False)
o=asset('Wulkan-Kikut');lat('Kikut','Osmalone',o,(0,0,0),[(0,.42),(.12,.28),(.55,.24),(.72,.27)],8,.022,smooth=False,wob=lambda i,j:1+.16*(i%2));lat('Żar','Zar',o,(0,0,.7),[(0,.18),(.03,.16)],8,0)
def wall(name,seed,h):
 o=asset(name);q=rn(seed)
 for x,y,r,t in [(-1.65,.1,.62,.95),(-.95,-.2,.56,.72),(-.35,.16,.68,1.08),(.4,-.18,.6,.8),(1.0,.14,.66,1.0),(1.7,-.08,.58,.86)]:block(o,x,y,r,h*t,'Bazalt' if q.random()>.35 else 'BazaltB',q,'Popiol',7,ry=r*.95,ch=.1)
 if seed%2:
  for x,z in ((-.62,h*.75),(.72,h*.72)):box('Zaciek','Zar',o,(x,-.62,z*.5),(.2,.12,z),line=.012,bev=.04);patch(o,'Zar',x,-.8,.36,.22,q,.01,10,.02,.01,.15)
wall('Wulkan-Urwisko',31,1.9);wall('Wulkan-Urwisko-B',32,2.2)
o=asset('Wulkan-Paproc');q=rn(37)
for i in range(9):a=2*pi*i/9;blades(o,'Rdza' if i%3 else 'Autumn',[(cos(a)*.06,sin(a)*.06,cos(a)*.42,sin(a)*.36,.22+.14*(i%2))],.07)
o=asset('Wulkan-Oltarz');q=rn(41)   # prastary krąg ognia
box('Stopień','BazaltB',o,(0,0,.12),(1.9,1.5,.28),line=.024);box('Stopień','Bazalt',o,(0,.05,.36),(1.35,1.05,.26),line=.022)
lat('Misa','Rdza',o,(0,.05,.48),[(0,.2),(.2,.26),(.45,.55),(.55,.55)],10,.022,smooth=False);lat('Żar','Zar',o,(0,.05,1.0),[(0,.46),(.05,.42)],10,0)
for x,y,z,s in [(0,.05,1.05,.3),(.16,0,1.05,.2),(-.17,.02,1.05,.2)]:lat('Płomień','Flame',o,(x,y,z),[(0,s*.6),(s*.5,s*.8),(s*2.1,.02)],7,.014)
for s in (-1,1):block(o,s*1.25,.2,.3,1.5,'Bazalt',q,None,5);box('Znak','Zar',o,(s*1.25,-.12,.85),(.12,.06,.5),line=0)
# Jezioro lawy na drodze, promień 1. Gra rozciąga je do promienia zagrożenia, gdy lawa się wylewa.
o=asset('Wulkan-Lawa');q=rn(43);N=30;w=[1+.035*sin(i*1.3)+.03*sin(i*2.9+1) for i in range(N)]
for k,r,z in (('Skorupa',1.03,.0),('Zar',.985,.004),('Magma',.93,.0075)):lat('Lawa',k,o,(0,0,z),[(0,r),(.003,r*.995)],N,0,wob=lambda i,j:w[i])
for i in range(22):
 a=i*2.4;r=.92*math.sqrt((i+.6)/22);s=q.uniform(.07,.14)*(1.15-.3*r);wob=[q.uniform(.75,1.2) for _ in range(7)];lat('Kra','Skorupa' if i%3 else 'Bazalt',o,(cos(a)*r,sin(a)*r,.011),[(0,s),(.012,s*.86)],7,.004,(0,0,q.random()*3),False,lambda i,j:wob[i])
finish('Wulkan-01')
