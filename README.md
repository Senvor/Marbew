<div align="center">

# Marbew

**A marble race you can print.**

Every piece is 3D printed and the whole thing clicks together on press-fit pegs. Nothing to glue, screw or tape.

![Hackatime](https://hackatime.hackclub.com/api/v1/badge/U0B4TE3MN1G/Senvor/Marbew)

<img src="images/v1-isometric.png" alt="Marbew 3D render, isometric" width="800" />

</div>

---

> **Status: in progress.** The design is done and the track has been checked in a marble physics sim, but it hasn't been printed yet.

## What is it?

Marbew is a marble run that sits on a desk, roughly 36 x 40 x 22 cm. The only things in it are printed parts and a handful of 12 mm steel balls. It breaks down like this:

- **Funnel and tower**: you drop the marble in at the top and it falls through a tunnel down the middle.
- **Double helix spiral**: wraps around the tower and sends the marble spinning down.
- **Wavy track**: six runs, held up by seven pillars.
- **Finish bowl**: sits at the end and collects everything that makes it through.
- **Press-fit pegs**: every joint uses them, so you just push pieces together.

## Why I Built It

I wanted a desk toy that anybody with a 3D printer could make out of one spool of filament, and I didn't want people hunting for glue halfway through. So the whole design is built around pegs.

## How to Use It

1. Print the parts and put them together (steps are further down).
2. Set the base on a flat table.
3. Drop a 12 mm marble in the funnel and watch it go. Feel free to send a bunch down one after the other.

## The CAD Design

I modelled everything in **Onshape**.

Onshape project: https://cad.onshape.com/documents/6e722b97afe982dad0c27d8c/w/847b63fe44fce6bcb835f68c/e/97b4e52ac59deffb3962c3eb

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
  <i>How two track pieces join, using a pair of press-fit pegs.</i>
</div>

## Marble Sim

I didn't want to print the whole thing and find out it didn't work, so I ran the track through a marble physics sim first. Ten marbles dropped one after another all end up in the bowl.

<div align="center">
  <img src="sim/marbew_10_marbles.gif" alt="10 marbles sim" width="600" />
</div>

## Parts to Print

The STL files live in `CAD/v1-parts/`, the STEP file for each part is in `CAD/step/parts/`, and the whole thing as one STEP is `CAD/step/marbew-v1.step`.

| Part | Qty | STL | STEP |
|---|---:|---|---|
| Tower (base, legs, centre column) | 1 | `tower.stl` | `tower.step` |
| Funnel | 1 | `funnel.stl` | `funnel.step` |
| Spiral (double helix) | 1 | `spiral.stl` | `spiral.step` |
| Track runs | 6 | `run-1.stl` to `run-6.stl` | `run-1.step` to `run-6.step` |
| Pillars | 7 | `pillar-1.stl` to `pillar-7.stl` | `pillar-1.step` to `pillar-7.step` |
| Finish bowl | 1 | `finish-bowl.stl` | `finish-bowl.step` |

What I'd use: PLA or PLA+, 0.2 mm layers, 20% infill, and supports turned on for the spiral and the tower. Solid, it comes to about 333 cm³ of plastic, so one 1 kg spool is plenty. One heads up: I haven't printed this yet, so the pegs might need a small tweak to suit your printer.

## How to Assemble

1. Stand the tower on the table. Everything else builds off it.
2. Fit pillar 1 first. It's the first track support. Its bottom peg goes into the hole in the tower base, and its top peg ends up holding the end of the spiral where run 1 joins.
3. Slide the spiral down over the tower's centre column until its end lands on pillar 1's top peg.
4. Press the funnel onto the top of the tower.
5. Connect the track in order, spiral to run 1, then run 1 through run 6. At each joint one piece has two pegs and the next has two holes, so you just push them together.
6. Now add pillars 2 to 7, one under each joint, pressing each top peg into the hole under the joint. They go tallest near the tower and get shorter toward the bowl.
7. Join run 6 to the finish bowl the same way with its two pegs. The track passes over the rim through the notch.
8. Try one marble first, then a few at once.

## Bill Of Materials

It's also in [BOM.csv](BOM.csv).

| Item | Qty | Supplier | Cost/item | Total Cost | Link |
|---|---:|---|---:|---:|---|
| PLA 3D print - all parts (557.84 g) | 1 | Printing Legion | $27.89 | $27.89 | [v1-parts](https://github.com/Senvor/Marbew/tree/main/CAD/v1-parts) |
| 12 mm steel balls (20 pcs) | 1 | Omrook | $1.32 | $1.32 | [Omrook](https://omrook.com/solid-iron-ball-12mm-50pcs) |

## Tech Stack

- **Onshape** - 3D CAD (FeatureScript)
- **Python (numpy, trimesh)** - generates the model, checks the fits and runs the marble sim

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
├── BOM.csv                 # bill of materials
├── journal.md              # build journal
└── LICENSE                 # MIT License
```

## License

This project is licensed under the [MIT License](LICENSE). You're free to use, modify, and share it, as long as the original copyright notice is kept.
