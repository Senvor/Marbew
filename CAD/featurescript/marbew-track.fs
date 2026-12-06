FeatureScript 3112;
import(path : "onshape/std/common.fs", version : "3112.0");

// Marbew drop tower: hollow tube with a funnel on top. Units mm.
annotation { "Feature Type Name" : "Marbew Funnel Tower" }
export const marbewFunnelTower = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        annotation { "Name" : "Tower height" }
        isLength(definition.towerH, { (millimeter) : [20, 120, 500] } as LengthBoundSpec);
        annotation { "Name" : "Funnel top radius" }
        isLength(definition.topR, { (millimeter) : [10, 25, 100] } as LengthBoundSpec);
        annotation { "Name" : "Funnel height" }
        isLength(definition.funnelH, { (millimeter) : [5, 20, 100] } as LengthBoundSpec);
        annotation { "Name" : "Tube inner radius" }
        isLength(definition.innerR, { (millimeter) : [2, 5, 50] } as LengthBoundSpec);
        annotation { "Name" : "Wall thickness" }
        isLength(definition.wall, { (millimeter) : [0.8, 2, 10] } as LengthBoundSpec);
    }
    {
        const H = definition.towerH;
        const rI = definition.innerR;
        const rO = definition.innerR + definition.wall;
        const t = definition.wall;
        const R = definition.topR;
        const fH = definition.funnelH;

        // Sketch on the XZ plane: sketch x = world X (radius), sketch y = world Z (height)
        var sk = newSketchOnPlane(context, id + "sk", {
                "sketchPlane" : plane(vector(0, 0, 0) * meter, vector(0, -1, 0), vector(1, 0, 0))
            });
        skPolyline(sk, "profile", {
                    "points" : [
                        vector(rI, 0 * meter),
                        vector(rO, 0 * meter),
                        vector(rO, H - t),
                        vector(R + t, H + fH - t),
                        vector(R + t, H + fH),
                        vector(R, H + fH),
                        vector(rI, H),
                        vector(rI, 0 * meter)
                    ]
                });
        skSolve(sk);

        opRevolve(context, id + "rev", {
                    "entities" : qSketchRegion(id + "sk"),
                    "axis" : line(vector(0, 0, 0) * meter, vector(0, 0, 1)),
                    "angleForward" : 2 * PI * radian
                });
        opDeleteBodies(context, id + "cleanup", { "entities" : qCreatedBy(id + "sk", EntityType.BODY) });
        setProperty(context, { "entities" : qCreatedBy(id + "rev", EntityType.BODY), "propertyType" : PropertyType.NAME, "value" : "Funnel Tower" });
    });

// Marbew spiral: U-channel helix wrapped around the tower, fed by a sloped exit tunnel from the tower bore.
annotation { "Feature Type Name" : "Marbew Spiral" }
export const marbewSpiral = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        annotation { "Name" : "Track center radius" }
        isLength(definition.rh, { (millimeter) : [8, 13.5, 200] } as LengthBoundSpec);
        annotation { "Name" : "Top height" }
        isLength(definition.zTop, { (millimeter) : [20, 99, 500] } as LengthBoundSpec);
        annotation { "Name" : "Bottom height" }
        isLength(definition.z0, { (millimeter) : [0, 15, 500] } as LengthBoundSpec);
        annotation { "Name" : "Turns" }
        isInteger(definition.turns, { (unitless) : [1, 3, 20] } as IntegerBoundSpec);
        annotation { "Name" : "Channel inner radius" }
        isLength(definition.ri, { (millimeter) : [2, 4.5, 50] } as LengthBoundSpec);
        annotation { "Name" : "Channel wall" }
        isLength(definition.wall, { (millimeter) : [0.8, 2, 10] } as LengthBoundSpec);
        annotation { "Name" : "Tower bore radius" }
        isLength(definition.bore, { (millimeter) : [2, 5, 50] } as LengthBoundSpec);
    }
    {
        const rh = definition.rh;
        const ri = definition.ri;
        const ro = definition.ri + definition.wall;
        const z0 = definition.z0;
        const pitch = (definition.zTop - z0) / definition.turns;
        const ang = atan(pitch / (2 * PI * rh));
        const start = vector(rh, 0 * meter, z0);
        const tangent = vector(0, cos(ang), sin(ang));

        opHelix(context, id + "helix", {
                    "direction" : vector(0, 0, 1),
                    "axisStart" : vector(0, 0, 0) * meter,
                    "startPoint" : start,
                    "interval" : vector(0, definition.turns),
                    "clockwise" : false,
                    "helicalPitch" : pitch,
                    "spiralPitch" : 0 * meter
                });

        var sk = newSketchOnPlane(context, id + "sk", { "sketchPlane" : plane(start, tangent, vector(1, 0, 0)) });
        const zero = 0 * meter;
        skArc(sk, "outer", { "start" : vector(-ro, zero), "mid" : vector(zero, ro), "end" : vector(ro, zero) });
        skLineSegment(sk, "r", { "start" : vector(ro, zero), "end" : vector(ri, zero) });
        skArc(sk, "inner", { "start" : vector(ri, zero), "mid" : vector(zero, ri), "end" : vector(-ri, zero) });
        skLineSegment(sk, "l", { "start" : vector(-ri, zero), "end" : vector(-ro, zero) });
        skSolve(sk);

        opSweep(context, id + "sweep", {
                    "profiles" : qSketchRegion(id + "sk"),
                    "path" : qCreatedBy(id + "helix", EntityType.EDGE)
                });
        opDeleteBodies(context, id + "cleanup", { "entities" : qUnion([qCreatedBy(id + "sk", EntityType.BODY), qCreatedBy(id + "helix", EntityType.BODY)]) });

        // Fill the tower bore below the exit, then carve a sloped tunnel out to the spiral's top end.
        const zt = definition.zTop;
        fCylinder(context, id + "fill", { "bottomCenter" : vector(0, 0, 0) * meter, "topCenter" : vector(zero, zero, zt + 9 * millimeter), "radius" : definition.bore + 0.01 * millimeter });
        opBoolean(context, id + "union", { "tools" : qBodyType(qEverything(EntityType.BODY), BodyType.SOLID), "operationType" : BooleanOperationType.UNION });
        fCylinder(context, id + "tunnel", { "topCenter" : vector(zero, zero, zt + 12 * millimeter), "bottomCenter" : vector(rh + 1 * millimeter, zero, zt + 1 * millimeter), "radius" : ri });
        opBoolean(context, id + "cut", { "tools" : qCreatedBy(id + "tunnel", EntityType.BODY), "targets" : qSubtraction(qBodyType(qEverything(EntityType.BODY), BodyType.SOLID), qCreatedBy(id + "tunnel", EntityType.BODY)), "operationType" : BooleanOperationType.SUBTRACTION });
    });

// Marbew wavy run: U-channel on a wavy descending spline along -Y from the spiral's bottom end, on pillars.
annotation { "Feature Type Name" : "Marbew Wavy Run" }
export const marbewWavyRun = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        annotation { "Name" : "Start X" }
        isLength(definition.x0, { (millimeter) : [0, 12.8, 500] } as LengthBoundSpec);
        annotation { "Name" : "Start height" }
        isLength(definition.z0, { (millimeter) : [10, 50, 500] } as LengthBoundSpec);
        annotation { "Name" : "Run length" }
        isLength(definition.len, { (millimeter) : [40, 170, 1000] } as LengthBoundSpec);
        annotation { "Name" : "Total drop" }
        isLength(definition.drop, { (millimeter) : [0, 38, 500] } as LengthBoundSpec);
        annotation { "Name" : "Wave amplitude" }
        isLength(definition.amp, { (millimeter) : [0, 4, 50] } as LengthBoundSpec);
        annotation { "Name" : "Wavelength" }
        isLength(definition.wl, { (millimeter) : [10, 80, 500] } as LengthBoundSpec);
        annotation { "Name" : "Channel inner radius" }
        isLength(definition.ri, { (millimeter) : [2, 4.5, 50] } as LengthBoundSpec);
        annotation { "Name" : "Channel wall" }
        isLength(definition.wall, { (millimeter) : [0.8, 2, 10] } as LengthBoundSpec);
        annotation { "Name" : "Pillar radius" }
        isLength(definition.pr, { (millimeter) : [1, 3, 20] } as LengthBoundSpec);
    }
    {
        const ri = definition.ri;
        const ro = ri + definition.wall;
        const zero = 0 * meter;
        const n = 34;
        var pts = [];
        for (var i = 0; i <= n; i += 1)
        {
            const s = definition.len * i / n;
            const z = definition.z0 - definition.drop * i / n - definition.amp * sin(2 * PI * radian * (s / definition.wl));
            pts = append(pts, vector(definition.x0, -s, z));
        }
        opFitSpline(context, id + "path", { "points" : pts });

        var t = normalize(pts[1] - pts[0]);
        var sk = newSketchOnPlane(context, id + "sk", { "sketchPlane" : plane(pts[0], t, vector(1, 0, 0)) });
        skArc(sk, "outer", { "start" : vector(-ro, zero), "mid" : vector(zero, -ro), "end" : vector(ro, zero) });
        skLineSegment(sk, "r", { "start" : vector(ro, zero), "end" : vector(ri, zero) });
        skArc(sk, "inner", { "start" : vector(ri, zero), "mid" : vector(zero, -ri), "end" : vector(-ri, zero) });
        skLineSegment(sk, "l", { "start" : vector(-ri, zero), "end" : vector(-ro, zero) });
        skSolve(sk);
        opSweep(context, id + "sweep", { "profiles" : qSketchRegion(id + "sk"), "path" : qCreatedBy(id + "path", EntityType.EDGE) });
        opDeleteBodies(context, id + "cleanup", { "entities" : qUnion([qCreatedBy(id + "sk", EntityType.BODY), qCreatedBy(id + "path", EntityType.BODY)]) });

        // Pillars with round feet at every second wave trough/peak
        var k = 0;
        for (var i = 8; i <= n - 8; i += 8)
        {
            const p = pts[i];
            fCylinder(context, id + ("pillar" ~ k), { "bottomCenter" : vector(p[0], p[1], zero), "topCenter" : vector(p[0], p[1], p[2] - ri - 1.2 * millimeter), "radius" : definition.pr });
            fCylinder(context, id + ("foot" ~ k), { "bottomCenter" : vector(p[0], p[1], zero), "topCenter" : vector(p[0], p[1], 2 * millimeter), "radius" : definition.pr * 2.2 });
            k += 1;
        }
        opBoolean(context, id + "union", { "tools" : qBodyType(qEverything(EntityType.BODY), BodyType.SOLID), "operationType" : BooleanOperationType.UNION });
    });

// Marbew finish bowl: vortex bowl the run's end drops into tangentially, with a post from the rim up to the track.
annotation { "Feature Type Name" : "Marbew Finish Bowl" }
export const marbewFinishBowl = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        annotation { "Name" : "Track X" }
        isLength(definition.tx, { (millimeter) : [-500, 12.8, 500] } as LengthBoundSpec);
        annotation { "Name" : "Track end Y" }
        isLength(definition.ty, { (millimeter) : [-1000, -170, 1000] } as LengthBoundSpec);
        annotation { "Name" : "Entry radius" }
        isLength(definition.re, { (millimeter) : [10, 30, 200] } as LengthBoundSpec);
        annotation { "Name" : "Bowl inner radius" }
        isLength(definition.rb, { (millimeter) : [15, 35, 200] } as LengthBoundSpec);
        annotation { "Name" : "Rim height" }
        isLength(definition.h, { (millimeter) : [5, 16, 100] } as LengthBoundSpec);
        annotation { "Name" : "Post top height" }
        isLength(definition.postTop, { (millimeter) : [5, 24, 200] } as LengthBoundSpec);
    }
    {
        const zero = 0 * meter;
        const mm = millimeter;
        const cx = definition.tx - definition.re;
        const cy = definition.ty;
        const rb = definition.rb;
        const h = definition.h;
        const c = vector(cx, cy, zero);
        var sk = newSketchOnPlane(context, id + "sk", { "sketchPlane" : plane(c, vector(0, -1, 0), vector(1, 0, 0)) });
        skPolyline(sk, "p", { "points" : [
                        vector(zero, zero), vector(rb + 2 * mm, zero), vector(rb + 2 * mm, h), vector(rb, h),
                        vector(6 * mm, 5 * mm), vector(zero, 4 * mm), vector(zero, zero)] });
        skSolve(sk);
        opRevolve(context, id + "rev", { "entities" : qSketchRegion(id + "sk"), "axis" : line(c, vector(0, 0, 1)), "angleForward" : 2 * PI * radian });
        opDeleteBodies(context, id + "cleanup", { "entities" : qCreatedBy(id + "sk", EntityType.BODY) });
        // Post standing on the rim, under the track where it crosses the rim
        const dy = sqrt((rb + 1 * mm) ^ 2 - definition.re ^ 2);
        fCylinder(context, id + "post", { "bottomCenter" : vector(definition.tx, cy + dy, h - 1 * mm), "topCenter" : vector(definition.tx, cy + dy, definition.postTop), "radius" : 3 * mm });
        opBoolean(context, id + "union", { "tools" : qBodyType(qEverything(EntityType.BODY), BodyType.SOLID), "operationType" : BooleanOperationType.UNION });
        setProperty(context, { "entities" : qBodyType(qEverything(EntityType.BODY), BodyType.SOLID), "propertyType" : PropertyType.NAME, "value" : "Marbew Track" });
    });
