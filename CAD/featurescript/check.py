import trimesh, glob, itertools, numpy as np, json, math, sys
sys.argv=['x']; exec(open('gen.py').read().split('out=[]')[0])
P='/workspace/work/Marbew/CAD/v2-parts/'
M={f.split('/')[-1][:-4]:trimesh.load(f) for f in glob.glob(P+'*.stl')}
names=sorted(M); bad=0
for a,b in itertools.combinations(names,2):
    if not (M[a].bounds[0]<=M[b].bounds[1]+0.1).all() or not (M[b].bounds[0]<=M[a].bounds[1]+0.1).all(): continue
    i=trimesh.boolean.intersection([M[a],M[b]])
    if i.volume>0.5: print("OVERLAP",a,b,round(i.volume,1), i.bounds.round(1).tolist()); bad+=1
print("overlaps",bad)
segs=["spiral"]+["run-%d"%k for k in range(1,7)]+["finish-bowl"]
for j,s in enumerate(JS):
    p,t,_=at(s)
    if j==0: p=np.array([RH,0,Z0])
    A,B=M[segs[j]],M[segs[j+1]]
    v=A.vertices; dpl=(v-p)@t
    near=v[(np.abs(dpl)<0.05)&(np.linalg.norm(v-p,axis=1)<12)]
    vb=B.vertices; nb=vb[(np.abs((vb-p)@t)<0.05)&(np.linalg.norm(vb-p,axis=1)<12)]
    if len(near)==0 or len(nb)==0: print(j,"no face verts",len(near),len(nb)); continue
    d=np.min(np.linalg.norm(near[:,None]-nb[None],axis=2),axis=1)
    print("joint",j,segs[j],"->",segs[j+1],"faceverts",len(near),"max mismatch %.2f"%d.max())
