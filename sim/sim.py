import trimesh, glob, numpy as np, sys, json, time, os
from collections import defaultdict
P=sys.argv[1] if len(sys.argv)>1 else os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', 'CAD', 'v1-parts', '')
N=int(sys.argv[2]) if len(sys.argv)>2 else 10
TMAX=float(sys.argv[3]) if len(sys.argv)>3 else 14
ms=[trimesh.load(f) for f in sorted(glob.glob(P+'*.stl'))]
U=trimesh.util.concatenate(ms); TR=U.triangles
C=8.0  # grid cell
lo=TR.min(1); hi=TR.max(1); g0=U.bounds[0]-1
grid=defaultdict(list)
a=np.floor((lo-g0)/C).astype(int); b=np.floor((hi-g0)/C).astype(int)
for i in range(len(TR)):
    for x in range(a[i,0],b[i,0]+1):
        for y in range(a[i,1],b[i,1]+1):
            for z in range(a[i,2],b[i,2]+1): grid[(x,y,z)].append(i)
grid={k:np.array(v) for k,v in grid.items()}
R=6.0; G=np.array([0,0,-9810.0]); dt=0.0004; e_wall=0.35; e_ball=0.6; roll=0.15 # rolling damping 1/s
def near(p):
    c=np.floor((p-g0)/C).astype(int); ids=[]
    for dx in (-1,0,1):
        for dy in (-1,0,1):
            for dz in (-1,0,1):
                k=(c[0]+dx,c[1]+dy,c[2]+dz)
                if k in grid: ids.append(grid[k])
    return np.unique(np.concatenate(ids)) if ids else None
rng=np.random.default_rng(1)
pos=[]; 
for i in range(N):  # pour into funnel bowl, spiral of positions
    ang=i*2.4; r=18+ (i%3)*5
    pos.append([r*np.cos(ang), r*np.sin(ang), 222+ i*6])
pos=np.array(pos,float)
import os
if os.environ.get('START'): pos=np.array([[float(x) for x in os.environ['START'].split(',')]]); N=1
vel=np.zeros_like(pos)
traj=[]; T=0; step=0; last=time.time(); json.dump({'dt':dt*50,'traj':traj},open(os.environ.get('OUT','traj.json'),'w'))
finished=[None]*N
while T<TMAX:
    acc=np.tile(G,(N,1))
    for i in range(N):
        ids=near(pos[i])
        if ids is None: continue
        for it in range(3):
            cp=trimesh.triangles.closest_point(TR[ids], np.repeat(pos[i][None],len(ids),0))
            d=np.linalg.norm(cp-pos[i],axis=1); hit=d<R
            if not hit.any(): break
            # resolve deepest
            k=np.argmin(d); n=(pos[i]-cp[k])/max(d[k],1e-9)
            pen=R-d[k]; pos[i]+=n*pen
            vn=vel[i]@n
            if vn<0: vel[i]-= (1+e_wall)*vn*n if vn<-80 else vn*n
            if it==0:
                # rolling: reduce tangential gravity to 5/7, add rolling damping
                gt=G-(G@n)*n; acc[i]-= (2/7)*gt
                vt=vel[i]-(vel[i]@n)*n; acc[i]-= roll*vt
    # ball-ball
    for i in range(N):
        for j in range(i+1,N):
            dvec=pos[j]-pos[i]; d=np.linalg.norm(dvec)
            if 0<d<2*R:
                n=dvec/d; pen=2*R-d; pos[i]-=n*pen/2; pos[j]+=n*pen/2
                rv=(vel[j]-vel[i])@n
                if rv<0: imp=-(1+e_ball)*rv/2; vel[i]-=imp*n; vel[j]+=imp*n
    vel+=acc*dt; pos+=vel*dt; T+=dt; step+=1
    if step%50==0: traj.append(pos.copy().tolist())
    if step%5000==0: print('t=%.1f'%T, 'z', np.round(pos[:,2],0).tolist(), 'v', np.round(np.linalg.norm(vel,axis=1)).astype(int).tolist(), '%.0fs'%(time.time()-last), flush=True); last=time.time()
    if (pos[:,2]<-50).any() or (np.abs(pos)>500).any():
        pass
json.dump({'dt':dt*50,'traj':traj},open(os.environ.get('OUT','traj.json'),'w'))
print('final', np.round(pos,1).tolist())
