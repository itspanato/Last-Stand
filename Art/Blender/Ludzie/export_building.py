# Eksport statycznego budynku do Unity:  blender -b Koszary-II-02.blend -P export_building.py  (albo Wieza-02.blend, Zamek-II-02.blend)
# Zapisuje Assets/Buildings/<nazwa>.json: wierzchołki, normalne cieniowania, gładkie normalne
# powłoki konturu, paletę 3 tonów na wierzchołek i grubość konturu. Siatkę, materiał i prefab
# buduje z tego BuildBuildings (menu Last Stand › Budynki).
# Osie: Blender (x, y, z) → Unity (x, z, y), więc front budynku (−Y) patrzy w −Z, w stronę kamery gry.
import bpy as b,json,os
P=os.path.abspath(os.path.join(os.path.dirname(__file__),'../../..'))+os.sep
roots={'Koszary_II':'KoszaryLudzi-II.json','Wieza_Ludzi':'WiezaLudzi.json','Zamek_Ludzi':'ZamekLudzi.json'}
d=b.data.objects
name=next(n for n in roots if n in d);root=d[name]
if name=='Zamek_Ludzi':
 level=root.get('poziom',2)
 roots[name]={1:'ZamekLudzi-I.json',2:'ZamekLudzi.json',3:'ZamekLudzi-III.json',4:'ZamekLudzi-IV.json'}[level]
def u(x):return [round(x.x,5),round(x.z,5),round(x.y,5)]
def palette(m):
 n=next((n for n in m.node_tree.nodes if n.type=='VALTORGB'),None)
 return [round(max(0,a)**(1/2.2)*255) for cc in ([e.color for e in n.color_ramp.elements] if n else [m.node_tree.nodes['Emission'].inputs[0].default_value]*3) for a in cc[:3]]
def tree(o):
 for c in o.children:
  if c.type=='MESH' and not c.name.startswith('Ink '):yield c
  yield from tree(c)
v=[];n=[];h=[];c=[];w=[];t=[];mats=[]
inv=root.matrix_world.inverted()
for o in tree(root):
 me=o.data;mat=inv@o.matrix_world;rot=mat.to_3x3().inverted().transposed()
 m=me.materials[0];pal=palette(m)
 line=next((k.modifiers[0].strength for k in o.children if k.modifiers),0)
 # Displace w Blenderze przesuwa wzdłuż normalnej wierzchołka w lokalnej skali obiektu
 for f in me.polygons:
  s=len(w)
  for i in f.vertices:
   vert=me.vertices[i]
   v+=u(mat@vert.co);n+=u((rot@(vert.normal if f.use_smooth else f.normal)).normalized());h+=u((rot@vert.normal).normalized())
   c+=pal;w.append(round(line,4))
  for i in range(2,len(f.vertices)):t.extend([s,s+i,s+i-1])  # odwrócony obieg: Unity ma lewoskrętny układ
 mats.append(m.name)
os.makedirs(P+'Assets/Buildings',exist_ok=True)
with open(P+'Assets/Buildings/'+roots[name],'w') as f:json.dump(dict(name=name,v=v,n=n,h=h,c=c,w=w,t=t),f,separators=(',',':'))
print('Eksport',name,len(w),'wierzchołków',len(t)//3,'trójkątów')
