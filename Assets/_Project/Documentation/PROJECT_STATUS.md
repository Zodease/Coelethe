# COELETHE — Project Status

> **Last Audited:** 2026-12-22  
> **Engine:** Unity `6000.6.6f1` (URP 2D `17.6.0`)  
> **Repository:** `https://github.com/Zodease/Coelethe.git`

---

## 1. Current Project State

Coelethe is in an **early playable prototype & visual transition stage**:
- The project recently moved away from the third-party `Bandits - Pixel Art` placeholder pack (deleted in commit `30bfc4d`) toward original pixel art, starting with **Umaria** (Idle + in-progress Walking animations), a custom **Slime** enemy sprite sheet, **Fantasy Decore** vegetation/props, stone platform tiles, and custom HUD health bar art.
- Core platforming movement, player health/i-frames, enemy contact damage, enemy health bars, camera follow, and Game Over UI are implemented in `Assets/_Project/Scenes/Prototype.unity`.
- Combat and animation integration are currently mid-transition and partially broken due to the switch from the Bandit Animator Controller to `Umaria_Idle.controller`.

---

## 2. Git Status & History

- **Active Branch:** `main` (synchronized with `origin/main` at commit `30bfc4d`).
- **`.plastic/` Status:** Properly removed from Git tracking and ignored via `/.plastic/` in `.gitignore`.
- **Recent Commits:**
  - `30bfc4d` (`2026-10-18`): `Update Umaria idle animation and game assets` *(HEAD, origin/main)*
  - `1eef5ea` (`2026-10-11`): `Add Bandit animations and fix attack timing`
  - `06131df` (`2026-10-09`): `Add initial playable character prototype`
  - `703c479` (`2026-10-09`): `Initial Coelethe project setup`

### Uncommitted Local Changes (Preserved Untouched)
- **Modified (not staged):**
  - `Assets/_Project/Animations/Umaria_Idle.controller` — added `IsMoving` bool parameter and transition to `Umaria_Walking_Animation`.
  - `Assets/_Project/Animations/Umaria_Idle/Umaria Base Idle_2_0.controller` — graph node position adjustment.
  - `Assets/_Project/Scripts/Player Movement.cs` — switched walk animation trigger from `AnimState` int to `IsMoving` bool.
- **Untracked:**
  - `Assets/_Project/Animations/Umaria_Walking/` (`umaria_walking.png`, `Umaria_Walking_Animation.anim`, and `.meta` files)
  - `Assets/_Project/Animations/Umaria_Walking.anim` (+ `.meta`)
  - `Assets/_Project/Animations/umaria_walkin.png` (+ `.meta`)
  - `Assets/_Project/Documentation/` (newly created audit documentation)

---

## 3. Verified Working Features (Code & Scene Inspection)

- Horizontal player movement with acceleration/deceleration and sprite flipping (`PlayerMovement`).
- Platformer jump mechanics with coyote time, jump buffering, variable jump height, and fall gravity multiplier (`PlayerMovement`).
- Umaria Idle <-> Walking animation transitions via `IsMoving` (`Umaria_Idle.controller` + `PlayerMovement`).
- Smooth camera tracking (`CameraFollow`).
- Player health damage, red hit flash, invulnerability blink frames, smooth HUD health bar fill, and Game Over trigger (`PlayerHealth`, `GameManager`).
- Single scene-placed Slime enemy chasing the player horizontally and dealing interval contact damage (`EnemyAI`, `EnemyContactDamage`).

*Note: Verification was performed via static inspection of C# source, Unity YAML scenes, prefabs, controllers, and metadata; live Unity Editor Play Mode testing was not executed during this audit.*

---

## 4. Known Issues & Blockers (Post-Milestone 0)

### Resolved in Milestone 0 (2026-12-22)
- **[FIXED] `PlayerAttack` soft-lock:** Added Animator state/parameter verification, `stateEntryTimeout` guard, and timed fallback melee hitbox window until Umaria's 6-frame attack animation is wired up.
- **[FIXED] `Prototype.unity` Restart failure:** Registered `Assets/_Project/Scenes/Prototype.unity` at index 0 in `ProjectSettings/EditorBuildSettings.asset`.
- **[FIXED] Missing Animator parameter warnings:** `PlayerMovement` and `PlayerHealth` now cache and verify parameter existence before calling `SetBool`/`SetFloat`/`SetTrigger`/`ResetTrigger`.
- **[FIXED] Tile-seam ground check bug:** Replaced `OnCollisionExit2D` in `PlayerMovement` with `Physics2D.OverlapBox` foot detection against `Default | Ground` layers (added `Ground` as Layer 7 in `TagManager.asset`), ignoring self/child colliders and enemies.
- **[FIXED] Inverted hitbox facing & Bandit offset:** Fixed `PlayerAttack` facing check (`spriteRenderer.flipX` = left) and replaced hardcoded `-0.7f` in `SwordHitBox.cs` with symmetrical effective-center mirroring.
- **[FIXED] `Enemy_Basic.prefab` / Spawner desync:** Synced collider & scale to `Enemy_Basic.prefab`, fixed `EnemyHealt` class identifier typo, and added runtime `FindAnyObjectByType<PlayerMovement>()` fallback to `EnemyAI.cs`.
- **[FIXED] `EnemyHealth.HitFlash()` visibility:** Added `untintedHitFlashColor` fallback when `originalColor` is white.
- **[FIXED] `Umaria_Walking_Animation.anim`:** Restored missing frame `umaria_walking_1` and set animation rate to `12 FPS` (`0.6666667s` loop) per Umaria specification.
- **[FIXED] Script filenames & encoding:** Converted all 6 Windows-1254 C# scripts to UTF-8 and cleanly renamed `Player Movement.cs` → `PlayerMovement.cs` and `SwordHitBox.cs` → `SwordHitbox.cs` with `.meta` GUIDs preserved intact.
- **[ADDED] UI, Game Feel & Combat Juice Upgrade:**
  - Added pause-safe `HitStop.cs` (impact freeze frames) and `CoeletheHUD.cs` (atmospheric top-left status strip `UMARIA | HP | RUN/WALK`, live `[E / RMB] NATURE ORB` cooldown strip, fading `COMBO x2 / FINISHER` indicator, toggleable bottom-left Controls Hint bar via `H`, and full `Esc` Pause Menu with Resume / Restart / Toggle Controls).
  - Activated `dealtdmg_hp` in `PlayerHealth.cs` as a Souls/Hollow-Knight-style delayed damage trail bar + added player knockback, screen shake, hitstop, `Heal()`, and C# health events (`OnHealthChanged`, `OnPlayerDied`).
  - Upgraded `PlayerMovement.cs` with Run-by-default + `Shift` hold or `C`/`CapsLock` Walk toggle, jump apex hang gravity, max fall speed clamp, frictionless `PhysicsMaterial2D`, `Rigidbody2D.Interpolate` + `Continuous` collision detection, upgraded `CapsuleCollider2D` (`0.48×1.42`), and jump/land/sprint dust VFX.
  - Upgraded `PlayerAttack.cs` & `SwordHitbox.cs` with timed 3-hit ground combo (`Attack1/2/3`), input buffering, separate-layer slash VFX overlays, procedural pixel-art leaf/spark bursts (`NatureVfxFactory.cs`), finisher shockwave ring, and fixed ground-level Slime hitbox alignment.
  - Added Umaria's first Nature-Magic ranged skill (`UmariaSkillController.cs` + `UmariaNatureProjectile.cs` + `Assets/_Project/Art/VFX/Umaria_NatureOrb.png`): fires a glowing emerald Nature Orb in Umaria's facing direction with a world-space comet trail, explosion burst, damage, and crowd-control slow (`EnemyAI.ApplySlow`).
  - Upgraded Umaria's animation set with a silky 12-frame Run (`Umaria_Run.png` @ 16 FPS), split `Jump_Rise` (4f) & `Jump_Fall` (4f) driven by `AirSpeed`, and full Walking (`Umaria_Walking_Animation.anim` @ 12 FPS) + 3-Hit Combo transitions wired via `Assets/_Project/Editor/UmariaAnimatorWiring.cs`.
  - Upgraded `CameraFollow.cs` with frame-rate-independent smoothing, subtle directional look-ahead, and unscaled-time Screen Shake.
  - Upgraded `EnemyAI.cs`, `EnemyHealth.cs`, and `EnemyContactDamage.cs` with knockback hitstun, impact squash punch, organic slime bounce, nature-slow tint/slowdown, low-friction physics, anti-head-wedging separation, and `Assets/_Project/Animations/Enemies/Slime_Idle.anim` (9f @ 10 FPS).

- **[ADDED] Approved Pixel-Art Direction Production Pack (`PPU = 32`):**
  - Created master 36-color palette files in `Assets/_Project/Art/Palettes/` (`Coelethe_Master36.gpl` for Krita/Aseprite + `Coelethe_Master36_Palette.png`).
  - Created finalized **High-Density (`160×224` locomotion / `256×224` combat @ `PPU = 80`)** Umaria pixel-art sprite strips under `Assets/_Project/Art/Characters/Umaria_HD/` (`Umaria_Approved_FullRes_Cutout.png`, `Umaria_HD_Idle.png` 6f, `Umaria_HD_Walk.png` 8f, `Umaria_HD_Run.png` 8f, `Umaria_HD_JumpRise.png` 3f, `Umaria_HD_JumpFall.png` 3f, `Umaria_HD_Cast.png` 5f, `Umaria_HD_Attack1/2/3.png` 6f + separate `_VFX.png` strips) extracted and foot-aligned directly from the creator-approved definitive HD Umaria concept while preserving all prior `Assets/_Project/Animations/` files untouched.
  - Unified character and environment pixel density at **`PPU = 80`** (`640×640` `80×80`-tile `LivingForest_GroundTiles.png`, `240×240` 3-frame waterfall, and `1280×720` smooth twilight parallax layers) with human-scale multi-tile `2×3` sanctuary doors, `2×2` mullioned windows, waist-high woven-root railings, and spacious `3.0u` platform headroom.
  - Implemented **Unity `Grid` + `Tilemap` + `TilemapCollider2D` + `CompositeCollider2D` + `RuleTile` (`LivingForest_EarthRuleTile.asset`) + Tile Palette (`LivingForest_Palette.prefab`)** workflow and **`S/Down + Space` One-Way Platform Drop-Through** (`PlayerMovement.cs`).
  - Upgraded `EnemyAI.cs` into a **Ledge- & Wall-Aware Patrol → Chase → Knockback FSM** with forward wall raycasts, downward cliff-edge raycasts, and turnaround debounce.
  - Added **`CheckpointShrine.cs`** (`1×2` tall Emerald Crystal Checkpoints with HUD toast & 1 HP first-attune heal), **`ChasmDeathZone.cs`** (pitfall chasm respawn to active shrine), and **`CameraZoneTrigger.cs` / `CameraFollow.cs`** smooth vista zoom & offset framing zones.
- **[ADDED] Concept-Art Environment, Animation & Platforming Polish (`PPU = 80`, V3):**
  - **Pause Menu & EventSystem Fix (`GameManager.cs`, `CoeletheHUD.cs`, `LivingForestAssetBuilder.cs`):** Added `EventSystem` + `InputSystemUIInputModule` (both serialized in `LivingForest_Sample.unity` and auto-ensured at runtime by `CoeletheHUD`), added `P`, `Tab`, and Gamepad `Start`/`Select` pause bindings alongside `Esc`, added a clickable top-right **`II PAUSE [P]`** HUD button (avoiding Unity Editor Game View cursor-unlock interception on first `Esc`), auto-focused `ResumeButton` when paused, and enabled `R` quick-restart while paused.
  - **Reachable One-Way Platforms & Jump Feel (`PlayerMovement.cs`, `LivingForestAssetBuilder.cs`):** Tuned `jumpForce` to `15.6` (`~4.05u` discrete jump height), prevented `jumpCutMultiplier` on the takeoff `FixedUpdate` tick, guarded `CheckGrounded()` against `PlatformEffector2D` one-way colliders while ascending (`vy > 0.35`), lowered Tier-1 timber platforms to **`y = 2.2u`** and Tier-2 canopy walkways to **`y = 4.2u`**, and thinned `OneWayCollider` to a `0.12u` top-plank surface so landing, standing, and `S/Down + Space` drop-through are 100% reliable.
  - **Concept-Art Character Combat, Cast & Locomotion Polish (`Assets/_Project/Art/Characters/Umaria_HD/`):** Upgraded `Umaria_HD_Attack1/2/3.png` to wide-stance athletic combat lunges, rising diagonal uppercuts, and two-handed high-overhead blossom finisher slams with forward combat step momentum (`PlayerMovement.ApplyAttackStep`), upgraded `Umaria_HD_Attack1/2/3_VFX.png` to foreshortened calligraphic chartreuse-emerald wind-and-leaf ribbons + tumbling pixel leaves + 4/5-petal botanical blossom bursts, upgraded `Umaria_HD_Cast.png` to an open-palm Nature Magic vortex cast, and unified all 8 frames of `Umaria_HD_Run.png` to true wind-swept sprint poses.
  - **Concept-Art Living Forest Tileset & Seamless Vista Parallax (`Assets/_Project/Art/Tilesets/LivingForest/`, `Assets/_Project/Art/Environment/LivingForest/Parallax/`):** Replaced procedural geometric circles with authentic `PPU = 80` pixel-art mossy rock-and-root `3×3` cliffs, carved spandrel stone-arch bridges, timber walkways, human-scale EPX-scaled `2×3` arched oak doors & `2×2` warm diamond-mullioned windows, glowing faceted Emerald Crystal Shrines, wrought-iron hanging lanterns, paired `2×2` quadrant pixel-clustered tree canopies, 3-frame frothy waterfalls, and a seamless Bayer-wrapped twilight Living-Tree Civilization panorama backdrop.
  - Added runtime scripts `ParallaxLayer.cs` & `LivingForestAtmosphere.cs` (ambient pixel spores + animated waterfall cycler), added Animator `Cast` trigger support in `UmariaSkillController.cs`, and created `Assets/_Project/Editor/LivingForestAssetBuilder.cs` to auto-slice at `PPU = 80`, build `Umaria_HD.controller`, and assemble `Assets/_Project/Scenes/LivingForest_Sample.unity` (keeping `Prototype.unity` 100% preserved).

### Remaining Open Issues

| Severity | Issue | Location |
| :---: | :--- | :--- |
| **MEDIUM** | Broken sprite GUIDs in `Player_Idle.anim` (6), `Player_Run.anim` (8), and `Assets/_Recovery/0.unity` (2) — preserved intact per creator request while recreating character designs. | `Animations/`, `_Recovery/0.unity` |
| **MEDIUM** | Mixed PPU (`32` on tiles vs `100` on characters/props/UI) compensated via non-uniform Transform scales (`2.1218×2.1966`, `3.3757×3.5392`) — target standard **`PPU = 32`** scheduled for Milestone 1. | `Prototype.unity`, Prefabs, `.meta` |
| **MEDIUM** | Missing Umaria animations (Run [default], Jump, 6-frame Attack + separate nature-energy VFX layer, Healing/CC casts, Hurt, Death) and Slime animations. | `Animations/` |
| **MEDIUM** | `Prototype.unity` lacks a `Global Light 2D` while sprites use `Sprite-Lit-Default`. | `Prototype.unity` |
| **LOW** | Empty `Assets/_gitignore/` folder; unused `InputSystem_Actions.inputactions`; `Player` not yet saved as a Prefab. | `Assets/`, `Prototype.unity` |
