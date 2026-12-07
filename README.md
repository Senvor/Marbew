<div align="center">

# Marbew

**A marble race you can print.**

A fully 3D-printed marble race that snaps together with press-fit pegs. No glue, no screws, no tape.

![Hackatime](https://hackatime.hackclub.com/api/v1/badge/U0B4TE3MN1G/Senvor/Marbew)

<img src="images/v2-isometric.png" alt="Marbew 3D render, isometric" width="800" />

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
  <img src="images/v2-front.png" alt="Marbew front view" width="700" />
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
  <img src="images/v2-joint-exploded.png" alt="Track joint exploded view" width="600" />
  <br/>
  <i>How the track pieces join, with twin press-fit pegs.</i>
</div>

## Marble Sim

Before printing, the track was tested with a marble physics sim. 10 marbles dropped in a row all reach the bowl.

<div align="center">
  <img src="sim/marbew_10_marbles.gif" alt="10 marbles sim" width="600" />
</div>

## Parts to Print

All print files are in `CAD/v2-parts/` (STL), with a STEP export in `CAD/step/`.

| Part | Qty | File |
|---|---:|---|
| Tower (base, legs, centre column) | 1 | `tower.stl` |
| Funnel | 1 | `funnel.stl` |
| Spiral (double helix) | 1 | `spiral.stl` |
| Track runs | 6 | `run-1.stl` to `run-6.stl` |
| Pillars | 7 | `pillar-1.stl` to `pillar-7.stl` |
| Finish bowl | 1 | `finish-bowl.stl` |

Suggested settings: PLA or PLA+, 0.2 mm layers, 20% infill, supports on for the spiral and tower. It's about 334 cm³ of plastic solid, so well under one 1 kg spool.

## How to Assemble

1. Put the tower on the table. It's the base for everything.
2. Install pillar 1 first. It's the first track support: its bottom peg goes into the hole in the tower base, and its top peg will hold up the end of the spiral where run 1 joins.
3. Slide the spiral down over the tower's centre column so its end drops onto pillar 1's top peg.
4. Press the funnel onto the top of the tower.
5. Join the track in order: spiral to run 1, then run 1 to run 6. Each joint has two pegs on one piece and two holes on the next, just push them together.
6. Add the remaining pillars (2 to 7), one under each joint. Press each pillar's top peg into the hole under the joint. They go from tallest near the tower to shortest near the bowl.
7. Join run 6 to the finish bowl the same way, with its two pegs. The track goes over the rim through the notch.
8. Test with one marble, then a few at once.

## Running the Scripts

These were written in my working folder, so some paths are hardcoded to `/workspace/work/Marbew/`. Change them to your clone's path before running. Needs Python with `numpy`, `trimesh`, `scipy`, `rtree` and `manifold3d` (plus `matplotlib` for the GIF).

- **`sim/sim.py`** - marble physics sim. Run from the repo root: `python sim/sim.py CAD/v2-parts/ 10 14` (parts folder, number of marbles, seconds). Writes `traj.json`.
- **`sim/render.py`** - turns a sim run into a GIF: `python sim/render.py traj.json out.gif`. Part paths are hardcoded.
- **`sim/analyze.py`** - prints which parts each marble touched and if any got stuck: `python sim/analyze.py traj.json`. Part paths are hardcoded.
- **`scripts/gen.py`** - writes the Onshape FeatureScript. Needs `path.json` (make it with `CAD/featurescript/path.py`) and `header.fs` in the same folder.
- **`scripts/check2.py`** - fit check for every peg, hole and slide-on joint. Needs `gen.py` and `path.json` in the same folder. Part paths are hardcoded.
- **`scripts/export.py`** - re-exports the STLs from Onshape. Needs your own Onshape API keys and the document IDs inside the script.

## Bill Of Materials

Also in [BOM.csv](BOM.csv).

BOM coming soon, I'm re-checking parts and prices.

## Tech Stack

- **Onshape** - 3D CAD (FeatureScript)
- **Python (numpy, trimesh)** - model generation, fit checks and the marble sim

## Project Structure

```
Marbew/
├── CAD/
│   ├── step/               # STEP export of the full model
│   ├── v2-parts/           # one STL per printable part
│   ├── marbew-v2-full.stl  # whole run in one STL
│   └── featurescript/      # Onshape FeatureScript source and checks
├── images/                 # README images
├── scripts/                # model generator, export and fit checks
├── sim/                    # marble physics sim and animation
└── BOM.csv                 # bill of materials
```

## Known Issues

- Not printed yet, so peg fits may need a small tolerance tweak for your printer.

## Credits

Parts of the CAD generation, fit checks and the marble sim were made with help from Hark (AI). This is declared on the Forge project as made with AI.

## License

This project is licensed under the [MIT License](LICENSE). You're free to use, modify, and share it, as long as the original copyright notice is kept.
