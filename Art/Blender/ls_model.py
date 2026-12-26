# Wspólne narzędzia modeli Last Stand (Blender 5.2): bryły, paleta trzech tonów i eksport do Unity.
# Eksport trafia do Assets/Models/<nazwa>.json. Unity zamienia go na siatkę: Last Stand › Assety › Importuj modele.
# Osie: Blender (x, y, z) → Unity (x, z, y). Front modelu (−Y) patrzy w −Z, w stronę kamery gry.
import bpy as b, bmesh, json, math, os
from math import sin,cos,pi,radians as rad
from mathutils import Vector as V, Matrix
REPO=os.path.abspath(os.path.join(os.path.dirname(__file__),'../..'))+os.sep
OUT=REPO+'Assets/Models/'
PAL=dict(
 Team='183973 2360bf 408af2',Gold='b5621b f4a931 ffdb57',Steel='89879a e3dac2 fff5dd',Skin='bb6935 f2a85d ffce88',
 Wood='593020 92512a c58041',Boot='3b221c 693720 96502e',Stone='c4a572 eedcb0 fbf0d2',Block='b39462 e2cc9b f4e5c0',
 Plinth='9b8261 c9b286 e6d5ad',Dark='301d19 301d19 301d19',Slab='908c84 bdb9b0 e6e3dc',Eye='241714 241714 241714',
 Light='fff7dd fff7dd fff7dd',Plume='c2ad8a f1e6cc fffaf0',Arcane='5b2fa0 9d6cf2 e4d6ff',
 Leaf='4c8a22 7fb834 b0dc4e',LeafB='3f7f26 6daa32 9bcf48',Pine='17513f 24795a 3fa074',PineB='1b5b3a 2f8a55 53b06c',
 Autumn='a8481a e0802a f8b548',Trunk='4d2b1c 7b472a a5673a',Rock='857b70 b9ada0 ded5c6',RockB='6f7480 a2a8b0 d3d8da',
 Moss='4e8a2c 76b23a a3d556',Thatch='b9781f ecb53c ffdd6c',Canvas='c9ae84 f3e3bf fffaea',Reed='3d7a2b 62a83a 93cd52',
 Cattail='4c2a18 7a4322 9d5c30',Petal='d9d0c0 ffffff ffffff',PetalB='c84a3a f4685a ff9a8a',Wheat='c58a26 eebb45 ffe07a',
 Soil='a87642 bd8a50 cf9d60',Water='1b8fb0 35b4cc a5ecec',Flame='e8561c ff9a2c ffe25a',Snow='b9cbd8 e8f1f4 ffffff',Coat='7a4a2c b0733f d99e5c',Mane='2e1b18 4e2d22 6f4430',
 Lion='b87a2c e5ab4b ffd485',White='c3c0c8 f1eee8 ffffff',Cliff='8a6f52 bd9c74 dfc49a',Char='2a211f 453733 63504a',
 # Demony
 Hide='2b1c36 4d3560 7a5a8c',Flesh='4b3a4c 7b6377 ab92a0',Horn='a58c6c e0cda6 fff3d8',Lava='c8330d ff7a1f ffd84f',Taint='1d1420 33233a 4a3452',TaintB='2a1b2e 443049 5d4562',Claw='1c1418 372a30 5a4850',
 # Nieumarli
 Gothic='3f465a 737d94 aab3c4',GothicB='333a4c 5d677d 8e98ac',Roof='232c3b 3d4a60 5f6f88',Bone='a5946f e6dabb fffaea',Ghost='3fa596 a5f3dc f2fffb',Rot='4f5f48 87996f b8c99a',Shroud='2a2436 473f5a 6b6184',Grave='3d443c 4f574c 626b5d',GraveB='31382f 414a3f 525c4f',
 # Bogoroby
 Lath='8f5b30 cc9455 f0c88c',Copper='7d3a22 c46a38 f3a56a',Paper='cdb889 f3e6c0 fffbe9',Dust='a87a45 c4965c d8ae76',DustB='96693a b0834c c49a62',Verdi='2c6f63 4fae98 9be3cd',
 # Rój
 Chitin='3b1626 7a2b41 b8536a',ChitinB='26101f 4a1f38 7a3a58',Meat='8a3f3a c8705c f2ab8c',Amber='c25a12 ffa42e ffe28a',Slime='4a1d4f 7d3a80 b56cb4',Fang='a8926a ead9ae fffbe6',
 # Sieć
 Cable='15181c 2c3238 56616b',Iron='4a4644 7d7772 b3aca4',Rust='5e2a16 9c4c26 cf8049',Screen='12804a 3dffa0 e2fff0',Pale='94706a d3aea2 f0d3c6',Lead='33383d 545c63 828d96',
 # Łowcy Głów
 DarkBark='1c1524 3a2c46 5f4b70',DarkBarkB='150f1c 2a2034 473757',Dusk='5317a8 a44dff ecd0ff',Shade='281a44 4a3273 7655a6',Pelt='2f2830 554a55 877983',Ivory='8f8064 d9cba6 fff8e0',
 # Bezcieleśni
 Void='0d0920 1f1740 3a2e6e',VoidB='171030 34285f 5b4a96',Rift='a81460 ff4f9e ffd2e6',Soul='5a9fc0 bdeaff ffffff',Tentacle='1c3044 38587a 6b92b4',Gaze='c07a10 ffd23c fff7c0',
 # Paladyni Świtu
 Marble='bdb4a4 f3ede0 ffffff',MarbleB='9c917f d3c8b4 eee6d6',GlassR='a01f36 ef4a58 ffa9a0',GlassB='1c55ad 459af0 b4deff',GlassG='1d8a5a 48cf8a bdf6cf',Sun='f09018 ffd040 fff6b8',
 # Księżycowe Elfy. Blask gaśnie w grze razem z maną.
 Moonstone='a4aec4 e2e8f3 ffffff',MoonstoneB='7f8aa6 bcc6da e2eaf6',Silver='5b6c88 9fb2cc e6f1ff',Navy='131d45 24376f 4a65ac',NavyB='0f1736 1c2b59 385090',Blask='1668e8 38b4ff a6ecff',ElfSkin='6d6fa8 a5a6d6 d9daf6',Night='1a2a5e 2f4d95 5a86cf',
 # Lud Grzybni
 # Kamienny Krąg
 Basalt='2f3b52 56688a 8fa3c0',Slate='4a566c 5f6e86 77879e',Rune='1fb5c9 6ff2f2 e6ffff',
 Stem='c79a68 f1d9ac fff3d6',Gill='a9784a dcb27c f7d7a4',Root='5a3a22 8a5e38 b58350',Bark='4a3022 74503a 9c7250',Venom='6f9a12 b9e02c f0ff8c',Cream='d8bf95 fbeccb fffaea',Mycel='b1845c b1845c b1845c',
).items()
PAL=dict(PAL)
def lin(h):return tuple(((int(h[i:i+2],16)/255+.055)/1.055)**2.4 for i in (0,2,4))+(1,)
def material(n,tones=None):
 if n in b.data.materials:return b.data.materials[n]
 tones=tones or PAL[n]
 m=b.data.materials.new(n);m.use_nodes=True;m.diffuse_color=lin(tones.split()[-2]);m['tony']=tones
 t=m.node_tree;t.nodes.clear()
 def node(k,x):o=t.nodes.new('ShaderNode'+k);o.location=(x,0);return o
 def link(a,i,d,j):t.links.new(a.outputs[i],d.inputs[j])
 out=node('OutputMaterial',690);em=node('Emission',455);link(em,0,out,0)
 g=node('NewGeometry',-630);d=node('VectorMath',-400);d.operation='DOT_PRODUCT';d.inputs[1].default_value=(-.38,-.50,.78)
 link(g,'Normal',d,0);a=node('MapRange',-190);a.inputs[1].default_value=-1;link(d,'Value',a,0)
 r=node('ValToRGB',55);r.color_ramp.interpolation='CONSTANT';e=r.color_ramp.elements;e[1].position=.81;e.new(.46)
 for el,h in zip(e,tones.split()):el.color=lin(h)
 link(a,0,r,0);link(r,0,em,0);return m
def tones(m):
 if 'tony' in m:return [int(h[i:i+2],16) for h in m['tony'].split() for i in (0,2,4)]
 n=next((n for n in m.node_tree.nodes if n.type=='VALTORGB'),None)
 cs=[e.color for e in n.color_ramp.elements] if n else [next(k for k in m.node_tree.nodes if k.type=='EMISSION').inputs[0].default_value]*3
 return [min(255,round(max(0,a)**(1/2.2)*255)) for c in cs for a in c[:3]]
col=None
def fresh():
 global col
 b.ops.wm.read_factory_settings(use_empty=True)
 col=b.data.collections.new('Modele');b.context.scene.collection.children.link(col)
def use(c):
 global col;col=c
def root(n,p=(0,0,0),parent=None):
 o=b.data.objects.new(n,None);col.objects.link(o);o.empty_display_size=.1;o.parent=parent;o.location=p;return o
def mk(n,me,k,parent,p=(0,0,0),rot=(0,0,0),line=.02,smooth=False):
 for f in me.polygons:f.use_smooth=smooth
 o=b.data.objects.new(n,me);col.objects.link(o);me.materials.clear();me.materials.append(material(k))
 o.parent=parent;o.location=p;o.rotation_euler=rot;o['kontur']=line;return o
def mesh(n,pts,faces,fix=True,bev=0):
 me=b.data.meshes.new(n);me.from_pydata([tuple(q) for q in pts],[],faces);me.update()
 bm=bmesh.new();bm.from_mesh(me)
 if fix:bmesh.ops.recalc_face_normals(bm,faces=bm.faces)
 if bev:bmesh.ops.bevel(bm,geom=[e for e in bm.edges if e.calc_face_angle(0)>.6],offset=bev,segments=1,affect='EDGES',profile=.5)
 bm.to_mesh(me);bm.free();return me
def box(n,k,parent,p,s,rot=(0,0,0),line=.02,bev=.03):
 bm=bmesh.new();bmesh.ops.create_cube(bm,size=1)
 for v in bm.verts:v.co=V((v.co.x*s[0],v.co.y*s[1],v.co.z*s[2]))
 bev=min(bev,min(s)*.3)
 if bev>0:bmesh.ops.bevel(bm,geom=list(bm.edges),offset=bev,segments=1,affect='EDGES',profile=.5)
 me=b.data.meshes.new(n);bm.to_mesh(me);bm.free();return mk(n,me,k,parent,p,rot,line)
def prism(n,k,parent,outline,y0,y1,p=(0,0,0),rot=(0,0,0),line=.02):
 N=len(outline);pts=[(x,y0,z) for x,z in outline]+[(x,y1,z) for x,z in outline]
 faces=[tuple(range(N))[::-1],tuple(range(N,2*N))]+[(i,(i+1)%N,(i+1)%N+N,i+N) for i in range(N)]
 return mk(n,mesh(n,pts,faces),k,parent,p,rot,line)
def lat(n,k,parent,p,profile,N=12,line=.02,rot=(0,0,0),smooth=True,wob=None):
 # Bryła obrotowa: (z, promień x[, promień y]). wob(i) mnoży promień kolejnych boków.
 pts=[];faces=[]
 for j,row in enumerate(profile):
  z,x,*r=row;y=r[0] if r else x
  for i in range(N):
   a=2*pi*i/N;w=wob(i,j) if wob else 1;pts.append((x*w*cos(a),y*w*sin(a),z))
   if j:
    a0=N*(j-1)+i;a1=N*(j-1)+(i+1)%N;faces.append((a0,a1,a1+N,a0+N))
 faces+=[tuple(reversed(range(N))),tuple(range(len(pts)-N,len(pts)))]
 return mk(n,mesh(n,pts,faces,False),k,parent,p,rot,line,smooth)
def ball(n,k,parent,p,size,line=.016,N=10,rot=(0,0,0),rings=(-80,-48,-16,16,48,80)):
 x,y,z=size if hasattr(size,'__len__') else (size,)*3
 return lat(n,k,parent,p,[(sin(a)*z,cos(a)*x,cos(a)*y) for a in map(rad,rings)],N,line,rot)
def rod(n,k,parent,a,d,w,line=.012,N=8,w2=None):
 q=V(d)-V(a);return lat(n,k,parent,a,[(0,w),(q.length,w if w2 is None else w2)],N,line,q.to_track_quat('Z','Y').to_euler())
def stone(n,k,parent,p,s,rnd,line=.022,rot=0,sub=1):
 bm=bmesh.new();bmesh.ops.create_icosphere(bm,subdivisions=sub,radius=1)
 for v in bm.verts:
  q=v.co*(1+rnd.uniform(-.2,.13));v.co=V((q.x*s[0],q.y*s[1],max(q.z,-.35)*s[2]))
 me=b.data.meshes.new(n);bm.to_mesh(me);bm.free();return mk(n,me,k,parent,p,(0,0,rot),line)
def flag(n,k,parent,x0,z0,L,H,line=.012,cols=4):
 top=[];bot=[]
 for c in range(cols+1):
  t=c/cols;q=(x0+L*t,.09*sin(t*pi*1.6)*t);dz=-.08*t*t;top.append((*q,z0+H/2+dz));bot.append((*q,z0-H/2+dz))
 m=((top[-2][0]+top[-1][0])/2-.03,top[-1][1],(top[-1][2]+bot[-1][2])/2);P=top+[m]+bot[::-1];n2=len(P);C=n2
 fr=[(c,c+1,n2-2-c,n2-1-c) for c in range(cols-1)]+[(cols-1,cols,cols+1),(cols-1,cols+1,cols+3),(cols+1,cols+2,cols+3)]
 th=.014;pts=[(x,y-th,z) for x,y,z in P]+[(x,y+th,z) for x,y,z in P]
 return mk(n,mesh(n,pts,fr+[tuple(i+C for i in reversed(f)) for f in fr]+[(i,(i+1)%C,(i+1)%C+C,i+C) for i in range(C)]),k,parent,line=line)
def arch(w,spring,seg=6,bottom=0):
 r=w/2;return [(-r,bottom),(r,bottom)]+[(r*cos(pi*i/seg),spring+r*sin(pi*i/seg)) for i in range(seg+1)]
def remove(o):
 for c in list(o.children):remove(c)
 b.data.objects.remove(o,do_unlink=True)

# ── Eksport ───────────────────────────────────────────────────────────────
P=Matrix(((1,0,0,0),(0,0,1,0),(0,1,0,0),(0,0,0,1)))
def inkwidth(o):
 if 'kontur' in o:return o['kontur']
 return next((k.modifiers[0].strength for k in o.children if k.modifiers and k.name.startswith('Ink')),0)
def simple(o,ratio,small):
 me=o.data;size=max(o.dimensions) if o.dimensions.length else 1
 bm=bmesh.new();bm.from_mesh(me);bmesh.ops.triangulate(bm,faces=bm.faces)
 if ratio<1 and len(bm.faces)>40:
  tmp=b.data.meshes.new('tmp');bm.to_mesh(tmp);bm.free()
  for i,f in enumerate(tmp.polygons):f.use_smooth=me.polygons[0].use_smooth
  t=b.data.objects.new('tmp',tmp);b.context.scene.collection.objects.link(t)
  mod=t.modifiers.new('d','DECIMATE');mod.ratio=max(ratio,20/len(tmp.polygons))
  dep=b.context.evaluated_depsgraph_get();out=b.data.meshes.new_from_object(t.evaluated_get(dep))
  b.data.objects.remove(t,do_unlink=True);return out
 out=b.data.meshes.new('tmp');bm.to_mesh(out);bm.free();return out
def meshes(o,bones=()):
 for c in o.children:
  if c in bones:continue
  if c.type=='MESH' and not c.name.startswith('Ink '):yield c
  yield from meshes(c,bones)
def collect(groups,ratio,small):
 # groups: [(kość, macierz odwrotna, [obiekty])]. Wierzchołki o tych samych danych są łączone.
 seen={};v=[];n=[];h=[];m=[];w=[];t=[];bone=[];mats=[];names=[]
 for bi,inv,objs in groups:
  for o in objs:
   mat=inv@o.matrix_world
   if small and max((mat.to_3x3()@V(c)-mat.to_3x3()@V(o.bound_box[0])).length for c in o.bound_box)<small:continue
   ma=o.material_slots[0].material;key=ma.name.split('.')[0]
   if key not in names:names.append(key);mats.append(tones(ma))
   k=names.index(key);rot=mat.to_3x3().inverted().transposed();ln=round(inkwidth(o),4);me=simple(o,ratio,small)
   flip=mat.to_3x3().determinant()<0
   for f in me.polygons:
    ids=[]
    for i in f.vertices:
     q=me.vertices[i];co=P@(mat@q.co);no=(P.to_3x3()@(rot@(q.normal if f.use_smooth else f.normal))).normalized();hu=(P.to_3x3()@(rot@q.normal)).normalized()
     r=tuple(round(x,4) for x in co)+tuple(round(x,3) for x in no)+tuple(round(x,3) for x in hu)+(k,ln,bi)
     if r not in seen:
      seen[r]=len(w);v+=r[:3];n+=r[3:6];h+=r[6:9];m.append(k);w.append(ln);bone.append(bi)
     ids.append(seen[r])
    t+=ids if flip else [ids[0],ids[2],ids[1]]
   b.data.meshes.remove(me)
 return dict(v=v,n=n,h=h,m=m,w=w,t=t,b=bone,mats=[x for y in mats for x in y],names=names)
def save(name,data):
 os.makedirs(OUT,exist_ok=True)
 with open(OUT+name+'.json','w',encoding='utf8') as f:json.dump(data,f,separators=(',',':'))
 print('EKSPORT',name,len(data['w']),'wierzchołków',len(data['t'])//3,'trójkątów')
def static(o,name,ratio=1,small=0):
 b.context.view_layer.update()
 data=collect([(0,o.matrix_world.inverted(),list(meshes(o)))],ratio,small);data.update(name=name,bones=0,walk=0,frames=[]);save(name,data)
def animated(rootobj,nodes,name,frames,walk,hit,ratio=1,small=0,update=None):
 # Każda kość to 3 wiersze macierzy względem korzenia, klatka po klatce.
 s=b.context.scene;s.frame_set(frames[0])
 if update:update(frames[0])
 for o in nodes:
  if min(o.scale)<1e-3:o.scale=(1,1,1)   # ukryty pocisk: bryłę zbieramy w pełnej skali
 b.context.view_layer.update()
 data=collect([(i,o.matrix_world.inverted(),list(meshes(o,nodes))) for i,o in enumerate(nodes)],ratio,small)
 rows=[]
 for f in frames:
  s.frame_set(f)
  if update:update(f)
  b.context.view_layer.update();inv=rootobj.matrix_world.inverted()
  for o in nodes:
   q=P@(inv@o.matrix_world)@P
   rows+=[round(q[i][j],5) for i in range(3) for j in range(4)]
 data.update(name=name,bones=len(nodes),walk=walk,hit=hit,frames=rows);save(name,data)
