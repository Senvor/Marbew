<div align="center">

# Marbew

**A marble race you can print.**

A fully 3D-printed marble race that snaps together with press-fit pegs. No glue, no screws, no tape.

![Hackatime](https://hackatime.hackclub.com/api/v1/badge/U0B4TE3MN1G/Senvor/Marbew)

<img src="images/v1-isometric.png" alt="Marbew 3D render, isometric" width="800" />

</div>

---

## What is it?

Marbew is a desk-sized marble race (about 36 x 40 x 22 cm) made only from printed parts and a few glass marbles. Here's what's packed into it:

- **A funnel and tower** where you drop the marble in, with a tunnel through the centre.
- **A double helix spiral** that spins the marble down around the tower.
- **A long wavy track** of 6 runs held up by 7 pillars.
- **A finish bowl** that catches every marble at the end.
- **Press-fit pegs at every joint**, so the whole thing just pushes together.

## Why I Built It

I wanted a fun desk toy that anyone with a 3D printer can make from a single spool of filament, and that goes together without glue.

## How to Use It

1. Print and assemble the parts (steps below).
2. Put the base on a flat table.
3. Drop a 12 mm marble into the funnel and watch it go. You can drop a bunch one after another.

## The CAD Design

The model was made in **Onshape**.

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
  <i>How the track pieces join, with twin press-fit pegs.</i>
</div>

## Marble Sim

Before printing, the track was tested with a marble physics sim. 10 marbles dropped in a row all reach the bowl.

<div align="center">
  <img src="sim/marbew_10_marbles.gif" alt="10 marbles sim" width="600" />
</div>

## Parts to Print

All print files are in `CAD/v1-parts/` (STL), with a STEP export in `CAD/step/`.

| Part | Qty | File |
|---|---:|---|
| Tower (base, legs, centre column) | 1 | `tower.stl` |
| Funnel | 1 | `funnel.stl` |
| Spiral (double helix) | 1 | `spiral.stl` |
| Track runs | 6 | `run-1.stl` to `run-6.stl` |
| Pillars | 7 | `pillar-1.stl` to `pillar-7.stl` |
| Finish bowl | 1 | `finish-bowl.stl` |

Suggested settings: PLA or PLA+, 0.2 mm layers, 20% infill, supports on for the spiral and tower. It's about 333 cm³ of plastic solid, so well under one 1 kg spool. Not printed yet, so the pegs may need a small tweak for your printer.

## How to Assemble

1. Put the tower on the table. It's the base for everything.
2. Install pillar 1 first. It's the first track support: its bottom peg goes into the hole in the tower base, and its top peg will hold up the end of the spiral where run 1 joins.
3. Slide the spiral down over the tower's centre column so its end drops onto pillar 1's top peg.
4. Press the funnel onto the top of the tower.
5. Join the track in order: spiral to run 1, then run 1 to run 6. Each joint has two pegs on one piece and two holes on the next, just push them together.
6. Add the remaining pillars (2 to 7), one under each joint. Press each pillar's top peg into the hole under the joint. They go from tallest near the tower to shortest near the bowl.
7. Join run 6 to the finish bowl the same way, with its two pegs. The track goes over the rim through the notch.
8. Test with one marble, then a few at once.

## Bill Of Materials

Also in [BOM.csv](BOM.csv).

| Item | Qty | Supplier | Cost/item | Total Cost | Link |
|---|---:|---|---:|---:|---|
| PLA 3D print - all parts (557.84 g) | 1 | Printing Legion | $27.89 | $27.89 | [v1-parts](https://github.com/Senvor/Marbew/tree/main/CAD/v1-parts) |
| 12 mm steel balls (20 pcs) | 1 | Omrook | $1.32 | $1.32 | [Omrook](https://omrook.com/solid-iron-ball-12mm-50pcs) |
| 12 mm glass marbles (10 pcs) | 1 | MakerBazar | $0.46 | $0.46 | [MakerBazar](https://makerbazar.in/products/glass-jumbo-marbles) |

## Tech Stack

- **Onshape** - 3D CAD (FeatureScript)
- **Python (numpy, trimesh)** - model generation, fit checks and the marble sim

## Project Structure

```
Marbew/
├── CAD/
│   ├── step/               # STEP export of the full model
│   ├── v1-parts/           # one STL per printable part
│   ├── marbew-v1-full.stl  # whole run in one STL
│   └── featurescript/      # path helper used by scripts/gen.py
├── images/                 # README images
├── scripts/                # model generator, export and fit checks
├── sim/                    # marble physics sim and animation
└── BOM.csv                 # bill of materials
```

## License

This project is licensed under the [MIT License](LICENSE). You're free to use, modify, and share it, as long as the original copyright notice is kept.
