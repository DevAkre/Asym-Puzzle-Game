# asym-game — Build Task List

Legend: **[BB]** = placed via Meta XR Building Blocks (Oculus Interaction / Building Blocks window — I likely can't do this through Unity MCP, you'll place these manually). **[MCP]** = I can do this via Unity MCP. **[CODE]** = a C# script I'll write. Most tasks mix all three — the tag marks the *first* atomic step.

Project already has: Meta XR SDK Core + Interaction SDK packages installed. Still missing: a scene, a networking package (Photon Fusion + Voice — not yet in the project), and all gameplay scripts.

---

## Phase 0 — Networking setup

- [ x ] **0.1** Install Photon Fusion (Fusion 2, Asset Store/Photon SDK download) and Photon Voice 2. **[Manual]** Fusion isn't in Unity's Package Manager — download it from the Photon dashboard and import the `.unitypackage` yourself (I can walk you through it, but can't fetch it via MCP). Meta's Building Blocks have first-party Fusion-networked variants (e.g. networked Grab Interactable), which is the main reason we're using Fusion over PUN2.
- [ x ] **0.2** Create a free Photon account + App ID (Fusion app type), paste it into the `NetworkProjectConfig` / `PhotonAppSettings` asset. **[Manual]** Requires your Photon dashboard login.
- [ x ] **0.3** Verify Fusion connects: a `NetworkRunner` component started with `StartGame` (GameMode.Shared or AutoHostOrClient for a simple 2-player session), confirm `OnPlayerJoined` fires in Play mode. **[CODE]**

## Phase 1 — Base scene

- [ x ] **1.1** Create a new scene `Assets/Scenes/AsymGame.unity` with a Camera + Directional Light. **[MCP]**
- [ x ] **1.2** Add a `NetworkRunner` GameObject (`NetworkManager`) that starts/joins a Fusion session for exactly 2 players. **[CODE]**
- [ x ] **1.3** Add a networked session property (via `NetworkRunner.SessionInfo.Properties`) for study condition (A = remote, C = co-located) that gets logged with the session — this is a simple string/enum set on session start. **[CODE]**

## Phase 2 — Player rigs & role assignment

- [ ] **2.1** [BB] Place the **Camera Rig / OVR Building Block** (first-person XR rig with hand tracking + controllers) — this is the base rig both roles start from.
- [ ] **2.2** [CODE] `RoleAssigner` script (a `NetworkBehaviour`): first player to join the session = Navigator, second = Agent (assign via Fusion's `PlayerRef`/join order in `OnPlayerJoined`).
- [ ] **2.3** [CODE] On role assignment, enable/disable the correct camera + UI setup per player (see 2.4/2.5).
- [ ] **2.4** Navigator camera setup: a secondary camera or the same XR rig, but able to see the whole room (either free-fly overhead camera, or just normal XR view — decide based on how "seeing objects in 3D space" should feel). **[CODE]** + **[MCP]** for camera placement.
- [ ] **2.5** Agent camera setup: standard XR first-person rig, no special view needed since Agent's limitation isn't visual range — it's that specific *objects* don't render for them (see Phase 4).
- [ ] **2.6** Swap roles after each round: re-run role assignment logic, swap which player gets Navigator/Agent camera+UI. **[CODE]**

## Phase 3 — Interactable objects (the core mechanic)

- [ ] **3.1** [BB] Place a **networked Grab Interactable Building Block** (Meta's Fusion-networked variant) on a test cube — confirms Meta Interaction SDK grabbing + Fusion sync works together before you build the real object.
- [ ] **3.2** [CODE] `TargetObject` script (a `NetworkBehaviour` with a `Networked` state field): holds object state (current action required: flip/throw/shake/place, and target placement zone if "place"), synced automatically by Fusion. Attach to a networked prefab (`NetworkObject`).
- [ ] **3.3** [CODE] Make `TargetObject` **invisible/non-interactable to Agent only** — use a Unity **Layer** (e.g. `AgentHidden`) and set Agent's camera Culling Mask to exclude it. Interaction collider stays active so Agent can still physically grab it once close enough (they just can't see it).
    - *Sub-note for learning*: this is the single most important beginner concept in this project — Camera Culling Mask lets one camera skip rendering a layer while physics/colliders on that layer still work normally for everyone.
- [ ] **3.4** [CODE] Navigator's camera/UI: render `TargetObject`s normally (no culling) plus an outline/highlight so Navigator can clearly see the position of the *current active* object.
- [ ] **3.5** [CODE] `TargetObjectPrefab` variants or a single prefab with randomized mesh/color (doesn't need to be fancy — a colored cube/sphere is enough for the study).

## Phase 4 — Proximity feedback for the blind Agent

- [ ] **4.1** [CODE] `ProximityFeedback` script on Agent's hand/controller: measures distance to the currently-active `TargetObject`, drives controller haptic amplitude (closer = stronger buzz).
- [ ] **4.2** [CODE] Same script also drives a subtle visual cue Agent *can* see (e.g. a screen-space vignette or a faint particle glow) that intensifies with proximity — this is the "visual feedback when close" you specified.
- [ ] **4.3** [CODE] Exposed tuning parameters (min/max distance, curve) as public fields so you can adjust in the Inspector without touching code — important since you noted this needs tuning.

## Phase 5 — Action command system

- [ ] **5.1** [CODE] `ActionCommand` enum: `Flip, Throw, Shake, PlaceElsewhere`.
- [ ] **5.2** [CODE] Navigator UI: a simple world-space or screen-space panel with 4 buttons (or voice-only, per your call) to issue the command for the currently grabbed object. Start with buttons — simplest to test.
- [ ] **5.3** [CODE] `PlaceElsewhere` special case: **[BB]**-adjacent — spawn a visual marker sphere (Building Block-style trigger volume) around Agent's current position, visible only to Navigator, that Navigator can drag/reposition to set the destination.
- [ ] **5.4** [CODE] Agent-side action detection: script on the grabbed object detects when Agent has physically performed the assigned action —
    - Flip: object's up-vector inverted beyond a threshold angle.
    - Throw: object released with velocity above a threshold.
    - Shake: rapid position/rotation delta over a short time window.
    - PlaceElsewhere: object released inside the marker zone's trigger collider.
- [ ] **5.5** [CODE] Correctness check + feedback to Navigator (confirm/correct UI prompt) when Agent completes (or fails) the assigned action.

## Phase 6 — Procedural round loop

- [ ] **6.1** [CODE] `RoundManager`: 60-second countdown timer, starts round, ends round, triggers role swap (calls Phase 2.6 logic).
- [ ] **6.2** [CODE] `ObjectSpawner`: spawns one `TargetObject` at a random position (within a defined play-space bounds) with a random `ActionCommand` assigned. Spawns a new one immediately after the current one is completed (or times out) — the "unlimited stream" you specified.
- [ ] **6.3** [CODE] Difficulty/position randomization bounds should be a serialized config (ScriptableObject or simple public fields) so you can tune spawn area size, min object spacing, etc. without code changes.

## Phase 7 — Scoring & session logging

- [ ] **7.1** [CODE] `SessionLogger`: per-object log entry — spawn timestamp, grab timestamp, action-completed timestamp, correctness (bool), object type/action.
- [ ] **7.2** [CODE] Derived metrics computed at round end: total objects completed, average time-to-grab, average time-to-complete-action, error rate.
- [ ] **7.3** [CODE] Write log to a file (CSV or JSON) per session, filename includes condition flag (A/B), pair ID, round number, and role-swap order — matches the study design's per-session logging requirement.

## Phase 8 — Study-specific infra (from project overview, still applies)

- [ ] **8.1** [BB] Place the **Passthrough Building Block** on Navigator's rig only, with a toggle button in Navigator's UI (co-located condition only; doesn't affect Agent).
- [ ] **8.2** [CODE] Condition flag (A/B) set at room creation, included in every log line (Phase 7.3 already covers the filename; make sure it's also inside the file content).
- [ ] **8.3** [CODE] Voice chat via Photon Voice 2 — confirm both roles can hear each other; no special UI needed, just confirm setup once Phase 0.1 is done.

## Phase 9 — Playtesting & polish

- [ ] **9.1** Solo test each phase in isolation (e.g. test Phase 3 culling with two Editor instances/ParrelSync before adding networking complexity).
- [ ] **9.2** Two-headset test: one round, both roles, confirm swap works.
- [ ] **9.3** Tune proximity feedback curve (Phase 4.3) and spawn bounds (Phase 6.3) based on how first playtest feels.
- [ ] **9.4** Pilot run with a real pair (not the study N=10) to catch usability issues before data collection starts.

---

## Suggested build order

Phase 0 → 1 → 2 → 3 → 4 → 5 → 6 → 7 → 8 → 9. Phases 3–5 are the actual novel gameplay and will take the most iteration; get a non-networked single-player version of Phases 3–5 working first (one Agent-only test scene, no Photon) before wiring up networking — much easier to debug the culling/haptics/action-detection logic without also debugging multiplayer sync at the same time.
