# Lantern Isle: a 3D level in 10 challenges

**Scene:** `Assets/Scenes/LanternIsle.unity` (index 3 in Build Settings)
**Materials:** `Assets/Materials/LanternIsle/`

The lighthouse on Lantern Isle has gone dark. You climb 91 m from a cove to relight the beacon. The level is built from Unity primitives and the kit's components, used as-is.

Screenshots are full editor captures with the object discussed selected in the Hierarchy and its key components expanded in the Inspector.

---

## The game

![Title screen art](../../Assets/Sprites/LanternIsle/Story/Title.png)

### Story

A storm has put out the beacon, and the fishing fleet is lost in the fog. **Pip**, the keeper's apprentice, climbs ten challenges to relight it. Each lantern you light brings five boats closer; when the beacon is lit, they sail into the cove.

### Scene flow

| # | Scene | What happens |
|---|---|---|
| 0 | `TitleScreen` | Title art and best scores. |
| 1 | `Cutscene1`: *The Storm* | The beacon goes dark. |
| 2 | `Cutscene2`: *The Climb* | A preview of the path. |
| 3 | `LanternIsle` | The 10 challenges. |
| 4 | `Cutscene3`: *Homecoming* | The fleet comes home. |
| 5 | `WinScreen` | Rank, time, sparks and falls. |

Cutscenes use the kit's Animator setup with in-engine renders of the island (`Assets/Sprites/LanternIsle/Story/`).

### Features

| Feature | What it is |
|---|---|
| **30 sparks** | Three hidden collectibles per challenge. |
| **10 lanterns** | Checkpoints that light up and add a line about the fleet. |
| **Place names** | Each challenge's name fades in when you arrive. |
| **HUD and pause stats** | Sparks, lanterns, timer, and stats per challenge. |
| **Gate shot** | The camera cuts to the courtyard gate as it opens. |
| **Music** | Crossfades between scenes; speeds up at lantern 6. |
| **Ranks** | Apprentice to Legendary Keeper; best scores are saved. |

### Controls

| Action | Keyboard and mouse | Gamepad |
|---|---|---|
| Move | WASD | Left stick |
| Camera | Mouse | Right stick |
| Jump | Space | Cross |
| Pause | Esc | Options |
| Restart from last lantern | Hold R while paused | Hold Share while paused |

### Code

The game layer is in `Assets/Scripts/LanternIsle/` and doesn't change any kit scripts:

- `LanternRun.cs`: time, falls, sparks, ranks and best scores.
- `LanternGame.cs`: HUD, place names, lantern messages and pause stats.
- `Spark.cs`, `LanternPostLight.cs`, `LanternFleet.cs`: collectibles, lantern posts and boats.
- `LanternMusic.cs`: crossfading music.
- `CutsceneCaptions.cs`, `LanternTitleInfo.cs`, `LanternWinScreen.cs`: cutscenes, title scores and results.

### Building

**File → Build Profiles → Windows** (or **Web**) **→ Build**. Don't ship the `*_BurstDebugInformation_DoNotShip` folder.

### Credits

By Maystoso, with the 3D Platformer Kit. Music from freepd.com and Freesound (CC0). Font: Pixelify Sans (OFL).

---

## The plan

The route spirals up three rock tiers to a lighthouse, which stays in view the whole way.

| Act | Challenges | Height | Feel |
|---|---|---|---|
| **I: Arrival** | 1–3 | 0 → 16 m | Wide and forgiving |
| **II: The ruins** | 4–6 | 16 → 22 m | Timing, then a puzzle |
| **III: Exposure** | 7–8 | 22 → 42 m | High, narrow, windy |
| **IV: Climax** | 9–10 | 42 → 91 m | Tight chimney, then the tower |

- **Vertical play:** you climb more than you walk, and ferries move toward and away from the camera.
- **Nothing floats:** every path sits on rock that goes into the sea.
- **Sightlines:** the lighthouse is framed at the start (Shot 2) and before the finale (Shot 13).
- **Checkpoints:** one per rest area. Falling only costs the current challenge.

---

## Screenshots

### 1. Overview of the whole island
![Overview](01_overview.png)

1. The **Scene view** shows the island from the south, with fog fading the distant islands.
2. The **Hierarchy** has **00_Environment**, **Checkpoints**, and one root per challenge.
3. **Player Controller:** **Death Height −8**, **Double Jumps 0**. Gaps are sized for a single jump.

### 2. The opening sightline (Game view, Play mode)
![Start sightline](02_start_sightline.png)

1. The first frame frames the lighthouse between the cove cliffs.
2. **EstablishingShot_CameraFocuser:** a beach **Trigger** calls **SetCameraAngleToFixed** on enter and **SetCameraAngleToFree** on exit.

## The 10 challenges

Taken in **Play mode** with gizmos on. The magenta ball is the player.

### 3. Challenge 1: Stepping Stones
![Challenge 1: Stepping Stones](ch01_stepping_stones.png)

1. Six stones shrink from **5 m to 3.2 m** and rise from **0.8 m to 3.5 m**, zig-zagging in depth.
2. **Lagoon_Water:** **Buoyancy Effector**, **Buoyancy 15**, **Damping 4**. A miss means a swim, not a death.

### 4. Challenge 2: Spike Switchbacks
![Challenge 2: Switchbacks](ch02_switchbacks.png)

1. Three ramps climb **4 m to 16 m**, each with a different spike pattern: hop, weave, slalom.
2. A kit **Spike:** **Trigger Enter Event → ObjectDestroyer.RespawnPlayer**.

### 5. Challenge 3: Rotunda Sweeper
![Challenge 3: Rotunda](ch03_rotunda.png)

1. **Sweeper_RotatingObject:** **Rotate Direction (0, 48, 0)** with a kinematic **Rigidbody**.
2. Jump the **red** low arms; stay down for the **yellow** high arms.

### 6. Challenge 4: Gorge Ferries
![Challenge 4: Gorge Ferries](ch04_gorge_ferries.png)

1. **FerryB_Loop/Platform:** **Looping ✓**, **Speed 0.42**, **4 nodes** that change height.
2. **FerryA_Depth** moves toward and away from the camera. Both pause **2 s** at each stop.

### 7. Challenge 5: Sinking Causeway
![Challenge 5: Sinking Causeway](ch05_sinking_causeway.png)

1. Five **4 × 4 m** slabs zig-zag across the water.
2. **SinkingSlab3:** **Timer → Time To Wait 0.8**, then **MovingObject.MoveToNode (0)** sinks it 16 m.

### 8. Challenge 6: Keepers' Courtyard
![Challenge 6: Keepers' Courtyard](ch06_courtyard.png)

1. A safe **30 × 30 m** puzzle: two switches open the gate.
2. **SwitchA_Button:** **Trigger Enter Event** presses the button, recolours it, calls **GateAnd.SetInputTrue (0)** and lights its gate lamp.
3. **WestGate:** **Gate And** raises the gate once both inputs are true.

### 9. Challenge 7: Launch Cliff
![Challenge 7: Launch Cliff](ch07_launch_cliff.png)

1. A **16 m** wall with a launch pad at its base.
2. Pad **MovingObject:** **Speed 2**, **Node0 (0, +8, −4)** throws you up onto the ridge.

### 10. Challenge 8: Crosswind Ridge
![Challenge 8: Crosswind Ridge](ch08_crosswind_ridge.png)

1. Five **3.6 m** fins with an **AreaEffector** in each gap.
2. **Tailwind_AreaEffector:** **Applied Force (3.76, 0, −5.9)**. Flags show each wind's direction.

### 11. Challenge 9: Lift Shaft
![Challenge 9: Lift Shaft](ch09_lift_shaft.png)

1. A dark rock chimney lit by **ShaftLight1/2**, climbed by two elevators.
2. **ElevatorB/Platform:** **Looping ✓**, **Speed 0.36**, two nodes 7 m apart.

### 12. Challenge 10: Beacon Spiral
![Challenge 10: Beacon Spiral](ch10_beacon_spiral.png)

1. **8 steps** spiral up the tower, **3 m** each, from 64 m to 91 m.
2. **LensVanes_High:** **Rotate Direction (0, −64, 0)**. The vanes speed up near the top.

---

## The finale

### 13. The bridge sightline (Game view, Play mode)
![Keeper's bridge](11_keepers_bridge.png)

1. **BridgeShot_CameraFocuser** frames the lighthouse along **KeepersBridge**, mirroring Shot 2.

### 14. The beacon relit (Game view, Play mode)
![Beacon lit](12_beacon_lit.png)

1. **BeaconTrigger:** **Trigger Enter Event** swaps **Beacon_Unlit** for **BeaconLit** and starts a **Timer**.
2. **Timer:** **Time To Wait 6**, then **SceneChanger.LoadSceneByName (Cutscene3)**.

---

## Playtesting

### Round 1: the level

An autopilot played each challenge with the real controls. It now finishes with **0 deaths**.

| # | Problem | Fix |
|---|---|---|
| 1 | Courtyard gate closed again | Stops at its last node |
| 2 | Wind too strong | Force 24 → 9 |
| 3 | Ridge fins too small | 2.8 m → 3.6 m |
| 4 | Lighthouse steps too tall | 3.5 m → 3 m |
| 5 | Slabs sank too fast | 0.55 s → 0.8 s |
| 6 | Middle vanes left no gap | Three bars → two |
| 7 | Lift Shaft exit jump too long | Ledge moved closer |
| 8 | Small lips stopped the ball | Edges made flush |

### Round 2: the full game

Title to win screen and back, with all 30 sparks checked as reachable. **0 falls**, no console errors.

| # | Problem | Fix |
|---|---|---|
| 1 | Checkpoints could be walked past | Triggers cover the whole platform |
| 2 | Skipping lantern 6 skipped the music change | Triggers at lantern 6 or later |
| 3 | Skip hint cut off in wide windows | Anchored to the corner |
| 4 | Win screen text overflowed | Panel enlarged |
| 5 | Controls hint named wrong buttons | Keys and sticks only |
| 6 | Fleet too small to notice | Bigger, and comes closer |
| 7 | Lanterns didn't advance the story | Each adds a fleet line |

Not tested: launching the `.exe` (blocked on the test machine) and a human playtest.

### Round 3: removing directions

Removed all text telling the player what to do: the three sign bubbles, "CHALLENGE n OF 10" and instruction lines, the opening goal message, orders in lantern messages, and pause menu numbers. Only the controls hint remains.

### WebGL fixes

| Problem | Fix |
|---|---|
| Failed mouse lock stopped the game | `Assets/Editor/WebGLPagePatch.cs` patches the page to ignore it |
| Level invisible in the browser | **Mobile_RPAsset:** additional-light shadows on, Render Scale 1 |
| Esc on the win screen tried to quit | Any key returns to the title |
