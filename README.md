# Grabbing Walnut Game (Grab the Walnut Before the Crow Does)

**Course:** CSE 4213 Game Programming — Final Project  
**Track:** 3D Track  
**Engine:** Unity 6.3 LTS (URP)  
**Developer:** Mehmet Ensar Dolgun  

---

## 🎮 Game Overview & Controls
A 3D arcade-action game set on a rooftop terrace where the player controls a character trying to grab falling walnuts before they crack on the floor, get eaten by the crow, or get stolen by a squirrel.

* **Move:** `W`, `A`, `S`, `D` or `Arrow Keys`
* **Jump:** `Left Shift`
* **Grab Walnut:** `Left Ctrl` or `Right Ctrl` (hold while approaching an intact walnut)
* **Pause Menu & Audio Volume Control:** `Esc`

---

## 🏆 Features Mapped to 3D Rubric Criteria (100 Points)

### 1. NPC & Enemy AI (25 pts)
* **Dual Distinct AI Agents:**
  * **Squirrel AI (`SincapAI.cs`):** Ground-based NPC utilizing Unity's `NavMeshAgent` on a baked `NavMeshSurface`. Implements a **4-state Finite State Machine** (`Devriye` / Patrol, `Inceleme` / Investigate, `CevizeKos` / Chase Walnut, `Kac` / Flee from Player) combined with a **Vision Cone** (`Vector3.Angle`) and **Line-of-Sight `Raycast`** checks.
  * **Crow AI (`KargaZekasi.cs`):** Aerial NPC implementing a **4-state Finite State Machine** (`Devriye` / Patrol, `Inceleme` / Investigate Cracked Walnut, `CevizeDal` / Dive & Eat, `Kac` / Flee). Dynamically varies flight altitude (`4.5f` to `7.5f`), drops walnuts periodically, and uses `Raycast` detection to dive down and consume cracked walnuts.
* **Inspector-Configurable Parameters:** Movement speeds, vision distances, cone angles, flee thresholds, and drop intervals are all exposed as public fields in the Inspector.

### 2. Player Control & Camera (15 pts)
* **New Input System:** Responsive player movement, jumping with ground checks, and walnut-grabbing actions built exclusively with `UnityEngine.InputSystem`.
* **Cinemachine Camera with Collision Handling:** Uses `CinemachineCamera` (`Follow` + `Hard Look At`) equipped with the **`Cinemachine Deoccluder`** extension to prevent the camera from clipping through terrace railings (`Trabzanlar`) or walls.
* **Directional Rotation (`CocukKontrol.cs`):** Smoothly rotates the player character (`Quaternion.Slerp`) toward the active movement direction (left, right, forward, backward) using Unity's New Input System.


### 3. Core Loop & Game State (10 pts)
* **Centralized Game State Management (`GameManager.cs`):** Tracks thrown walnuts (`20` total limit), grabbed walnuts, and player lives (`5` starting lives).
* **Win / Draw / Lose Conditions:**
  * **Win:** Collect more than `10` walnuts before 20 are thrown.
  * **Draw:** Collect exactly `10` walnuts.
  * **Lose:** Lose all `5` lives, fall off the terrace (`DusmeZemini`), or collect fewer than `10` walnuts.
* **Pause Menu (`PauseKontrol.cs`):** Pressing `Esc` freezes gameplay (`Time.timeScale = 0`), allowing the player to resume, adjust audio volume, or restart the scene.

### 4. Level & Environment Design (10 pts)
* **Rooftop Terrace Arena:** Enclosed playable terrace surrounded by physical railings (`Trabzanlar`), fall-detection trigger zones (`DusmeZemini`), and a baked `NavMeshSurface` guiding ground AI navigation.

### 5. 3D Physics & Interaction (8 pts)
* **Physics-Driven Mechanics:** Uses `Rigidbody`, `SphereCollider`, `CapsuleCollider`, triggers, and custom `PhysicsMaterial` (`ZiplamaFizigi` with `Maximum` bounce combine) so walnuts bounce and roll realistically across the terrace.
* **Two Distinct Interactive Object Types:**
  1. **Walnuts (`CevizDavranisi.cs`):** Impact velocity detection (`relativeVelocity.magnitude > 9.8f`) splits intact walnuts into two cracked halves upon hard impact, whereas soft landings keep them intact and collectible.
  2. **Energy Potion (`EnerjiIksiri.cs`):** Trigger-based collectible pickup that grants a temporary `+70%` movement speed boost for `5` seconds before respawning after `10` seconds.

### 6. UI & HUD (7 pts)
* **Real-Time HUD:** Displays Grabbed Walnuts (`X / 20`), Thrown Walnuts (`X / 20`), and Remaining Lives using TextMeshPro.
* **Menus & Screens:** Includes a 3-second custom splash screen, a Game Over panel with match outcome text, and an interactive `Esc` Pause Menu.

### 7. Animation & VFX (8 pts)
* **Particle System VFX (`CevizEfekti`):** Instantiates burst particle effects dynamically colored to match the interaction—golden yellow sparks when the player successfully grabs a walnut, and brown shell fragments when a walnut cracks on the terrace.
* **Character Animation & Procedural Motion:** Integrates `Animator` state transitions (`Idle` / `Run`) alongside smooth procedural running sway motion during movement.

### 8. Audio (5 pts)
* **Original Music & Voice-Over:** Features original background music composed by the developer using **FreePiano**, alongside a custom voice-over intro slogan synchronized with the splash screen.
* **Volume Control:** Real-time master volume slider (`AudioListener.volume`) integrated directly into the `Esc` Pause Menu.

### 9. Code Architecture (7 pts)
* **Data-Driven Design (`OyunAyarlari.cs`):** Core game rules, win thresholds, and speed boost durations are stored inside a `ScriptableObject` (`YeniOyunAyarlari`) rather than hardcoded.
* **Event-Driven Communication:** Uses C# `System.Action` events (`OnHizIkisiriAlindi`) and modular single-purpose scripts with clean version control history.

### 10. Build, Stability & Performance (5 pts)
* **Standalone Build:** Compiled as a clean, error-free Windows executable (`.exe`).

---

## 🎨 Credits & Third-Party Assets
* **Original Background Music:** Composed by **Mehmet Ensar Dolgun** using **FreePiano**.
* **Original Voice-Over & Splash Screen Art:** Created by **Mehmet Ensar Dolgun**.
* **3D Crow Model:** *Bird* package by Zacxophone (Unity Asset Store).
* **3D Squirrel Model:** *Furry Squirrel* package (Unity Asset Store).
* **3D Player Character Model:** *Kids character Free* by Sigmoid Button Assets (Unity Asset Store).
