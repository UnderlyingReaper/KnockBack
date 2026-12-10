# Kickback — Project Context

> Always read `Docs/GDD.md` for full game design details when planning features or systems.

## 1. Project & Scope
- **Game:** **Kickback** — physics-based arena brawler / roguelite (PC / Windows).
- **Immediate Goal:** **Phase 1 — CS-464 Course Vertical Slice (3 Weeks)** first; Phase 2 Steam release features are out of scope until Phase 1 is complete.
- **Phase 1 Deliverable:**
  - **2–4 Local PvP (Best-of-5):** `Lobby/Join` → `Countdown` → `ActiveRound` → `RingOutSlowMo` → `CardDraft` (loser picks first) → `NextArena`.
  - **4 ProBuilder Arenas:** *Classic*, *Shrinking Floor*, *Bouncy Bumpers*, *Moving Pillars*.
  - **6–8 Upgrade Cards (`ScriptableObject`):** Modify both combat and recoil/movement physics on runtime `TankStats`.
  - **1 Basic PvE Survival Arena:** For solo play/grading.
  - **Game Feel & Diegetic UI:** Orbiting 3-pip ammo UI around each tank's base, barrel charge arc, 30–50ms hitstop (`Time.timeScale`), directional camera shake, dynamic framing, particle trails, and layered SFX.

## 2. Core Gameplay Mechanic
- **No WASD / directional movement.** Players rotate a hovering geometric tank 360° (fixed turn rate for keyboard/gamepad parity) and **move solely via cannon recoil**.
- **Physics:** `Rigidbody.AddForce(-transform.forward * recoilForce, ForceMode.Impulse)` with tuned linear drag and clamped max velocity to prevent wall-tunneling.
- **Ammo & Firing:** 3-pip regenerating ammo pool (~0.8s–1.0s cooldown per pip) with tap-to-fire and optional hold-to-charge (`<= 0.5s`) for amplified knockback and recoil.

## 3. Tech Stack & Packages
- **Engine:** Unity 6 (`6000.3.24f1`), Universal Render Pipeline (`17.3.0`).
- **Cinemachine (`3.1.8`):** Use the **Cinemachine 3 (`Unity.Cinemachine`)** API — `CinemachineCamera`, `CinemachineTargetGroup` (keep active tanks framed), and `CinemachineImpulseSource` / `CinemachineImpulseListener` (firing & impact camera shake).
- **DOTween (`Assets/Plugins/Demigiant/DOTween`):** UI card-draft animations, barrel recoil / squash-and-stretch punch, orbiting ammo pip feedback, countdowns, and shrinking-floor warning flashes/drops.
- **Unity New Input System (`1.20.0`):** See Input Architecture below.
- **ProBuilder (`6.1.4`):** Geometric whitebox arenas, modular shrinking-floor tiles, neon bumper pillars, sliding backstops, and hovering tank geometry.

## 4. Input Architecture Decision
- Use a **single `Gameplay` Action Map** with two core actions:
  - `Rotate` (`1D Axis`)
  - `Fire` (`Button`)
- Define **3 Control Schemes** inside that same map:
  - `KeyboardP1`: `A` / `D` (Rotate), `W` or `Space` (Fire)
  - `KeyboardP2`: `Left Arrow` / `Right Arrow` (Rotate), `Up Arrow` or `Enter` (Fire)
  - `Gamepad`: `Left Stick X` or `LB / RB` (Rotate), `Right Trigger` or `South Button` (Fire)
- **Device + Scheme Filtering:** Each joined player must be bound to **both** their assigned physical `InputDevice` and their Control Scheme (`bindingMask`) so two players can share a single `Keyboard` alongside up to 4 `Gamepad`s without cross-talk. Prefer per-player input handles persisting across round respawns rather than destroying/re-pairing bindings each round.

## 5. Script Architecture & Future Unity NGO Readiness
- **Folder Map (`Assets/Scripts/`):**
  - `Core/Interfaces/`: Pure C# contracts (`ITankInputSource`, `IKnockbackable`, etc.) decoupling simulation from input/visuals.
  - `Core/Data/`: Plain C# runtime structs/classes (`TankInputData`, `TankStats`, etc.) kept free of `MonoBehaviour` coupling so `INetworkSerializable` can be added trivially in Phase 2.
  - `Input/`: New Input System asset/C# class and input wrappers emitting `TankInputData`.
  - `Tank/`: Authoritative tank simulation (`TankMotor`, `TankAmmo`, `TankController`, `RingOutDetector`) consuming `ITankInputSource` and `TankStats`.
  - `Combat/`: Projectiles, blast/knockback resolution, bouncy-shell ricochet logic, and hit detection.
  - `Cards/`: `UpgradeCard` `ScriptableObject` definitions, stat modifiers, and card-draft pool/application logic.
  - `Arena/`: Arena hazard controllers (*Shrinking Floor* tile drops, *Bouncy Bumpers*, *Moving Pillars*, spawn points, ring-out bounds).
  - `Match/`: `MatchManager` state machine (`Lobby/Join` → `Countdown` → `ActiveRound` → `RingOutSlowMo` → `CardDraft` → `NextArena`), round scoring, and PvE survival loop.
  - `AI/`: PvE enemy behavior/controllers feeding into the same `ITankInputSource` / simulation contracts.
  - `UI/`: Menus, lobby join UI, round HUD, countdowns, and 3-card draft overlay animations (DOTween).
  - `Visuals/`: Orbiting 3-pip ammo UI, barrel charge arc, barrel recoil squash-and-stretch (DOTween), Cinemachine 3 framing/impulse, hitstop, SFX, and VFX.
- **3 NGO-Compatibility Habits (Phase 1 → Phase 2):**
  1. **Keep `Input/` separate from `Tank/`:** `Tank/` reads `ITankInputSource` (`TankInputData`) rather than reading hardware devices directly.
  2. **Keep gameplay logic separate from `Visuals/` and `UI/`:** Simulation scripts (`Tank/`, `Combat/`, `Arena/`, `Match/`) emit plain C# `event Action`s that `Visuals/` and `UI/` subscribe to (no direct DOTween, Cinemachine, or Audio calls inside simulation).
  3. **Keep runtime payloads/stats plain C# in `Core/Data/`:** Avoid `MonoBehaviour` references inside data structs/classes so adding `INetworkSerializable` later is trivial.
- **Assembly Definitions (`.asmdef`):** Intentionally deferred until DOTween's `.asmdef` is generated via the DOTween Utility Panel (`Assets/Plugins/Demigiant/DOTween` currently has no `.asmdef`).
- **Fail-Fast Coding Style:** Do not add silent null-return guards or `Debug.LogWarning` fallbacks for required components, serialized references, or invariants—let missing wiring fail loudly with red exceptions/`Debug.LogError` so bugs surface immediately. Only keep `if` checks for genuine control flow, Unity lifecycle/Edit Mode boundaries, or truly optional values.
