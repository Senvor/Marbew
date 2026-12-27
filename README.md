<div align="center">

# Marbew

**A marble run you can print and click together.**

What happens when a marble run needs no glue at all? Every piece just pushes into the next one, it turns out.

![Hackatime](https://hackatime.hackclub.com/api/v1/badge/U0B4TE3MN1G/Senvor/Marbew)

**[Website](https://senvor.dev/projects/marbew/)**

<a href="https://senvor.dev/projects/marbew/"><img src="images/v1-isometric.png" alt="Marbew 3D render, isometric" width="800" /></a>

</div>

---

> **Status: in progress.** The design is finished and I tested the track in a marble physics sim, but I haven't printed it yet.

## What is it?

It is a desk sized Marble Run, about 36 x 40 x 22 cm, made only from 3D printed parts and a few 12 mm steel balls. You drop a marble in at the top, it spins down a spiral, rolls along a wavy track and ends up in a bowl at the bottom.

Every part joins with Press-fit Pegs, so there's no glue, screws or tape anywhere. I made the whole CAD Design in **Onshape**, and you can open the Onshape project here: https://cad.onshape.com/documents/6e722b97afe982dad0c27d8c/w/847b63fe44fce6bcb835f68c/e/97b4e52ac59deffb3962c3eb

## Why I Built It

I wanted to make a desk toy that anyone with a 3D printer can make from just one spool of filament. I also didn't want anyone looking for glue halfway through building it, so I built the whole design around press-fit pegs.

## Features

- **Funnel and tower**: the marble goes in the funnel and drops through a tunnel down the middle of the tower.
- **Double helix spiral**: wraps around the tower and spins the marble down.
- **Wavy track**: six track runs held up by seven pillars.
- **Finish bowl**: catches every marble at the end.
- **Press-fit pegs**: used on every joint, so you just push the pieces together.
- **Tested in a Sim**: Before printing it, I dropped ten marbles one after another in a marble physics sim, and all of them made it into the bowl.

<div align="center">
  <img src="images/v1-front.png" alt="Marbew front view" width="700" />
  <br/>
  <i>Front view of the full run.</i>
</div>

| Funnel and tower | Spiral |
|:---:|:---:|
| <img src="images/funnel-tower.png" alt="Funnel and tower" width="350" /> | <img src="images/spiral.png" alt="Spiral" width="350" /> |

| Wavy run | Finish bowl |
|:---:|:---:|
| <img src="images/wavy-run.png" alt="Wavy run" width="350" /> | <img src="images/finish-bowl.png" alt="Finish bowl" width="350" /> |

<div align="center">
  <img src="images/v1-joint-exploded.png" alt="Track joint exploded view" width="600" />
  <br/>
  <i>How two track pieces join together with a pair of press-fit pegs.</i>
</div>

<div align="center">
  <img src="sim/marbew_10_marbles.gif" alt="10 marbles sim" width="600" />
  <br/>
  <i>Ten marbles in the sim, all of them reaching the bowl.</i>
</div>

## How to Use It

1. Print all the parts and assemble them (the steps are below).
2. Put the base on a flat table.
3. Drop a 12 mm marble in the funnel and watch it roll down. You can also drop a bunch of them one after another.

## Getting Started

### Bill Of Materials

The same list is also in [BOM.csv](BOM.csv).

| Item | Qty | Supplier | Cost/item | Total Cost | Link |
|---|---:|---|---:|---:|---|
| PLA 3D print - all parts (557.84 g) | 1 | Printing Legion | $27.89 | $27.89 | [v1-parts](https://github.com/Senvor/Marbew/tree/main/CAD/v1-parts) |
| 12 mm steel balls (20 pcs) | 1 | Omrook | $1.32 | $1.32 | [Omrook](https://omrook.com/solid-iron-ball-12mm-50pcs) |

You also need a 3D printer (or a print service like the one above).

### Printing

The STL files are in `CAD/v1-parts/`, the STEP file for each part is in `CAD/step/parts/`, and the full model as one STEP file is `CAD/step/marbew-v1.step`.

| Part | Qty | STL | STEP |
|---|---:|---|---|
| Tower (base, legs, centre column) | 1 | `tower.stl` | `tower.step` |
| Funnel | 1 | `funnel.stl` | `funnel.step` |
| Spiral (double helix) | 1 | `spiral.stl` | `spiral.step` |
| Track runs | 6 | `run-1.stl` to `run-6.stl` | `run-1.step` to `run-6.step` |
| Pillars | 7 | `pillar-1.stl` to `pillar-7.stl` | `pillar-1.step` to `pillar-7.step` |
| Finish bowl | 1 | `finish-bowl.stl` | `finish-bowl.step` |

Print settings I'd use: PLA or PLA+, 0.2 mm layers, 20% infill, and supports on for the spiral and the tower. The whole thing is about 333 cm³ of plastic if solid, so one 1 kg spool is more than enough. I haven't printed it yet, so the pegs might need a small adjustment for your printer.

### How to Assemble

1. Put the tower on the table. Everything else is built around it.
2. Add pillar 1 first, it is the first track support. Its bottom peg goes into the hole in the tower base, and its top peg holds the end of the spiral where run 1 joins.
3. Slide the spiral down over the centre column of the tower until its end sits on the top peg of pillar 1.
4. Push the funnel onto the top of the tower.
5. Join the track in order, the spiral to run 1, then run 1 to run 6. On every joint one piece has two pegs and the next one has two holes, so you just push them together.
6. Add pillars 2 to 7, one under each joint, and push each top peg into the hole under the joint. The tallest ones go near the tower and they get shorter towards the bowl.
7. Join run 6 to the finish bowl the same way with its two pegs. The track goes over the rim through the notch.
8. Test it with one marble first, then try a few at once.

### Running the Marble Sim

You need Python with numpy and trimesh (and matplotlib to make the animation).

```
git clone https://github.com/Senvor/Marbew.git
cd Marbew
python sim/sim.py
python sim/render.py traj.json marbles.gif
```

`sim.py` drops 10 marbles down the STL parts by default and saves their paths to `traj.json`, then `render.py` turns that into a GIF.

## Help

- Pegs too tight or too loose? I haven't printed it yet, so the fit might need a small adjustment for your printer.
- Marble stops on the track? Check that every joint is pushed all the way in and that the pillars are in order, tallest near the tower.
- Spiral or tower print failed? Turn supports on for those two.

## Tech Stack

- **Onshape** - 3D CAD and FeatureScript
- **Python (numpy, trimesh)** - generating the model, checking the fits and running the marble sim
- **matplotlib** - rendering the sim into a GIF

## Project Structure

```
Marbew/
├── CAD/
│   ├── step/               # STEP export of the full model, plus one per part in parts/
│   ├── v1-parts/           # one STL per printable part
│   ├── marbew-v1-full.stl  # whole run in one STL
│   └── featurescript/      # path helper used by scripts/gen.py
├── images/                 # README images
├── scripts/                # model generator, export and fit checks
├── sim/                    # marble physics sim and animation
├── BOM.csv                 # bill of materials
├── journal.md              # build journal
└── LICENSE                 # MIT License
```

## What I Learned

- Modelling in Onshape and designing every joint around press-fit pegs
- Generating parts with Python scripts instead of drawing each one by hand
- Checking how parts fit together before printing anything
- Writing a simple marble physics sim to make sure every marble reaches the bowl

## AI Usage

<!-- TODO: one or two lines on how you used AI here -->

## License

This project is licensed under the [MIT License](LICENSE). You're free to use, modify, and share it, as long as the original copyright notice is kept.
