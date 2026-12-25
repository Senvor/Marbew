import json, numpy as np, trimesh, glob, sys, os, matplotlib
CAD=os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', 'CAD')
matplotlib.use("Agg")
import matplotlib.pyplot as plt
from mpl_toolkits.mplot3d.art3d import Poly3DCollection
from matplotlib.animation import FuncAnimation, PillowWriter
d=json.load(open(sys.argv[1])); a=np.array(d['traj']); dt=d['dt']
out=sys.argv[2]
cols={'tower':'#14a39a','funnel':'#14a39a','spiral':'#f5781f','finish-bowl':'#14a39a'}
fig=plt.figure(figsize=(7,7),dpi=90); ax=fig.add_subplot(111,projection='3d')
for f in sorted(glob.glob(os.path.join(CAD, 'v1-parts', '*.stl'))):
    n=f.split('/')[-1][:-4]; m=trimesh.load(f)
    c=cols.get(n, '#14a39a' if n.startswith('run') and int(n[-1])%2 else ('#f5781f' if n.startswith('run') else '#e8e8e2'))
    pc=Poly3DCollection(m.triangles, facecolor=c, edgecolor='none', alpha=0.35 if n in ('funnel','tower') else 0.55)
    ax.add_collection3d(pc)
allv=trimesh.load(os.path.join(CAD, 'marbew-v1-full.stl')).bounds
c=allv.mean(0); r=(allv[1]-allv[0]).max()/2
ax.set_xlim(c[0]-r,c[0]+r); ax.set_ylim(c[1]-r,c[1]+r); ax.set_zlim(0,2*r*0.6)
ax.set_box_aspect((1,1,0.6)); ax.set_axis_off(); ax.view_init(elev=28, azim=-60)
cm=plt.cm.tab10(np.arange(a.shape[1])%10)
sc=ax.scatter(a[0,:,0],a[0,:,1],a[0,:,2],s=60,c=cm,depthshade=False,edgecolors='k',linewidths=0.4)
title=ax.set_title('',fontsize=11)
step=int(sys.argv[3]) if len(sys.argv)>3 else 2
frames=list(range(0,len(a),step))
def upd(k):
    p=a[k]; sc._offsets3d=(p[:,0],p[:,1],p[:,2]); title.set_text('Marbew v1  |  %d marbles  |  t = %.1f s'%(a.shape[1],k*dt)); return sc,
if out.endswith('.png'):
    k=int(sys.argv[4]) if len(sys.argv)>4 else len(a)-1
    for i in range(a.shape[1]): ax.plot(a[:k,i,0],a[:k,i,1],a[:k,i,2],lw=0.8,color=cm[i])
    upd(k); fig.savefig(out,bbox_inches='tight')
else:
    FuncAnimation(fig,upd,frames=frames,blit=False).save(out,writer=PillowWriter(fps=int(1/(dt*step))))
print('done',out)
