def duplicate(previous,rev,step):
 check(previous)
 assert frozen()==json.loads((r2/'14/controls.json').read_text())
 folder=newdir(rev)
 scene.render.filepath=str(folder/'Seat.png')
 save(rev)
 (folder/'resume.txt').write_text(f'{filename(rev)} saved as an unchanged continuation of {previous}. Review {step} next. Compare Grip, Seat, Listener against R2-14. Preserve support contact and all non-thumb geometry.')
 return folder
def fit(rev):
 check(rev)
 results=grip()
 old=json.loads((r2/'14/grip.json').read_text())
 for label,rows in results.items():
  packet='Marta • folded wire'
  pair=rows[packet]
  assert pair['support']==old[label][packet]['support']
  assert not any(row['overlaps'] for key,row in rows.items() if key!='wrist')
  assert all(0<pair[k]['gap_mm']<.25 for k in ['thumb','support']) and abs(pair['thumb']['mm_local'][0])<65
  print(label,pair['thumb']['mm_local'],pair['thumb']['gap_mm'],pair['support']['gap_mm'])
 write(base/rev,'grip.json',results)
 a=hands()
 b=json.loads((base/'baseline/hands.json').read_text())
 changes=json.loads((base/'05/changes.json').read_text())
 tests={}
 for label,q in a.items():
  prior=b[label]
  assert all(q[k]==prior[k] for k in ['wrist','triangles','pivot','tip_id'])
  moved=[i for i,(v,w) in enumerate(zip(q['cage'],prior['cage'])) if v!=w]
  assert set(moved)=={row[0] for row in changes[label]}
  span=max(abs(u-v) for u,v in zip(q['nail_distances'],prior['nail_distances']))
  assert span<.0001
  tests[label]=dict(untouched=len(q['cage'])-len(moved),changed=len(moved),max_nail_distance_change_mm=span,tip_shift_mm=np.subtract(q['tip_mm'],prior['tip_mm']).tolist(),wrist_unchanged=True,pivot_unchanged=True,protected_support_unchanged=True,triangles=q['triangles'])
 print(tests)
 write(base/rev,'tests.json',tests)

