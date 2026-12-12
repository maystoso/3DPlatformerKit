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
- **Sightlines guide you.** The lighthouse is framed from the very first frame (Shot 2) and again from the bridge right before the finale (Shot 11). Each zone's exit is visible from its entrance. The Rotunda's exit is the gap in its column ring, and the courtyard gate is visible from the causeway.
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

### 3. Challenge 1, Stepping Stones, and Challenge 2, Switchbacks
![Cove and switchbacks](03_cove_switchbacks.png)

1. **Challenge 1** is six round stones across the lagoon. They shrink from **5 m to 3.2 m** across and rise from **0.8 m to 3.5 m**, so the first jumps are generous and the last are real jumps. They also zig-zag in depth, which teaches you to judge distance toward and away from the camera early on, while it's safe.
2. The lagoon is the kit's **Water** prefab (**Lagoon_Water**, selected; orange outline in the **Scene view**). Its **Buoyancy Effector** has **Buoyancy 15** and **Damping 4**, so missing a stone means a swim back, not a death. That's the right stakes for challenge 1.
3. **Challenge 2** (top of the view) is three switchback ramps from 4 m to 16 m, lined with kit **Spike** strips. Ramp A has full-width rows you jump. Ramp B has half-width rows that make you weave. Ramp C combines both: a slalom, then a double row you need a running jump to clear. Each turn is a flat landing (**TurnT1**, **TurnT2**), and **CP2** waits at the top.

### 4. Challenge 3, the Rotunda Sweeper
![Rotunda](04_rotunda.png)

1. A 22 m round floor ringed by ruined columns. The ring hems you in, and the gap opposite the entrance is the exit. Selected is **Sweeper_RotatingObject**, the kit **Rotating Object** with **Rotate Direction (0, 48, 0)**: one turn every 7.5 s.
2. It carries two kinds of arm, and they ask opposite things of you. The **red** arms are low (0.6 m), so you **jump over** them. The **yellow** arms are high (3.4 m), so you **stay on the ground**, because a jump hits them. The colours keep that rule readable mid-panic, and the challenge uses height rather than just timing.
3. In the **Scene view**, the teal block beyond the exit is the first gorge ferry, so the next challenge is already in sight.

### 5. Challenge 4, Gorge Ferries, and Challenge 5, Sinking Causeway
![Ferries and causeway](05_ferries_causeway.png)

1. This view looks south from the sea. **Challenge 4** is two kit **MovingObject** ferries across a gorge. **FerryA_Depth** moves toward and away from the camera, which makes it hard to judge. **FerryB_Loop** runs a four-node loop that dips low and rises high. Both pause **2 s** at each stop, so there is always a calm moment to board.
2. **Challenge 5** is the line of green-outlined slabs in the middle of the view. Each one sinks **0.8 s** after you land and comes back 2.2 s later, so you have to keep moving. The selected **StepTrigger** shows the logic in the **Inspector**: its **Trigger Enter Event** calls **Timer.StartTimer** on the slab. The Timer then calls **MovingObject.MoveToNode(0)**, the "sunk" node, and the slab returns to its home node by itself.
3. The courtyard ruin is already visible on the right, past the end of the causeway.

### 6. Challenge 6, the Keepers' Courtyard
![Courtyard](06_courtyard.png)

1. This is the level's breather: a **30 × 30 m** walled ruin with nothing that can kill you. The walls are **16 m** tall, so it feels enclosed after the open gorge. The puzzle is to press two kit **Buttons**. Switch A is on the high balcony, reached by **StairBlock1/2**. Switch B is on the **CentralColumn**, reached by three stubs. Lamps beside the gate (**GateLampA/B_On** in the **Hierarchy**) light up as each switch is pressed.
2. Selected is **WestGate**. Its **Gate And** has **Inputs 2**, and **Gate Event** calls **MovingObject.MoveToNode** with **1**. The gate's nodes run from closed (node 0) to raised (node 1). The node order matters: playtesting showed the first version reopened and then *closed again*, because a non-looping MovingObject carries on to its next node. With the raised node last, it stops open for good.
3. The window bars on the west wall let you see the next challenge, the cliff, before you can reach it.

### 7. Challenge 7, the Launch Cliff
![Launch cliff](07_launch_cliff.png)

1. Outside the gate, the path ends at a sheer **16 m** cliff, the ridge ledge **Ridge_R1** high on the right. The only way up is the yellow pad on **Ledge_W1**. This is the kit **LaunchingPlatform** prefab, whose child **MovingObject** is selected: **Play On Start ✓**, **Looping ✓**, **Speed 2**, and two nodes.
2. I moved **Node0** to **(0, +8, −4)** from the pad, so the flick throws you about 21 m up and 20 m toward the ridge. It's a single moment where the level lifts you higher than you could ever jump, which marks the move from Act II into Act III.
3. The magenta boxes in the **Scene view** are the wind volumes of the next challenge, already visible above.

### 8. Challenge 8, the Crosswind Ridge
![Crosswind ridge](08_crosswind_ridge.png)

1. These are five **3.6 m** rock fins along the island's outer edge, with the open sea on one side. It's the most exposed part of the climb. The magenta boxes are kit **AreaEffectors**, one per gap. The selected **Crosswind_AreaEffector** has **Applied Force ≈ (−9, 0, −0.3)**, which pushes outward toward the sea (west, here).
2. The wind has a rhythm: a crosswind, then a **calm gap** to breathe, another crosswind, then a **Tailwind_AreaEffector** that pushes you along the path so you overshoot, and a last crosswind. Flags on each fin and light streaks (**WindStreak** in the **Hierarchy**) show which way it blows, so you can see the wind before you feel it.

### 9. Challenge 9, the Lift Shaft
![Lift shaft](09_lift_shaft.png)

1. Looking down into **ChimneyRock** through its open top. After the exposed ridge, this is deliberately dark and tight: a 12 × 12 m stone chimney lit only by two warm point lights. You climb it on two kit **MovingObject** elevators and two wall ledges, zig-zagging from the west door (42 m) to an exit door near the top (64 m).
2. Selected is **ElevatorA/Platform**: **Speed 0.36**, **Play On Start ✓**, **Looping ✓**, with two nodes 8 m apart (**ElevatorA Node0/Node1**). Each elevator waits 1.4–1.6 s at each end. You ride it up, then jump off at the top onto the next ledge.
3. The squeeze is there to set up the release. The exit door opens straight onto the bridge in Shot 11.

### 10. Challenge 10, the Beacon Spiral
![Beacon spiral](10_beacon_spiral.png)

1. The finale climbs the lighthouse itself: **8 steps** cantilevered off the tower, each 45° further round and **3 m** higher, from the summit (64 m) up to the gallery (91 m). Because the climb wraps around the tower, the camera keeps swinging and the sea, island and every earlier challenge pass below you.
2. The hazard is three kit **Rotating Objects**, the "lens vanes" (yellow bars). Each sweeps across one step at head height. Selected is **LensVanes_Mid** with **Rotate Direction (0, 48, 0)**. The low vanes pass every **4.5 s**, the middle ones every **3.75 s**, and the top ones every **2.8 s**, so the rhythm quickens as you near the top.
3. The **BeaconTrigger** box (green, around the gallery) is the finish. The **TextBubble** near **CP9** warns: "Mind the lens vanes – they still turn."

### 11. The bridge sightline before the finale (Game view, Play mode)
![Keeper's bridge](11_keepers_bridge.png)

1. Leaving the dark Lift Shaft, you step onto **KeepersBridge**, a narrow 32 m bridge aimed straight at the lighthouse. The **BridgeShot_CameraFocuser** (selected) takes over the camera for the length of the bridge and frames the tower, steps and vanes. You can read the whole final challenge before you start it.
2. Its **Camera Focuser** uses the same Trigger and **SetCameraAngleToFixed** setup as Shot 2. That bookends the level: the first and last sightlines are both of the lighthouse, first from far below and then from close up.

### 12. The beacon relit (Game view, Play mode)
![Beacon lit](12_beacon_lit.png)

1. Landing on the gallery relights the beacon. The lantern glows, a point light floods the summit, and two beams begin to sweep across the sea. Selected is **BeaconTrigger**. Its **Trigger Enter Event** calls **GameObject.SetActive(true)** on **BeaconLit** and **SetActive(false)** on **Beacon_Unlit**, then **Timer.StartTimer**. **Limit Number Of Uses** is on, so it only fires once.
2. The **Timer** has **Time To Wait 6**: six seconds to enjoy the view. Its **Timed Event** then calls **SceneChanger.LoadSceneByName** with **Scene Name WinScreen**.

---

## Playtesting

I played the level with a scripted autopilot. It walked, ran and jumped through each challenge using the player's real controls and physics, and logged every landing and every death. It now gets from the beach to the beacon with **0 deaths** in every challenge. The runs found real problems, and I fixed them in the level, not just in the bot:

1. **Courtyard gate reopened, then closed.** Reversed the node order, as described in Shot 6.
2. **Wind too strong.** An outward force of 24 threw the ball 9 m in under a second, which isn't readable. It's now 9 (tailwind 7), which you can fight with air control.
3. **Fins too small.** Widened from 2.8 m to 3.6 m. The player's box collider snags on edges, so near-misses on tiny targets felt unfair.
4. **Spiral too steep.** Each step rose 3.5 m, too close to the 4.4 m maximum jump. Lowered to **3 m**, which gives a fair margin for the climax. The tower is now 91 m tall.
5. **Sinking slabs too quick.** Raised the delay from 0.55 s to **0.8 s**. That's long enough to land, look and jump, but still too short to stand around.
6. **Middle lens vanes.** Three bars at 52°/s left no safe window, so it's now two bars at 48°/s.
7. **Lift Shaft jump to the exit** was 11.7 m with almost no run-up, so **LedgeB** was moved closer.
8. **Lips and gaps.** The pier and the Rotunda exit were made flush: any lip stops the player's box collider dead.

The level is generated by an editor script (`LanternIsleBuilder.cs`, removed after the build), so these changes could be re-run cleanly. The scene file is the finished level and doesn't depend on that script.
