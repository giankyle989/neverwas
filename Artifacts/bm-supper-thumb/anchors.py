import csv
from bpy_extras.object_utils import world_to_camera_view
check('14')
folder=base/'14'
before=json.loads((base/'baseline/hands.json').read_text())
after=hands()
results={}
orig=Vector((-.008,-.439,.886))
def paper(pt):
 return M.transposed()@Vector(pt)*.001+orig
def pixels(cam,pt):
 n=world_to_camera_view(scene,cam,pt)
 return [1920*n.x,1080*(1-n.y)]
def rows():
 for name,y in [('origin',-40),('top',40)]:
  yield name,[paper((0,y,.5))]*3
 for k,sign in [('L',1),('R',-1)]:
  a,b=before[k],after[k]
  control=Vector(a['wrist'])
  yield k+' wrist',[control,control,Vector(b['wrist'])]
  prev=Vector(a['tip_mm'])
  goal=prev+Vector((sign*7,0,0))
  yield k+' tip',[paper(goal),paper(prev),paper(b['tip_mm'])]
  old=json.loads((r2/'14/grip.json').read_text())['Marta • hand.'+k]['Marta • folded wire']['support']['point_m']
  new=json.loads((folder/'grip.json').read_text())['Marta • hand.'+k]['Marta • folded wire']['support']['point_m']
  yield k+' support',[Vector(old),Vector(old),Vector(new)]
for name in ['Grip','Seat','Listener']:
 cam=scene.objects[name]
 points={label:sum([pixels(cam,v) for v in triple],[]) for label,triple in rows()}
 results[name]=dict(distance_m=(orig-cam.location).length,eye_m=list(cam.location),hfov=math.degrees(cam.data.angle_x),measurement='R2-14 plus proposed 7 mm in paper X, R2-14, reopened correction. Projected wrist and support are geometric controls, including hidden positions.',points=points)
 with (folder/(name+'.csv')).open('x',newline='') as f:
  out=csv.writer(f)
  out.writerow(['name','reference_x','reference_y','before_x','before_y','after_x','after_y'])
  for label,xy in points.items():
   out.writerow([label]+xy)
   if 'tip' in label: print(name,label,xy)
write(folder,'projections.json',results)

