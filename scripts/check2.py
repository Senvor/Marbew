import trimesh, glob, numpy as np, math, itertools
exec(open('gen.py').read().split('out=[]')[0])
a_=math.atan(pitch/(2*math.pi*RH)); ts=np.array([0,math.cos(a_),math.sin(a_)])
P='/workspace/work/Marbew/CAD/v2-parts/'
M={f.split('/')[-1][:-4]:trimesh.load(f) for f in glob.glob(P+'*.stl')}
segs=["spiral"]+["run-%d"%k for k in range(1,7)]+["finish-bowl"]
def ring(c0,c1,r,n=24,m=6):
    ax=c1-c0; L=np.linalg.norm(ax); ax/=L; a=np.cross(ax,[0.3,0.2,1]); a/=np.linalg.norm(a); b=np.cross(ax,a)
    return np.array([c0+ax*L*s+r*(math.cos(q)*a+math.sin(q)*b) for s in np.linspace(0.05,0.95,m) for q in np.linspace(0,2*math.pi,n,endpoint=False)])
problems=[]
for j,s in enumerate(JS):
    p,t,_=at(s)
    if j==0: p=np.array([RH,0,Z0]); t=-ts
    A,B=segs[j],segs[j+1]; zm=-(ro+6+ri+0.7)/2
    for yy in (-4.5,4.5):
        c0=loc(p,t,0.2,yy,zm); c1=loc(p,t,8.4,yy,zm)
        # hole wall: ring at r=2.15+0.8 must be inside B
        w=M[B].contains(ring(c0,c1,2.95)).mean()
        # hole void: points at r=2.1 inside the hole must NOT be inside B
        v=M[B].contains(ring(c0,c1,2.1)).mean()
        # peg present in A: points at r=1.5 along peg (x 0.2..7.2) inside A
        pg=M[A].contains(ring(loc(p,t,0.2,yy,zm),loc(p,t,7.2,yy,zm),1.5)).mean()
        print("joint",j,A,"->",B,"y",yy,"wall%.2f void%.2f peg%.2f"%(w,v,pg))
        if w<0.98 or v>0.02 or pg<0.98: problems.append(("joint",j,yy,w,v,pg))
    # pillar
    q=loc(p,t,-5,0,-(ro+6)); pn="pillar-%d"%(j+1)
    c0=np.array([q[0],q[1],q[2]+0.2]); c1=np.array([q[0],q[1],q[2]+4.8])
    w=M[A].contains(ring(c0,c1,2.15+0.8)).mean(); v=M[A].contains(ring(c0,c1,2.05)).mean(); pg=M[pn].contains(ring(c0,c1,1.5)).mean()
    print("pillar",j+1,"in",A,"wall%.2f void%.2f peg%.2f"%(w,v,pg))
    if w<0.98 or v>0.02 or pg<0.98: problems.append(("pillar",j+1,w,v,pg))
    # slide-on check: move B back along t
    for d in (3,6,9):
        mb=M[B].copy(); mb.apply_translation(t*d)
        for o in M:
            if o!=A: continue  # only the part already in place matters while sliding B on
            if not (mb.bounds[0]<=M[o].bounds[1]).all() or not (M[o].bounds[0]<=mb.bounds[1]).all(): continue
            iv=trimesh.boolean.intersection([mb,M[o]]).volume
            if iv>1: print("  slide clash",B,"d",d,"with",o,round(iv,1)); problems.append(("slide",j,B,d,o,iv))
# base peg
q=loc(np.array([RH,0,Z0]),-ts,-5,0,-(ro+6)); c0=np.array([q[0],q[1],1.2]); c1=np.array([q[0],q[1],3.8])
print("basepeg wall%.2f void%.2f peg%.2f"%(M['tower'].contains(ring(c0,c1,3.3)).mean(),M['tower'].contains(ring(c0,c1,2.6)).mean(),M['pillar-1'].contains(ring(c0,c1,2.0)).mean()))
print("PROBLEMS",problems)
