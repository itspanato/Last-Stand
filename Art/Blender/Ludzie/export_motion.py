# Run on Piechur-Ruch-01.blend, Lucznik-Ruch-01.blend CiezkaPiechota-Ruch-01.blend Mag-Ruch-01.blend or Straznik-Ruch-01.blend with Blender -b model.blend -P export_motion.py
# Samples editable Blender keys without regenerating or modifying the source.
import bpy as b,math,json,os
from mathutils import Vector
from math import sin,cos,pi
s=b.context.scene
d=b.data.objects
P=os.path.abspath(os.path.join(os.path.dirname(__file__),'../../..'))+os.sep
units=[('Lucznik_01','ArcherMotion.json'),('CiezkaPiechota_01','HeavyMotion.json'),('Mag_01','MageMotion.json'),('Straznik_01','HeroMotion.json'),('Piechur_01','FootmanMotion.json')]
unit,filename=next(u for u in units if u[0] in d)
def controls(o):
 yield o
 for child in o.children:
  if child.type=='EMPTY':yield from controls(child)
nodes=list(controls(d[unit]))
if unit=='Lucznik_01' and not {'Pocisk','Łuk','Naciąg-1','Naciąg1'}.issubset({o.name for o in nodes}):
 raise ValueError('Brak łuku, cięciwy lub strzały w hierarchii łucznika')
def v(x):return [round(k,6) for k in (x.x,x.z,-x.y)]
def q(x):return v(x)+[round(x.w,6)]
def palette(m):
 n=next((n for n in m.node_tree.nodes if n.type=='VALTORGB'),None)
 return [round(max(0,a)**(1/2.2)*255) for cc in ([e.color for e in n.color_ramp.elements] if n else [m.diffuse_color]*3) for a in cc[:3]]
parts=[]
for o in nodes:
 verts=[];norm=[];tris=[];cols=[];width=[]
 for child in o.children:
  if child.type!='MESH':continue
  mat=child.matrix_local;me=child.data;pal=palette(me.materials[0])
  line=next((k.modifiers[0].strength for k in child.children if k.modifiers),0)
  for face in me.polygons:
   start=len(verts)//3
   for i in face.vertices:
    vert=me.vertices[i];verts+=v(mat@vert.co);norm+=v(mat.to_3x3()@(vert.normal if face.use_smooth else face.normal));cols+=pal;width.append(round(line,4))
   for i in range(2,len(face.vertices)):tris.extend([start,start+i-1,start+i])
 parts.append(dict(name=o.name,parent=nodes.index(o.parent) if o.parent else -1,v=verts,n=norm,t=tris,c=cols,w=width))
frames=[];scales=[]
for f in [*range(1,26),*range(31,s.frame_end+1)]:
 s.frame_set(f);frames.extend(val for o in nodes for val in v(o.location)+q(o.rotation_quaternion if o.rotation_mode=='QUATERNION' else o.rotation_euler.to_quaternion()))
 scales.extend(round(val,6) for o in nodes for val in (o.scale.x,o.scale.z,o.scale.y))
for samples,size in [(frames,7),(scales,3)]:
 stride=size*len(nodes)
 for start,end in [(0,24),(25,len(samples)//stride-1)]:
  if any(abs(samples[start*stride+i]-samples[end*stride+i])>1e-5 for i in range(stride)):
   raise ValueError('Niezgodne klatki na końcach pętli')
with open(P+'Assets/Footman/'+filename,'w') as stream:json.dump(dict(parts=parts,frames=frames,scales=scales),stream,separators=(',',':'))
