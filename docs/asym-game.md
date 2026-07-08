# asym-game (working title)

## Concept

Asymmetric VR co-op. **Navigator** sees the room in full (overhead or normal 3D view) and knows where target objects are located. **Agent** is blind to objects — they don't render/highlight in Agent's view — and must be guided by Navigator to find and grab them.

Agent gets passive haptic and visual proximity feedback that strengthens as they approach a target object — purely verbal guidance is not the only channel, but the primary one. Feedback intensity/range will need tuning to keep Navigator's guidance load-bearing without making it redundant.

## Core loop

1. Navigator sees an object's location in 3D space and directs Agent there verbally.
2. Agent gropes/searches and grabs the object once close enough.
3. Navigator issues an action command: **flip**, **throw**, **shake**, or **place somewhere else** — for "place," Navigator sees a marked spherical zone around Agent and directs them to move the object into it.
4. Agent performs the action; Navigator confirms correctness or corrects.
5. Repeat until round timer ends.

## Round structure

- Each round: **60 seconds**.
- Roles **swap** after each round (both players experience Navigator and Agent).
- Objects and their target actions/destinations are **procedurally generated per round** — random positions, random action assigned per object, random placement targets.
- Object count is **unlimited**: a new object spawns as soon as the current one is used up, so the round is a continuous stream rather than a fixed set.

## Scoring

- **Time**: per-object time from "object active" to "action completed."
- **Correctness**: right object found, right action performed, right destination (for "place") — logged as pass/fail or distance-based error per object.
- **Throughput**: objects successfully completed within the 60s window.