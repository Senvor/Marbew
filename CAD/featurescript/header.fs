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
//BODY
    });
