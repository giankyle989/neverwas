from pathlib import Path
import hashlib,json,struct,zlib
root=Path("D:/GameDev/neverwas")
directory=root/'Artifacts/bm-supper-thumb/14'
baseline=root/'Artifacts/bm-supper-r2/14'
path=root/'art/blender/bm-supper-thumb/Marta-Saloon-Thumb-14.blend'
digest=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
src=json.loads((directory/'reopened.json').read_text())
assert digest(path)==src['sha256'] and src['samples']==16 and src['device']=='CPU'
assert digest(root/'art/blender/bm-supper-r2/Marta-Saloon-R2-14.blend')=='8af2843a8f0e52370571d3581e7c14728f5a161ddca560f92126ebfc6d28696c'
assert json.loads((directory/'controls.json').read_text())==json.loads((baseline/'controls.json').read_text())
log=(directory/'Final.log').read_text()
assert 'verified 65476' in log and 'Blender quit' in log
assert not (directory/'Final.err').read_text().strip()
def verify_png(path):
 b=path.read_bytes()
 assert b[:8]==b'\x89PNG\r\n\x1a\n'
 assert struct.unpack('>II',b[16:24])==(1920,1080)
 i=8
 while i<len(b):
  n=struct.unpack('>I',b[i:i+4])[0]
  data=b[i+4:i+n+8]
  assert zlib.crc32(data)==struct.unpack('>I',b[i+n+8:i+n+12])[0]
  i+=n+12
 assert i==len(b) and data==b'IEND'
 return digest(path)
records=[]
for view in ('Grip','Listener','Seat'):
 name='Final-'+view+'.png'
 gray='gray-'+name
 assert 'render '+view in log and 'finished '+str(directory/name) in log
 row=dict(image=name,sha256=verify_png(directory/name),camera=view,samples=16,log='Final.log',resolution=[1920,1080],grayscale=gray,gray_sha256=verify_png(directory/gray),reference_sha256=verify_png(baseline/name))
 records.append(row)
 print(name,row['sha256'])
with (directory/'render-provenance.json').open('x') as f:
 json.dump(dict(source=src['sha256'],pid=65476,device='CPU',frames=records),f,indent=2)
