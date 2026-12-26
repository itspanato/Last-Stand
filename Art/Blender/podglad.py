# Podgląd wyeksportowanych modeli z konturem, tak jak rysuje je gra:
# blender -b -P Art/Blender/podglad.py -- wynik.png szerokość odstęp klatka[,klatka] Model Model ...
import sys,os
sys.path.insert(0,os.path.dirname(os.path.abspath(__file__)))
import ls_model as L
from ls_model import *
from mathutils import Matrix
out,W,gap,fr,*names=sys.argv[sys.argv.index('--')+1:];gap=float(gap);fr=[int(x) for x in fr.split(',')]
L.fresh();sc=b.context.scene
def flat(n,h):
 m=b.data.materials.new(n);m.use_nodes=True;t=m.node_tree;t.nodes.clear();o=t.nodes.new('ShaderNodeOutputMaterial');e=t.nodes.new('ShaderNodeEmission');e.inputs[0].default_value=lin(h);t.links.new(e.outputs[0],o.inputs[0]);return m
ink=flat('kontur','2a1a12');ink.use_backface_culling=True
def put(name,f,x,y,z=0):
 d=json.load(open(OUT+name+'.json',encoding='utf8'));n=len(d['w']);M=[]
 if d['bones']:
  q=d['frames'][f*d['bones']*12:]
  M=[Matrix((q[i*12:i*12+4],q[i*12+4:i*12+8],q[i*12+8:i*12+12],(0,0,0,1))) for i in range(d['bones'])]
 def T(a,i,w):
  v=V(a[i*3:i*3+3]);
  if M:m=M[d['b'][i]];v=m@v if w else m.to_3x3()@v
  return V((v.x,v.z,v.y))
 co=[T(d['v'],i,1) for i in range(n)];no=[T(d['n'],i,0).normalized() for i in range(n)];hu=[T(d['h'],i,0).normalized() for i in range(n)]
 F=[(d['t'][i],d['t'][i+2],d['t'][i+1]) for i in range(0,len(d['t']),3)]
 me=b.data.meshes.new(name);me.from_pydata(co,[],F);me.update()
 for k,nm in enumerate(d['names']):
  c=d['mats'][k*9:k*9+9];me.materials.append(material(nm,' '.join('%02x%02x%02x'%tuple(c[j:j+3]) for j in (0,3,6))))
 for p,t in zip(me.polygons,F):p.material_index=d['m'][t[0]];p.use_smooth=True
 me.normals_split_custom_set([no[v] for t in F for v in t])
 o=b.data.objects.new(name,me);L.col.objects.link(o);o.location=(x,y,z)
 G=[t for t in F if d['w'][t[0]]>0]
 s=b.data.meshes.new('k');s.from_pydata([c+h*w*1.25 for c,h,w in zip(co,hu,d['w'])],[],[t[::-1] for t in G]);s.materials.append(ink);k=b.data.objects.new('k',s);L.col.objects.link(k);k.location=(x,y,z)
 print(name,len(d['t'])//3,'kości',d['bones'])
for j,f in enumerate(fr):
 for i,n in enumerate(names):
  # Kilka modeli w jednym miejscu: Prototyp-Nogi+Prototyp@0.56+Prototyp-Glowa@0.56 (liczba to wysokość)
  for q in n.split('+'):m,_,h=q.partition('@');put(m,f,(i-(len(names)-1)/2)*gap,-j*gap*1.35,float(h or 0))
g=b.data.meshes.new('g');g.from_pydata([(-99,-99,-.01),(99,-99,-.01),(99,99,-.01),(-99,99,-.01)],[],[(0,1,2,3)]);g.materials.append(flat('trawa','8fbf3f'));L.col.objects.link(b.data.objects.new('g',g))
cam=b.data.objects.new('cam',b.data.cameras.new('cam'));L.col.objects.link(cam);sc.camera=cam;cam.data.type='ORTHO'
a=rad(48);wide=len(names)*gap;tall=((len(fr)-1)*gap*1.35)*cos(a)+gap*1.45
cam.data.ortho_scale=max(wide,tall);cam.rotation_euler=(a,0,0);c=V((0,-(len(fr)-1)*gap*.675,gap*.32));cam.location=c+V((0,-sin(a),cos(a)))*40
sc.render.engine=next(e for e in ('BLENDER_EEVEE','BLENDER_EEVEE_NEXT') if e in b.types.RenderSettings.bl_rna.properties['engine'].enum_items.keys()) if False else 'BLENDER_EEVEE'
sc.view_settings.view_transform='Standard';sc.render.resolution_x=int(W);sc.render.resolution_y=int(int(W)*tall/wide);sc.render.resolution_percentage=100;sc.render.filepath=os.path.abspath(out);b.ops.render.render(write_still=True)
