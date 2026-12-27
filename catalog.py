from pathlib import Path
import re, itertools, csv, sys
root=Path(__file__).resolve().parents[1]
src=(root/'Assets/Form.cs').read_text()
poses=re.findall(r'new Form\("([^"]+)",([^)]+)\)',src)
assert len(poses)==18 and len(set(p for _,p in poses))==18
for _,p in poses:
    assert len([float(n.rstrip('f')) for n in p.split(',')])==10
names=[s+' '+name for name,_ in poses for s in 'LR']
rows=list(itertools.product(names,repeat=3))
assert len(set(rows))==46656
for i,row in enumerate(rows):
    assert row==tuple(names[i//d%36] for d in (1296,36,1))
path=root/'Moves.csv'
if '--write' in sys.argv:
    with path.open('w',newline='') as f:
        w=csv.writer(f,lineterminator='\n')
        w.writerow(['ID','Opening','Middle','Finish'])
        w.writerows((i,*r) for i,r in enumerate(rows,1))
with path.open() as f:
    data=list(csv.reader(f))[1:]
    assert data==[[str(i),*r] for i,r in enumerate(rows,1)]
print('Verified',len(rows),'ordered routines')
