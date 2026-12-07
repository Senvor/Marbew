FeatureScript 3112;
import(path : "onshape/std/common.fs", version : "3112.0");

// Marbew v1: modular marble run matching the cover art. All units mm.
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
                "interval" : vector(0, turns), "clockwise" : true, "helicalPitch" : pitch * millimeter, "spiralPitch" : 0 * meter });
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

annotation { "Feature Type Name" : "Marbew V1" }
export const marbewV1 = defineFeature(function(context is Context, id is Id, definition is map)
    precondition { }
    {
    revolveProfile(context, id + "tower", [[8,20],[11,20],[11,185],[8,185]]);
    revolveProfile(context, id + "towerfill", [[0,20],[8.01,20],[8.01,159.50],[0,159.50]]);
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
    fSplineTrack(context, id + "chute", [P(2.911, 13.694, 164.451), P(5.442, 20.060, 163.729), P(9.582, 24.510, 163.006), P(14.826, 27.080, 162.284), P(20.669, 27.805, 161.562), P(26.607, 26.722, 160.840), P(32.135, 23.866, 160.117), P(36.749, 19.273, 159.395), P(39.944, 12.979, 158.673)], vector(10.47577, 49.28463, -5.74072), vector(15.58548, -47.96716, -5.28361));
    fSplineTrack(context, id + "seg0_0", [P(42.000, 0.000, 102.000), P(42.429, -8.321, 101.127), P(43.240, -16.614, 100.254), P(44.189, -24.893, 99.381)], vector(-0.00000, -24.86394, -2.60473), vector(2.78032, -24.70800, -2.60473));
    fSplineTrack(context, id + "seg0_1", [P(44.189, -24.893, 99.381), P(45.045, -33.182, 98.508), P(45.564, -41.497, 97.635), P(45.457, -49.825, 96.762)], vector(2.78032, -24.70800, -2.60473), vector(-1.63503, -24.81012, -2.60473));
    fSplineTrack(context, id + "seg0_2", [P(45.457, -49.825, 96.762), P(44.389, -58.078, 95.889), P(42.304, -66.141, 95.016), P(39.636, -74.032, 94.143)], vector(-1.63503, -24.81012, -2.60473), vector(-8.63918, -23.31480, -2.60473));
    fSplineTrack(context, id + "seg0_3", [P(39.636, -74.032, 94.143), P(36.421, -81.717, 93.270), P(32.623, -89.131, 92.397), P(28.181, -96.176, 91.524)], vector(-8.63918, -23.31480, -2.60473), vector(-14.20333, -20.40786, -2.60473));
    fSplineTrack(context, id + "seg1_0", [P(28.181, -96.176, 91.524), P(23.001, -102.696, 90.651), P(16.990, -108.454, 89.778), P(10.112, -113.140, 88.905)], vector(-14.20333, -20.40786, -2.60473), vector(-21.64646, -12.23300, -2.60473));
    fSplineTrack(context, id + "seg1_1", [P(10.112, -113.140, 88.905), P(2.634, -116.802, 88.032), P(-5.198, -119.635, 87.159), P(-13.246, -121.784, 86.286)], vector(-21.64646, -12.23300, -2.60473), vector(-24.27839, -5.36426, -2.60473));
    fSplineTrack(context, id + "seg1_2", [P(-13.246, -121.784, 86.286), P(-21.429, -123.345, 85.413), P(-29.696, -124.379, 84.540), P(-38.010, -124.916, 83.667)], vector(-24.27839, -5.36426, -2.60473), vector(-24.84777, -0.89652, -2.60473));
    fSplineTrack(context, id + "seg1_3", [P(-38.010, -124.916, 83.667), P(-46.339, -124.921, 82.794), P(-54.605, -123.950, 81.921), P(-62.718, -122.066, 81.048)], vector(-24.84777, -0.89652, -2.60473), vector(-24.01946, 6.42502, -2.60473));
    fSplineTrack(context, id + "seg2_0", [P(-62.718, -122.066, 81.048), P(-70.687, -119.634, 80.175), P(-78.565, -116.920, 79.302), P(-86.423, -114.145, 78.429)], vector(-24.01946, 6.42502, -2.60473), vector(-23.49410, 8.13895, -2.60473));
    fSplineTrack(context, id + "seg2_1", [P(-86.423, -114.145, 78.429), P(-94.334, -111.528, 77.556), P(-102.373, -109.341, 76.683), P(-110.582, -107.943, 75.810)], vector(-23.49410, 8.13895, -2.60473), vector(-24.71851, 2.68522, -2.60473));
    fSplineTrack(context, id + "seg2_2", [P(-110.582, -107.943, 75.810), P(-118.877, -107.156, 74.937), P(-127.193, -106.631, 74.064), P(-135.524, -106.476, 73.191)], vector(-24.71851, 2.68522, -2.60473), vector(-24.86237, -0.27917, -2.60473));
    fSplineTrack(context, id + "seg2_3", [P(-135.524, -106.476, 73.191), P(-143.846, -106.840, 72.318), P(-152.101, -107.927, 71.445), P(-160.152, -110.030, 70.572)], vector(-24.86237, -0.27917, -2.60473), vector(-23.58798, -7.86272, -2.60473));
    fSplineTrack(context, id + "seg3_0", [P(-160.152, -110.030, 70.572), P(-167.705, -113.501, 69.699), P(-174.546, -118.237, 68.826), P(-180.666, -123.880, 67.953)], vector(-23.58798, -7.86272, -2.60473), vector(-17.30467, -17.85396, -2.60473));
    fSplineTrack(context, id + "seg3_1", [P(-180.666, -123.880, 67.953), P(-186.026, -130.252, 67.080), P(-190.498, -137.274, 66.207), P(-193.775, -144.921, 65.334)], vector(-17.30467, -17.85396, -2.60473), vector(-7.26492, -23.77890, -2.60473));
    fSplineTrack(context, id + "seg3_2", [P(-193.775, -144.921, 65.334), P(-195.275, -153.087, 64.461), P(-194.879, -161.395, 63.588), P(-193.216, -169.551, 62.715)], vector(-7.26492, -23.77890, -2.60473), vector(6.74256, -23.93226, -2.60473));
    fSplineTrack(context, id + "seg3_3", [P(-193.216, -169.551, 62.715), P(-190.600, -177.456, 61.842), P(-187.137, -185.028, 60.969), P(-182.802, -192.133, 60.096)], vector(6.74256, -23.93226, -2.60473), vector(14.32059, -20.32575, -2.60473));
    fSplineTrack(context, id + "seg4_0", [P(-182.802, -192.133, 60.096), P(-177.435, -198.482, 59.223), P(-170.896, -203.609, 58.350), P(-163.578, -207.571, 57.477)], vector(14.32059, -20.32575, -2.60473), vector(22.45306, -10.68060, -2.60473));
    fSplineTrack(context, id + "seg4_1", [P(-163.578, -207.571, 57.477), P(-155.850, -210.679, 56.604), P(-147.907, -213.192, 55.731), P(-139.847, -215.306, 54.858)], vector(22.45306, -10.68060, -2.60473), vector(24.15355, -5.90098, -2.60473));
    fSplineTrack(context, id + "seg4_2", [P(-139.847, -215.306, 54.858), P(-131.728, -217.181, 53.985), P(-123.562, -218.837, 53.112), P(-115.297, -219.882, 52.239)], vector(24.15355, -5.90098, -2.60473), vector(24.76612, -2.20333, -2.60473));
    fSplineTrack(context, id + "seg4_3", [P(-115.297, -219.882, 52.239), P(-106.984, -220.454, 51.366), P(-98.656, -220.746, 50.493), P(-90.325, -220.924, 49.620)], vector(24.76612, -2.20333, -2.60473), vector(24.85873, -0.50886, -2.60473));
    fSplineTrack(context, id + "seg5_0", [P(-90.325, -220.924, 49.620), P(-81.994, -221.140, 48.747), P(-73.672, -221.546, 47.874), P(-65.369, -222.249, 47.001)], vector(24.85873, -0.50886, -2.60473), vector(24.75358, -2.34005, -2.60473));
    fSplineTrack(context, id + "seg5_1", [P(-65.369, -222.249, 47.001), P(-57.067, -222.969, 46.128), P(-48.761, -223.642, 45.255), P(-40.459, -224.372, 44.382)], vector(24.75358, -2.34005, -2.60473), vector(24.75444, -2.33084, -2.60473));
    fSplineTrack(context, id + "seg5_2", [P(-40.459, -224.372, 44.382), P(-32.174, -225.259, 43.509), P(-23.922, -226.416, 42.636), P(-15.738, -227.981, 41.763)], vector(24.75444, -2.33084, -2.60473), vector(24.25404, -5.47329, -2.60473));
    fSplineTrack(context, id + "seg5_3", [P(-15.738, -227.981, 41.763), P(-7.682, -230.103, 40.890), P(0.240, -232.688, 40.017), P(8.051, -235.587, 39.144)], vector(24.25404, -5.47329, -2.60473), vector(23.05980, -9.29844, -2.60473));
    fSplineTrack(context, id + "seg6_0", [P(8.051, -235.587, 39.144), P(14.749, -238.422, 38.382), P(21.284, -241.614, 37.620), P(27.588, -245.238, 36.858)], vector(20.12868, -8.11652, -2.27365), vector(18.51354, -11.32654, -2.27365));
    fSplineTrack(context, id + "seg6_1", [P(27.588, -245.238, 36.858), P(33.566, -249.372, 36.096), P(39.066, -254.119, 35.334), P(43.783, -259.634, 34.572)], vector(18.51354, -11.32654, -2.27365), vector(12.26295, -17.90703, -2.27365));
    fSplineTrack(context, id + "seg6_2", [P(43.783, -259.634, 34.572), P(47.491, -265.882, 33.810), P(50.384, -272.552, 33.048), P(52.806, -279.409, 32.286)], vector(12.26295, -17.90703, -2.27365), vector(6.80355, -20.60954, -2.27365));
    fSplineTrack(context, id + "seg6_3", [P(52.806, -279.409, 32.286), P(55.034, -286.334, 31.524), P(57.341, -293.231, 30.762), P(60.000, -300.000, 30.000)], vector(6.80355, -20.60954, -2.27365), vector(8.30119, -20.05323, -2.27365));
    orientedBox(context, id + "ja0", P(42.000, 0.000, 102.000), vector(-0.00000, -0.99456, -0.10419), vector(0.00000, -0.10419, 0.99456), [-10, 0, -9, 9, -15.50, -8.20]);
    orientedBox(context, id + "jb0", P(42.000, 0.000, 102.000), vector(-0.00000, -0.99456, -0.10419), vector(0.00000, -0.10419, 0.99456), [0, 10, -9, 9, -15.50, -8.20]);
    fCylinder(context, id + "peg0_0", { "bottomCenter" : P(37.500, 2.229, 90.319), "topCenter" : P(37.500, -6.225, 89.433), "radius" : 2.0 * millimeter });
    fCylinder(context, id + "pegtip0_0", { "bottomCenter" : P(37.500, -6.125, 89.443), "topCenter" : P(37.500, -6.722, 89.381), "radius" : 1.6 * millimeter });
    fCylinder(context, id + "hole0_0", { "bottomCenter" : P(37.500, 1.245, 90.216), "topCenter" : P(37.500, -7.219, 89.329), "radius" : 2.15 * millimeter });
    subtractFrom(context, id + "hs0_0", qCreatedBy(id + "jb0", EntityType.BODY), qCreatedBy(id + "hole0_0", EntityType.BODY));
    fCylinder(context, id + "peg0_1", { "bottomCenter" : P(46.500, 2.229, 90.319), "topCenter" : P(46.500, -6.225, 89.433), "radius" : 2.0 * millimeter });
    fCylinder(context, id + "pegtip0_1", { "bottomCenter" : P(46.500, -6.125, 89.443), "topCenter" : P(46.500, -6.722, 89.381), "radius" : 1.6 * millimeter });
    fCylinder(context, id + "hole0_1", { "bottomCenter" : P(46.500, 1.245, 90.216), "topCenter" : P(46.500, -7.219, 89.329), "radius" : 2.15 * millimeter });
    subtractFrom(context, id + "hs0_1", qCreatedBy(id + "jb0", EntityType.BODY), qCreatedBy(id + "hole0_1", EntityType.BODY));
    fCylinder(context, id + "pil0", { "bottomCenter" : P(42.000, 6.588, 4.000), "topCenter" : P(42.000, 6.588, 86.805), "radius" : 4 * millimeter });
    fCylinder(context, id + "basepeg", { "bottomCenter" : P(42.000, 6.588, 1.000), "topCenter" : P(42.000, 6.588, 4.200), "radius" : 2.5 * millimeter });
    fCylinder(context, id + "basehole", { "bottomCenter" : P(42.000, 6.588, 0.500), "topCenter" : P(42.000, 6.588, 4.500), "radius" : 2.65 * millimeter });
    subtractFrom(context, id + "bhs", qCreatedBy(id + "base", EntityType.BODY), qCreatedBy(id + "basehole", EntityType.BODY));
    fCylinder(context, id + "ppeg0", { "bottomCenter" : P(42.000, 6.588, 86.605), "topCenter" : P(42.000, 6.588, 92.105), "radius" : 2 * millimeter });
    fCylinder(context, id + "phole0", { "bottomCenter" : P(42.000, 6.588, 86.105), "topCenter" : P(42.000, 6.588, 92.605), "radius" : 2.15 * millimeter });
    subtractFrom(context, id + "phs0", qCreatedBy(id + "ja0", EntityType.BODY), qCreatedBy(id + "phole0", EntityType.BODY));
    orientedBox(context, id + "ja1", P(28.181, -96.176, 91.524), vector(-0.56813, -0.81631, -0.10419), vector(-0.05952, -0.08552, 0.99456), [-10, 0, -9, 9, -15.50, -8.20]);
    orientedBox(context, id + "jb1", P(28.181, -96.176, 91.524), vector(-0.56813, -0.81631, -0.10419), vector(-0.05952, -0.08552, 0.99456), [0, 10, -9, 9, -15.50, -8.20]);
    fCylinder(context, id + "peg1_0", { "bottomCenter" : P(25.761, -91.776, 79.843), "topCenter" : P(20.932, -98.715, 78.957), "radius" : 2.0 * millimeter });
    fCylinder(context, id + "pegtip1_0", { "bottomCenter" : P(20.988, -98.633, 78.968), "topCenter" : P(20.648, -99.123, 78.905), "radius" : 1.6 * millimeter });
    fCylinder(context, id + "hole1_0", { "bottomCenter" : P(25.198, -92.584, 79.740), "topCenter" : P(20.364, -99.531, 78.853), "radius" : 2.15 * millimeter });
    subtractFrom(context, id + "hs1_0", qCreatedBy(id + "jb1", EntityType.BODY), qCreatedBy(id + "hole1_0", EntityType.BODY));
    fCylinder(context, id + "peg1_1", { "bottomCenter" : P(33.148, -96.917, 79.843), "topCenter" : P(28.319, -103.856, 78.957), "radius" : 2.0 * millimeter });
    fCylinder(context, id + "pegtip1_1", { "bottomCenter" : P(28.376, -103.774, 78.968), "topCenter" : P(28.035, -104.264, 78.905), "radius" : 1.6 * millimeter });
    fCylinder(context, id + "hole1_1", { "bottomCenter" : P(32.585, -97.725, 79.740), "topCenter" : P(27.751, -104.672, 78.853), "radius" : 2.15 * millimeter });
    subtractFrom(context, id + "hs1_1", qCreatedBy(id + "jb1", EntityType.BODY), qCreatedBy(id + "hole1_1", EntityType.BODY));
    fCylinder(context, id + "pil1", { "bottomCenter" : P(31.944, -90.769, 3.000), "topCenter" : P(31.944, -90.769, 76.329), "radius" : 4 * millimeter });
    fCylinder(context, id + "foot1", { "bottomCenter" : P(31.944, -90.769, 0.000), "topCenter" : P(31.944, -90.769, 3.000), "radius" : 11 * millimeter });
    fCylinder(context, id + "ppeg1", { "bottomCenter" : P(31.944, -90.769, 76.129), "topCenter" : P(31.944, -90.769, 81.629), "radius" : 2 * millimeter });
    fCylinder(context, id + "phole1", { "bottomCenter" : P(31.944, -90.769, 75.629), "topCenter" : P(31.944, -90.769, 82.129), "radius" : 2.15 * millimeter });
    subtractFrom(context, id + "phs1", qCreatedBy(id + "ja1", EntityType.BODY), qCreatedBy(id + "phole1", EntityType.BODY));
    orientedBox(context, id + "ja2", P(-62.718, -122.066, 81.048), vector(-0.96078, 0.25700, -0.10419), vector(-0.10065, 0.02692, 0.99456), [-10, 0, -9, 9, -15.50, -8.20]);
    orientedBox(context, id + "jb2", P(-62.718, -122.066, 81.048), vector(-0.96078, 0.25700, -0.10419), vector(-0.10065, 0.02692, 0.99456), [0, 10, -9, 9, -15.50, -8.20]);
    fCylinder(context, id + "peg2_0", { "bottomCenter" : P(-59.401, -118.295, 69.367), "topCenter" : P(-67.568, -116.110, 68.481), "radius" : 2.0 * millimeter });
    fCylinder(context, id + "pegtip2_0", { "bottomCenter" : P(-67.472, -116.136, 68.492), "topCenter" : P(-68.048, -115.982, 68.429), "radius" : 1.6 * millimeter });
    fCylinder(context, id + "hole2_0", { "bottomCenter" : P(-60.353, -118.040, 69.264), "topCenter" : P(-68.529, -115.853, 68.377), "radius" : 2.15 * millimeter });
    subtractFrom(context, id + "hs2_0", qCreatedBy(id + "jb2", EntityType.BODY), qCreatedBy(id + "hole2_0", EntityType.BODY));
    fCylinder(context, id + "peg2_1", { "bottomCenter" : P(-61.727, -126.989, 69.367), "topCenter" : P(-69.894, -124.805, 68.481), "radius" : 2.0 * millimeter });
    fCylinder(context, id + "pegtip2_1", { "bottomCenter" : P(-69.798, -124.830, 68.492), "topCenter" : P(-70.374, -124.676, 68.429), "radius" : 1.6 * millimeter });
    fCylinder(context, id + "hole2_1", { "bottomCenter" : P(-62.678, -126.735, 69.264), "topCenter" : P(-70.854, -124.548, 68.377), "radius" : 2.15 * millimeter });
    subtractFrom(context, id + "hs2_1", qCreatedBy(id + "jb2", EntityType.BODY), qCreatedBy(id + "hole2_1", EntityType.BODY));
    fCylinder(context, id + "pil2", { "bottomCenter" : P(-56.354, -123.768, 3.000), "topCenter" : P(-56.354, -123.768, 65.853), "radius" : 4 * millimeter });
    fCylinder(context, id + "foot2", { "bottomCenter" : P(-56.354, -123.768, 0.000), "topCenter" : P(-56.354, -123.768, 3.000), "radius" : 11 * millimeter });
    fCylinder(context, id + "ppeg2", { "bottomCenter" : P(-56.354, -123.768, 65.653), "topCenter" : P(-56.354, -123.768, 71.153), "radius" : 2 * millimeter });
    fCylinder(context, id + "phole2", { "bottomCenter" : P(-56.354, -123.768, 65.153), "topCenter" : P(-56.354, -123.768, 71.653), "radius" : 2.15 * millimeter });
    subtractFrom(context, id + "phs2", qCreatedBy(id + "ja2", EntityType.BODY), qCreatedBy(id + "phole2", EntityType.BODY));
    orientedBox(context, id + "ja3", P(-160.152, -110.030, 70.572), vector(-0.94352, -0.31451, -0.10419), vector(-0.09884, -0.03295, 0.99456), [-10, 0, -9, 9, -15.50, -8.20]);
    orientedBox(context, id + "jb3", P(-160.152, -110.030, 70.572), vector(-0.94352, -0.31451, -0.10419), vector(-0.09884, -0.03295, 0.99456), [0, 10, -9, 9, -15.50, -8.20]);
    fCylinder(context, id + "peg3_0", { "bottomCenter" : P(-159.460, -105.056, 58.891), "topCenter" : P(-167.480, -107.730, 58.005), "radius" : 2.0 * millimeter });
    fCylinder(context, id + "pegtip3_0", { "bottomCenter" : P(-167.385, -107.698, 58.016), "topCenter" : P(-167.952, -107.887, 57.953), "radius" : 1.6 * millimeter });
    fCylinder(context, id + "hole3_0", { "bottomCenter" : P(-160.394, -105.368, 58.788), "topCenter" : P(-168.423, -108.044, 57.901), "radius" : 2.15 * millimeter });
    subtractFrom(context, id + "hs3_0", qCreatedBy(id + "jb3", EntityType.BODY), qCreatedBy(id + "hole3_0", EntityType.BODY));
    fCylinder(context, id + "peg3_1", { "bottomCenter" : P(-156.614, -113.594, 58.891), "topCenter" : P(-164.634, -116.268, 58.005), "radius" : 2.0 * millimeter });
    fCylinder(context, id + "pegtip3_1", { "bottomCenter" : P(-164.539, -116.236, 58.016), "topCenter" : P(-165.105, -116.425, 57.953), "radius" : 1.6 * millimeter });
    fCylinder(context, id + "hole3_1", { "bottomCenter" : P(-157.548, -113.906, 58.788), "topCenter" : P(-165.577, -116.582, 57.901), "radius" : 2.15 * millimeter });
    subtractFrom(context, id + "hs3_1", qCreatedBy(id + "jb3", EntityType.BODY), qCreatedBy(id + "hole3_1", EntityType.BODY));
    fCylinder(context, id + "pil3", { "bottomCenter" : P(-153.902, -107.947, 3.000), "topCenter" : P(-153.902, -107.947, 55.377), "radius" : 4 * millimeter });
    fCylinder(context, id + "foot3", { "bottomCenter" : P(-153.902, -107.947, 0.000), "topCenter" : P(-153.902, -107.947, 3.000), "radius" : 11 * millimeter });
    fCylinder(context, id + "ppeg3", { "bottomCenter" : P(-153.902, -107.947, 55.177), "topCenter" : P(-153.902, -107.947, 60.677), "radius" : 2 * millimeter });
    fCylinder(context, id + "phole3", { "bottomCenter" : P(-153.902, -107.947, 54.677), "topCenter" : P(-153.902, -107.947, 61.177), "radius" : 2.15 * millimeter });
    subtractFrom(context, id + "phs3", qCreatedBy(id + "ja3", EntityType.BODY), qCreatedBy(id + "phole3", EntityType.BODY));
    orientedBox(context, id + "ja4", P(-182.802, -192.133, 60.096), vector(0.57282, -0.81303, -0.10419), vector(0.06001, -0.08517, 0.99456), [-10, 0, -9, 9, -15.50, -8.20]);
    orientedBox(context, id + "jb4", P(-182.802, -192.133, 60.096), vector(0.57282, -0.81303, -0.10419), vector(0.06001, -0.08517, 0.99456), [0, 10, -9, 9, -15.50, -8.20]);
    fCylinder(context, id + "peg4_0", { "bottomCenter" : P(-187.765, -192.902, 48.415), "topCenter" : P(-182.896, -199.813, 47.529), "radius" : 2.0 * millimeter });
    fCylinder(context, id + "pegtip4_0", { "bottomCenter" : P(-182.953, -199.732, 47.540), "topCenter" : P(-182.609, -200.220, 47.477), "radius" : 1.6 * millimeter });
    fCylinder(context, id + "hole4_0", { "bottomCenter" : P(-187.197, -193.707, 48.312), "topCenter" : P(-182.323, -200.626, 47.425), "radius" : 2.15 * millimeter });
    subtractFrom(context, id + "hs4_0", qCreatedBy(id + "jb4", EntityType.BODY), qCreatedBy(id + "hole4_0", EntityType.BODY));
    fCylinder(context, id + "peg4_1", { "bottomCenter" : P(-180.407, -187.719, 48.415), "topCenter" : P(-175.538, -194.629, 47.529), "radius" : 2.0 * millimeter });
    fCylinder(context, id + "pegtip4_1", { "bottomCenter" : P(-175.595, -194.548, 47.540), "topCenter" : P(-175.252, -195.036, 47.477), "radius" : 1.6 * millimeter });
    fCylinder(context, id + "hole4_1", { "bottomCenter" : P(-179.840, -188.524, 48.312), "topCenter" : P(-174.965, -195.442, 47.425), "radius" : 2.15 * millimeter });
    subtractFrom(context, id + "hs4_1", qCreatedBy(id + "jb4", EntityType.BODY), qCreatedBy(id + "hole4_1", EntityType.BODY));
    fCylinder(context, id + "pil4", { "bottomCenter" : P(-186.596, -186.747, 3.000), "topCenter" : P(-186.596, -186.747, 44.902), "radius" : 4 * millimeter });
    fCylinder(context, id + "foot4", { "bottomCenter" : P(-186.596, -186.747, 0.000), "topCenter" : P(-186.596, -186.747, 3.000), "radius" : 11 * millimeter });
    fCylinder(context, id + "ppeg4", { "bottomCenter" : P(-186.596, -186.747, 44.702), "topCenter" : P(-186.596, -186.747, 50.202), "radius" : 2 * millimeter });
    fCylinder(context, id + "phole4", { "bottomCenter" : P(-186.596, -186.747, 44.202), "topCenter" : P(-186.596, -186.747, 50.702), "radius" : 2.15 * millimeter });
    subtractFrom(context, id + "phs4", qCreatedBy(id + "ja4", EntityType.BODY), qCreatedBy(id + "phole4", EntityType.BODY));
    orientedBox(context, id + "ja5", P(-90.325, -220.924, 49.620), vector(0.99435, -0.02035, -0.10419), vector(0.10417, -0.00213, 0.99456), [-10, 0, -9, 9, -15.50, -8.20]);
    orientedBox(context, id + "jb5", P(-90.325, -220.924, 49.620), vector(0.99435, -0.02035, -0.10419), vector(0.10417, -0.00213, 0.99456), [0, 10, -9, 9, -15.50, -8.20]);
    fCylinder(context, id + "peg5_0", { "bottomCenter" : P(-92.646, -225.377, 37.939), "topCenter" : P(-84.194, -225.550, 37.053), "radius" : 2.0 * millimeter });
    fCylinder(context, id + "pegtip5_0", { "bottomCenter" : P(-84.293, -225.548, 37.064), "topCenter" : P(-83.697, -225.560, 37.001), "radius" : 1.6 * millimeter });
    fCylinder(context, id + "hole5_0", { "bottomCenter" : P(-91.661, -225.397, 37.836), "topCenter" : P(-83.199, -225.570, 36.949), "radius" : 2.15 * millimeter });
    subtractFrom(context, id + "hs5_0", qCreatedBy(id + "jb5", EntityType.BODY), qCreatedBy(id + "hole5_0", EntityType.BODY));
    fCylinder(context, id + "peg5_1", { "bottomCenter" : P(-92.462, -216.379, 37.939), "topCenter" : P(-84.010, -216.552, 37.053), "radius" : 2.0 * millimeter });
    fCylinder(context, id + "pegtip5_1", { "bottomCenter" : P(-84.109, -216.550, 37.064), "topCenter" : P(-83.512, -216.562, 37.001), "radius" : 1.6 * millimeter });
    fCylinder(context, id + "hole5_1", { "bottomCenter" : P(-91.477, -216.399, 37.836), "topCenter" : P(-83.015, -216.572, 36.949), "radius" : 2.15 * millimeter });
    subtractFrom(context, id + "hs5_1", qCreatedBy(id + "jb5", EntityType.BODY), qCreatedBy(id + "hole5_1", EntityType.BODY));
    fCylinder(context, id + "pil5", { "bottomCenter" : P(-96.911, -220.789, 3.000), "topCenter" : P(-96.911, -220.789, 34.426), "radius" : 4 * millimeter });
    fCylinder(context, id + "foot5", { "bottomCenter" : P(-96.911, -220.789, 0.000), "topCenter" : P(-96.911, -220.789, 3.000), "radius" : 11 * millimeter });
    fCylinder(context, id + "ppeg5", { "bottomCenter" : P(-96.911, -220.789, 34.226), "topCenter" : P(-96.911, -220.789, 39.726), "radius" : 2 * millimeter });
    fCylinder(context, id + "phole5", { "bottomCenter" : P(-96.911, -220.789, 33.726), "topCenter" : P(-96.911, -220.789, 40.226), "radius" : 2.15 * millimeter });
    subtractFrom(context, id + "phs5", qCreatedBy(id + "ja5", EntityType.BODY), qCreatedBy(id + "phole5", EntityType.BODY));
    orientedBox(context, id + "ja6", P(8.051, -235.587, 39.144), vector(0.92239, -0.37194, -0.10419), vector(0.09663, -0.03896, 0.99456), [-10, 0, -9, 9, -15.50, -8.20]);
    orientedBox(context, id + "jb6", P(8.051, -235.587, 39.144), vector(0.92239, -0.37194, -0.10419), vector(0.09663, -0.03896, 0.99456), [0, 10, -9, 9, -15.50, -8.20]);
    fCylinder(context, id + "peg6_0", { "bottomCenter" : P(4.301, -238.927, 27.463), "topCenter" : P(12.141, -242.088, 26.577), "radius" : 2.0 * millimeter });
    fCylinder(context, id + "pegtip6_0", { "bottomCenter" : P(12.049, -242.051, 26.588), "topCenter" : P(12.602, -242.274, 26.525), "radius" : 1.6 * millimeter });
    fCylinder(context, id + "hole6_0", { "bottomCenter" : P(5.214, -239.295, 27.360), "topCenter" : P(13.064, -242.460, 26.473), "radius" : 2.15 * millimeter });
    subtractFrom(context, id + "hs6_0", qCreatedBy(id + "jb6", EntityType.BODY), qCreatedBy(id + "hole6_0", EntityType.BODY));
    fCylinder(context, id + "peg6_1", { "bottomCenter" : P(7.667, -230.580, 27.463), "topCenter" : P(15.507, -233.741, 26.577), "radius" : 2.0 * millimeter });
    fCylinder(context, id + "pegtip6_1", { "bottomCenter" : P(15.415, -233.704, 26.588), "topCenter" : P(15.968, -233.927, 26.525), "radius" : 1.6 * millimeter });
    fCylinder(context, id + "hole6_1", { "bottomCenter" : P(8.580, -230.948, 27.360), "topCenter" : P(16.429, -234.113, 26.473), "radius" : 2.15 * millimeter });
    subtractFrom(context, id + "hs6_1", qCreatedBy(id + "jb6", EntityType.BODY), qCreatedBy(id + "hole6_1", EntityType.BODY));
    fCylinder(context, id + "pil6", { "bottomCenter" : P(1.942, -233.123, 3.000), "topCenter" : P(1.942, -233.123, 23.950), "radius" : 4 * millimeter });
    fCylinder(context, id + "foot6", { "bottomCenter" : P(1.942, -233.123, 0.000), "topCenter" : P(1.942, -233.123, 3.000), "radius" : 11 * millimeter });
    fCylinder(context, id + "ppeg6", { "bottomCenter" : P(1.942, -233.123, 23.750), "topCenter" : P(1.942, -233.123, 29.250), "radius" : 2 * millimeter });
    fCylinder(context, id + "phole6", { "bottomCenter" : P(1.942, -233.123, 23.250), "topCenter" : P(1.942, -233.123, 29.750), "radius" : 2.15 * millimeter });
    subtractFrom(context, id + "phs6", qCreatedBy(id + "ja6", EntityType.BODY), qCreatedBy(id + "phole6", EntityType.BODY));
    revolveProfileAt(context, id + "bowl", P(101.578, -282.788, 0.000), [[0,2],[55.0,17.0],[55.0,0],[57.5,0],[57.5,40.0],[55.0,40.0],[55.0,20.0],[8,5],[0,4.5]]);
    orientedBox(context, id + "notch", P(47.798, -266.523, 0.000), vector(0.42821, -0.89765, 0.00000), vector(0.00000, 0.00000, 1.00000), [-9, 9, -10.5, 10.5, 19.50, 41.00]);
    subtractFrom(context, id + "ncut", qCreatedBy(id + "bowl", EntityType.BODY), qCreatedBy(id + "notch", EntityType.BODY));
    fCylinder(context, id + "rimpost", { "bottomCenter" : P(47.798, -266.523, 19.000), "topCenter" : P(47.798, -266.523, 25.436), "radius" : 3.5 * millimeter });
    fCylinder(context, id + "tunnel", { "bottomCenter" : P(-1.247, -5.869, 166.730), "topCenter" : P(3.221, 15.152, 164.281), "radius" : 7 * millimeter });
    subtractFrom(context, id + "tcut", qUnion([qCreatedBy(id + "tower", EntityType.BODY), qCreatedBy(id + "towerfill", EntityType.BODY), qCreatedBy(id + "sleeve", EntityType.BODY)]), qCreatedBy(id + "tunnel", EntityType.BODY));
    finishPart(context, id + "Tower", qUnion([qCreatedBy(id + "tower", EntityType.BODY), qCreatedBy(id + "towerfill", EntityType.BODY), qCreatedBy(id + "ledge", EntityType.BODY), qCreatedBy(id + "base", EntityType.BODY), qCreatedBy(id + "leg0", EntityType.BODY), qCreatedBy(id + "leg1", EntityType.BODY), qCreatedBy(id + "leg2", EntityType.BODY), qCreatedBy(id + "leg3", EntityType.BODY)]), "Tower", color(0.05, 0.62, 0.58));
    finishPart(context, id + "Funnel", qUnion([qCreatedBy(id + "funnel", EntityType.BODY)]), "Funnel", color(0.05, 0.62, 0.58));
    finishPart(context, id + "Spiral", qUnion([qCreatedBy(id + "spiral", EntityType.BODY), qCreatedBy(id + "sleeve", EntityType.BODY), qCreatedBy(id + "spoke1", EntityType.BODY), qCreatedBy(id + "spoke2", EntityType.BODY), qCreatedBy(id + "spoke3", EntityType.BODY), qCreatedBy(id + "spoke4", EntityType.BODY), qCreatedBy(id + "spoke5", EntityType.BODY), qCreatedBy(id + "spoke6", EntityType.BODY), qCreatedBy(id + "spoke7", EntityType.BODY), qCreatedBy(id + "spoke8", EntityType.BODY), qCreatedBy(id + "spoke9", EntityType.BODY), qCreatedBy(id + "spoke10", EntityType.BODY), qCreatedBy(id + "spoke11", EntityType.BODY), qCreatedBy(id + "chute", EntityType.BODY), qCreatedBy(id + "ja0", EntityType.BODY), qCreatedBy(id + "peg0_0", EntityType.BODY), qCreatedBy(id + "pegtip0_0", EntityType.BODY), qCreatedBy(id + "peg0_1", EntityType.BODY), qCreatedBy(id + "pegtip0_1", EntityType.BODY)]), "Spiral", color(0.96, 0.47, 0.12));
    finishPart(context, id + "Run_1", qUnion([qCreatedBy(id + "seg0_0", EntityType.BODY), qCreatedBy(id + "seg0_1", EntityType.BODY), qCreatedBy(id + "seg0_2", EntityType.BODY), qCreatedBy(id + "seg0_3", EntityType.BODY), qCreatedBy(id + "jb0", EntityType.BODY), qCreatedBy(id + "ja1", EntityType.BODY), qCreatedBy(id + "peg1_0", EntityType.BODY), qCreatedBy(id + "pegtip1_0", EntityType.BODY), qCreatedBy(id + "peg1_1", EntityType.BODY), qCreatedBy(id + "pegtip1_1", EntityType.BODY)]), "Run 1", color(0.05, 0.62, 0.58));
    finishPart(context, id + "Run_2", qUnion([qCreatedBy(id + "seg1_0", EntityType.BODY), qCreatedBy(id + "seg1_1", EntityType.BODY), qCreatedBy(id + "seg1_2", EntityType.BODY), qCreatedBy(id + "seg1_3", EntityType.BODY), qCreatedBy(id + "jb1", EntityType.BODY), qCreatedBy(id + "ja2", EntityType.BODY), qCreatedBy(id + "peg2_0", EntityType.BODY), qCreatedBy(id + "pegtip2_0", EntityType.BODY), qCreatedBy(id + "peg2_1", EntityType.BODY), qCreatedBy(id + "pegtip2_1", EntityType.BODY)]), "Run 2", color(0.96, 0.47, 0.12));
    finishPart(context, id + "Run_3", qUnion([qCreatedBy(id + "seg2_0", EntityType.BODY), qCreatedBy(id + "seg2_1", EntityType.BODY), qCreatedBy(id + "seg2_2", EntityType.BODY), qCreatedBy(id + "seg2_3", EntityType.BODY), qCreatedBy(id + "jb2", EntityType.BODY), qCreatedBy(id + "ja3", EntityType.BODY), qCreatedBy(id + "peg3_0", EntityType.BODY), qCreatedBy(id + "pegtip3_0", EntityType.BODY), qCreatedBy(id + "peg3_1", EntityType.BODY), qCreatedBy(id + "pegtip3_1", EntityType.BODY)]), "Run 3", color(0.05, 0.62, 0.58));
    finishPart(context, id + "Run_4", qUnion([qCreatedBy(id + "seg3_0", EntityType.BODY), qCreatedBy(id + "seg3_1", EntityType.BODY), qCreatedBy(id + "seg3_2", EntityType.BODY), qCreatedBy(id + "seg3_3", EntityType.BODY), qCreatedBy(id + "jb3", EntityType.BODY), qCreatedBy(id + "ja4", EntityType.BODY), qCreatedBy(id + "peg4_0", EntityType.BODY), qCreatedBy(id + "pegtip4_0", EntityType.BODY), qCreatedBy(id + "peg4_1", EntityType.BODY), qCreatedBy(id + "pegtip4_1", EntityType.BODY)]), "Run 4", color(0.96, 0.47, 0.12));
    finishPart(context, id + "Run_5", qUnion([qCreatedBy(id + "seg4_0", EntityType.BODY), qCreatedBy(id + "seg4_1", EntityType.BODY), qCreatedBy(id + "seg4_2", EntityType.BODY), qCreatedBy(id + "seg4_3", EntityType.BODY), qCreatedBy(id + "jb4", EntityType.BODY), qCreatedBy(id + "ja5", EntityType.BODY), qCreatedBy(id + "peg5_0", EntityType.BODY), qCreatedBy(id + "pegtip5_0", EntityType.BODY), qCreatedBy(id + "peg5_1", EntityType.BODY), qCreatedBy(id + "pegtip5_1", EntityType.BODY)]), "Run 5", color(0.05, 0.62, 0.58));
    finishPart(context, id + "Run_6", qUnion([qCreatedBy(id + "seg5_0", EntityType.BODY), qCreatedBy(id + "seg5_1", EntityType.BODY), qCreatedBy(id + "seg5_2", EntityType.BODY), qCreatedBy(id + "seg5_3", EntityType.BODY), qCreatedBy(id + "jb5", EntityType.BODY), qCreatedBy(id + "ja6", EntityType.BODY), qCreatedBy(id + "peg6_0", EntityType.BODY), qCreatedBy(id + "pegtip6_0", EntityType.BODY), qCreatedBy(id + "peg6_1", EntityType.BODY), qCreatedBy(id + "pegtip6_1", EntityType.BODY)]), "Run 6", color(0.96, 0.47, 0.12));
    finishPart(context, id + "Finish_Bowl", qUnion([qCreatedBy(id + "seg6_0", EntityType.BODY), qCreatedBy(id + "seg6_1", EntityType.BODY), qCreatedBy(id + "seg6_2", EntityType.BODY), qCreatedBy(id + "seg6_3", EntityType.BODY), qCreatedBy(id + "jb6", EntityType.BODY), qCreatedBy(id + "bowl", EntityType.BODY), qCreatedBy(id + "rimpost", EntityType.BODY)]), "Finish Bowl", color(0.05, 0.62, 0.58));
    finishPart(context, id + "Pillar_1", qUnion([qCreatedBy(id + "pil0", EntityType.BODY), qCreatedBy(id + "basepeg", EntityType.BODY), qCreatedBy(id + "ppeg0", EntityType.BODY)]), "Pillar 1", color(0.93, 0.93, 0.9));
    finishPart(context, id + "Pillar_2", qUnion([qCreatedBy(id + "pil1", EntityType.BODY), qCreatedBy(id + "foot1", EntityType.BODY), qCreatedBy(id + "ppeg1", EntityType.BODY)]), "Pillar 2", color(0.96, 0.47, 0.12));
    finishPart(context, id + "Pillar_3", qUnion([qCreatedBy(id + "pil2", EntityType.BODY), qCreatedBy(id + "foot2", EntityType.BODY), qCreatedBy(id + "ppeg2", EntityType.BODY)]), "Pillar 3", color(0.93, 0.93, 0.9));
    finishPart(context, id + "Pillar_4", qUnion([qCreatedBy(id + "pil3", EntityType.BODY), qCreatedBy(id + "foot3", EntityType.BODY), qCreatedBy(id + "ppeg3", EntityType.BODY)]), "Pillar 4", color(0.96, 0.47, 0.12));
    finishPart(context, id + "Pillar_5", qUnion([qCreatedBy(id + "pil4", EntityType.BODY), qCreatedBy(id + "foot4", EntityType.BODY), qCreatedBy(id + "ppeg4", EntityType.BODY)]), "Pillar 5", color(0.93, 0.93, 0.9));
    finishPart(context, id + "Pillar_6", qUnion([qCreatedBy(id + "pil5", EntityType.BODY), qCreatedBy(id + "foot5", EntityType.BODY), qCreatedBy(id + "ppeg5", EntityType.BODY)]), "Pillar 6", color(0.96, 0.47, 0.12));
    finishPart(context, id + "Pillar_7", qUnion([qCreatedBy(id + "pil6", EntityType.BODY), qCreatedBy(id + "foot6", EntityType.BODY), qCreatedBy(id + "ppeg6", EntityType.BODY)]), "Pillar 7", color(0.93, 0.93, 0.9));
    });
