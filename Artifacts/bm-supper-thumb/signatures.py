def signature(rev):
 check(rev)
 src=(r2/'compare14.py').read_text()
 exec(src[:src.index('def registration')].replace("base/'11b/shader-signature.json'","r2/'14/shader-signature.json'"),globals())
 shader_manifest(rev)
 rows=inventory()
 write(base/rev,'parts.json',rows)
 a={r['name']:r for r in rows}
 b={r['name']:r for r in json.loads((r2/'14/parts.json').read_text())}
 assert a.keys()==b.keys()
 delta={k:[key for key,val in r.items() if b[k][key]!=val] for k,r in a.items() if b[k]!=r}
 print(len(rows),delta)
 assert all(not set(keys)-{'high','low','geometry'} for keys in delta.values())
 assert set(delta)=={'Marta • hand.L','Marta • hand.R'}
 write(base/rev,'parts-delta.json',delta)
 print({k:a[k]['materials'] for k in delta})

