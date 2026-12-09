# 3D Game Kit Discoveries

All changes live in **Assets/Scenes/Discoveries.unity**, a copy of the Playground scene, so the original level is untouched.
The screenshots are in this folder. Every number below was measured in Play mode.

---

## 1. Jump Lab: measuring the jump (`01_jump_lab.png`)

![Jump Lab](01_jump_lab.png)

I built a "Jump Lab" off to the left of the spawn: a 60 m floor with a measuring wall behind it (a line every 1 m, orange every 5 m). Then I did the same running jump three ways and traced the path. **Tapping** jump gave about **2.6 m** of height. **Holding** it gave **4.5 m**. **Holding plus a double jump** reached **8.6 m** and carried me **37 m** forward in 2.4 s. The short hop comes from `JumpButtonReleased()`, which switches straight to fall gravity when you let go. It's the same trick as in the 2D kit. In 3D I had to build a ruler to see it, because there's no flat background to judge height against. One surprise: the Playground player starts with **0 double jumps**. You only get one from the powerup.

## 2. Depth is hard: adding a landing shadow (`02_landing_shadow.png`)

![Landing shadow](02_landing_shadow.png)

The biggest "this is 3D now" moment was misjudging landings. The sun is tilted 50°, so when I'm 4.5 m up, the real shadow lands **3.8 m away** from where I'll actually come down. From the chase camera it still *looks* like it's right under me. In the 2D kit the ground is always beside you on screen, so this problem never came up. I wrote a small script, `LandingShadow.cs`, which raycasts straight down and puts a dark disc where you'll land. The disc shrinks as you get higher, so it also shows your height. Most 3D platformers use this trick, and landings felt much more fair afterward.

## 3. Camera: closer, higher, and it dodges walls (`03_camera.png`)

![Camera](03_camera.png)

The Playground camera sits **15 m** behind the ball, which made the ball tiny. On the `CameraController` (Main Camera, inside GameController) I set the **distance to 9** and raised the **pivot 1.25 m**, so I can see over the ball and judge the floor better. I also found that the camera fires a ray backward from the player. If a wall is in the way, it pulls in, from 9 m down to **3 m** in the third panel, so the wall never blocks the view. The 2D camera never had to worry about something getting between it and the player.

## 4. Physics ramp: "slippery" isn't that slippery (`04_physics_ramp.png`)

![Physics ramp](04_physics_ramp.png)

I built a 28° ramp and dropped eight physics prefabs down it at once. The **balls rolled about 47 m**. The **bouncy capsule** hopped its way down (the pink zigzag). The **normal and bouncy boxes didn't move at all**. The surprise was the **slippery box**. Its material has 0 friction, but it only crept down at about 1.1 m/s², which works out to an effective friction of about 0.4. On my first ramp (18°) it didn't slide at all. The cause is the ground's physics material, which uses **Friction Combine = Maximum**, so the *ground's* friction beats the box's. A slippery object is only slippery on another slippery surface (like the Ice Zone).

## 5. A moving platform that loops through 3D space (`05_moving_platform.png`)

![Moving platform](05_moving_platform.png)

I added a new moving platform with **4 nodes** that travels in all three directions. It rises 5 m while moving 14 m away from the camera, slides 14 m sideways while climbing to 8 m, then comes back toward the camera and down to where it started. It moves at speed 0.35, pauses ¼ s at each node and 1 s at the start. In 2D a path only goes left, right, up and down. Here it also moves toward and away from the camera, which makes timing a jump onto it harder. I expected to slide off, but the ball **rode the whole 14-second loop**. The player's high-friction physics material is enough to carry it along, so no parenting script was needed.

---

### Bonus: leftovers from the 2D kit

- The GameController still has a **Global Light 2D**, which does nothing in a 3D scene. The player's mesh also sits under an object called **"Sprites"**.
- **Crouch bug:** `PlayerController.CheckIfCrouching()` set the box collider size using a `Vector2`. In 3D, the missing z value becomes **0**, so crouching turned the player into a paper-thin sheet (size `(1, 0.2, 0)`). I changed it to a `Vector3` that keeps the original depth.
