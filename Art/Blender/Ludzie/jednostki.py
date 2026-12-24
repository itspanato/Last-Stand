# Jednostki ludzi do bitwy:  blender -b -P Art/Blender/Ludzie/jednostki.py -- piechur lucznik ciezka mag straznik halabardnik kusznik kaplan rycerz gryf
# Pięć pierwszych to uproszczone wersje gotowych animacji. Pozostałe powstają z ich części.
# Klatki 1–24 to marsz, od 31 atak. „hit” wskazuje klatkę trafienia lub wystrzału.
import sys,os
D=os.path.dirname(os.path.abspath(__file__));sys.path.insert(0,os.path.join(D,'..'))
import ls_model as L
from ls_model import *
WHO=sys.argv[sys.argv.index('--')+1:]
def load(f,n):
 b.ops.wm.open_mainfile(filepath=os.path.join(D,f+'.blend'));r=b.data.objects[n];L.use(r.users_collection[0]);return r
def keep(f):
 b.context.preferences.filepaths.save_version=0;b.context.scene.frame_set(1);b.ops.wm.save_as_mainfile(filepath=os.path.join(D,f+'.blend'))
def bones(o):
 yield o
 for c in o.children:
  if c.type=='EMPTY':yield from bones(c)
def frames(end):return [*range(1,25),*range(31,end+1)]
def wipe(o,*names):
 for c in list(o.children):
  if c.type=='MESH' and (not names or c.name.startswith(names)):remove(c)
def tint(o,k):
 o.data=o.data.copy();o.data.materials[0]=material(k)
 for c in o.children:
  if c.name.startswith('Ink '):c.data=o.data
def out(r,name,end,hit,ratio,small=.05):
 d=b.data.objects;shot=d.get('Pocisk')
 def update(f):
  if shot and f>hit:shot.scale=(1e-5,)*3
 animated(r,list(bones(r)),name,frames(end),24,frames(end).index(hit),ratio,small,update)
d=lambda n:b.data.objects[n]

if 'piechur' in WHO:out(load('Piechur-Ruch-01','Piechur_01'),'Piechur',57,41,.3)
if 'lucznik' in WHO:out(load('Lucznik-Ruch-01','Lucznik_01'),'Lucznik',64,49,.3)
if 'ciezka' in WHO:out(load('CiezkaPiechota-Ruch-01','CiezkaPiechota_01'),'Ciezka',61,46,.26)
if 'mag' in WHO:out(load('Mag-Ruch-01','Mag_01'),'Mag',62,48,.28)
if 'straznik' in WHO:out(load('Straznik-Ruch-01','Straznik_01'),'Straznik',64,49,.32)

if 'halabardnik' in WHO:
 r=load('Piechur-Ruch-01','Piechur_01');wipe(d('Tarcza'));s=d('Włócznia');wipe(s,'Grot','Tuleja')
 rod('Drzewce długie','Wood',s,(0,0,1.0),(0,0,1.42),.038,.011)
 mk('Ostrze',mesh('Ostrze',[(x,y,z) for y in (-.03,.03) for x,z in [(.05,1.02),(.05,1.34),(.3,1.44),(.42,1.2),(.32,.94)]],[(4,3,2,1,0),(5,6,7,8,9)]+[(i,(i+1)%5,(i+1)%5+5,i+5) for i in range(5)]),'Steel',s,line=.016)
 lat('Kolec','Steel',s,(-.04,0,1.18),[(0,.06),(.26,.005)],4,.012,(0,rad(-90),0),False);lat('Grot','Steel',s,(0,0,1.4),[(0,.045),(.1,.09),(.38,.005)],4,.014,smooth=False);rod('Okucie','Gold',s,(0,0,.94),(0,0,1.02),.055,.007)
 h=d('Głowa')
 for i,(y,z,q) in enumerate([(-.12,.52,.13),(.06,.6,.16),(.25,.5,.15),(.38,.32,.12)]):ball('Pióropusz','Gold' if i%2 else 'Plume',h,(0,y,z),(.09,q,q),.014,8)
 t=d('Tułów');lat('Napierśnik','Gold',t,(0,0,0),[(.6,.29,.222),(.64,.31,.24),(.72,.325,.245),(.76,.3,.225)],12,.01)
 keep('Halabardnik-Ruch-01');out(r,'Halabardnik',57,41,.3)

if 'kusznik' in WHO:
 r=load('Lucznik-Ruch-01','Lucznik_01');w=d('Łuk');wipe(w);wipe(d('Naciąg-1'));wipe(d('Naciąg1'));q=d('Kołczan')
 for n in [o.name for o in q.children_recursive if o.type=='MESH' and not o.name.startswith('Ink ')]:remove(d(n))
 box('Łoże','Wood',w,(0,.2,0),(.11,.95,.12),line=.013);box('Zamek','Gold',w,(0,.36,.05),(.13,.16,.09),line=.009)
 for s in (-1,1):
  rod('Łuczysko','Steel',w,(0,-.2,.03),(s*.36,-.12,.03),.05,.012,8);rod('Łuczysko','Steel',w,(s*.35,-.125,.03),(s*.58,.06,.03),.045,.012,8,.025);rod('Cięciwa','Light',w,(s*.57,.05,.05),(0,.3,.07),.012,0,5)
 rod('Bełt','Coat',w,(0,.3,.09),(0,-.3,.09),.02,.006,6);lat('Grot','Steel',w,(0,-.28,.09),[(0,.05),(.14,.004)],4,.01,(rad(90),0,0),False)
 h=d('Głowa');wipe(h,'Kaptur');lat('Kapalin','Team',h,(0,0,0),[(.04,.42,.41),(.2,.37,.36),(.34,.24,.23),(.41,.05)],14,.017);lat('Rondo','Steel',h,(0,0,0),[(-.03,.5,.49),(-.0,.6,.58),(.04,.58,.57),(.1,.42,.41)],16,.016);ball('Guz','Gold',h,(0,0,.42),.06,.01,7)
 p=root('Pawęż',(0,.36,.62),d('Tułów'));box('Pole','Team',p,(0,0,0),(.62,.09,.8),line=.02,bev=.03);box('Rama','Gold',p,(0,.05,.0),(.12,.05,.84),line=.01);ball('Umbo','Steel',p,(0,.08,.05),(.13,.07,.13),.012,8)
 keep('Kusznik-Ruch-01');out(r,'Kusznik',64,49,.3)

if 'kaplan' in WHO:
 r=load('Mag-Ruch-01','Mag_01');t=d('Tułów');h=d('Głowa')
 for o in t.children:
  if o.name.startswith(('Szata','Kołnierz')):tint(o,'White')
  if o.name.startswith('Sprzączka'):tint(o,'Gold')
 wipe(t,'Pas szaty');prism('Stuła','Team',t,[(-.1,.14),(.1,.14),(.085,.8),(-.085,.8)],-.345,-.2,line=.012);box('Krzyż','Gold',t,(0,-.36,.3),(.12,.03,.03),line=.004);box('Krzyż','Gold',t,(0,-.36,.29),(.03,.03,.15),line=.004)
 wipe(h,'Czapa','Rondo','Opaska','Szpic','Gwiazda')
 lat('Otok','Gold',h,(0,0,0),[(.03,.4,.39),(.05,.42,.41),(.13,.41,.4),(.15,.39,.38)],14,.013)
 for y,z in ((-.12,0),(.16,-.03)):prism('Mitra','Team',h,[(-.35,.12),(.35,.12),(.38,.42),(.0,.86),(-.38,.42)],y-.13,y+.09,(0,0,z),line=.017)
 box('Znak','Gold',h,(0,-.27,.42),(.07,.05,.42),line=.008);box('Znak','Gold',h,(0,-.27,.46),(.28,.05,.07),line=.008)
 k=d('Kula');wipe(k)
 box('Krzyż','Gold',k,(0,0,.08),(.09,.08,.52),line=.012);box('Krzyż','Gold',k,(0,0,.14),(.38,.08,.09),line=.012);ball('Serce','Light',k,(0,-.05,.14),.06,.008,7);wipe(d('Kostur'),'Szpon')
 wipe(d('Pocisk'))
 for s in ('R','L'):
  for o in d('Ramię.'+s).children:
   if o.name.startswith('Rękaw'):tint(o,'White')
 keep('Kaplan-Ruch-01');out(r,'Kaplan',62,48,.28)

def ride(nodes,pose,end):
 for o in nodes:o.animation_data_clear()
 rest=[(o.location.copy(),o.rotation_euler.copy(),o.scale.copy()) for o in nodes];N={o.name:o for o in nodes}
 s=b.context.scene;s.frame_start=1;s.frame_end=end
 for f in frames(end):
  for o,(p,a,c) in zip(nodes,rest):o.location=p;o.rotation_euler=a;o.scale=c
  t=(f-1)*pi/12;k=0
  if f>30:
   keys=[(31,0),(37,-.6),(41,1),(44,1),(end,0)]
   for (x,u),(y,w) in zip(keys,keys[1:]):
    if x<=f<=y:q=(f-x)/(y-x);q=q*q*(3-2*q);k=u+(w-u)*q;break
   t=0
  pose(N,t,k,f>30)
  for o in nodes:
   for z in ('location','rotation_euler','scale'):o.keyframe_insert(data_path=z,frame=f)

if 'rycerz' in WHO:
 r=load('CiezkaPiechota-Ruch-01','CiezkaPiechota_01')
 for o in list(bones(r)):o.animation_data_clear()
 b.context.scene.frame_set(1)
 for n in ('Noga.L','Noga.R'):remove(d(n))
 r.name='Rycerz_01';kon=root('Koń',(0,0,0),r);jez=root('Jeździec',(0,.1,.6),kon);jez.scale=(.86,)*3
 for n in ('Tułów','Głowa'):d(n).parent=jez
 d('Tułów').location=(0,0,0);d('Głowa').location=(0,-.012,1.155);d('Głowa').rotation_euler=(-rad(24),0,0)
 ball('Tułów konia','Coat',kon,(0,.12,.78),(.3,.66,.31),.02,12)
 lat('Kropierz','Team',kon,(0,.14,0),[(.36,.4,.74),(.42,.42,.76),(.74,.37,.7),(.98,.24,.52),(1.06,.1,.3)],16,.018);lat('Lamówka','Gold',kon,(0,.14,0),[(.34,.405,.745),(.42,.43,.77),(.45,.42,.76)],16,.01)
 for s in (-1,1):
  ball('But','Boot',kon,(s*.42,-.05,.62),(.1,.17,.1),.012,8);rod('Noga','Steel',kon,(s*.27,.08,1.02),(s*.42,0,.7),.11,.012,8);lat('Herb','Gold',kon,(s*.4,.42,.66),[(0,.13),(.02,.12)],8,.008,(0,s*rad(80),0))
 sz=root('Szyja',(0,-.42,.86),kon);rod('Szyja','Coat',sz,(0,.05,-.05),(0,-.3,.42),.23,.018,10,.16);ball('Łeb','Coat',sz,(0,-.47,.4),(.155,.3,.165),.017,10,(rad(28),0,0));ball('Chrapy','Mane',sz,(0,-.68,.27),(.115,.12,.11),.012,8);box('Naczółek','Steel',sz,(0,-.47,.55),(.2,.34,.06),(rad(30),0,0),.014);ball('Rozeta','Gold',sz,(0,-.42,.6),.055,.008,7)
 for s in (-1,1):lat('Ucho','Coat',sz,(s*.09,-.27,.52),[(0,.055),(.17,.005)],5,.011);ball('Oko','Eye',sz,(s*.145,-.5,.46),.032,0,6)
 for i in range(5):ball('Grzywa','Mane',sz,(0,.1-.09*i,.12+.115*i),(.07,.13,.12),.012,7)
 og=root('Ogon',(0,.76,.9),kon);ball('Ogon','Mane',og,(0,.1,-.2),(.09,.12,.32),.014,8,(rad(-18),0,0))
 legs=[]
 for n,x,y in (('LP',-.17,-.32),('PP',.17,-.32),('LT',-.17,.56),('PT',.17,.56)):
  g=root('Kopyto.'+n,(x,y,.55),r);rod('Noga','Coat',g,(0,0,.05),(0,0,-.4),.1,.013,8,.075);lat('Kopyto','Mane',g,(0,-.02,-.55),[(0,.12),(.12,.1),(.17,.08)],8,.014)
  legs.append(g)
 m=d('Młot');wipe(m);m.rotation_euler=(rad(62),0,0)
 rod('Kopia','White',m,(0,0,-.55),(0,0,1.75),.05,.013,8,.03)
 for z in (.35,.75,1.15):rod('Pas','Team',m,(0,0,z),(0,0,z+.17),.056,0,8,.05)
 lat('Garda','Gold',m,(0,0,.1),[(0,.14),(.05,.12),(.14,.05)],10,.012);lat('Grot','Steel',m,(0,0,1.72),[(0,.05),(.08,.075),(.32,.004)],6,.012,smooth=False);flag('Proporczyk','Team',m,.03,1.5,.42,.24)
 nodes=[o for o in bones(r)]
 def pose(N,t,k,hit):
  kn=N['Koń'];kn.location.z+=.055*abs(sin(t));kn.rotation_euler.x=.045*sin(2*t)-.09*k*(k<0)+.05*max(k,0);kn.location.y-=.22*max(k,0)
  for i,g in enumerate(legs):
   ph=t+(0 if i in (0,3) else pi);g.rotation_euler.x=.62*sin(ph) if not hit else (-.5*k if i<2 else .25*k);g.location.z+=.09*max(0,cos(ph))*(not hit);g.location.y-=.2*max(k,0)
  N['Szyja'].rotation_euler.x=.09*sin(2*t+.8)-.12*k;N['Ogon'].rotation_euler.x=.22*sin(t)-.2;N['Jeździec'].location.z+=.02*abs(sin(t+.5));N['Jeździec'].rotation_euler.x=.12*max(k,0)
  N['Młot'].rotation_euler.x+=rad(20)*max(k,0)+(.05*sin(2*t));N['Ramię.R'].location.y-=.24*k
 ride(nodes,pose,56);keep('Rycerz-Ruch-01');out(r,'Rycerz',56,41,.28)

if 'gryf' in WHO:
 r=load('Piechur-Ruch-01','Piechur_01')
 for o in list(bones(r)):o.animation_data_clear()
 b.context.scene.frame_set(1)
 for n in ('Noga.L','Noga.R'):remove(d(n))
 r.name='Gryf_01';g=root('Gryf',(0,0,0),r);jez=root('Jeździec',(0,.12,.42),g);jez.scale=(.72,)*3
 for n in ('Tułów','Głowa'):d(n).parent=jez
 d('Tułów').location=(0,0,0);d('Głowa').location=(0,-.012,1.139);d('Głowa').rotation_euler=(-rad(24),0,0)
 ball('Tułów gryfa','Lion',g,(0,.2,.5),(.3,.66,.29),.02,12);ball('Pierś','White',g,(0,-.28,.56),(.31,.32,.34),.02,10);lat('Siodło','Team',g,(0,.12,.0),[(.5,.34,.36),(.72,.28,.31),(.8,.14,.2)],12,.015);lat('Lamówka','Gold',g,(0,.12,0),[(.47,.345,.365),(.53,.35,.37)],12,.009)
 h=root('Łeb',(0,-.5,.8),g);ball('Łeb','White',h,(0,-.05,.1),(.24,.27,.24),.018,10);lat('Dziób','Gold',h,(0,-.26,.1),[(0,.12),(.14,.1),(.3,.02)],7,.015,(rad(108),0,0))
 for s in (-1,1):ball('Oko','Eye',h,(s*.14,-.24,.17),.042,0,6);lat('Ucho','White',h,(s*.13,.05,.27),[(0,.07),(.2,.005)],5,.012,(rad(-20),s*.3,0))
 for i in range(3):ball('Kołnierz','White',g,((i-1)*.2,-.34,.78-.07*abs(i-1)),(.16,.12,.17),.013,7)
 wings=[]
 for s,n in ((-1,'P'),(1,'L')):
  w=root('Skrzydło.'+n,(s*.24,-.02,.74),g);top=[(0,-.24),(.45,-.36),(.95,-.3),(1.42,-.02)];bot=[(1.5,.3),(1.28,.28),(1.2,.52),(.95,.42),(.84,.66),(.6,.5),(.46,.68),(.2,.44),(0,.4)]
  def plate(nm,k,q,z,th,line):
   n2=len(q);pts=[(s*x,y,z+.05*x) for x,y in q]+[(s*x,y,z+th+.05*x) for x,y in q];mk(nm,mesh(nm,pts,[tuple(range(n2)),tuple(range(n2,2*n2))]+[(i,(i+1)%n2,(i+1)%n2+n2,i+n2) for i in range(n2)]),k,w,line=line)
  plate('Lotki','White',top+bot,0,.045,.02);plate('Barwa','Team',[(0,-.2),(.45,-.32),(.93,-.26),(1.3,-.02),(1.1,.16),(.7,.2),(.3,.16),(0,.18)],.045,.035,.012);wings.append((s,w))
  for y in (-.3,.55):ball('Łapa','Gold' if y<0 else 'Lion',g,(s*.18,y,.2),(.1,.16,.13),.014,8)
 og=root('Ogon',(0,.8,.56),g);rod('Ogon','Lion',og,(0,0,0),(0,.5,.12),.05,.012,7);ball('Kita','Mane',og,(0,.58,.14),(.1,.17,.1),.013,8)
 wipe(d('Tarcza'))
 s=d('Włócznia');s.rotation_euler=(rad(58),0,0)
 nodes=[o for o in bones(r)]
 def pose(N,t,k,hit):
  fl=2*t if not hit else 0
  N['Gryf'].location.z+=.09*sin(fl);N['Gryf'].location.y-=.34*max(k,0);N['Gryf'].location.z-=.16*max(k,0)-.14*max(-k,0);N['Gryf'].rotation_euler.x=.24*k
  for sgn,w in wings:w.rotation_euler.y=-sgn*(.18+.55*cos(fl)*(not hit)+(-.7*k if hit else 0))
  N['Łeb'].rotation_euler.x=.08*sin(fl+1)-.2*k;N['Ogon'].rotation_euler.x=.2*sin(t);N['Ogon'].rotation_euler.z=.25*sin(t)
  N['Włócznia'].rotation_euler.x+=.55*max(k,0);N['Ramię.R'].location.y-=.24*k;N['Jeździec'].rotation_euler.x=.1*k
 ride(nodes,pose,56);keep('Gryf-Ruch-01');out(r,'Gryf',56,41,.3)
