# Marbew Journal

A marble race you can print, designed in Onshape.

## Day 1 (Learning Onshape)

**1h** · [Timelapse](https://lapse.hackclub.com/timelapse/NCROa61HcKw6)

I started by making a new document in Onshape and named it "Marbew". I'd never really done a marble run before, so I opened Sketch 1 on the Top plane and drew a couple of rectangles to figure out the size of the track cross-section. After that I spent the rest of the session going through karnxx's merbl Onshape marble-run guide, learning the circle tools, splines and how to extrude a sketch into an actual 3D track. Nothing solid yet, but now I know how I'm going to build the tracks.

<img src="https://cdn.hackclub.com/01a249e9-7648-721a-9633-55079632c146/marbew-day1.jpg" width="400" />

## Day 2 (First Track)

**1h 40m** · [Timelapse](https://lapse.hackclub.com/timelapse/4tdv88Zx8Wly)

I opened Marbew again and drew a wavy spline in Sketch 1 on the Front plane, this is the path the marble will follow. Then I added Plane 1 at the start of the path and made Sketch 2 on it, a U-shaped channel from two arcs (ø0.354 and ø0.551) which is the track profile the marble sits in. I swept the profile along the spline (Sweep 1) and got my first real track piece, deleted a leftover part, and started Plane 2 for the next profile. In between I kept checking the guide for the track profile and the line + fillet part, so the track slopes and the marble actually rolls.

<img src="https://cdn.hackclub.com/01a249ea-ed8c-7e93-a445-8ef1b1568ce5/marbew-day2.jpg" width="400" />

## Day 3 (Funnel Tower & Spiral)

**1h**

today i started building the actual marble run like my cover. made a funnel tower first, 140mm tall with a hollow tube so the marble drops straight down the middle. then wrapped a 3 turn spiral track around the tower using the same U channel size as my first track (fits 8mm marbles). filled the bottom of the tube and cut a sloped tunnel so the marble rolls out of the tower right onto the top of the spiral. next up is the wavy track on pillars

<img src="https://cdn.hackclub.com/01a24a12-3ec5-775d-93e0-66b969cb91ef/marbew-day3-funnel.png" width="400" /> <img src="https://cdn.hackclub.com/01a24a12-6352-794b-a5e4-84a4c16d60f7/marbew-day3-spiral.png" width="400" />

## Day 4 (Modular Rebuild)

**2h**

finished the wavy run and a finish bowl, then rebuilt the whole thing to actually look like my cover. tower now stands on 4 legs with a base ring, funnel plugs into the top, and the spiral is way wider (2 turns) and slides onto the tower on a sleeve with spokes. the run is a long s curve that snakes down into a spiral bowl with a groove so the marble circles to the middle. split everything into 17 printable parts (tower, funnel, spiral, 6 run pieces, bowl, 7 pillars) with peg joints between pieces and pegs on top of every pillar so it all clicks together. channel is bigger now so 12mm marbles fit

<img src="https://cdn.hackclub.com/01a24a27-3086-7cf2-9dac-d616f3ab8c07/marbew-day4-v2.png" width="400" /> <img src="https://cdn.hackclub.com/01a24a27-fa5c-70f2-bc4b-8c9270ec7467/marbew-day4-front.png" width="400" />

## Day 5 (Joint Fixes)

**2 hours**

Fixed the joints between the track pieces. The spiral was winding the wrong way, so it clashed with the first run piece and the marble would have reversed at that joint. Flipped the helix and moved the spokes to match. The seams were also twisting up to 2 mm out of line because of sweep drift, so I rebuilt each run piece from short sub sweeps that stay level. Now every seam lines up within the peg clearance (about 0.3 mm). Also hollowed out the finish bowl underside to save filament. Checked every part pair for overlaps (none) and every part is one watertight solid.

<img src="https://cdn.hackclub.com/01a24a31-2ad1-7eb6-b811-a5ad6e66a6f6/v2-isometric.png" width="400" /> <img src="https://cdn.hackclub.com/01a24a31-dce8-7375-9028-f0b940de80ac/v2-front.png" width="400" />

## Day 6 (Attachable Parts)

**1 hour 20 minutes**

Made every part attachable. Each track joint now has two press fit pegs with small lead in tips instead of one loose peg, so the pieces cannot twist apart. Widened the saddle blocks to give the holes thicker walls. Pillar 1 now pegs into the tower base and the pillar pegs are tighter. Then I wrote a check script that tests every peg for solid hole walls, a clear hole and a solid peg, and simulates sliding each piece on in build order from the spiral down to the bowl. All 22 pegs passed with no clashes.

<img src="https://cdn.hackclub.com/01a24a58-4262-7cf3-a992-15e34ced5fc4/v2-joint-exploded.png" width="400" /> <img src="https://cdn.hackclub.com/01a24a58-65f7-7fb0-a1a2-38edade759e5/v2-isometric-attach.png" width="400" />

## Day 7 (Marble Sim)

**2h 0m**

Simulated 10 marbles (12 mm) running through the whole track at once to see where it fails. Three problems showed up. Marbles jammed where they leave the tower, so I added a curved chute that feeds them smoothly into the top of the spiral and recentred the tunnel through the tower. Marbles came into the bowl too fast and flew over the 20 mm rim, so I raised the rim to 40 mm with a notch where the track enters. The spiral rib in the bowl trapped marbles, so I removed it and made the bowl a plain cone. Also moved the spiral supports so they sit right under the track. Now all 10 marbles reach the bowl in about 2 to 4 seconds and every joint still fits.

<img src="https://cdn.hackclub.com/01a24aa1-4a00-79c2-8ab2-a09d378c8d17/frame_mid.png" width="400" /> <img src="https://cdn.hackclub.com/01a24aa1-7651-7bb0-900c-4c06088d4582/marbew_10_marbles.gif" width="400" />

## Next up

- Print the parts and test the peg fit for real
- Fill in the BOM
