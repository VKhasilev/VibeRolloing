# VibeRolling – Rolling Ball Setup Guide

## Quick Start

1. **Run the scene setup**  
   In Unity menu: **Tools → VibeRolling → Setup Rolling Ball Scene**.  
   This creates:
   - **Ground** (Plane, scaled 20×20)
   - **Player** (Sphere with Rigidbody, PhysicMaterial, PlayerController)
   - **Main Camera** with FollowCamera (target = Player)
   - **Walls** (4 static walls around the play area)
   - **ObstacleSpawner** (spawns cubes at Start)
   - **GameBootstrap** (MobileSettings for 60 FPS)

2. **Press Play**  
   - In Editor: use **WASD** (or Arrow keys) to roll the ball.  
   - On device: **tilt** the phone to move (accelerometer).

---

## Attaching Scripts Manually (if needed)

| Object            | Script(s) to attach        | Notes |
|-------------------|----------------------------|--------|
| **Player** (Sphere) | `PlayerController`         | Requires **Rigidbody**. Add a **Physic Material** on the Sphere Collider (e.g. `Assets/Physics/BallPhysicMaterial`) for friction/bounce. |
| **Main Camera**   | `FollowCamera`             | Assign **Target** = Player transform. |
| **Empty GameObject** | `ObstacleSpawner`       | Assign **Area Center** = Ground transform; set **Area Size** and **Obstacle Count** as desired. |
| **Any GameObject** (e.g. GameBootstrap) | `MobileSettings` | Optional; sets `Application.targetFrameRate = 60` and can lock landscape. |

---

## Physics (Ball)

- **Rigidbody**: Interpolation = Interpolate, Collision Detection = Continuous recommended.  
- **Physic Material**: Created by the setup at `Assets/Physics/BallPhysicMaterial.asset` (friction ~0.4, bounciness ~0.2). Adjust in the Inspector for feel.

---

## Build Settings (iOS & Android)

### Orientation (Landscape)

- **Edit → Project Settings → Player**  
- Under **Resolution and Presentation**:  
  - **Default Orientation**: set to **Landscape Left** (or **Landscape Right**) to lock, or **Auto Rotation** and allow only the two landscape orientations.  
- Uncheck **Portrait** and **Portrait Upside Down** if you want landscape only.

### Bundle Identifier

- **Edit → Project Settings → Player**  
- Expand **Other Settings**.  
- Set **Bundle Identifier** (e.g. `com.yourcompany.viberolling`) for both iOS and Android.  
- For Android, set **Minimum API Level** (e.g. 24+).  
- For iOS, set **Minimum iOS Version** and **Target SDK** as required.

### Target Frame Rate

- Handled by **MobileSettings** at runtime (60 FPS).  
- You can also set **Edit → Project Settings → Quality** → **VSync Count** (e.g. Every V Blank) and/or a fixed **Target Frame Rate** in Player if you prefer.

### One-click build config (Editor)

Use **Tools → VibeRolling → Configure Build (Landscape + Bundle ID)** to lock orientation to Landscape and set the Bundle Identifier for iOS and Android. Edit the `bundleId` constant in `Assets/Editor/SceneSetup.cs` (e.g. `com.yourcompany.viberolling`) before running, or change it later in **Edit → Project Settings → Player**.

---

## File Overview

| File | Purpose |
|------|--------|
| `Scripts/PlayerController.cs` | Tilt (mobile) + WASD (editor), Rigidbody force, speed clamp. |
| `Scripts/FollowCamera.cs` | Smooth follow and look-at for the ball. |
| `Scripts/ObstacleSpawner.cs` | Spawns random cubes on the plane at Start. |
| `Scripts/MobileSettings.cs` | Sets target frame rate (60) and optional landscape lock. |
| `Editor/SceneSetup.cs` | Menu: **Tools → VibeRolling → Setup Rolling Ball Scene**. |

After setup, all scripts are attached by the menu; you only need to run the menu once per scene (or per new scene if you duplicate the scene).
