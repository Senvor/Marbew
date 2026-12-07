<div align="center">

# Marbew

**A marble race you can print.**

![Hackatime](https://hackatime.hackclub.com/api/v1/badge/U0B4TE3MN1G/Senvor/Marbew)

![Marbew isometric](images/v2-isometric.png)

</div>

---

## What is it?

Marbew is a fully 3D-printable marble race. Drop a 12 mm glass marble into the funnel at the top, it drops through a tunnel in the tower, spins down a double helix, then rolls along a long wavy track held up by pillars until it lands in the finish bowl.

What makes it different:
- Every part snaps together with press-fit pegs. No glue, no screws, no tape.
- The whole run fits on a desk, about 36 x 40 x 22 cm.
- It was checked with a marble physics sim: 10 marbles dropped in a row all reach the bowl.

![10 marbles sim](sim/marbew_10_marbles.gif)

## How to use it

1. Print and assemble the parts (steps below).
2. Put the base on a flat table.
3. Drop a 12 mm marble into the funnel and watch it go. You can drop several one after another.

## Why I made it

I wanted a fun desk toy that anyone with a 3D printer can make from a single spool of filament, and that goes together without glue.

## Pictures

| Full run | Front |
|---|---|
| ![](images/v2-isometric.png) | ![](images/v2-front.png) |

| Funnel and tower | Spiral |
|---|---|
| ![](images/funnel-tower.png) | ![](images/spiral.png) |

| Wavy run | Finish bowl |
|---|---|
| ![](images/wavy-run.png) | ![](images/finish-bowl.png) |

How the track pieces join (twin press-fit pegs):

![Joint exploded view](images/v2-joint-exploded.png)

## Parts to print

All print files are in `CAD/v2-parts/` (STL) and `CAD/step/` (STEP).

| Part | Qty | File |
|---|---|---|
| Tower (base, legs, centre column) | 1 | `tower.stl` |
| Funnel | 1 | `funnel.stl` |
| Spiral (double helix) | 1 | `spiral.stl` |
| Track runs | 6 | `run-1.stl` to `run-6.stl` |
| Pillars | 7 | `pillar-1.stl` to `pillar-7.stl` |
| Finish bowl | 1 | `finish-bowl.stl` |

Suggested print settings: PLA or PLA+, 0.2 mm layers, 20% infill, supports on for the spiral and tower. Total is about 334 cm³ of plastic solid, so well under one 1 kg spool at normal infill.

## How to assemble

1. Put the tower on the table. It is the base for everything.
2. Slide the spiral down over the tower's centre column.
3. Press the funnel onto the top of the tower.
4. Press pillar 1 into the hole in the tower base.
5. Join the track runs in order, run 1 to run 6. Each joint has two pegs on one piece and two holes on the next, push them together.
6. Press each pillar's top peg into the hole under its track joint. Pillars go from tallest (near the tower) to shortest (near the bowl).
7. Push the end of run 6 into the notch on the finish bowl rim.
8. Test with one marble, then a few at once.

## Bill of Materials

| Item | Qty | Supplier | Cost |
|---|---|---|---|
| PLA+ filament 1.75 mm, 1 kg spool | 1 | [Robu.in](https://robu.in/product/pro-range-pla-175mm-3d-printing-filament-1kg-spool-clear/) | $9.18 (INR 780) |
| 12 mm glass marbles, pack of 10 | 1 | [Makerbazar](https://makerbazar.in/products/glass-jumbo-marbles) | $0.46 (INR 39) |
| **Total** | | | **$9.64** |

Full BOM: [BOM.csv](BOM.csv). USD prices converted at about INR 85 = $1.

## Repo layout

```
Marbew/
├── BOM.csv                 # bill of materials with links and total
├── CAD/
│   ├── step/               # STEP export of the full model
│   ├── v2-parts/           # one STL per printable part
│   ├── marbew-v2-full.stl  # whole run in one STL
│   └── featurescript/      # Onshape FeatureScript source and checks
├── images/                 # renders used in this README
├── scripts/                # model generator, export and fit checks
├── sim/                    # marble physics sim and animation
└── LICENSE
```

## Known issues

- Not printed yet, so peg fits may need a small tolerance tweak for your printer.

## Credits

- Designed in Onshape. Parts of the CAD generation, fit checks and the marble sim were made with help from Hark (AI). This is declared on the Forge project as made with AI.

## License

MIT, see [LICENSE](LICENSE).
