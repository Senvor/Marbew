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
2. Slide the spiral down over the tower's centre column.
3. Press the funnel onto the top of the tower.
4. Press pillar 1 into the hole in the tower base.
5. Join the track runs in order, run 1 to run 6. Each joint has two pegs on one piece and two holes on the next, just push them together.
6. Press each pillar's top peg into the hole under its track joint. Pillars go from tallest (near the tower) to shortest (near the bowl).
7. Push the end of run 6 into the notch on the finish bowl rim.
8. Test with one marble, then a few at once.

## Bill Of Materials

Also in [BOM.csv](BOM.csv).

| Item | Qty | Supplier | Cost/item | Total Cost | Link |
|---|---:|---|---:|---:|---|
| PLA+ filament 1.75 mm, 1 kg spool | 1 | Robu.in | $9.18 | $9.18 | https://robu.in/product/pro-range-pla-175mm-3d-printing-filament-1kg-spool-clear/ |
| 12 mm glass marbles, pack of 10 | 1 | Makerbazar | $0.46 | $0.46 | https://makerbazar.in/products/glass-jumbo-marbles |
| **Total** | | | | **$9.64** | |

Prices converted from INR at about 85 = $1.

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
