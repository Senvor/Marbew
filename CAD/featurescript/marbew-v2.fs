FeatureScript 3112;
import(path : "onshape/std/common.fs", version : "3112.0");

// Marbew v2: modular marble run matching the cover art. All units mm.
function P(x is number, y is number, z is number) returns Vector { return vector(x, y, z) * millimeter; }

function revolveProfileAt(context is Context, id is Id, c is Vector, pts is array)
{
    var sk = newSketchOnPlane(context, id + "sk", { "sketchPlane" : plane(c, vector(0, -1, 0), vector(1, 0, 0)) });
    var v = [];
    for (var p in pts) v = append(v, vector(p[0], p[1]) * millimeter);
    v = append(v, v[0]);
    skPolyline(sk, "p", { "points" : v });
    skSolve(sk);
    opRevolve(context, id + "rev", { "entities" : qSketchRegion(id + "sk"), "axis" : line(c, vector(0, 0, 1)), "angleForward" : 2 * PI * radian });
    opDeleteBodies(context, id + "del", { "entities" : qCreatedBy(id + "sk", EntityType.BODY) });
}
function revolveProfile(context is Context, id is Id, pts is array) { revolveProfileAt(context, id, P(0, 0, 0), pts); }

function uSketch(context is Context, id is Id, p is Vector, t is Vector)
{
    const ri = 7.5 * millimeter; const ro = 9.5 * millimeter; const hw = 3 * millimeter; const z = 0 * meter;
    var up = vector(0, 0, 1);
    up = normalize(up - t * dot(up, t));
    var sk = newSketchOnPlane(context, id, { "sketchPlane" : plane(p, t, cross(up, t)) });
    skArc(sk, "o", { "start" : vector(-ro, z), "mid" : vector(z, -ro), "end" : vector(ro, z) });
    skLineSegment(sk, "a", { "start" : vector(ro, z), "end" : vector(ro, hw) });
    skLineSegment(sk, "b", { "start" : vector(ro, hw), "end" : vector(ri, hw) });
    skLineSegment(sk, "c", { "start" : vector(ri, hw), "end" : vector(ri, z) });
    skArc(sk, "i", { "start" : vector(ri, z), "mid" : vector(z, -ri), "end" : vector(-ri, z) });
    skLineSegment(sk, "d", { "start" : vector(-ri, z), "end" : vector(-ri, hw) });
    skLineSegment(sk, "e", { "start" : vector(-ri, hw), "end" : vector(-ro, hw) });
    skLineSegment(sk, "f", { "start" : vector(-ro, hw), "end" : vector(-ro, z) });
    skSolve(sk);
}

function fSplineTrack(context is Context, id is Id, pts is array, d0 is Vector, d1 is Vector)
{
    opFitSpline(context, id + "path", { "points" : pts, "startDerivative" : d0 * millimeter, "endDerivative" : d1 * millimeter });
    uSketch(context, id + "sk", pts[0], normalize(d0));
    opSweep(context, id + "sw", { "profiles" : qSketchRegion(id + "sk"), "path" : qCreatedBy(id + "path", EntityType.EDGE) });
    opDeleteBodies(context, id + "del", { "entities" : qUnion([qCreatedBy(id + "sk", EntityType.BODY), qCreatedBy(id + "path", EntityType.BODY)]) });
}

function fHelixTrack(context is Context, id is Id, start is Vector, pitch is number, turns is number, t is Vector)
{
    opHelix(context, id + "hx", { "direction" : vector(0, 0, 1), "axisStart" : P(0, 0, 0), "startPoint" : start,
                "interval" : vector(0, turns), "clockwise" : false, "helicalPitch" : pitch * millimeter, "spiralPitch" : 0 * meter });
    uSketch(context, id + "sk", start, t);
    opSweep(context, id + "sw", { "profiles" : qSketchRegion(id + "sk"), "path" : qCreatedBy(id + "hx", EntityType.EDGE) });
    opDeleteBodies(context, id + "del", { "entities" : qUnion([qCreatedBy(id + "sk", EntityType.BODY), qCreatedBy(id + "hx", EntityType.BODY)]) });
}

// Box given in a local frame (x along xAxis, z along zAxis made perpendicular) at origin o; b = [x0,x1,y0,y1,z0,z1] mm
function orientedBox(context is Context, id is Id, o is Vector, xAxis is Vector, zAxis is Vector, b is array)
{
    const xn = normalize(xAxis);
    var z = normalize(zAxis - xn * dot(zAxis, xn));
    fCuboid(context, id, { "corner1" : P(b[0], b[2], b[4]), "corner2" : P(b[1], b[3], b[5]) });
    opTransform(context, id + "tf", { "bodies" : qCreatedBy(id, EntityType.BODY), "transform" : toWorld(coordSystem(o, xn, z)) });
}

function subtractFrom(context is Context, id is Id, targets is Query, tool is Query)
{
    opBoolean(context, id, { "tools" : tool, "targets" : targets, "operationType" : BooleanOperationType.SUBTRACTION });
}

// Spiral guide rib on the bowl's cone, from r14 out to r50, 3 turns.
function bowlRib(context is Context, id is Id, c is Vector, slope is number)
{
    const r0 = 14; const z0 = 5 + slope * (r0 - 8);
    const start = c + P(r0, 0, z0 + 1.2);
    opHelix(context, id + "hx", { "direction" : vector(0, 0, 1), "axisStart" : c, "startPoint" : start,
                "interval" : vector(0, 3), "clockwise" : false, "helicalPitch" : 12 * slope * millimeter, "spiralPitch" : 12 * millimeter });
    var sk = newSketchOnPlane(context, id + "sk", { "sketchPlane" : plane(start, vector(0, 1, 0), vector(1, 0, 0)) });
    skRectangle(sk, "r", { "firstCorner" : vector(-1.2, -3.2) * millimeter, "secondCorner" : vector(1.2, 2.8) * millimeter });
    skSolve(sk);
    opSweep(context, id + "sw", { "profiles" : qSketchRegion(id + "sk"), "path" : qCreatedBy(id + "hx", EntityType.EDGE) });
    opDeleteBodies(context, id + "del", { "entities" : qUnion([qCreatedBy(id + "sk", EntityType.BODY), qCreatedBy(id + "hx", EntityType.BODY)]) });
}

function finishPart(context is Context, id is Id, q is Query, name is string, col)
{
    const bodies = evaluateQuery(context, qBodyType(q, BodyType.SOLID));
    if (size(bodies) > 1)
        opBoolean(context, id + "u", { "tools" : qUnion(bodies), "operationType" : BooleanOperationType.UNION });
    setProperty(context, { "entities" : qBodyType(q, BodyType.SOLID), "propertyType" : PropertyType.NAME, "value" : name });
    setProperty(context, { "entities" : qBodyType(q, BodyType.SOLID), "propertyType" : PropertyType.APPEARANCE, "value" : col });
}

annotation { "Feature Type Name" : "Marbew V2" }
export const marbewV2 = defineFeature(function(context is Context, id is Id, definition is map)
    precondition { }
    {
    revolveProfile(context, id + "tower", [[8,20],[11,20],[11,185],[8,185]]);
    revolveProfile(context, id + "towerfill", [[0,20],[8.01,20],[8.01,160],[0,160]]);
    revolveProfile(context, id + "ledge", [[10.9,84],[16,84],[16,88],[10.9,88]]);
    revolveProfile(context, id + "base", [[38,0],[60,0],[60,4],[38,4]]);
    fCylinder(context, id + "leg0", { "bottomCenter" : P(34.648, 34.648, 2.000), "topCenter" : P(6.364, 6.364, 80.000), "radius" : 4.5 * millimeter });
    fCylinder(context, id + "leg1", { "bottomCenter" : P(-34.648, 34.648, 2.000), "topCenter" : P(-6.364, 6.364, 80.000), "radius" : 4.5 * millimeter });
    fCylinder(context, id + "leg2", { "bottomCenter" : P(-34.648, -34.648, 2.000), "topCenter" : P(-6.364, -6.364, 80.000), "radius" : 4.5 * millimeter });
    fCylinder(context, id + "leg3", { "bottomCenter" : P(34.648, -34.648, 2.000), "topCenter" : P(6.364, -6.364, 80.000), "radius" : 4.5 * millimeter });
    revolveProfile(context, id + "funnel", [[6.5,175],[7.75,175],[7.75,185.2],[11,185.2],[42.5,215],[40,215],[6.5,187.5]]);
    fHelixTrack(context, id + "spiral", P(42.000, 0.000, 102.000), 27.6454, 2.0500, vector(0.00000, 0.99456, 0.10419));
    revolveProfile(context, id + "sleeve", [[11.3,88],[14.5,88],[14.5,165],[11.3,165]]);
    orientedBox(context, id + "spoke1", P(0.000, 0.000, 0.000), vector(0.50000, 0.86603, 0.00000), vector(0.00000, 0.00000, 1.00000), [13.5, 40.00, -2.5, 2.5, 93.11, 98.31]);
    orientedBox(context, id + "spoke2", P(0.000, 0.000, 0.000), vector(-0.50000, 0.86603, 0.00000), vector(0.00000, 0.00000, 1.00000), [13.5, 40.00, -2.5, 2.5, 97.72, 102.92]);
    orientedBox(context, id + "spoke3", P(0.000, 0.000, 0.000), vector(-1.00000, 0.00000, 0.00000), vector(0.00000, 0.00000, 1.00000), [13.5, 40.00, -2.5, 2.5, 102.32, 107.52]);
    orientedBox(context, id + "spoke4", P(0.000, 0.000, 0.000), vector(-0.50000, -0.86603, 0.00000), vector(0.00000, 0.00000, 1.00000), [13.5, 40.00, -2.5, 2.5, 106.93, 112.13]);
    orientedBox(context, id + "spoke5", P(0.000, 0.000, 0.000), vector(0.50000, -0.86603, 0.00000), vector(0.00000, 0.00000, 1.00000), [13.5, 40.00, -2.5, 2.5, 111.54, 116.74]);
    orientedBox(context, id + "spoke6", P(0.000, 0.000, 0.000), vector(1.00000, -0.00000, 0.00000), vector(0.00000, 0.00000, 1.00000), [13.5, 40.00, -2.5, 2.5, 116.15, 121.35]);
    orientedBox(context, id + "spoke7", P(0.000, 0.000, 0.000), vector(0.50000, 0.86603, 0.00000), vector(0.00000, 0.00000, 1.00000), [13.5, 40.00, -2.5, 2.5, 120.75, 125.95]);
    orientedBox(context, id + "spoke8", P(0.000, 0.000, 0.000), vector(-0.50000, 0.86603, 0.00000), vector(0.00000, 0.00000, 1.00000), [13.5, 40.00, -2.5, 2.5, 125.36, 130.56]);
    orientedBox(context, id + "spoke9", P(0.000, 0.000, 0.000), vector(-1.00000, 0.00000, 0.00000), vector(0.00000, 0.00000, 1.00000), [13.5, 40.00, -2.5, 2.5, 129.97, 135.17]);
    orientedBox(context, id + "spoke10", P(0.000, 0.000, 0.000), vector(-0.50000, -0.86603, 0.00000), vector(0.00000, 0.00000, 1.00000), [13.5, 40.00, -2.5, 2.5, 134.58, 139.78]);
    orientedBox(context, id + "spoke11", P(0.000, 0.000, 0.000), vector(0.50000, -0.86603, 0.00000), vector(0.00000, 0.00000, 1.00000), [13.5, 40.00, -2.5, 2.5, 139.18, 144.38]);
    fSplineTrack(context, id + "seg0", [P(42.000, 0.000, 102.000), P(42.400, -7.989, 101.162), P(43.165, -15.952, 100.324), P(44.077, -23.900, 99.486), P(44.931, -31.854, 98.648), P(45.513, -39.832, 97.810), P(45.577, -47.829, 96.972), P(44.833, -55.788, 96.133), P(43.057, -63.583, 95.295), P(40.667, -71.216, 94.457), P(37.781, -78.675, 93.619), P(34.376, -85.911, 92.781), P(30.401, -92.850, 91.943), P(28.181, -96.176, 91.524)], vector(-0.00000, -99.45575, -10.41893), vector(-56.81333, -81.63144, -10.41893));
    fSplineTrack(context, id + "seg1", [P(28.181, -96.176, 91.524), P(23.217, -102.443, 90.686), P(17.494, -108.019, 89.848), P(10.972, -112.631, 89.010), P(3.858, -116.275, 88.172), P(-3.610, -119.129, 87.334), P(-11.299, -121.328, 86.496), P(-19.127, -122.968, 85.658), P(-27.043, -124.108, 84.819), P(-35.013, -124.785, 83.981), P(-43.008, -125.005, 83.143), P(-50.985, -124.521, 82.305), P(-58.844, -123.061, 81.467), P(-62.718, -122.066, 81.048)], vector(-56.81333, -81.63144, -10.41893), vector(-96.07784, 25.70009, -10.41893));
    fSplineTrack(context, id + "seg2", [P(-62.718, -122.066, 81.048), P(-70.370, -119.737, 80.210), P(-77.937, -117.141, 79.372), P(-85.480, -114.476, 78.534), P(-93.064, -111.932, 77.696), P(-100.754, -109.735, 76.858), P(-108.599, -108.203, 76.020), P(-116.552, -107.354, 75.182), P(-124.530, -106.764, 74.344), P(-132.524, -106.479, 73.505), P(-140.521, -106.618, 72.667), P(-148.484, -107.340, 71.829), P(-156.328, -108.870, 70.991), P(-160.152, -110.030, 70.572)], vector(-96.07784, 25.70009, -10.41893), vector(-94.35194, -31.45089, -10.41893));
    fSplineTrack(context, id + "seg3", [P(-160.152, -110.030, 70.572), P(-167.414, -113.338, 69.734), P(-174.020, -117.828, 68.896), P(-179.960, -123.172, 68.058), P(-185.206, -129.201, 67.220), P(-189.657, -135.836, 66.382), P(-193.090, -143.044, 65.544), P(-195.036, -150.771, 64.706), P(-195.152, -158.745, 63.868), P(-193.930, -166.639, 63.029), P(-191.748, -174.328, 62.191), P(-188.763, -181.744, 61.353), P(-184.999, -188.794, 60.515), P(-182.802, -192.133, 60.096)], vector(-94.35194, -31.45089, -10.41893), vector(57.28235, -81.30300, -10.41893));
    fSplineTrack(context, id + "seg4", [P(-182.802, -192.133, 60.096), P(-177.671, -198.247, 59.258), P(-171.453, -203.243, 58.420), P(-164.480, -207.142, 57.582), P(-157.103, -210.221, 56.744), P(-149.505, -212.720, 55.906), P(-141.787, -214.820, 55.068), P(-134.004, -216.668, 54.230), P(-126.184, -218.351, 53.392), P(-118.280, -219.563, 52.554), P(-110.312, -220.267, 51.715), P(-102.321, -220.640, 50.877), P(-94.324, -220.843, 50.039), P(-90.325, -220.924, 49.620)], vector(57.28235, -81.30300, -10.41893), vector(99.43492, -2.03543, -10.41893));
    fSplineTrack(context, id + "seg5", [P(-90.325, -220.924, 49.620), P(-82.328, -221.128, 48.782), P(-74.337, -221.502, 47.944), P(-66.364, -222.155, 47.106), P(-58.395, -222.859, 46.268), P(-50.422, -223.507, 45.430), P(-42.451, -224.188, 44.592), P(-34.492, -224.992, 43.754), P(-26.558, -226.017, 42.916), P(-18.675, -227.372, 42.078), P(-10.887, -229.188, 41.240), P(-3.235, -231.517, 40.401), P(4.317, -234.153, 39.563), P(8.051, -235.587, 39.144)], vector(99.43492, -2.03543, -10.41893), vector(92.23919, -37.19378, -10.41893));
    fSplineTrack(context, id + "seg6", [P(8.051, -235.587, 39.144), P(15.406, -238.730, 38.306), P(22.559, -242.306, 37.468), P(29.419, -246.415, 36.630), P(35.836, -251.181, 35.792), P(41.546, -256.762, 34.954), P(46.102, -263.316, 34.116), P(49.575, -270.514, 33.278), P(52.346, -278.017, 32.440), P(54.808, -285.628, 31.602), P(57.336, -293.217, 30.764), P(60.000, -300.000, 30.000)], vector(80.51471, -32.46609, -9.09458), vector(33.20476, -80.21290, -9.09458));
    orientedBox(context, id + "ja0", P(42.000, 0.000, 102.000), vector(-0.00000, -0.99456, -0.10419), vector(0.00000, -0.10419, 0.99456), [-10, 0, -7, 7, -15.50, -8.20]);
    orientedBox(context, id + "jb0", P(42.000, 0.000, 102.000), vector(-0.00000, -0.99456, -0.10419), vector(0.00000, -0.10419, 0.99456), [0, 10, -7, 7, -15.50, -8.20]);
    fCylinder(context, id + "peg0", { "bottomCenter" : P(42.000, 2.229, 90.319), "topCenter" : P(42.000, -6.722, 89.381), "radius" : 2.1 * millimeter });
    fCylinder(context, id + "hole0", { "bottomCenter" : P(42.000, 1.235, 90.214), "topCenter" : P(42.000, -7.219, 89.329), "radius" : 2.35 * millimeter });
    subtractFrom(context, id + "hs0", qCreatedBy(id + "jb0", EntityType.BODY), qCreatedBy(id + "hole0", EntityType.BODY));
    fCylinder(context, id + "pil0", { "bottomCenter" : P(42.000, 6.588, 4.000), "topCenter" : P(42.000, 6.588, 86.805), "radius" : 4 * millimeter });
    fCylinder(context, id + "ppeg0", { "bottomCenter" : P(42.000, 6.588, 86.605), "topCenter" : P(42.000, 6.588, 92.105), "radius" : 2 * millimeter });
    fCylinder(context, id + "phole0", { "bottomCenter" : P(42.000, 6.588, 86.105), "topCenter" : P(42.000, 6.588, 92.605), "radius" : 2.25 * millimeter });
    subtractFrom(context, id + "phs0", qCreatedBy(id + "ja0", EntityType.BODY), qCreatedBy(id + "phole0", EntityType.BODY));
    orientedBox(context, id + "ja1", P(28.181, -96.176, 91.524), vector(-0.56813, -0.81631, -0.10419), vector(-0.05952, -0.08552, 0.99456), [-10, 0, -7, 7, -15.50, -8.20]);
    orientedBox(context, id + "jb1", P(28.181, -96.176, 91.524), vector(-0.56813, -0.81631, -0.10419), vector(-0.05952, -0.08552, 0.99456), [0, 10, -7, 7, -15.50, -8.20]);
    fCylinder(context, id + "peg1", { "bottomCenter" : P(29.454, -94.347, 79.843), "topCenter" : P(24.341, -101.693, 78.905), "radius" : 2.1 * millimeter });
    fCylinder(context, id + "hole1", { "bottomCenter" : P(28.886, -95.163, 79.739), "topCenter" : P(24.057, -102.102, 78.853), "radius" : 2.35 * millimeter });
    subtractFrom(context, id + "hs1", qCreatedBy(id + "jb1", EntityType.BODY), qCreatedBy(id + "hole1", EntityType.BODY));
    fCylinder(context, id + "pil1", { "bottomCenter" : P(31.944, -90.769, 3.000), "topCenter" : P(31.944, -90.769, 76.329), "radius" : 4 * millimeter });
    fCylinder(context, id + "foot1", { "bottomCenter" : P(31.944, -90.769, 0.000), "topCenter" : P(31.944, -90.769, 3.000), "radius" : 11 * millimeter });
    fCylinder(context, id + "ppeg1", { "bottomCenter" : P(31.944, -90.769, 76.129), "topCenter" : P(31.944, -90.769, 81.629), "radius" : 2 * millimeter });
    fCylinder(context, id + "phole1", { "bottomCenter" : P(31.944, -90.769, 75.629), "topCenter" : P(31.944, -90.769, 82.129), "radius" : 2.25 * millimeter });
    subtractFrom(context, id + "phs1", qCreatedBy(id + "ja1", EntityType.BODY), qCreatedBy(id + "phole1", EntityType.BODY));
    orientedBox(context, id + "ja2", P(-62.718, -122.066, 81.048), vector(-0.96078, 0.25700, -0.10419), vector(-0.10065, 0.02692, 0.99456), [-10, 0, -7, 7, -15.50, -8.20]);
    orientedBox(context, id + "jb2", P(-62.718, -122.066, 81.048), vector(-0.96078, 0.25700, -0.10419), vector(-0.10065, 0.02692, 0.99456), [0, 10, -7, 7, -15.50, -8.20]);
    fCylinder(context, id + "peg2", { "bottomCenter" : P(-60.564, -122.642, 69.367), "topCenter" : P(-69.211, -120.329, 68.429), "radius" : 2.1 * millimeter });
    fCylinder(context, id + "hole2", { "bottomCenter" : P(-61.525, -122.385, 69.263), "topCenter" : P(-69.692, -120.200, 68.377), "radius" : 2.35 * millimeter });
    subtractFrom(context, id + "hs2", qCreatedBy(id + "jb2", EntityType.BODY), qCreatedBy(id + "hole2", EntityType.BODY));
    fCylinder(context, id + "pil2", { "bottomCenter" : P(-56.354, -123.768, 3.000), "topCenter" : P(-56.354, -123.768, 65.853), "radius" : 4 * millimeter });
    fCylinder(context, id + "foot2", { "bottomCenter" : P(-56.354, -123.768, 0.000), "topCenter" : P(-56.354, -123.768, 3.000), "radius" : 11 * millimeter });
    fCylinder(context, id + "ppeg2", { "bottomCenter" : P(-56.354, -123.768, 65.653), "topCenter" : P(-56.354, -123.768, 71.153), "radius" : 2 * millimeter });
    fCylinder(context, id + "phole2", { "bottomCenter" : P(-56.354, -123.768, 65.153), "topCenter" : P(-56.354, -123.768, 71.653), "radius" : 2.25 * millimeter });
    subtractFrom(context, id + "phs2", qCreatedBy(id + "ja2", EntityType.BODY), qCreatedBy(id + "phole2", EntityType.BODY));
    orientedBox(context, id + "ja3", P(-160.152, -110.030, 70.572), vector(-0.94352, -0.31451, -0.10419), vector(-0.09884, -0.03295, 0.99456), [-10, 0, -7, 7, -15.50, -8.20]);
    orientedBox(context, id + "jb3", P(-160.152, -110.030, 70.572), vector(-0.94352, -0.31451, -0.10419), vector(-0.09884, -0.03295, 0.99456), [0, 10, -7, 7, -15.50, -8.20]);
    fCylinder(context, id + "peg3", { "bottomCenter" : P(-158.037, -109.325, 58.891), "topCenter" : P(-166.528, -112.156, 57.953), "radius" : 2.1 * millimeter });
    fCylinder(context, id + "hole3", { "bottomCenter" : P(-158.980, -109.640, 58.787), "topCenter" : P(-167.000, -112.313, 57.901), "radius" : 2.35 * millimeter });
    subtractFrom(context, id + "hs3", qCreatedBy(id + "jb3", EntityType.BODY), qCreatedBy(id + "hole3", EntityType.BODY));
    fCylinder(context, id + "pil3", { "bottomCenter" : P(-153.902, -107.947, 3.000), "topCenter" : P(-153.902, -107.947, 55.377), "radius" : 4 * millimeter });
    fCylinder(context, id + "foot3", { "bottomCenter" : P(-153.902, -107.947, 0.000), "topCenter" : P(-153.902, -107.947, 3.000), "radius" : 11 * millimeter });
    fCylinder(context, id + "ppeg3", { "bottomCenter" : P(-153.902, -107.947, 55.177), "topCenter" : P(-153.902, -107.947, 60.677), "radius" : 2 * millimeter });
    fCylinder(context, id + "phole3", { "bottomCenter" : P(-153.902, -107.947, 54.677), "topCenter" : P(-153.902, -107.947, 61.177), "radius" : 2.25 * millimeter });
    subtractFrom(context, id + "phs3", qCreatedBy(id + "ja3", EntityType.BODY), qCreatedBy(id + "phole3", EntityType.BODY));
    orientedBox(context, id + "ja4", P(-182.802, -192.133, 60.096), vector(0.57282, -0.81303, -0.10419), vector(0.06001, -0.08517, 0.99456), [-10, 0, -7, 7, -15.50, -8.20]);
    orientedBox(context, id + "jb4", P(-182.802, -192.133, 60.096), vector(0.57282, -0.81303, -0.10419), vector(0.06001, -0.08517, 0.99456), [0, 10, -7, 7, -15.50, -8.20]);
    fCylinder(context, id + "peg4", { "bottomCenter" : P(-184.086, -190.310, 48.415), "topCenter" : P(-178.930, -197.628, 47.477), "radius" : 2.1 * millimeter });
    fCylinder(context, id + "hole4", { "bottomCenter" : P(-183.513, -191.123, 48.311), "topCenter" : P(-178.644, -198.034, 47.425), "radius" : 2.35 * millimeter });
    subtractFrom(context, id + "hs4", qCreatedBy(id + "jb4", EntityType.BODY), qCreatedBy(id + "hole4", EntityType.BODY));
    fCylinder(context, id + "pil4", { "bottomCenter" : P(-186.596, -186.747, 3.000), "topCenter" : P(-186.596, -186.747, 44.902), "radius" : 4 * millimeter });
    fCylinder(context, id + "foot4", { "bottomCenter" : P(-186.596, -186.747, 0.000), "topCenter" : P(-186.596, -186.747, 3.000), "radius" : 11 * millimeter });
    fCylinder(context, id + "ppeg4", { "bottomCenter" : P(-186.596, -186.747, 44.702), "topCenter" : P(-186.596, -186.747, 50.202), "radius" : 2 * millimeter });
    fCylinder(context, id + "phole4", { "bottomCenter" : P(-186.596, -186.747, 44.202), "topCenter" : P(-186.596, -186.747, 50.702), "radius" : 2.25 * millimeter });
    subtractFrom(context, id + "phs4", qCreatedBy(id + "ja4", EntityType.BODY), qCreatedBy(id + "phole4", EntityType.BODY));
    orientedBox(context, id + "ja5", P(-90.325, -220.924, 49.620), vector(0.99435, -0.02035, -0.10419), vector(0.10417, -0.00213, 0.99456), [-10, 0, -7, 7, -15.50, -8.20]);
    orientedBox(context, id + "jb5", P(-90.325, -220.924, 49.620), vector(0.99435, -0.02035, -0.10419), vector(0.10417, -0.00213, 0.99456), [0, 10, -7, 7, -15.50, -8.20]);
    fCylinder(context, id + "peg5", { "bottomCenter" : P(-92.554, -220.878, 37.939), "topCenter" : P(-83.604, -221.061, 37.001), "radius" : 2.1 * millimeter });
    fCylinder(context, id + "hole5", { "bottomCenter" : P(-91.559, -220.898, 37.835), "topCenter" : P(-83.107, -221.071, 36.949), "radius" : 2.35 * millimeter });
    subtractFrom(context, id + "hs5", qCreatedBy(id + "jb5", EntityType.BODY), qCreatedBy(id + "hole5", EntityType.BODY));
    fCylinder(context, id + "pil5", { "bottomCenter" : P(-96.911, -220.789, 3.000), "topCenter" : P(-96.911, -220.789, 34.426), "radius" : 4 * millimeter });
    fCylinder(context, id + "foot5", { "bottomCenter" : P(-96.911, -220.789, 0.000), "topCenter" : P(-96.911, -220.789, 3.000), "radius" : 11 * millimeter });
    fCylinder(context, id + "ppeg5", { "bottomCenter" : P(-96.911, -220.789, 34.226), "topCenter" : P(-96.911, -220.789, 39.726), "radius" : 2 * millimeter });
    fCylinder(context, id + "phole5", { "bottomCenter" : P(-96.911, -220.789, 33.726), "topCenter" : P(-96.911, -220.789, 40.226), "radius" : 2.25 * millimeter });
    subtractFrom(context, id + "phs5", qCreatedBy(id + "ja5", EntityType.BODY), qCreatedBy(id + "phole5", EntityType.BODY));
    orientedBox(context, id + "ja6", P(8.051, -235.587, 39.144), vector(0.92239, -0.37194, -0.10419), vector(0.09663, -0.03896, 0.99456), [-10, 0, -7, 7, -15.50, -8.20]);
    orientedBox(context, id + "jb6", P(8.051, -235.587, 39.144), vector(0.92239, -0.37194, -0.10419), vector(0.09663, -0.03896, 0.99456), [0, 10, -7, 7, -15.50, -8.20]);
    fCylinder(context, id + "peg6", { "bottomCenter" : P(5.984, -234.753, 27.463), "topCenter" : P(14.285, -238.101, 26.525), "radius" : 2.1 * millimeter });
    fCylinder(context, id + "hole6", { "bottomCenter" : P(6.906, -235.125, 27.359), "topCenter" : P(14.746, -238.287, 26.473), "radius" : 2.35 * millimeter });
    subtractFrom(context, id + "hs6", qCreatedBy(id + "jb6", EntityType.BODY), qCreatedBy(id + "hole6", EntityType.BODY));
    fCylinder(context, id + "pil6", { "bottomCenter" : P(1.942, -233.123, 3.000), "topCenter" : P(1.942, -233.123, 23.950), "radius" : 4 * millimeter });
    fCylinder(context, id + "foot6", { "bottomCenter" : P(1.942, -233.123, 0.000), "topCenter" : P(1.942, -233.123, 3.000), "radius" : 11 * millimeter });
    fCylinder(context, id + "ppeg6", { "bottomCenter" : P(1.942, -233.123, 23.750), "topCenter" : P(1.942, -233.123, 29.250), "radius" : 2 * millimeter });
    fCylinder(context, id + "phole6", { "bottomCenter" : P(1.942, -233.123, 23.250), "topCenter" : P(1.942, -233.123, 29.750), "radius" : 2.25 * millimeter });
    subtractFrom(context, id + "phs6", qCreatedBy(id + "ja6", EntityType.BODY), qCreatedBy(id + "phole6", EntityType.BODY));
    revolveProfileAt(context, id + "bowl", P(101.578, -282.788, 0.000), [[0,0],[57.5,0],[57.5,20.0],[55.0,20.0],[8,5],[0,4.5]]);
    try silent { bowlRib(context, id + "rib", P(101.578, -282.788, 0.000), 0.3191); }
    fCylinder(context, id + "rimpost", { "bottomCenter" : P(47.798, -266.523, 19.000), "topCenter" : P(47.798, -266.523, 25.436), "radius" : 3.5 * millimeter });
    fCylinder(context, id + "tunnel", { "bottomCenter" : P(0.000, 0.000, 163.000), "topCenter" : P(45.000, 0.000, 157.791), "radius" : 7 * millimeter });
    subtractFrom(context, id + "tcut", qUnion([qCreatedBy(id + "tower", EntityType.BODY), qCreatedBy(id + "towerfill", EntityType.BODY), qCreatedBy(id + "sleeve", EntityType.BODY), qCreatedBy(id + "spiral", EntityType.BODY)]), qCreatedBy(id + "tunnel", EntityType.BODY));
    finishPart(context, id + "Tower", qUnion([qCreatedBy(id + "tower", EntityType.BODY), qCreatedBy(id + "towerfill", EntityType.BODY), qCreatedBy(id + "ledge", EntityType.BODY), qCreatedBy(id + "base", EntityType.BODY), qCreatedBy(id + "leg0", EntityType.BODY), qCreatedBy(id + "leg1", EntityType.BODY), qCreatedBy(id + "leg2", EntityType.BODY), qCreatedBy(id + "leg3", EntityType.BODY)]), "Tower", color(0.05, 0.62, 0.58));
    finishPart(context, id + "Funnel", qUnion([qCreatedBy(id + "funnel", EntityType.BODY)]), "Funnel", color(0.05, 0.62, 0.58));
    finishPart(context, id + "Spiral", qUnion([qCreatedBy(id + "spiral", EntityType.BODY), qCreatedBy(id + "sleeve", EntityType.BODY), qCreatedBy(id + "spoke1", EntityType.BODY), qCreatedBy(id + "spoke2", EntityType.BODY), qCreatedBy(id + "spoke3", EntityType.BODY), qCreatedBy(id + "spoke4", EntityType.BODY), qCreatedBy(id + "spoke5", EntityType.BODY), qCreatedBy(id + "spoke6", EntityType.BODY), qCreatedBy(id + "spoke7", EntityType.BODY), qCreatedBy(id + "spoke8", EntityType.BODY), qCreatedBy(id + "spoke9", EntityType.BODY), qCreatedBy(id + "spoke10", EntityType.BODY), qCreatedBy(id + "spoke11", EntityType.BODY), qCreatedBy(id + "ja0", EntityType.BODY), qCreatedBy(id + "peg0", EntityType.BODY)]), "Spiral", color(0.96, 0.47, 0.12));
    finishPart(context, id + "Run_1", qUnion([qCreatedBy(id + "seg0", EntityType.BODY), qCreatedBy(id + "jb0", EntityType.BODY), qCreatedBy(id + "ja1", EntityType.BODY), qCreatedBy(id + "peg1", EntityType.BODY)]), "Run 1", color(0.05, 0.62, 0.58));
    finishPart(context, id + "Run_2", qUnion([qCreatedBy(id + "seg1", EntityType.BODY), qCreatedBy(id + "jb1", EntityType.BODY), qCreatedBy(id + "ja2", EntityType.BODY), qCreatedBy(id + "peg2", EntityType.BODY)]), "Run 2", color(0.96, 0.47, 0.12));
    finishPart(context, id + "Run_3", qUnion([qCreatedBy(id + "seg2", EntityType.BODY), qCreatedBy(id + "jb2", EntityType.BODY), qCreatedBy(id + "ja3", EntityType.BODY), qCreatedBy(id + "peg3", EntityType.BODY)]), "Run 3", color(0.05, 0.62, 0.58));
    finishPart(context, id + "Run_4", qUnion([qCreatedBy(id + "seg3", EntityType.BODY), qCreatedBy(id + "jb3", EntityType.BODY), qCreatedBy(id + "ja4", EntityType.BODY), qCreatedBy(id + "peg4", EntityType.BODY)]), "Run 4", color(0.96, 0.47, 0.12));
    finishPart(context, id + "Run_5", qUnion([qCreatedBy(id + "seg4", EntityType.BODY), qCreatedBy(id + "jb4", EntityType.BODY), qCreatedBy(id + "ja5", EntityType.BODY), qCreatedBy(id + "peg5", EntityType.BODY)]), "Run 5", color(0.05, 0.62, 0.58));
    finishPart(context, id + "Run_6", qUnion([qCreatedBy(id + "seg5", EntityType.BODY), qCreatedBy(id + "jb5", EntityType.BODY), qCreatedBy(id + "ja6", EntityType.BODY), qCreatedBy(id + "peg6", EntityType.BODY)]), "Run 6", color(0.96, 0.47, 0.12));
    finishPart(context, id + "Finish_Bowl", qUnion([qCreatedBy(id + "seg6", EntityType.BODY), qCreatedBy(id + "jb6", EntityType.BODY), qCreatedBy(id + "bowl", EntityType.BODY), qCreatedBy(id + "rib", EntityType.BODY), qCreatedBy(id + "rimpost", EntityType.BODY)]), "Finish Bowl", color(0.05, 0.62, 0.58));
    finishPart(context, id + "Pillar_1", qUnion([qCreatedBy(id + "pil0", EntityType.BODY), qCreatedBy(id + "ppeg0", EntityType.BODY)]), "Pillar 1", color(0.93, 0.93, 0.9));
    finishPart(context, id + "Pillar_2", qUnion([qCreatedBy(id + "pil1", EntityType.BODY), qCreatedBy(id + "foot1", EntityType.BODY), qCreatedBy(id + "ppeg1", EntityType.BODY)]), "Pillar 2", color(0.96, 0.47, 0.12));
    finishPart(context, id + "Pillar_3", qUnion([qCreatedBy(id + "pil2", EntityType.BODY), qCreatedBy(id + "foot2", EntityType.BODY), qCreatedBy(id + "ppeg2", EntityType.BODY)]), "Pillar 3", color(0.93, 0.93, 0.9));
    finishPart(context, id + "Pillar_4", qUnion([qCreatedBy(id + "pil3", EntityType.BODY), qCreatedBy(id + "foot3", EntityType.BODY), qCreatedBy(id + "ppeg3", EntityType.BODY)]), "Pillar 4", color(0.96, 0.47, 0.12));
    finishPart(context, id + "Pillar_5", qUnion([qCreatedBy(id + "pil4", EntityType.BODY), qCreatedBy(id + "foot4", EntityType.BODY), qCreatedBy(id + "ppeg4", EntityType.BODY)]), "Pillar 5", color(0.93, 0.93, 0.9));
    finishPart(context, id + "Pillar_6", qUnion([qCreatedBy(id + "pil5", EntityType.BODY), qCreatedBy(id + "foot5", EntityType.BODY), qCreatedBy(id + "ppeg5", EntityType.BODY)]), "Pillar 6", color(0.96, 0.47, 0.12));
    finishPart(context, id + "Pillar_7", qUnion([qCreatedBy(id + "pil6", EntityType.BODY), qCreatedBy(id + "foot6", EntityType.BODY), qCreatedBy(id + "ppeg6", EntityType.BODY)]), "Pillar 7", color(0.93, 0.93, 0.9));
    });
