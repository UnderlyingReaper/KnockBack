# KICKBACK — Game Design Document (GDD)

**Working Title:** Kickback

**Genre:** Physics-Based Arena Brawler / Roguelite

**Platform:** PC (Windows)

**Target Release:** Phase 1 — CS-464 Course Vertical Slice (3 Weeks) | Phase 2 — Commercial Steam Release

**Players:** 1–4 Local (PvP & PvE), expanding to Online Multiplayer post-semester

## 1. High Concept & Elevator Pitch

**Kickback** is a minimalist, high-energy physics brawler where **there is no WASD or directional movement**. Players pilot hovering geometric tanks on floating, hazard-filled arenas, and **firing your cannon is the only way to move**. Every shot you take to attack an enemy or dodge danger launches you backward with heavy recoil—creating a constant risk-reward tug-of-war between offense, positioning, and accidentally blasting yourself off the edge.

Between rounds (PvP) or cleared sectors (PvE), players draft physics-bending **Upgrade Cards** that simultaneously alter their firepower *and* their movement mechanics.

## 2. Core Design Pillars

1. **Dual-Purpose Mechanical Elegance:** Movement and combat are fused into a single action. Upgrading your weapon directly changes how you navigate the arena.

2. **Instant Readability, High Skill Ceiling:** Anyone can grasp the 3-key controls in five seconds, yet mastering mid-air recoil recovery, ammo management, and momentum banking creates deep competitive play.

3. **Game Feel Over Asset Bloat:** Designed to look sharp and feel addictive even in a clean, geometric whitebox aesthetic—relying on punchy audio, hitstop, camera shake, and diegetic UI.

## 3. MDA Framework & Player Profile

* **Mechanics:** 360-degree turret rotation, recoil-impulse firing, optional hold-to-charge shots, a 3-pip regenerating ammo pool, arena hazards, ring-out boundaries, and between-round card drafting.

* **Dynamics:**

  * *Ammo-for-Recovery Tradeoff:* Deciding whether to spend your last ammo pip on a finishing shot or save it to launch back onto the platform mid-air.

  * *Center Control vs. Baiting:* Holding the center is safest, encouraging players to bait rivals near the edge so their own recoil sends them over.

  * *Environmental Banking:* Using bumpers and moving pillars to cancel unwanted momentum or ricochet back from near-ring-outs.

  * *Build Adaptation:* Adapting your movement style when cards like *Triple Shot* or *Heavy Chassis* drastically alter your recoil physics.

* **Aesthetics:**

  * **Competition:** Tense head-to-head mind games over positioning and momentum.

  * **Fellowship:** Laugh-out-loud couch-party chaos driven by accidental self-ring-outs and clutch mid-air saves.

* **Primary Bartle Player Type:** **Killer** (driven by direct PvP conflict, reading human mistakes, and physically dominating rivals in arena combat).

## 4. Core Controls & Tank Capabilities

Designed to run cleanly on **3 keys per player** (no mouse required) so two players can fairly share a single laptop keyboard, while seamlessly scaling to 4+ controllers.

### Tank Actions

1. **Rotate Turret (360°):** Fixed rotation speed ensures fairness across keyboard and controller players.

2. **Fire (Tap):** Consumes 1 ammo pip; fires a standard knockback blast and applies opposite-direction recoil impulse to the tank.

3. **Charge Shot (Hold — Optional Polish):** Holding Fire for up to `0.5s` charges a heavy blast with amplified knockback and recoil.

4. **3-Pip Regenerating Ammo:** Prevents mindless spamming. Each pip regenerates after a short cooldown (\~0.8s–1.0s).

### Control Mapping

| Input Device | Rotate Left / Right | Fire / Charge | 
| ----- | ----- | ----- | 
| **Keyboard (P1)** | `A` / `D` | `W` or `Space` | 
| **Keyboard (P2)** | `Left Arrow` / `Right Arrow` | `Up Arrow` or `Enter` | 
| **Gamepad (P1–P4)** | `Left Stick X` (or `LB / RB`) | `Right Trigger` or `South Button (A / Cross)` | 

## 5. Game Modes

### Mode A: PvP Arena (Local 2–4 Players)

* **Format:** Best-of-5 (or Best-of-7) rounds.

* **Core Loop:** Aim → Fire/Launch → Manage Momentum & Hazards → Ring-Out Opponent → Draft Card (Loser picks first for comeback balance) → Instant Next Arena.

* **Win Condition:** Last tank remaining on the platform wins the round.

### Mode B: PvE Infinite Sectors (Solo or Co-op)

* **Format:** Endless, escalating arena stages ("Sectors").

* **Core Loop:** Clear all enemy waves in the current Sector → Choose 1 of 3 Upgrade Cards → Advance to the next Sector with tougher enemies and denser hazards.

* **Enemy Archetypes (Post-Semester Expansion):**

  * *Chaser Cube:* Light, fast, tries to ram you off the edge.

  * *Sniper Turret:* Stationary, telegraphed laser beam with heavy knockback.

  * *Heavy Bruiser:* High mass, requires multiple hits or environmental hazards to ring out.

  * *Sector Bosses:* Every 5th Sector features a multi-phase hazard boss.

## 6. Arena Layouts (Initial 4 Maps)

1. **Classic:** Clean square/octagonal platform. Pure recoil and positioning fundamentals.

2. **Shrinking Floor:** Outer tiles flash and drop away every 10 seconds, forcing close-quarters duels.

3. **Bouncy Bumpers:** High-restitution neon pillars that launch tanks wildly on contact—used for trick shots and emergency saves.

4. **Moving Pillars:** Sliding geometric blocks that periodically shift across the arena, breaking line of sight and acting as moving backstops.

## 7. Roguelite Card Drafting System

At the end of each PvP round or PvE Sector, players pick 1 of 3 randomly drawn cards. Because recoil *is* movement, every card creates a meaningful physics tradeoff:

| Card Name | Combat Effect | Movement / Physics Tradeoff | 
| ----- | ----- | ----- | 
| **Extra Mag** | +1 Max Ammo Pip | More mid-air recovery charges available. | 
| **Shotgun Blast** | Fires 3 spread projectiles | Massive backward recoil—turns your tank into a rocket. | 
| **Heavy Chassis** | +40% Mass (harder to knock off) | Less recoil distance per shot; harder to recover from edges. | 
| **Featherweight** | \-30% Mass | Huge mobility and launch speed, but vulnerable to enemy hits. | 
| **Bouncy Shells** | Projectiles ricochet off walls/pillars | Enables trick angles, but risks self-hits. | 
| **Quick Loader** | +30% Ammo Regen Speed | Faster tempo and more aggressive edge-guarding. | 
| **Overcharge** | Larger blast radius & knockback | Slightly slower turret turn speed while charging. | 
| **Dash-Cancel** | Instant braking impulse on double-tap | High precision control, consumes 1 ammo pip. | 

## 8. UI, Audio & Game Feel ("Juice")

Because the game uses minimalist geometric visuals, **feedback and polish are the star of the show**:

* **Diegetic UI:** 3 glowing ammo pips orbit directly around each tank's base so players never have to look away from the action. A subtle charge arc fills around the cannon barrel when holding Fire.

* **HUD:** Minimalist top-bar round tracker (color-coded pips), Sector counter (PvE), and a clean 3-card overlay between rounds.

* **Hitstop:** `30ms–50ms` freeze-frame (`Time.timeScale`) on direct hits and ring-outs to make impacts feel heavy.

* **Camera Juice:** Directional impulse camera shake on firing and impacts; slight dynamic zoom/framing to keep all active tanks in view.

* **Audio Design:** Layered cannon thump (sub-bass punch + metallic click), pitch-shifted whoosh tied to tank velocity, crisp UI clicks for card drafting, and a dramatic low-pass filter drop on ring-out slow-mo.

## 9. Technical Architecture (Unity / C#)

* **Input System:** Unity New Input System using **1 Action Map (`Gameplay`)** and **Control Schemes (`KeyboardP1`, `KeyboardP2`, `Gamepad`)**. Tanks are spawned dynamically via `PlayerInput.Instantiate(prefab, playerIndex, controlScheme, pairWithDevice)` so 2 keyboard players and up to 4 controllers work seamlessly with zero hardcoded player scripts.

* **Physics:** `Rigidbody.AddForce(-transform.forward * recoilForce, ForceMode.Impulse)` with tuned linear drag and a clamped max velocity to prevent wall-tunneling.

* **Match State Machine:** Event-driven `MatchManager` handling: `Lobby/Join` → `Countdown` → `ActiveRound` → `RingOutSlowMo` → `CardDraft` → `NextArena`.

* **Card System:** ScriptableObject-based `UpgradeCard` assets that apply modular stat modifiers (`TankStats`) at runtime.

## 10. Production Roadmap

### Phase 1: CS-464 Course Vertical Slice (3 Weeks / \~45 Team Hours)

* **Week 1 — Core Feel & Input:** Recoil/knockback Rigidbody physics, 3-pip ammo system, `PlayerInput.Instantiate` spawner (2P shared keyboard + controller support), and basic ring-out detection.

* **Week 2 — Arenas, Loop & Light Cards:** Build the 4 arena layouts, Best-of-5 `MatchManager`, 6–8 core stat cards, and 1 basic PvE survival arena (for solo play/grading).

* **Week 3 — Polish & UI:** Diegetic ammo UI, menus/pause screen, hitstop, camera shake, particle trails, layered SFX, playtesting, and Windows build export.

### Phase 2: Post-Semester Steam Release

* **PvE Expansion:** Full Infinite Sectors mode with 5+ enemy types, Sector bosses, and 2P Co-op PvE.

* **Card Pool Expansion:** 30+ physics-bending cards with synergy tags.

* **Online Multiplayer:** Ship with **Steam Remote Play Together** immediately, followed by dedicated online netcode using **FishNet** or **Unity Netcode for GameObjects** over Steam P2P relays.

* **Meta & Progression:** Leaderboards for Infinite Sectors, unlockable geometric tank skins/trails, and Steam Achievements.
