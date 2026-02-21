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

## Deploy to your phone

### Android

1. **Switch platform**  
   **File → Build Settings** → select **Android** → **Switch Platform** (wait for Unity to finish).

2. **Player settings**  
   **Edit → Project Settings → Player** → **Android** tab:  
   - Set **Bundle Identifier** (e.g. `com.yourcompany.viberolling`).  
   - Set **Minimum API Level** (e.g. **Android 7.0 (API 24)** or higher).

3. **Enable USB debugging on your phone**  
   **Settings → About phone** → tap **Build number** 7 times → **Settings → Developer options** → turn on **USB debugging**. Connect the phone with a USB cable.

4. **Build and run**  
   In **Build Settings**:  
   - Check **Build And Run** (installs on the connected device after build).  
   - Or leave it unchecked to only build an **APK** (saved to the path you choose); you can copy the APK to the phone and install it manually.

5. **Click Build And Run** (or **Build**, then install the APK on the device). Unity will build, install, and launch the app. Tilt the phone to move the ball.

---

### iOS (requires Mac and Xcode)

1. **Install Xcode** from the Mac App Store and open it once to accept the license.

2. **Switch platform**  
   **File → Build Settings** → select **iOS** → **Switch Platform**.

3. **Player settings**  
   **Edit → Project Settings → Player** → **iOS** tab:  
   - Set **Bundle Identifier** (e.g. `com.yourcompany.viberolling`).  
   - Set **Minimum iOS Version** (e.g. 12.0 or higher).  
   - For a **physical device**: **Signing** → set **Team** to your Apple Developer account (free or paid).

4. **Build**  
   In **Build Settings** click **Build** (or **Build And Run** if the device is connected). Choose a folder; Unity will create an Xcode project.

5. **Run on device**  
   Open the generated **.xcworkspace** in Xcode. Select your **iPhone** as the run target, then **Run** (▶). The first time you may need to trust the developer in **Settings → General → VPN & Device Management** on the iPhone.

#### Run on iOS Simulator (no physical iPhone)

1. **Install a simulator** (if needed)  
   In Xcode: **Xcode → Settings** (or **Preferences**) → **Platforms** (or **Components**) → under **iOS**, click **+** to add a simulator runtime (e.g. **iOS 17.x**). Wait for the download to finish.

2. **Open your Unity-built project in Xcode**  
   Open the **.xcworkspace** file Unity generated (not the `.xcodeproj`).

3. **Pick a simulator**  
   In the Xcode toolbar, click the **device dropdown** next to the Run (▶) button (it may say "Any iOS Device" or a device name). In the list, under **iOS Simulators**, choose e.g. **iPhone 15** or **iPhone 16**.

4. **Run**  
   Press **Run** (▶) or **⌘R**. The simulator will start (if it wasn’t already) and install/launch your app.

**Note:** The accelerometer/tilt won’t work like on a real device; you can test layout and basic flow in the simulator. For tilt controls, use a real device or add a keyboard fallback in the simulator (your game already uses WASD in the editor).

---

### Quick checklist before building

- [ ] Scene is in **Build Settings** (e.g. add **SampleScene** via **Add Open Scenes**).  
- [ ] **Bundle Identifier** is set for the platform you’re building.  
- [ ] For Android: phone has **USB debugging** on and is connected.  
- [ ] For iOS: **Team** is set under **Signing** and the device is trusted.

---

## Two scenes: Main Menu + Game

You use **two scene files** in **Assets/Scenes**:

| Scene file        | Purpose           |
|-------------------|-------------------|
| **MainMenu.unity** | Main menu (Start opens the game). |
| **SampleScene.unity** | Rolling ball game. |

**Where to see them in Unity:** In the **Project** window, open **Assets → Scenes**. You should see `MainMenu` and `SampleScene` (and optionally `LevelSelect` if it was created earlier; you can ignore or remove it).

1. **Create/refresh the main menu**  
   **Tools → VibeRolling → Setup Main Menu Scenes** creates or overwrites **MainMenu.unity** with a Start button (opens default game scene) and Choose Level (no-op for now).

2. **Build order**  
   **File → Build Settings**: add **MainMenu** (index 0) and **SampleScene** (index 1) so the game starts at the main menu.

---

## File Overview

| File | Purpose |
|------|--------|
| `Scripts/PlayerController.cs` | Tilt (mobile) + WASD (editor), Rigidbody force, speed clamp. |
| `Scripts/FollowCamera.cs` | Smooth follow and look-at for the ball. |
| `Scripts/ObstacleSpawner.cs` | Spawns random cubes on the plane at Start. |
| `Scripts/MobileSettings.cs` | Sets target frame rate (60) and optional landscape lock. |
| `Scripts/LevelManager.cs` | Saves/loads last level (PlayerPrefs); loads level by index. |
| `Scripts/MainMenuController.cs` | Start = resume last level; Choose Level = open level select. |
| `Scripts/LevelSelectController.cs` | Level buttons and Back; creates level buttons from LevelManager. |
| `Editor/SceneSetup.cs` | Menu: **Tools → VibeRolling → Setup Rolling Ball Scene**. |
| `Editor/MenuSceneSetup.cs` | Menu: **Tools → VibeRolling → Setup Main Menu Scenes**. |

After setup, all scripts are attached by the menu; you only need to run the menu once per scene (or per new scene if you duplicate the scene).
