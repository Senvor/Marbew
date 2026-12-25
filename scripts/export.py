import numpy as np, subprocess, json, sys, time, base64, zipfile, io, os, trimesh
B="https://cad.onshape.com/api/v10"; D="6e722b97afe982dad0c27d8c"; W="847b63fe44fce6bcb835f68c"; PS="97b4e52ac59deffb3962c3eb"
R=os.path.join(os.path.dirname(os.path.abspath(__file__)), "..")
def curl(*a): return subprocess.run(["curl","-s",*a],capture_output=True).stdout
def post(url,body): return json.loads(curl("-X","POST","-H","Content-Type: application/json","-d",json.dumps(body),url))
T=json.loads(curl(f"{B}/partstudios/d/{D}/w/{W}/e/{PS}/tessellatedfaces?chordTolerance=0.00002&angleTolerance=0.05&outputFaceAppearances=false&outputVertexNormals=false&outputFacetNormals=false&outputIndexTable=false"))
meshes=[]
for b in T["bodies"]:
    tri=[[[v["x"],v["y"],v["z"]] for v in fc["vertices"]] for f in b["faces"] for fc in f["facets"]]
    m=trimesh.Trimesh(**trimesh.triangles.to_kwargs(np.array(tri)*1000.0)); m.merge_vertices(digits_vertex=5); m.fix_normals()
    m.export(f"{R}/CAD/v1-parts/"+b["name"].replace(" ","-").lower()+".stl"); meshes.append(m); print(b["name"],len(m.faces),m.is_watertight)
trimesh.util.concatenate(meshes).export(f"{R}/CAD/marbew-v1-full.stl")
if "img" in sys.argv:
    for v in ("isometric","front","top"):
        j=json.loads(curl("-H","Accept: application/json",f"{B}/partstudios/d/{D}/w/{W}/e/{PS}/shadedviews?viewMatrix={v}&outputHeight=700&outputWidth=1100&pixelSize=0"))
        open(f"{R}/v_{v}.png","wb").write(base64.b64decode(j["images"][0]))
