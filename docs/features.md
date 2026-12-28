# R.A.T.S. Hold Course: feature detail

Short list in the [README](../README.md).

## The game's turn

- `AlignUnitToTarget` holds one turn per attack; `GetValidHeadingArcs` gives the headings to fire from.
- The headings come from the arcs of all launchers that carry the missile, cut with each other.
- Example Ticonderoga class, Mk 26: front 120 degrees to each side, rear all but 60 degrees to each side of the bow. Both
  together: 60 to 120 degrees on each side, so the ship turns its side to every target.
- A launcher does not wait for the turn: it fires when the target is in its own arc.

## What the mod changes

- One hook, before `GetValidHeadingArcs`: the arcs are worked out again, by the game's own method, over the launchers that have
  this order.
- The game then steers to the ordered course as far as these arcs allow.
- Worked out again when another launcher takes the order over.
- 60 mission seconds without a missile from the same launchers: the game's arcs come back.

## Left as in the game

- Guns, torpedoes, submarines, aircraft and land units.
- The turn before a target is in range.
- Steering into range, collision avoidance, torpedo evasion, *Allow Alignment*.

## Not tried yet

- Together with Alternative Weapons Control, which also changes how ships steer in an attack
