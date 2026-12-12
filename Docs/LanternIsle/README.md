# Lantern Isle: a 3D level in 10 challenges

**Scene:** `Assets/Scenes/LanternIsle.unity` (index 1 in Build Settings, so it plays straight after the menu)
**Materials:** `Assets/Materials/LanternIsle/`

**Story.** The lighthouse on Lantern Isle has gone dark. You wash up in a cove at sea level and climb 91 m to relight the beacon. The lighthouse stays in view for the whole climb.

**How it's built.** The geometry is all Unity primitives (cubes, cylinders, spheres, plus the kit's cone model) with plain colour materials. Every mechanic is a kit component used as-is: MovingObject, RotateObject, Water/BuoyancyEffector, AreaEffector, Trigger, Timer, GateAnd, Button, Checkpoint, Spike, CameraFocuser, TextBubble and SceneChanger. No new gameplay scripts were written.

**Screenshots.** Each one is a full Unity editor capture: Hierarchy on the left, Scene or Game view in the middle, Inspector on the right, and the Project window at the bottom, open on the level's materials. The object discussed in each description is selected, and only its relevant components are expanded in the Inspector.

---

## The plan: space, height and pacing

The island is a wedding cake of three rock tiers with a lighthouse on top. The route spirals clockwise around it, so you are always climbing and the lighthouse is always on your left shoulder. The "narrative" is the climb, and the size of the spaces tells you how far into it you are.

| Act | Challenges | Height | How the space feels |
|---|---|---|---|
| **I: Arrival** | 1 Stepping Stones, 2 Switchbacks, 3 Rotunda | 0 → 16 m | Wide, low and forgiving: big platforms, water under you, walls on both sides |
| **II: The ruins** | 4 Gorge Ferries, 5 Sinking Causeway, 6 Keepers' Courtyard | 16 → 22 m | Rhythm and timing, then the walled courtyard as a breather and puzzle |
| **III: Exposure** | 7 Launch Cliff, 8 Crosswind Ridge | 22 → 42 m | High, narrow and open to the sea; small targets and wind |
| **IV: Climax** | 9 Lift Shaft, 10 Beacon Spiral | 42 → 91 m | Squeezed into a dark rock chimney, released onto the summit, then a spiral up the tower itself |

How the space is used:

- **The third dimension is the challenge.** You climb most of the time rather than walk. The ferries move you toward and away from the camera, not just side to side. The Launch Cliff throws you 16 m straight up. The Lift Shaft is a vertical maze, and the last climb wraps *around* the lighthouse.
- **Nothing floats in a void.** Every path sits on top of a rock body that goes down into the sea. Behind each challenge there is cliff, more island, sea stacks, or a ring of 14 distant cone islands, faded by fog. Trees, lanterns, boulders, ruined columns and flags fill the edges, and the lanterns double as breadcrumbs.
- **Sightlines guide you.** The lighthouse is framed from the very first frame (Shot 2) and again from the bridge right before the finale (Shot 13). Each zone's exit is visible from its entrance. The Rotunda's exit is the gap in its column ring, and the courtyard gate is visible from the causeway.
- **Scale tracks pacing.** Act I platforms are 4–5 m wide, Act II's are 3.5–5 m, and Act III's fins are 3.6 m with steps of 3.2 m. Rest areas get bigger as the danger rises: the 30 × 30 m courtyard sits halfway, and the summit opens wide before the final climb.
- **Checkpoints follow the beats.** There are 9 checkpoints (CP1–CP9), one at each rest area. Falling into the sea (**Death Height −8**) only costs you the challenge you were on.

---

## Screenshots

### 1. Overview of the whole island
![Overview](01_overview.png)

1. The **Scene view** shows the whole island from the south. The cove is at the bottom. The red switchback ramps climb the right side. The courtyard ruin is on the left at mid-height, and the lighthouse is on the summit. Sea stacks and distant cone islands fill the horizon, and fog fades them so the island always reads as the subject. The sky is a procedural skybox material (**LanternSky**, visible in the **Project** window) whose ground colour matches the fog, so the sea melts into the horizon.
2. The **Hierarchy** shows how the level is organised: **00_Environment** (sea, island tiers, waterfall, stacks), **Checkpoints**, then one root object per challenge, **01_Cove_SteppingStones** through **10_Beacon_Spiral**.
3. The **Inspector** shows the **Player → Player Controller**. I set **Death Height** to **−8**, so touching the sea counts as a fall. I left **Double Jumps** at **0** on purpose. Every gap is sized for the single jump: about 4.4 m high and 21 m far with jump held, or 2.6 m high with a tap.

### 2. The opening sightline (Game view, Play mode)
![Start sightline](02_start_sightline.png)

1. This is the very first frame in **Play mode**. The **Game view** looks across the lagoon, and the lighthouse is framed in the slot between the two cove cliffs. That's your goal before you've moved. The stepping stones lead toward the red spike strips of the switchbacks on the right, which shows the way.
2. The default chase camera is level and would only show the cliff wall. The beach therefore has an **EstablishingShot_CameraFocuser**, selected in the **Hierarchy**. Its **Camera Focuser** points **Camera Angle** at a child transform; the preview in the **Inspector** shows the framed shot. A 36 × 6 × 14 m **Trigger** covers the beach. Entering it calls **SetCameraAngleToFixed** and leaving calls **SetCameraAngleToFree**, so control returns to the player the moment they step onto the first stone.

## The 10 challenges

These ten shots were taken in **Play mode** (the Play button is lit at the top), so moving parts are caught mid-motion. The magenta ball is the player, placed inside each challenge for scale. Gizmos are on, so the kit's trigger boxes (green/purple), node paths (cyan/green lines) and wind volumes (magenta) are visible.

### 3. Challenge 1: Stepping Stones
![Challenge 1: Stepping Stones](ch01_stepping_stones.png)

1. The **Scene view** looks over the cove from the beach. Six round stones cross the lagoon to **Shelf_L1** at the back right. They shrink from **5 m to 3.2 m** across and rise from **0.8 m to 3.5 m**, so the first hop is a step and the last is a real jump. The ball is standing on the third stone.
2. The stones zig-zag *in depth* as well as sideways. This is the first lesson in judging distance toward and away from the camera, and it comes while the stakes are lowest.
3. Selected in the **Hierarchy** is **Lagoon_Water** (orange outline), the kit's **Water** prefab. Its **Buoyancy Effector** has **Buoyancy 15** and **Damping 4** in the **Inspector**. A missed jump means a swim back to the beach, not a death.
4. The red spike strips of Challenge 2 are already visible above the shelf. The goal ahead is always in view.

### 4. Challenge 2: Spike Switchbacks
![Challenge 2: Switchbacks](ch02_switchbacks.png)

1. Three ramps zig-zag up the cliff from **4 m to 16 m**, with flat turns (**TurnT1**, **TurnT2**) between them. The ball is resting on TurnT1. The **Hierarchy** shows one spike group per ramp, each a different pattern:
   - **SpikesA_Hop** on Ramp A: full-width rows you jump.
   - **SpikesB_Weave** on Ramp B: half-width rows on alternating sides, so you weave.
   - **SpikesC_Slalom** on Ramp C: a slalom, then a double row that needs a running jump.
2. Selected is one kit **Spike** from SpikesC_Slalom. Its **Trigger** fires **Trigger Enter Event → ObjectDestroyer.RespawnPlayer** with **Triggerable By Player ✓**, so a touch sends you back to **CP1**.
3. The switchback turns the path back and forth across the cliff face. Each turn also changes your view: one ramp faces the sea and the next faces the island, which is how the level stops a long climb from feeling like a corridor.

### 5. Challenge 3: Rotunda Sweeper
![Challenge 3: Rotunda](ch03_rotunda.png)

1. A **22 m** round floor ringed by ruined columns. The ball waits on the approach path at the top of the view, and the exit is the gap at the bottom, with the first ferry (teal) beyond it.
2. Selected is **Sweeper_RotatingObject**: **Rotate Object** with **Rotate Direction (0, 48, 0)**, so one turn takes 7.5 s. It has a kinematic **Rigidbody** so it pushes the player instead of passing through.
3. There are two kinds of arm, and they ask opposite things of you:
   - The **red** arms are low, so you **jump over** them.
   - The **yellow** arms are high, so you **stay on the ground**, because a jump hits them.

   You have to cross while both kinds keep coming, and the colour tells you which move to make.

### 6. Challenge 4: Gorge Ferries
![Challenge 4: Gorge Ferries](ch04_gorge_ferries.png)

1. A deep gorge separates the Rotunda (left) from the north side of the island. You cross it on two kit **MovingObject** ferries with a rest on **MidPillar_M** (the round pillar) in between. The ball is standing on MidPillar.
2. Selected is **FerryB_Loop/Platform**: **Play On Start ✓**, **Looping ✓**, **Speed 0.42**, and **4 nodes** (**FerryB_Loop Node0–3** in the **Hierarchy**). The cyan lines in the **Scene view** trace its loop: it dips low, swings to the far landing, rises high and comes back. That changes the height of every jump on and off it.
3. **FerryA_Depth** (Speed 0.28) only moves toward and away from the camera, which is the hardest direction to judge. Both ferries pause **2 s** at each stop, so there is always a calm moment to board.
4. The green-boxed slabs of Challenge 5 and the courtyard are already visible on the right.

### 7. Challenge 5: Sinking Causeway
![Challenge 5: Sinking Causeway](ch05_sinking_causeway.png)

1. This view looks back at the island from the sea, toward the waterfall. Five **4 × 4 m** slabs alternate north and south, rising 0.4 m each, so you zig-zag across. Each slab sinks shortly after you land on it, so you can't stop.
2. Selected is **SinkingSlab3**. Its **Timer** has **Time To Wait 0.8**, and its **Timed Event** calls **MovingObject.MoveToNode** with **0**, the "sunk" node 16 m below (the cyan lines going down). Each slab's green **StepTrigger** box starts its timer when you land.
3. A slab waits 2.2 s at the bottom and then rises again, so if you fall, the causeway is back when you return. **0.8 s** came out of playtesting. At 0.55 s you couldn't even look before jumping again; at 0.8 s you can land, look and go.

### 8. Challenge 6: Keepers' Courtyard
![Challenge 6: Keepers' Courtyard](ch06_courtyard.png)

1. This is the level's breather: a **30 × 30 m** walled ruin where nothing can kill you. It's a puzzle instead. The gate in the south wall (bottom left) only opens when **both** switches are pressed:
   - **Switch A** is on the high balcony (top left), reached by **StairBlock1/2**.
   - **Switch B** is on top of the **CentralColumn**, reached by three stubs.
2. Selected is **SwitchA_Button**, a kit **Button**. Its **Trigger Enter Event** lists four calls:
   - **MovingObject.MoveToNode (1)** pushes the button down.
   - **ColorManipulator** changes its colour.
   - **GateAnd.SetInputTrue (0)** reports it to the **WestGate**.
   - **GameObject.SetActive (✓)** turns on **GateLampA_On**.

   **Number Of Uses** is **1**. The ball is on the balcony, one step from the switch.
3. The lamps beside the gate show your progress. The **Gate And** on WestGate fires once both inputs are true and raises the gate. The barred west window shows the cliff of Challenge 7 before you can reach it.

### 9. Challenge 7: Launch Cliff
![Challenge 7: Launch Cliff](ch07_launch_cliff.png)

1. Past the gate, **Ledge_W1** ends at a sheer **16 m** wall, with **Ridge_R1** at the top right. The ball is standing on the ledge next to the yellow launch pad.
2. Selected is the pad's **MovingObject** (from the kit's **LaunchingPlatform** prefab): **Play On Start ✓**, **Looping ✓**, **Speed 2**, and **2 nodes**. I moved **Node0** to **(0, +8, −4)** from the pad. The quick flick throws you about 21 m up and 20 m forward onto the ridge.
3. It's the only point where the level lifts you higher than you could ever jump, and it marks the move from the sheltered ruins into the exposed Act III. The magenta wind volumes of Challenge 8 are already in view at the right.

### 10. Challenge 8: Crosswind Ridge
![Challenge 8: Crosswind Ridge](ch08_crosswind_ridge.png)

1. Five **3.6 m** fins along the island's outer edge, with the sea far below. The lagoon from Challenge 1 is visible at the bottom right, which shows how far you've climbed. Each gap has a kit **AreaEffector** (magenta box). The ball is on Fin 2, the one calm gap.
2. Selected is **Tailwind_AreaEffector**: **Applied Force (3.76, 0, −5.9)**, a push of 7 *along* the path that makes you overshoot. The other gaps are crosswinds of 9 pushing out to sea. The pattern is crosswind, calm, crosswind, tailwind, crosswind.
3. Flags on each fin and **WindStreak** bars (in the **Hierarchy**) point the way each wind blows, so you can see it before you feel it.

### 11. Challenge 9: Lift Shaft
![Challenge 9: Lift Shaft](ch09_lift_shaft.png)

1. Looking straight down into **ChimneyRock**, a 12 × 12 m hollow rock with an open top. After the open ridge, this is dark and tight on purpose, lit only by two warm point lights (**ShaftLight1/2**).
2. You zig-zag up the shaft:
   - in through the west door (42 m);
   - **ElevatorA** up to **LedgeA**;
   - **ElevatorB** up to **LedgeB**;
   - a final jump to the exit ledge at 64 m.

   The ball is on LedgeA, waiting for ElevatorB.
3. Selected is **ElevatorB/Platform**: **Play On Start ✓**, **Looping ✓**, **Speed 0.36**, and two nodes, **ElevatorB Node0/Node1**, 7 m apart. It waits 1.6 s at the bottom and 1.4 s at the top. **LedgeB** was moved closer to the exit after playtesting: the old 11.7 m jump with no run-up was too much.
4. The squeeze sets up the release. The exit door opens onto **KeepersBridge** (Shot 13).

### 12. Challenge 10: Beacon Spiral
![Challenge 10: Beacon Spiral](ch10_beacon_spiral.png)

1. The finale climbs the lighthouse itself: **8 steps** around the tower, each 45° further round and **3 m** higher, from the summit (64 m) to the gallery (91 m). The ball is standing on Step 3.
2. Three kit **Rotating Objects**, the "lens vanes" (yellow bars), each sweep across one step at head height. Selected is **LensVanes_High** with **Rotate Direction (0, −64, 0)**: a bar every **2.8 s**, turning the opposite way from the middle vanes. The low vanes pass every 4.5 s and the middle ones every 3.75 s, so the rhythm quickens as you near the top. The trick is to wait until a bar has just passed, then go.
3. Climbing in a circle keeps turning the camera, so the sea, the island and every earlier challenge pass below you on the way up. The green **BeaconTrigger** box around the gallery is the finish line (Shot 14).

---

## The finale

### 13. The bridge sightline before the finale (Game view, Play mode)
![Keeper's bridge](11_keepers_bridge.png)

1. Leaving the dark Lift Shaft, you step onto **KeepersBridge**, a narrow 32 m bridge aimed straight at the lighthouse. The **BridgeShot_CameraFocuser** (selected) takes over the camera for the length of the bridge and frames the tower, steps and vanes. You can read the whole final challenge before you start it.
2. Its **Camera Focuser** uses the same Trigger and **SetCameraAngleToFixed** setup as Shot 2. That bookends the level: the first and last sightlines are both of the lighthouse, first from far below and then from close up.

### 14. The beacon relit (Game view, Play mode)
![Beacon lit](12_beacon_lit.png)

1. Landing on the gallery relights the beacon. The lantern glows, a point light floods the summit, and two beams begin to sweep across the sea. Selected is **BeaconTrigger**. Its **Trigger Enter Event** calls **GameObject.SetActive(true)** on **BeaconLit** and **SetActive(false)** on **Beacon_Unlit**, then **Timer.StartTimer**. **Limit Number Of Uses** is on, so it only fires once.
2. The **Timer** has **Time To Wait 6**: six seconds to enjoy the view. Its **Timed Event** then calls **SceneChanger.LoadSceneByName** with **Scene Name WinScreen**.

---

## Playtesting

I played the level with a scripted autopilot. It walked, ran and jumped through each challenge using the player's real controls and physics, and logged every landing and every death. It now gets from the beach to the beacon with **0 deaths** in every challenge. The runs found real problems, and I fixed them in the level, not just in the bot:

1. **Courtyard gate opened, then closed again.** A non-looping MovingObject carries on to its next node after arriving, so the gate rose and then dropped back. I reversed its nodes (node 0 closed, node 1 raised, called with **MoveToNode 1**), so it now stops at the last node and stays open.
2. **Wind too strong.** An outward force of 24 threw the ball 9 m in under a second, which isn't readable. It's now 9 (tailwind 7), which you can fight with air control.
3. **Fins too small.** Widened from 2.8 m to 3.6 m. The player's box collider snags on edges, so near-misses on tiny targets felt unfair.
4. **Spiral too steep.** Each step rose 3.5 m, too close to the 4.4 m maximum jump. Lowered to **3 m**, which gives a fair margin for the climax. The tower is now 91 m tall.
5. **Sinking slabs too quick.** Raised the delay from 0.55 s to **0.8 s**. That's long enough to land, look and jump, but still too short to stand around.
6. **Middle lens vanes.** Three bars at 52°/s left no safe window, so it's now two bars at 48°/s.
7. **Lift Shaft jump to the exit** was 11.7 m with almost no run-up, so **LedgeB** was moved closer.
8. **Lips and gaps.** The pier and the Rotunda exit were made flush: any lip stops the player's box collider dead.

The level is generated by an editor script (`LanternIsleBuilder.cs`, removed after the build), so these changes could be re-run cleanly. The scene file is the finished level and doesn't depend on that script.
