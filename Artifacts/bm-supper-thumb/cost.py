def cost(rev):
 check(rev)
 src=(r2/'proof.py').read_text()
 exec(src[src.index('def costs('):src.index('def breakdown(')].replace("['04','07b','08b','11b',rev]","[rev]"),globals())
 costs(rev)
 old=json.loads((r2/'14/costs.json').read_text())
 now=json.loads((base/rev/'costs.json').read_text())
 assert now.pop('comparison')[rev]==old.pop('comparison')['14'] and old==now
 print('Costs matched R2-14')

