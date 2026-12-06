import numpy as np, json
W=[(42,0),(44,-60),(15,-110),(-45,-125),(-110,-108),(-165,-112),(-195,-150),(-178,-198),(-128,-218),(-68,-222),(-8,-230),(40,-255),(60,-300)]
W=np.array(W,float)
# start tangent must be -Y: prepend ghost
P=np.vstack([W[0]+[0,60],W,W[-1]+(W[-1]-W[-2])])
pts=[]
for i in range(1,len(P)-2):
    p0,p1,p2,p3=P[i-1],P[i],P[i+1],P[i+2]
    for u in np.linspace(0,1,40,endpoint=False):
        pts.append(0.5*((2*p1)+(-p0+p2)*u+(2*p0-5*p1+4*p2-p3)*u*u+(-p0+3*p1-3*p2+p3)*u**3))
pts.append(W[-1]); pts=np.array(pts)
d=np.r_[0,np.cumsum(np.linalg.norm(np.diff(pts,axis=0),axis=1))]
L=d[-1]
# resample uniform 4mm
s=np.linspace(0,L,int(L/4)+1); x=np.interp(s,d,pts[:,0]); y=np.interp(s,d,pts[:,1])
# curvature radius
dx,dy=np.gradient(x,s),np.gradient(y,s); ddx,ddy=np.gradient(dx,s),np.gradient(dy,s)
k=np.abs(dx*ddy-dy*ddx); print("L",L,"min R",1/k.max())
# self clearance
from itertools import combinations
mind=1e9
for i in range(0,len(s),3):
  for j in range(i+20,len(s),3):
    mind=min(mind,np.hypot(x[i]-x[j],y[i]-y[j]))
print("min sep",mind, "tower dist", np.hypot(x,y)[10:].min())
json.dump({"s":s.tolist(),"x":x.tolist(),"y":y.tolist(),"L":L},open("path.json","w"))
