import bpy,os,hashlib,json,runpy,math
from pathlib import Path
scene=bpy.context.scene
root=Path("D:/GameDev/neverwas")
r2=root/'Artifacts/bm-supper-r2'
baseline=root/'art/blender/bm-supper-r2/Marta-Saloon-R2-14.blend'
base=root/'Artifacts/bm-supper-thumb'
dst=root/'art/blender/bm-supper-thumb'
assert os.getpid()==44452
exec((r2/'audit.py').read_text())
gesture=runpy.run_path(str(r2/'gesture.py'))
h,faces,rest,weights=gesture['source']()
def landmarks(o,sign):
 indices={}
 for poly,face in zip(o.data.polygons,faces):
  for idx,i in zip(poly.vertices,face[::sign]):assert indices.setdefault(idx,i)==i
 assert len(indices)==1669
 for idx,i in indices.items():
  u,v,w=rest[i]
  d=.8*(u-66)+.3*(v-58)+.5*(w-39)
  t=min(1.,sum(weights[f'finger1-{j}.L'].get(i,0) for j in (1,2,3)))
  if t>0:
   p=local(o.matrix_world@o.data.vertices[idx].co)
   yield idx,i,d,t,p

def sha(path): return hashlib.sha256(path.read_bytes()).hexdigest()
def write(folder,name,obj):
 path=folder/name
 assert path.resolve().is_relative_to(base) and not path.exists()
 path.write_text(json.dumps(obj,indent=2))
def newdir(rev):
 folder=base/rev
 assert folder.resolve().parent==base and dst.resolve()==dst
 folder.mkdir()
 return folder
def shift(o,sign):
 # Preserve the distal thumb, including the nail and pad. Decrease
 # reach gradually across the thumb's proximal shaft in paper space.
 easing=gesture['ease']
 inv=o.matrix_world.inverted().to_3x3()
 delta=inv@(M.transposed()@Vector((sign*.007,0,0)))
 rows=[]
 for idx,i,d,t,p in landmarks(o,sign):
  f=easing((d+28)/38)*easing((t-.70)/.27)
  if f==0:continue
  o.data.vertices[idx].co+=delta*f
  rows.append([idx,i,d,t,7*f])
 o.data.update()
 return rows
def hands():
 ret={}
 for label,sign in [('L',1),('R',-1)]:
  o=scene.objects['Marta • hand.'+label]
  assert o.data.users==1 and o.get('gesture_pass')==11
  assert o.modifiers[0].levels==o.modifiers[0].render_levels==1
  ev=o.evaluated_get(dg)
  pts=[local(ev.matrix_world@v.co) for v in ev.data.vertices]
  x,idx=min((sign*p.x,i) for i,p in enumerate(pts) if p.z>.5 and abs(p.y)<32)
  nail={i:list(p) for k,i,d,t,p in landmarks(o,sign) if i in range(9434,9446)}
  assert len(nail)==12
  n=np.array(list(nail.values()))
  d=[float(np.linalg.norm(nail[a]-np.array(nail[b]))) for a in nail for b in nail if a<b]
  ret[label]=dict(cage=[list(v.co) for v in o.data.vertices],pivot=list(o.location),wrist=list(o['wrist_center_m']),bounds=list(o.dimensions),triangles=len(ev.data.loop_triangles),tip_id=idx,tip_mm=list(pts[idx]),reach_mm=70-x,nail_mm=nail,nail_span_mm=np.ptp(n,axis=0).tolist(),nail_distances=d)
 return ret
def measurements(folder):
 a=hands()
 write(folder,'hands.json',a)
 write(folder,'controls.json',frozen())
 assert frozen()==json.loads((r2/'14/controls.json').read_text())
 for label,b in a.items():
  print(label,b['reach_mm'],b['nail_span_mm'],b['triangles'])
def proofview(folder,cams='Grip Seat Side Listener',style='clay',scale=60):
 src=(r2/'stage.py').read_text()
 exec(src[src.index('def work('):src.index('def evidence(')],globals())
 work(folder,cams,style,scale)
def filename(rev): return dst/f'Marta-Saloon-Thumb-{rev}.blend'
def save(rev):
 p=filename(rev)
 assert p.resolve().parent==dst and not p.exists()
 scene.name='Supper Thumb '+rev
 assert scene.camera.name=='Seat' and scene.cycles.device=='CPU'
 bpy.ops.wm.save_as_mainfile(filepath=str(p),check_existing=True)
 check(rev,False)
 write(base/rev,'source.json',dict(path=str(p),sha256=sha(p),scene=scene.name,pid=os.getpid(),frame=scene.frame_current,camera=scene.camera.name,device=scene.cycles.device,dirty=bpy.data.is_dirty))
def check(rev,hashed=True):
 p=filename(rev)
 assert Path(bpy.data.filepath)==p and not bpy.data.is_dirty and scene.name=='Supper Thumb '+rev
 if hashed: assert sha(p)==json.loads((base/rev/'source.json').read_text())['sha256']

