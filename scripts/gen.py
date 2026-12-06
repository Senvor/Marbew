import json, math, numpy as np
d=json.load(open('path.json')); S=np.array(d['s']); X=np.array(d['x']); Y=np.array(d['y']); L=d['L']
ri,wall=7.5,2.0; ro=ri+wall
RH=42.0; Z0=102.0; ZE=30.0; m=-(Z0-ZE)/L
pitch=-m*2*math.pi*RH; turns=2.05; ZT=Z0+pitch*2
def at(s):
    x=np.interp(s,S,X); y=np.interp(s,S,Y); z=Z0+m*s
    e=min(s+1,L); b=max(s-1,0)
    tx=np.interp(e,S,X)-np.interp(b,S,X); ty=np.interp(e,S,Y)-np.interp(b,S,Y); h=math.hypot(tx,ty)
    tx,ty=tx/h,ty/h; n=math.sqrt(1+m*m)
    return np.array([x,y,z]), np.array([tx/n,ty/n,m/n]), np.array([tx,ty])
def V(p): return "P(%.3f, %.3f, %.3f)"%tuple(p)
def U(p): return "vector(%.5f, %.5f, %.5f)"%tuple(p)
def frame(t):
    up=np.array([0,0,1.0]); u=up-t*np.dot(up,t); u/=np.linalg.norm(u); yv=np.cross(u,t); return t,yv,u  # x=t, y, z=up
def loc(o,t,lx,ly,lz):
    x,y,z=frame(t); return o+x*lx+y*ly+z*lz
JS=[0,100,200,300,400,500,600]
pend,tend,thend=at(L)
# bowl side
nl=np.array([-thend[1],thend[0]]); best=None
for sg in (1,-1):
    C=pend[:2]+sg*45*nl; dd=np.hypot(X-C[0],Y-C[1]); mn=dd[S<600].min()
    if best is None or mn>best[0]: best=(mn,C)
C=best[1]; print("bowl clearance",best[0],"C",C)
Rb,hb=55.0,20.0
# rim crossing
ss=np.linspace(600,L,400); dist=np.hypot(np.interp(ss,S,X)-C[0],np.interp(ss,S,Y)-C[1])
sr=ss[np.argmin(abs(dist-(Rb+1.25)))]; print("rim s",sr, "j600 dist", np.hypot(*(at(600)[0][:2]-C)))
out=[]; w=out.append
parts={}  # name -> list of ids
def add(name,i): parts.setdefault(name,[]).append(i)
cnt=[0]
def nid(p): cnt[0]+=1; return "%s%d"%(p,cnt[0])
# --- tower
w('    revolveProfile(context, id + "tower", [[8,20],[11,20],[11,185],[8,185]]);'); add("Tower","tower")
TOPF=159.5
w('    revolveProfile(context, id + "towerfill", [[0,20],[8.01,20],[8.01,%.2f],[0,%.2f]]);'%(TOPF,TOPF)); add("Tower","towerfill")
w('    revolveProfile(context, id + "ledge", [[10.9,84],[16,84],[16,88],[10.9,88]]);'); add("Tower","ledge")
w('    revolveProfile(context, id + "base", [[38,0],[60,0],[60,4],[38,4]]);'); add("Tower","base")
for k in range(4):
    a=math.radians(45+90*k)
    w('    fCylinder(context, id + "leg%d", { "bottomCenter" : %s, "topCenter" : %s, "radius" : 4.5 * millimeter });'%(k,V([49*math.cos(a),49*math.sin(a),2]),V([9*math.cos(a),9*math.sin(a),80])))
    add("Tower","leg%d"%k)
# --- funnel
w('    revolveProfile(context, id + "funnel", [[6.5,175],[7.75,175],[7.75,185.2],[11,185.2],[42.5,215],[40,215],[6.5,187.5]]);'); add("Funnel","funnel")
# --- spiral
a=math.atan(pitch/(2*math.pi*RH)); ts=np.array([0,math.cos(a),math.sin(a)])
w('    fHelixTrack(context, id + "spiral", %s, %.4f, %.4f, %s);'%(V([RH,0,Z0]),pitch,turns,U(ts))); add("Spiral","spiral")
w('    revolveProfile(context, id + "sleeve", [[11.3,88],[14.5,88],[14.5,165],[11.3,165]]);'); add("Spiral","sleeve")
for k in range(1,12):
    th=math.radians(60*k); zc=Z0+pitch*th/(2*math.pi); rad=np.array([math.cos(th),math.sin(th),0])
    o=np.array([0,0,0.0]); 
    w('    orientedBox(context, id + "spoke%d", %s, %s, %s, [13.5, %.2f, -2.5, 2.5, %.2f, %.2f]);'%(k,V([0,0,0]),U(rad),U([0,0,1]),RH-2,zc-ro-4,zc-ri-0.8)); add("Spiral","spoke%d"%k)

# --- feed chute: from the sleeve (radial, through the tunnel) curving into the helix top end, descending clockwise
thE=2*math.pi*turns; zE=Z0+pitch*turns; phs=thE+math.radians(60); rs=14.0
E=np.array([RH*math.cos(thE),RH*math.sin(thE),zE])
dEh=np.array([math.sin(thE),-math.cos(thE),0.0])
def herm(S,E,m0,m1,u):
    h00=2*u**3-3*u**2+1; h10=u**3-2*u**2+u; h01=-2*u**3+3*u**2; h11=u**3-u**2
    return h00*S+h10*m0+h01*E+h11*m1
Sh=np.array([rs*math.cos(phs),rs*math.sin(phs),0.0]); d0h=np.array([math.cos(phs),math.sin(phs),0.0])
K=60.0
hp=[herm(Sh,np.array([E[0],E[1],0]),d0h*K,dEh*K,u) for u in np.linspace(0,1,201)]
clen=sum(np.linalg.norm(hp[i+1]-hp[i]) for i in range(200))
slope=math.radians(6.5); zs=zE+clen*math.tan(slope)
cu=np.linspace(0,1,9); cpts=[herm(Sh,np.array([E[0],E[1],0]),d0h*K,dEh*K,u)+np.array([0,0,zs+(zE-zs)*u]) for u in cu]
d0=d0h*math.cos(slope)-np.array([0,0,math.sin(slope)])
dE=dEh*math.cos(a)-np.array([0,0,math.sin(a)])
w('    fSplineTrack(context, id + "chute", [%s], %s, %s);'%(", ".join(V(p) for p in cpts),U(d0*clen),U(dE*clen))); add("Spiral","chute")
print("chute len %.1f zs %.2f"%(clen,zs), "S",np.round(cpts[0],2))
# --- run segments
cols={}
segname=lambda j: "Run %d"%(j+1) if j<6 else "Finish Bowl"
for j in range(7):
    a_,b_=JS[j],(JS[j+1] if j<6 else L)
    nsub=int(math.ceil((b_-a_)/25.0)); edges=np.linspace(a_,b_,nsub+1)
    for k in range(nsub):
        sa,sb=edges[k],edges[k+1]
        pts=[at(s)[0] for s in np.linspace(sa,sb,4)]; t0=at(sa)[1]; t1=at(sb)[1]
        if j==0 and k==0: t0=ts*-1
        w('    fSplineTrack(context, id + "seg%d_%d", [%s], %s, %s);'%(j,k,", ".join(V(p) for p in pts),U(t0*(sb-sa)),U(t1*(sb-sa)))); add(segname(j),"seg%d_%d"%(j,k))
# --- joints
for j,s in enumerate(JS):
    p,t,th=at(s)
    if j==0: t=-ts; p=np.array([RH,0,Z0])
    A=("Spiral" if j==0 else segname(j-1)); B=segname(j)
    x,y,z=frame(t)
    w('    orientedBox(context, id + "ja%d", %s, %s, %s, [-10, 0, -9, 9, %.2f, %.2f]);'%(j,V(p),U(x),U(z),-(ro+6),-(ri+0.7))); add(A,"ja%d"%j)
    w('    orientedBox(context, id + "jb%d", %s, %s, %s, [0, 10, -9, 9, %.2f, %.2f]);'%(j,V(p),U(x),U(z),-(ro+6),-(ri+0.7))); add(B,"jb%d"%j)
    zm=-(ro+6+ri+0.7)/2
    for side,yy in ((0,-4.5),(1,4.5)):
        w('    fCylinder(context, id + "peg%d_%d", { "bottomCenter" : %s, "topCenter" : %s, "radius" : 2.0 * millimeter });'%(j,side,V(loc(p,t,-1,yy,zm)),V(loc(p,t,7.5,yy,zm)))); add(A,"peg%d_%d"%(j,side))
        w('    fCylinder(context, id + "pegtip%d_%d", { "bottomCenter" : %s, "topCenter" : %s, "radius" : 1.6 * millimeter });'%(j,side,V(loc(p,t,7.4,yy,zm)),V(loc(p,t,8,yy,zm)))); add(A,"pegtip%d_%d"%(j,side))
        w('    fCylinder(context, id + "hole%d_%d", { "bottomCenter" : %s, "topCenter" : %s, "radius" : 2.15 * millimeter });'%(j,side,V(loc(p,t,-0.01,yy,zm)),V(loc(p,t,8.5,yy,zm))))
        w('    subtractFrom(context, id + "hs%d_%d", qCreatedBy(id + "jb%d", EntityType.BODY), qCreatedBy(id + "hole%d_%d", EntityType.BODY));'%(j,side,j,j,side))
    # pillar under A half at local x=-5
    q=loc(p,t,-5,0,-(ro+6)); zb=4.0 if j==0 else 3.0
    pn="Pillar %d"%(j+1)
    w('    fCylinder(context, id + "pil%d", { "bottomCenter" : %s, "topCenter" : %s, "radius" : 4 * millimeter });'%(j,V([q[0],q[1],zb]),V([q[0],q[1],q[2]-0.3]))); add(pn,"pil%d"%j)
    if j==0:
        w('    fCylinder(context, id + "basepeg", { "bottomCenter" : %s, "topCenter" : %s, "radius" : 2.5 * millimeter });'%(V([q[0],q[1],1]),V([q[0],q[1],4.2]))); add(pn,"basepeg")
        w('    fCylinder(context, id + "basehole", { "bottomCenter" : %s, "topCenter" : %s, "radius" : 2.65 * millimeter });'%(V([q[0],q[1],0.5]),V([q[0],q[1],4.5])))
        w('    subtractFrom(context, id + "bhs", qCreatedBy(id + "base", EntityType.BODY), qCreatedBy(id + "basehole", EntityType.BODY));')
    if j>0:
        w('    fCylinder(context, id + "foot%d", { "bottomCenter" : %s, "topCenter" : %s, "radius" : 11 * millimeter });'%(j,V([q[0],q[1],0]),V([q[0],q[1],3]))); add(pn,"foot%d"%j)
    w('    fCylinder(context, id + "ppeg%d", { "bottomCenter" : %s, "topCenter" : %s, "radius" : 2 * millimeter });'%(j,V([q[0],q[1],q[2]-0.5]),V([q[0],q[1],q[2]+5]))); add(pn,"ppeg%d"%j)
    w('    fCylinder(context, id + "phole%d", { "bottomCenter" : %s, "topCenter" : %s, "radius" : 2.15 * millimeter });'%(j,V([q[0],q[1],q[2]-1]),V([q[0],q[1],q[2]+5.5])))
    w('    subtractFrom(context, id + "phs%d", qCreatedBy(id + "ja%d", EntityType.BODY), qCreatedBy(id + "phole%d", EntityType.BODY));'%(j,j,j))
# --- bowl
HR=40.0
w('    revolveProfileAt(context, id + "bowl", %s, [[0,2],[%.1f,%.1f],[%.1f,0],[%.1f,0],[%.1f,%.1f],[%.1f,%.1f],[%.1f,%.1f],[8,5],[0,4.5]]);'%(V([C[0],C[1],0]),Rb,hb-3,Rb,Rb+2.5,Rb+2.5,HR,Rb,HR,Rb,hb)); add("Finish Bowl","bowl")
_pn,_tn,_=at(sr)
w('    orientedBox(context, id + "notch", %s, %s, %s, [-9, 9, -10.5, 10.5, %.2f, %.2f]);'%(V([_pn[0],_pn[1],0]),U(np.array([_tn[0],_tn[1],0])),U([0,0,1]),hb-0.5,HR+1))
w('    subtractFrom(context, id + "ncut", qCreatedBy(id + "bowl", EntityType.BODY), qCreatedBy(id + "notch", EntityType.BODY));')
pass  # rib removed: it trapped marbles (sim)
pr,_,_=at(sr)
w('    fCylinder(context, id + "rimpost", { "bottomCenter" : %s, "topCenter" : %s, "radius" : 3.5 * millimeter });'%(V([pr[0],pr[1],hb-1]),V([pr[0],pr[1],pr[2]-ri-0.8]))); add("Finish Bowl","rimpost")
# tunnel
w('    fCylinder(context, id + "tunnel", { "bottomCenter" : %s, "topCenter" : %s, "radius" : 7 * millimeter });'%(V(np.append(-d0h[:2]*6, zs+(rs+6)*math.tan(slope))),V(cpts[0]+d0*1.5)))
w('    subtractFrom(context, id + "tcut", qUnion([qCreatedBy(id + "tower", EntityType.BODY), qCreatedBy(id + "towerfill", EntityType.BODY), qCreatedBy(id + "sleeve", EntityType.BODY)]), qCreatedBy(id + "tunnel", EntityType.BODY));')
TEAL="0.05, 0.62, 0.58"; OR="0.96, 0.47, 0.12"; WH="0.93, 0.93, 0.9"
colormap={"Tower":TEAL,"Funnel":TEAL,"Spiral":OR,"Finish Bowl":TEAL}
for j in range(6): colormap["Run %d"%(j+1)]= TEAL if j%2==0 else OR
for j in range(7): colormap["Pillar %d"%(j+1)]= WH if j%2==0 else OR
for name,ids in parts.items():
    q="qUnion([%s])"%", ".join('qCreatedBy(id + "%s", EntityType.BODY)'%i for i in ids)
    w('    finishPart(context, id + "%s", %s, "%s", color(%s));'%(name.replace(" ","_"),q,name,colormap[name]))
body="\n".join(out)
fs=open('header.fs').read().replace("//BODY",body)
open('marbew_v2.fs','w').write(fs)
print(len(fs), list(parts))
