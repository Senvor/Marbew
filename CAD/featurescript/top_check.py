import trimesh, numpy as np, math, glob
exec(open('gen.py').read().split('JS=')[0])
P='/workspace/work/Marbew/CAD/v2-parts/'
M={f.split('/')[-1][:-4]:trimesh.load(f) for f in glob.glob(P+'*.stl')}
print('pitch %.2f ZT %.2f'%(pitch,ZT))
F,T,S=M['funnel'],M['tower'],M['spiral']
I=lambda a,b: trimesh.boolean.intersection([a,b]).volume
print('overlap funnel-tower %.2f funnel-spiral %.2f spiral-tower %.2f'%(I(F,T),I(F,S),I(S,T)))
for d in (1,3,6,12):
    f=F.copy(); f.apply_translation([0,0,d]); s=S.copy(); s.apply_translation([0,0,d])
    print('lift',d,'funnel clash %.2f spiral clash(tower) %.2f'%(I(f,T),I(s,T)))
# seating gaps
print('funnel z-min %.2f tower z-max %.2f'%(F.bounds[0][2],T.bounds[1][2]))
print('spiral z-min %.2f'%S.bounds[0][2])
# what holds spiral up: closest distances of spiral bottom-facing verts to tower
pq=trimesh.proximity.ProximityQuery(T)
v=S.vertices; low=v[v[:,2]<88.5]; print('spiral verts below 88.5:',len(low), 'r range' , (np.hypot(low[:,0],low[:,1]).min().round(2) if len(low) else '-'))
d,_=pq.vertex(S.vertices) if False else (None,None)
_,dist,_=pq.on_surface(S.vertices[::5]); print('min spiral-tower gap %.3f'%dist.min())
_,dist,_=trimesh.proximity.ProximityQuery(T).on_surface(F.vertices); print('min funnel-tower gap %.3f'%dist.min())
# marble path (12mm marble r=6): axis points
U=trimesh.util.concatenate([F,T,S])
pts=[np.array([0,0,z]) for z in np.linspace(205,166,40)]
a=np.array([0,0,163.]); b=np.array([RH+3,0,ZT+0.5]); pts+= [a+(b-a)*s for s in np.linspace(0,1,40)]
seg=['funnel/bore']*40+['tunnel']*40
for k,th in enumerate(np.linspace(0,-math.radians(120),40)):
    # spiral descends from top (angle 4pi) going with decreasing angle
    ang=4*math.pi+th; z=Z0+pitch*ang/(2*math.pi)
    pts.append(np.array([RH*math.cos(ang),RH*math.sin(ang),z])); seg.append('spiral top')
pts=np.array(pts); _,dist,_=trimesh.proximity.ProximityQuery(U).on_surface(pts); ins=U.contains(pts)
for sname in dict.fromkeys(seg):
    idx=[i for i,s in enumerate(seg) if s==sname]
    print('%-12s min free radius %.2f  inside-solid %d'%(sname,dist[idx].min(),ins[idx].sum()))
print('tunnel slope %.1f deg'%math.degrees(math.atan2(163-(ZT+0.5),RH+3)))
print('--- tunnel detail')
for nm in ('funnel','tower','spiral'):
    _,dd,_=trimesh.proximity.ProximityQuery(M[nm]).on_surface(pts[40:80])
    print(nm,' '.join('%.1f'%x for x in dd))
