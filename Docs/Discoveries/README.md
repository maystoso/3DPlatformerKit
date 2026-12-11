# 3D Game Kit Discoveries

All my changes live in **Assets/Scenes/Discoveries.unity**, a copy of the Playground scene, so the original level is untouched.
The screenshots are full Unity editor captures: Hierarchy on the left, Scene or Game view in the middle, the Inspector on the right showing the settings I changed, and the Project window at the bottom. Every number below was measured in Play mode.

---

## 1. Jump Lab: measuring the jump

![Jump Lab in the Scene view](01a_jumplab_scene.png)

I built a **JumpLab** object off to the left of the spawn (expanded in the Hierarchy). It's a long floor (**LabFloor**, a StaticBox prefab scaled to **60 × 20 × 14** in the Inspector) plus a **MarkerWall** with height lines **Height_1m … Height_14m** and distance lines **Dist_0m … Dist_50m**. Every 5th line is orange. **LabBridge** connects the lab to the start area so you can walk over in Play mode. The Inspector also shows that the floor's Box Collider uses **GroundPhysicsMaterial**, which matters later in #4.

![Jump Lab in Play mode](01b_jumplab_game.png)

In Play mode I did the same running jump three ways and traced the path. **Tapping** jump reached **2.6 m**, **holding** it reached **4.5 m**, and **holding plus a double jump** reached **8.6 m** and carried me **37 m** in 2.4 s. The Inspector on the right shows the values that cause this, under **Player → Player Controller → Jumping → Jump Values**: **Jump Force 600, Jump Gravity 12, Air Hang Gravity 6**. Letting go early switches straight to fall gravity, which is how the short hop works. The 2D kit had the same idea. In 3D I had to build a ruler, because there's no flat background to judge height against. One surprise: **Double Jumps** is **0** in the Playground. You only get one from the powerup, so I set it to 1 for this test.

## 2. Depth is hard: adding a landing shadow

![Landing Shadow off](02a_shadow_off.png)
![Landing Shadow on](02b_shadow_on.png)

The biggest "this is 3D now" moment was misjudging landings. The **Directional Light** is tilted 50°, so when I'm 5 m up, the sun's shadow (the blue one) lands about **4 m away** from where I'll actually come down. From the chase camera it still *looks* like it's right under me. I wrote a small script, **LandingShadow**, and added it to the Player. You can see it at the bottom of the Player's Inspector with **Shadow Material = BlobShadow, Size 1.1, Max Distance 60, Min Scale 0.35**. It raycasts straight down and puts a dark disc where you'll land, shrinking it the higher you are. In the first screenshot the component's checkbox is **off** and only the sun shadow shows. In the second it's **on** and the black blob marks the real landing spot. In the 2D kit the ground was always beside you on screen, so this problem never came up.

## 3. Camera: closer, higher, and it dodges walls

![Camera distance 15](03a_camera_15.png)
![Camera distance 9](03b_camera_9.png)
![Camera pulled in by a wall](03c_camera_wall.png)

The camera settings live on **GameController → CameraFollow → Main Camera → Camera Controller (Script)**. The Playground had **Camera Distance 15**, which made the ball tiny (first shot). I changed it to **Camera Distance 9** and **Camera Offset Y 1.25**, so the camera aims a bit above the ball and I can see over it (second shot). The third shot shows something I discovered. The camera fires a ray backward, using the layers in **Camera Layer Mask**. If a wall is in the way, it pulls in, here from 9 m to about **3 m**, minus the **Camera Clip Offset of 2**. That's why the ball suddenly fills the screen. The 2D camera never had to deal with something getting between it and the player.

## 4. Physics ramp: "slippery" isn't that slippery

![Ground physics material](04a_ramp_groundmaterial.png)

I built a **PhysicsRamp** (a 28° **Ramp** plus a flat **Runout**) and dropped eight physics prefabs down it at once. The trails show where each one went. The balls rolled about **47 m**, the bouncy capsule hopped down (pink zigzag), and the normal and bouncy boxes **stuck**. The Inspector shows why the slippery box barely moved. I selected **GroundPhysicsMaterial** in the Project window (**Assets → PhysicsMaterials**), and its **Friction Combine** is set to **Maximum** with **0.2** friction. When two objects touch, Unity uses the *bigger* friction of the two, so the ground's friction wins.

![Slippery box inspector](04b_ramp_slipperybox.png)

Here the **PhysicsBoxSlippery** is selected. Its **Box Collider → Material** is **SlipperyMaterial** (0 friction), but it still only crept down at about 1.1 m/s², which works out to an effective friction of about 0.4. On my first, 18° ramp it didn't move at all. Lesson: a slippery object is only slippery on another slippery surface, like the kit's **IceZone**.

## 5. A moving platform that loops through 3D space

![Moving platform in the Scene view](05a_platform_scene.png)

I added a **MovingObjectPath** prefab, renamed it **LoopingPlatform3D**, and gave it 4 nodes (**MovingObject Node0–Node3** in the Hierarchy, listed under **Nodes** in the Inspector). The **Add Node** button in the Inspector creates these too. The cyan lines in the Scene view are the kit's path gizmos (**Draw Lines** and **Node Color** in the Inspector). Settings: **Play On Start** and **Looping** on, **Speed 0.35**. The path rises 5 m while moving away from the camera, slides 14 m sideways while climbing to 8 m, then comes back down to the start. In 2D, paths only go left, right, up and down. Here the platform also moves toward and away from the camera, which makes timing a jump harder.

![Riding the platform in Play mode](05b_platform_ride.png)

In Play mode I expected to slide off, but the ball **rode the whole ~14-second loop**. Here it's paused at the second corner, 5 m up. The player's high-friction physics material is enough to carry it along, so no parenting script was needed. (The trails in the background are left over from the ramp test.)

---

## 6. Leftovers from the 2D kit

![2D leftovers in the Hierarchy and Inspector](06_2d_leftovers.png)

Digging through the Hierarchy, I found that this kit was clearly built on top of the 2D one. Under **GameController** there's still a **Global Light 2D**, a light that only affects 2D sprites, so it does nothing here. The player is split into **Player → Sprites → Ball → Sprite**. I selected that last object, and the Inspector shows it isn't a sprite at all. It has a **Sphere (Mesh Filter)** with **Mesh = Sphere** and a **Mesh Renderer** using **PlayerMaterial**. The 2D kit had a Sprite Renderer here. The names stayed the same and only the components were swapped for 3D. There's even a **Sprites** folder left in the Project window. It made me realize that a lot of the 2D kit's logic carried over unchanged: coyote time (**Coyote Time 0.5** on the Player Controller), the movement states, and the moving-platform nodes.

Not every leftover is harmless. I found a real bug: **`PlayerController.CheckIfCrouching()`** set the Box Collider size with a `Vector2`. In 3D the missing z value becomes **0**, so crouching turned the player into a paper-thin sheet (size `(1, 0.2, 0)`) that could clip through walls. In 2D that line was fine because there's no depth. I changed it to a `Vector3` that keeps the original depth.
