# Wspólne części assetów kampanii. Bryły, kontur i eksport pochodzą z ls_model.py, tu są barwy trzech krain
# i kształty, z których korzysta więcej niż jedna kraina. Pliki trafiają do Assets/Kampania/Models.
import sys,os,random
sys.path.insert(0,os.path.join(os.path.dirname(os.path.abspath(__file__)),'..'))
import ls_model as L
from ls_model import *
from mathutils import noise
L.OUT=REPO+'Assets/Kampania/Models/'
L.PAL.update(
 # Góry
 Granit='4b566a 7c8899 b6bfc9',GranitB='5f5a60 948e90 c9c2bb',Snieg='a5bfd6 e2edf5 ffffff',Hala='43603a 64834a 87a35f',
 Swierk='1b4844 2b6b5b 4b957c',Lod='5fa9ca a4dbec e6faff',
 # Bagna
 Kora='332e2a 564c41 7d705c',Olsza='30502f 4f763b 7f9f4c',Mech='4f6428 7a953b a9ba57',Porost='66774f 94a671 c2cf9b',
 Ton='1c3638 28504e 38665f',Polysk='4c7a6c 5b8a78 6f9f88',Torf='3a2d26 584536 7a634b',Szuwar='586f2e 87994b bac271',Lilia='b0668c e39cbc ffd4e4',
 Ognik='5cab3d a9e85c edffb4',Stare='4b4138 736250 9c8973',Strzecha='5f5838 8e8351 b7ac74',Omszaly='5a6458 87917d b4bba0',
 # Pola
 Klos='b27f26 dfae44 f8dc7e',Sciern='a78444 cdac65 e7cf93',Gleba='573a28 7a5539 9d744f',Kapusta='4b8650 80b56d bbdc9a',
 Platki='d68a16 f5ba2e ffe37a',Pestki='3b2417 5d3920 7c5130',Topola='3b6a2e 5f9241 8fba5a',Sad='477d2c 76a83c a9cf58',
 Jablko='9c2a22 d5473a ff8468',Dynia='b5521b e6862c ffb658',Deska='7b2e24 a74636 cd6b52',Zywoplot='335d2d 55863c 86b058',
 Chaber='3550b0 5a7de0 97b4ff',Dachowka='84472b b4693c dc9359',Kreda='c3b79c eee5cd fffaea',
 # Stara kopalnia
 Ochra='7a4a2c b0764a d9a873',OchraB='8a5c3c bd8a5e e4bb8c',Darn='5d6a2c 8b9a3f b9c25c',Ruda='4a4550 716a78 9d95a0',Rdza='6b3620 9c5430 c97e4a',Miedz='8f3f24 cf7238 f3a55e',
 # Pustynia
 Piach='c9964f ecc67e fbe3a8',Wydma='d6a45c f1cf8a fdeab6',Piaskowiec='a24f2e d07a48 eda66e',PiaskowiecB='b8683c e09a5e f6c48a',Kaktus='2f6b45 4e9a5a 86c878',KaktusB='567a3a 86a851 b9cf79',Palma='3f7a34 6bad42 a6d862',Pien='7a5230 a97a48 d1a56c',Mur='b08a58 dcbd86 f5e2b4',Tkanina='2f7f8c 4fb3b8 9be0d6',Uschle='8a6a3a b8965a dcc083',
 # Wulkan
 Bazalt='28242e 453f4c 69616f',BazaltB='342a2e 574a4c 7f6d6a',Popiol='4c464c 736c70 a19a98',Zar='d8380e ff7d1c ffd650',Magma='a81f0a d8400e f2701a',Skorupa='2a1c1e 48302e 6d4a40',Obsydian='1d1730 3a2f5c 8f7cd0',Osmalone='1d1719 382d2c 5a4a44',Siarka='a88a1e dcc03a fbec86')

made=[]
def start():L.fresh();made.clear()
def asset(name):
 r=root(name,(len(made)%6*11,-(len(made)//6)*11,0));made.append(r);return r
def rn(s):return random.Random(s)
def finish(name):
 for r in made:static(r,r.name,1)
 b.context.preferences.filepaths.save_version=0
 b.ops.wm.save_as_mainfile(filepath=REPO+'Art/Blender/Kampania/'+name+'.blend')

def crown(o,blobs,k,line=.03,N=8,flat=.86):
 for x,y,h,s in blobs:ball('Korona',k,o,(x,y,h),(s,s*.95,s*flat),line,N,(0,0,x*7),(-62,-14,32,72))
def trunk(o,h,w,k='Trunk',lean=(0,0,0)):
 lat('Pień',k,o,(0,0,0),[(0,w*1.75),(.09,w*1.2),(h*.6,w*.86),(h,w*1.1)],7,.022,lean,wob=lambda i,j:1+.16*(i%2) if j==0 else 1)
def blades(o,k,pts,w,line=.0):
 for x,y,dx,dy,h in pts:
  s=V((w,0,0));a=V((x,y,0));tip=V((x+dx,y+dy,h));mid=(a+tip)/2+V((-dx*.18,0,h*.1))
  mk('Źdźbło',mesh('Źdźbło',[a-s,a+s,mid+s*.8,tip,mid-s*.8],[(0,1,2,4),(4,2,3)],False),k,o,line=0)
  mk('Źdźbło',mesh('Źdźbło',[a-s,a+s,mid+s*.8,tip,mid-s*.8],[(4,2,1,0),(3,2,4)],False),k,o,line=0)
def patch(o,k,x,y,rx,ry,q,z=.012,N=14,h=.02,line=0,rough=.12):
 # Płaska plama przy ziemi: śnieg, torf, woda, ściernisko.
 w=[1+q.uniform(-rough,rough) for _ in range(N)]
 return lat('Plama',k,o,(x,y,z),[(0,rx,ry),(h,rx*.97,ry*.97)],N,line,wob=lambda i,j:w[i])
def block(o,x,y,r,h,k,q,cap=None,N=7,line=.03,ry=None,ch=.13,z=-.05,lean=0):
 # Graniasty słup skalny z uskokiem i czapą śniegu, trawy albo mchu.
 w=[[q.uniform(.86,1.13) for _ in range(N)] for _ in range(4)];s=(ry or r)/r;t=q.uniform(.38,.62);turn=q.uniform(0,pi)
 pr=[(0,r*1.1),(h*t,r*1.0),(h*t+.05,r*.9),(h,r*.82)]
 a=root('Słup',(x,y,z),o);a.rotation_euler=(q.uniform(-lean,lean),q.uniform(-lean,lean),0);a.scale=(1,s,1)
 lat('Skała',k,a,(0,0,0),pr,N,line,(0,0,turn),False,lambda i,j:w[j if j<2 else 2 if j==2 else 3][i])
 if cap:
  c=w[3];lat('Czapa',cap,a,(0,0,h-.05),[(0,r*.9),(ch*.7,r*.88),(ch,r*.66)],N,line*.7,(0,0,turn),False,lambda i,j:c[i]*(1.07 if j==0 and i%2 else 1))
 return a

def massif(o,peaks,seed,snow=None,rock='Granit',step=.5,line=.045,floor=.0):
 # Masyw z siatki trójkątów: żebra skalne i śnieg na łagodniejszych ścianach.
 q=rn(seed);ph=[[q.uniform(0,2*pi) for _ in range(3)] for _ in peaks]
 def high(x,y):
  best=-1
  for (px,py,r,h),f in zip(peaks,ph):
   dx,dy=x-px,(y-py)*1.12;d=math.hypot(dx,dy);a=math.atan2(dy,dx)
   rr=r*(1+.17*sin(3*a+f[0])+.11*sin(5*a+f[1])+.06*sin(8*a+f[2]));t=1-d/rr
   best=max(best,h*(t if t<0 else t**1.22))
  return best
 x0=min(p[0]-p[2]*1.4 for p in peaks);x1=max(p[0]+p[2]*1.4 for p in peaks);y0=min(p[1]-p[2]*1.3 for p in peaks);y1=max(p[1]+p[2]*1.3 for p in peaks)
 nx=int((x1-x0)/step)+2;ny=int((y1-y0)/step)+2;pts=[]
 for j in range(ny):
  for i in range(nx):
   x=x0+(i+(j%2)*.5)*step+q.uniform(-.17,.17)*step;y=y0+j*step+q.uniform(-.17,.17)*step
   for px,py,r,h in peaks:            # wierzchołek siatki dokładnie na szczycie
    if abs(x-px)<step*.5 and abs(y-py)<step*.5:x,y=px,py
   z=high(x,y);pts.append(V((x,y,max(z+(q.uniform(-.24,.24)*min(1,z) if z>.3 else 0),-.12))))
 groups={}
 for j in range(ny-1):
  for i in range(nx-1):
   a=j*nx+i;c=a+nx
   for f in ([(a,a+1,c),(a+1,c+1,c)] if j%2==0 else [(a,a+1,c+1),(a,c+1,c)]):
    P3=[pts[v] for v in f]
    if max(p.z for p in P3)<=.12:continue
    n=(P3[1]-P3[0]).cross(P3[2]-P3[0]).normalized();z=sum(p.z for p in P3)/3
    k=rock
    if snow is not None and z>snow+q.uniform(-.35,.35)+(.75 if n.z<.42 else 0):k='Snieg'
    groups.setdefault(k,[]).append(f)
 for k,faces in groups.items():
  used=sorted({v for f in faces for v in f});at={v:i for i,v in enumerate(used)}
  mk('Masyw '+k,mesh('Masyw',[pts[v] for v in used],[tuple(at[v] for v in f) for f in faces],False),k,o,line=line)

def planks(o,x0,x1,w,k,q,z=.03,along=True,gap=.035,size=.42,tilt=.01):
 n=max(1,round((x1-x0)/size));s=(x1-x0)/n
 for i in range(n):
  c=x0+(i+.5)*s;j=q.uniform(-.06,.06);p=(c,j,z) if along else (j,c,z);d=(s-gap,w+q.uniform(0,.18),.09) if along else (w+q.uniform(0,.18),s-gap,.09)
  box('Deska',k[int(q.random()*len(k))],o,p,d,(q.uniform(-tilt,tilt),q.uniform(-tilt,tilt),q.uniform(-tilt,tilt)*1.5),.012,.016)
def gable(o,w,d,z,rise,k,over=.18,th=.12,p=(0,0),line=.024,cap=None):
 # Dwuspadowy dach z kalenicą wzdłuż Y, szczytem do kamery.
 for s in (-1,1):
  a=math.atan2(rise,w/2);ln=math.hypot(w/2,rise)+over
  box('Połać',k,o,(p[0]+s*(w/4+over*.35),p[1],z+rise/2-over*.22),(ln,d+over*2,th),(0,s*a,0),line,.03)
  if cap:box('Śnieg',cap,o,(p[0]+s*(w/4+over*.2),p[1],z+rise/2-over*.12+th*.85),(ln*.86,d+over*1.7,th*.8),(0,s*a,0),line*.7,.05)
def lantern(o,x,y,z,k='Flame',s=1,hood='Boot'):
 lat('Klosz',k,o,(x,y,z),[(0,.1*s),(.08*s,.17*s),(.26*s,.15*s)],6,.014,smooth=False);lat('Daszek',hood,o,(x,y,z+.26*s),[(0,.1*s),(.06*s,.03*s)],6,.012,smooth=False)
