# Marbew Journal

A marble race you can print, designed in Onshape.

## Day 1 (Learning Onshape tracks)

**55m** · [Timelapse](https://lapse.hackclub.com/timelapse/NCROa61HcKw6)

I started by making a new document in Onshape and named it "Marbew". I'd never really done a marble run before, so I opened Sketch 1 on the Top plane and drew a couple of rectangles to figure out the size of the track cross-section. After that I spent the rest of the session going through karnxx's merbl Onshape marble-run guide, learning the circle tools, splines and how to extrude a sketch into an actual 3D track. Nothing solid yet, but now I know how I'm going to build the tracks.

## Day 2 (First swept track)

**1h 31m** · [Timelapse](https://lapse.hackclub.com/timelapse/4tdv88Zx8Wly)

I opened Marbew again and drew a wavy spline in Sketch 1 on the Front plane, this is the path the marble will follow. Then I added Plane 1 at the start of the path and made Sketch 2 on it, a U-shaped channel from two arcs (ø0.354 and ø0.551) which is the track profile the marble sits in. I swept the profile along the spline (Sweep 1) and got my first real track piece, deleted a leftover part, and started Plane 2 for the next profile. In between I kept checking the guide for the track profile and the line + fillet part, so the track slopes and the marble actually rolls.

## Day 3 (Full run, joints and marble sim)

I planned out the full layout: a funnel and tower you drop the marble into, a double helix spiral around the tower, a long wavy track on pillars, and a finish bowl at the end. I used AI (Hark) to write the Onshape FeatureScript that builds these parts, and directed every change to it myself.

Then I worked on making it actually go together. Every track joint got twin press-fit pegs, pillar 1 pegs into the tower base, and I fixed the spiral direction, a twist at one seam and a solid bowl that should've been hollow. AI also wrote a Python fit check for the peg walls, holes and slide-on paths, and a marble physics sim (numpy + trimesh). The sim showed marbles getting stuck, so I directed these fixes: a curved feed chute into the helix, a centred tunnel through the tower, a taller 40 mm bowl rim with an entry notch, and spokes under the helix. After that, 10 out of 10 simulated marbles reached the bowl.

## Day 4 (Cleanup and docs)

I re-exported the finish bowl from the current Onshape model and rebuilt the full STL (it's watertight). I cleaned out old files, renamed everything to v1, and rewrote the README with the assembly order (pillar 1 first) and how to run the scripts and sim. The BOM is on hold while I re-check parts.

## Next up

- Print the parts and test the peg fit for real
- Fill in the BOM
- Make my own zine cover
