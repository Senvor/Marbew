import json,numpy as np,trimesh,glob,sys
a=np.array(json.load(open(sys.argv[1] if len(sys.argv)>1 else 'traj.json'))['traj']); dt=0.02
M={f.split('/')[-1][:-4]:trimesh.load(f) for f in sorted(glob.glob('/workspace/work/Marbew/CAD/v2-parts/*.stl'))}
names=list(M); 
for i in range(a.shape[1]):
    P=a[:,i]; ds=np.array([trimesh.proximity.closest_point(M[n],P)[1] for n in names])  # parts x T
    near=ds.min(0); who=[names[k] for k in ds.argmin(0)]
    ok=np.where(near<6.6)[0]; last=ok.max() if len(ok) else 0
    seq=[]; 
    for t in range(0,last+1):
        if near[t]<6.6 and (not seq or seq[-1][0]!=who[t]): seq.append((who[t],round(t*dt,2)))
    stuck = np.linalg.norm(P[-1]-P[max(0,len(P)-50)])<3
    print('marble',i,'path',' > '.join('%s@%.1fs'%s for s in seq),'| last contact t=%.2f at'%(last*dt),np.round(P[last],1),'stuck' if stuck else '', 'end z %.0f'%P[-1][2])
