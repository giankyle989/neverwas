import bpy,sys,os,time,json,hashlib
from pathlib import Path
root=Path('D:/GameDev/neverwas')
base=root/'Artifacts/bm-supper-thumb'
mode,device,rev,prefix,scale,samples,*cameras=sys.argv[sys.argv.index('--')+1:]
f=base/rev
sc=bpy.context.scene
p=root/'art/blender/bm-supper-thumb'/('Marta-Saloon-Thumb-'+rev+'.blend')
assert f.resolve()==f and mode=='--cycles-device' and device=='CPU' and bpy.app.background and not bpy.data.is_dirty and sc.name=='Supper Thumb '+rev and Path(bpy.data.filepath)==p
assert hashlib.sha256(p.read_bytes()).hexdigest()==json.loads((f/'source.json').read_text())['sha256']
assert sc.cycles.device=='CPU' and sc.render.engine=='CYCLES' and sc.camera.name=='Seat'
print('verified',os.getpid(),bpy.data.filepath,sc.name,bpy.data.is_dirty,flush=True)
sc.cycles.samples=int(samples)
sc.render.resolution_percentage=int(scale)
sc.render.use_persistent_data=True
if prefix.startswith('neutral'):
    for ob in sc.objects:
        if ob.type=='LIGHT':
            ob.data.color=(1,1,1)
            if ob.name.startswith('Supper | Linen fill'):ob.data.energy=16
            if ob.name.startswith('Supper | Pendant'):ob.data.size=1.4
            if ob.name.startswith('Supper | Evening'):ob.data.energy=23
for name in cameras:
    if name=='Control':
        prefix='Control'
        continue
    dest=f/(prefix+'-'+name+'.png')
    gray=f/('gray-'+prefix+'-'+name+'.png')
    assert not dest.exists() and not gray.exists() and dest.parent.resolve()==f.resolve()
    r=sc.render
    r.use_border=prefix!='Final'
    r.use_crop_to_border=prefix!='Final'
    xmin,ymin,xmax,ymax=dict(Grip=(555,342,1440,790),Listener=(700,660,1490,1040),Seat=(1090,524,1650,830))[name]
    r.border_min_x=xmin/1920
    r.border_max_x=xmax/1920
    r.border_min_y=1-ymax/1080
    r.border_max_y=1-ymin/1080
    sc.camera=sc.objects[name]
    sc.render.filepath=str(dest)
    print('render',name,sc.camera.data.lens,sc.cycles.samples,flush=True)
    start=time.monotonic()
    bpy.ops.render.render(write_still=True)
    print('finished',str(dest),time.monotonic()-start,flush=True)
    color=sc.render.image_settings.color_mode
    sc.render.image_settings.color_mode='BW'
    bpy.data.images["Render Result"].save_render(str(gray),scene=sc)
    sc.render.image_settings.color_mode=color
    print("saved",gray,flush=True)


