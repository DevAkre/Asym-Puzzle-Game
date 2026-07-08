# VR Asymmetric Puzzle Study — Project Overview

## What this is

A Unity VR game + empirical study. The game is the instrument; the study is the point.

We are partially replicating **Born, Sykownik & Masuch (2019)** — a study that found remote pairs outperformed co-located pairs in a symmetric cooperative VR game. Our contribution: does that result hold when the game is **asymmetric** (players have different information and roles)? The hypothesis is that co-location should *help* when information asymmetry creates communication pressure — physical proximity gives players extra channels (natural voice, body awareness) that become useful when one player has something the other urgently needs.

---

## Study design

**Two conditions, within-subjects, N ≈ 10 pairs. Each pair plays both.**

| | Condition A | Condition C |
|---|---|---|
| Setup | Remote — players in separate rooms | Co-located — players in same room |
| Headsets | One per player, networked | One per player, networked |
| Communication | In-VR voice chat only | In-VR voice chat + natural physical presence |
| Navigator visual | VR overhead view only | VR overhead view + optional passthrough (Meta Quest) |

Counterbalanced order. Primary measures: task completion time, error count, SPGQ (social presence), IPQ (presence/immersion), NASA-TLX (workload). Behavioral coding of co-located sessions from room camera.

---

## Game design — "Signal" (working title)

### Roles (both players in HMDs the whole time)

**Navigator**
- Overhead orthographic camera — sees the full level from above
- Has a UI panel showing the *solution state*: which objects need to be activated, in what order, and what configuration
- Cannot interact with any game objects
- Assigns waypoints by clicking on the overhead map (a marker appears in Agent's world)

**Agent**
- First-person XR — physically moves through the environment
- Can interact with puzzle objects (grab, rotate, press)
- Has no map, no solution info — only sees what's in front of them
- Receives waypoint markers from Navigator

### Core loop

1. Navigator reads the solution panel; Agent explores the space
2. They communicate to match what Agent physically sees to what Navigator knows
3. Agent activates terminals in the correct order/configuration — Navigator confirms or corrects
4. Round ends when all terminals are correctly solved, or timer expires
5. Errors logged when Agent activates a terminal in wrong state

### Puzzle mechanic — terminal stations

Each level has 4–5 **terminal stations** in the environment. Each terminal has:
- A **visible symbol/state** (color, shape, dial position) — only Agent can see it up close
- A **correct target state** — only Navigator sees it on their solution panel
- An **interaction** — Agent physically sets the terminal to the target state (rotate a dial, press a sequence, slot an object)

Neither player has complete information alone. Agent describes what they see; Navigator interprets and instructs. This is the core asymmetry.

### Why this mechanic

- Clean information asymmetry — each player's information is genuinely exclusive
- Naturally forces verbal communication (describable states)
- Performance is unambiguous (time + errors)
- Scales difficulty by adding terminals or increasing state complexity
- Low art/asset overhead — terminals can be abstract geometric objects
- Directly comparable to the Soma cube paradigm from the replication literature

---

## Tech stack

| Component | Choice | Notes |
|---|---|---|
| Engine | Unity (current LTS) | |
| Networking | **Photon PUN2** | Easier for beginners than Unity Netcode; free tier fine for N=10 |
| Target headset | **Meta Quest 3 / 3S** | Passthrough via Meta XR Core SDK (co-located condition) |
| XR framework | Meta XR SDK or OpenXR + XRI | Confirm compatibility with PUN2 |
| Voice chat | Photon Voice 2 | Pairs with PUN2, minimal extra setup |
| Reference codebase | **CoCoVR** (GitHub) | Open-source Unity asymmetric VR; Instructor/Builder paradigm — review before building |

CoCoVR: https://github.com/GhasempourYousefdeh/CoCoVR

---

## Key technical requirements

- **Role assignment on room join** — first player = Navigator, second = Agent (or selectable)
- **Two distinct camera setups** — Navigator gets orthographic overhead camera + 2D UI; Agent gets standard first-person XR rig
- **Networked object state** — terminal states sync across clients in real time
- **Waypoint system** — Navigator clicks overhead map → marker spawns in Agent's 3D world
- **Session logging** — per-terminal timestamps, error events, round completion time written to file
- **Passthrough toggle** (co-located condition only) — Meta XR SDK passthrough on/off button in Navigator's UI; does not affect Agent
- **Condition flag** — a room property (A or C) that the game logs with every session

---

## What is explicitly out of scope (for now)

- Condition B (remote + camera feed) — removed from design, do not build
- Leaderboards, persistent accounts, matchmaking
- Complex art, narrative, audio design
- Mobile / PC non-VR builds
- More than 2 players per session

---

## Source to read before building

Born, Sykownik & Masuch (2019) — *Co-Located vs. Remote Gameplay in Multiplayer Room-Scale VR*
https://ieeexplore.ieee.org/document/8848001
Their symmetric game, N=92 — remote pairs outperformed co-located. This is what we are partially replicating with an asymmetric task.
