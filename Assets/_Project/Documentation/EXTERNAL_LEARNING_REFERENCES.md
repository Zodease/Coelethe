# COELETHE — External Game Development Learning References

> **Evaluated Date:** 2026-12-22  
> **Coelethe Target Engine:** Unity `6000.6.6f1` (URP 2D `17.6.0`, C#, Input System `1.20.0`)  
> **Status:** Architectural Audit & Reference Evaluation Complete *(No external code or assets imported; awaiting creator approval before implementing architectural upgrades)*

---

## 1. Executive Summary & License Compliance Matrix

All five external GitHub repositories were inspected directly via their repository trees, `README.md` syllabi, `ProjectSettings/ProjectVersion.txt` metadata, and C# source scripts.

> [!CAUTION]
> **Strict License & IP Policy for Coelethe:**
> Three of the five repositories (**`longndt/unity-2d-course`**, **`matskse/platformer-course`**, and **`mbacallado/unity-2d-fundamentals`**) contain **no open-source `LICENSE` file**, which under copyright law defaults to **All Rights Reserved**. Even for the two **`MIT`** repositories, third-party tutorial sprites/audio must **never** be imported into Coelethe. All five repositories are used strictly as **conceptual and architectural study references**, with every useful pattern written fresh in clean, Unity 6-native C# tailored to Coelethe.

| # | Repository | License Status | Verified Unity Version | Primary Strength for Coelethe | Safe Usage Scope |
| :-: | :--- | :--- | :--- | :--- | :--- |
| **1** | `longndt/unity-2d-course` | **None** *(All Rights Reserved)* | Docs: `6000.2.10f1`<br>Code: Pre-Unity 6 APIs | Object pooling concepts, moving/one-way platforms, 2D lifecycle diagrams | **Concepts only** *(do not copy scripts)* |
| **2** | `matskse/platformer-course` | **None** *(All Rights Reserved)* | `2021.3.11f1` | Raycast wall/ledge turnaround debounce for enemy patrol, `CallbackContext` input | **Concepts only** *(incomplete workshop stubs)* |
| **3** | `TUTOUNITYFR/creer-un-jeu-en-2d-facilement-unity` | **MIT License** | `2019.3.15f1` | Queue-based **Dialogue System**, **Checkpoints**, **DeathZones**, **AudioMixer** SFX | **Architecture adaptation** *(modernize to TMP & URP; avoid singletons)* |
| **4** | `mbacallado/unity-2d-fundamentals` | **None** *(Code: ARR; Art: Kenney CC0)* | `6000.0.57f1` | **Camera triggers**, **crumbling platforms**, **doors/keys**, **cautionary physics anti-patterns** | **Concepts & hazard ideas only** *(do not copy scripts or Kenney art)* |
| **5** | `VladimirVaize/Unity-Developer-Roadmap` | **MIT License** | Unity 6 (`2026` active; uses `linearVelocity`) | **`ScriptableObject` configs**, **Finite State Machines**, **Composite Tilemaps**, **Action Maps**, **AudioMixer** | **Primary architectural reference** |

---

## 2. Repository-by-Repository Technical Audit

---

### 2.1 `longndt/unity-2d-course`
- **URL:** `https://github.com/longndt/unity-2d-course`
- **License:** **No License Detected** *(All Rights Reserved — study concepts only; zero verbatim code reuse).*
- **Course Structure & Main Topics:**
  - `lesson0-game-development-fundamentals/` through `lesson5-ui-complete-game/` (theory, labs, and example scripts covering 2D sprites, Animator control, 2D colliders/triggers, jump feel, Input System comparison, and uGUI menus).
  - `diagrams/`: Flowcharts for `animation_flow.md`, `physics_update_order.md`, `input_flow.md`, `game_loop.md`, `ui_navigation_flow.md`, and `build_pipeline.md`.
  - `extras/`: `design-patterns.md`, `advanced-physics-mechanics.md`, `performance-optimization.md`, and `common-scripts-library/` (28 standalone utility components).
- **Relevant Scripts Inspected:**
  - `extras/common-scripts-library/Simple2DPlayerController.cs`
  - `extras/common-scripts-library/HealthSystem.cs`
  - `extras/common-scripts-library/ObjectPoolManager.cs`
  - `extras/common-scripts-library/MovingPlatform.cs`
  - `extras/common-scripts-library/PatrolAI.cs`
  - `extras/advanced-physics-mechanics.md` (`VariableJump`, `CoyoteTime`, `JumpBuffer`, `OneWayPlatform`)
- **Useful Implementation Techniques:**
  - **Projectile & VFX Pooling (`ObjectPoolManager.cs`):** Pre-warming reusable queues and invoking a reset hook (`OnObjectSpawn`) on activation instead of calling `Instantiate`/`Destroy` during combat.
  - **Unified `HealthSystem` Component:** Sharing a single event-driven health/invulnerability/heal component across players, enemies, and destructible environment props rather than duplicating health logic in separate scripts.
  - **One-Way Platform Drop-Through (`advanced-physics-mechanics.md`):** Temporarily disabling collision or flipping `PlatformEffector2D.rotationalOffset` when the player presses `Down + Jump` on timber/root ledges.
- **Unity Version Compatibility & Outdated APIs:**
  - Although the README recommends **Unity 6.2 (`6000.2.10f1`)**, the C# scripts use pre-Unity-6 APIs:
    - `rb.velocity` *(deprecated in Unity 6 → use `rb.linearVelocity`)*.
    - `rb.isKinematic = true` *(obsolete → use `rb.bodyType = RigidbodyType2D.Kinematic`)*.
    - Legacy `Input.GetAxis` / `Input.GetButtonDown` and editor `OnGUI()` debug text.
- **Potential Applications in Coelethe:**
  - Add **`Down + Space` one-way ledge drop-through** onto Coelethe's timber/root platforms (`PlatformEffector2D`).
  - Pool **Umaria's `UmariaNatureProjectile`**, future ranged-character projectiles, and `NatureVfxFactory` particle emitters using Unity 6's built-in `UnityEngine.Pool.ObjectPool<T>`.
- **Limitations & Risks:**
  - `PatrolAI.cs` rotates `transform.rotation` around Z toward movement velocity (`Mathf.Atan2`), which is designed for top-down 2D games and would tilt/invert side-scrolling sprites like Umaria or Slimes.
  - `MovingPlatform.cs` moves via `transform.position += ...` in `Update()` and parents the player (`player.SetParent(transform)`). Parenting a `Rigidbody2D` player to a scaled transform distorts scale and conflicts with mid-fight character switching; in Coelethe, moving platforms should use a Kinematic `Rigidbody2D` in `FixedUpdate` and apply platform delta velocity to the rider.

---

### 2.2 `matskse/platformer-course`
- **URL:** `https://github.com/matskse/platformer-course`
- **License:** **No License Detected** *(All Rights Reserved — do not import scripts or sprite assets).*
- **Verified Unity Version:** `2021.3.11f1` (`ProjectSettings/ProjectVersion.txt`).
- **Course Structure & Relevant Scripts:**
  - Workshop starter project containing `Assets/Scripts/PlayerMovement.cs`, `PlayerAttack.cs`, `PlayerHealth.cs`, `Bullet.cs`, `EnemyMovement.cs`, `EnemyAttack.cs`, `EnemyHealth.cs`, `CameraScript.cs`, and `ParallaxBackground.cs`.
  - Note: `PlayerMovement.Move()`, `Jump()`, `flipTowardsMovement()`, and `PlayerAttack.Shoot()` are unimplemented student `// TODO` stubs.
- **Useful Implementation Techniques:**
  - **Debounced Wall-Detection Raycast (`EnemyMovement.lookForWalls()`):** Casts a short horizontal `Physics2D.Raycast` from collider bounds center in `movementDirection` against environment layers, combined with a `turnAroundTimer` (`0.5s`) so patrolling enemies cleanly turn around at walls without rapid multi-frame flip-flopping.
  - **Modulo Parallax Wrapping (`ParallaxBackground.cs`):** Computes `textureUnitSizeX = texture.width / sprite.pixelsPerUnit` to wrap seamless parallax backgrounds relative to the camera.
  - **`InputAction.CallbackContext` Pattern:** Demonstrates event-callback wiring (`context.performed`, `context.ReadValue<Vector2>()`) for `UnityEngine.InputSystem`.
- **Unity Version Compatibility & Outdated APIs:**
  - Built on `2021.3.11f1`; uses `rb.velocity` instead of `rb.linearVelocity`.
  - Decrements `turnAroundTimer -= Time.deltaTime` inside `FixedUpdate()` *(should use `Time.fixedDeltaTime` or clear separation)*.
- **Potential Applications in Coelethe:**
  - **Upgrade `EnemyAI.cs` with Wall & Cliff-Edge Raycast Sensors:** Right now Coelethe's Slime stops or walks blindly toward `playerTarget.position.x` even into walls or off elevated bridge edges. Adding a forward wall raycast + downward ledge-edge raycast with a `0.4s` turnaround debounce will let Slimes patrol Living Forest ledges intelligently when Umaria is out of range!
- **Limitations & Risks:**
  - `EnemyMovement.Move()` pushes via `rb.AddForce` capped by `if (Mathf.Abs(rb.velocity.x) < maxSpeed)`, producing sluggish, slippery velocity curves unsuitable for tight action-platformer combat.
  - `PlayerMovement.isGrounded()` casts `Physics2D.BoxCast` using the **full width** of `capsuleCollider.bounds.size`, which falsely registers "grounded" whenever the player rubs against a vertical wall. *(Coelethe's `PlayerMovement.cs` already solves this via `groundCheckWidthInset = 0.08f`.)*

---

### 2.3 `TUTOUNITYFR/creer-un-jeu-en-2d-facilement-unity`
- **URL:** `https://github.com/TUTOUNITYFR/creer-un-jeu-en-2d-facilement-unity`
- **License:** **`MIT License`** *(permissive code license; third-party tutorial sprites/audio inside `Assets/` must still NOT be imported).*
- **Verified Unity Version:** `2019.3.15f1` (`ProjectSettings/ProjectVersion.txt` — Built-in Render Pipeline).
- **Course Structure & Main Topics:**
  - Complete 33-script beginner-to-intermediate 2D adventure platformer covering locomotion, ladders, checkpoints, death zones, enemy patrol & stomp weak spots, **NPC dialogue**, inventory/chests/shop, scene transitions, settings/audio mixer, and data persistence.
- **Relevant Scripts Inspected:**
  - `Assets/Scripts/Dialogue.cs`, `DialogueTrigger.cs`, `DialogueManager.cs`
  - `Assets/Scripts/Checkpoint.cs`, `DeathZone.cs`, `Ladder.cs`
  - `Assets/Scripts/AudioManager.cs`
  - `Assets/Scripts/PlayerMovement.cs`, `EnemyPatrol.cs`, `PlayerHealth.cs`
- **Useful Implementation Techniques:**
  - **FIFO Queue Dialogue Architecture (`Dialogue.cs` + `DialogueManager.cs` + `DialogueTrigger.cs`):** Stores dialogue lines in a `Queue<string>`, opens/closes a UI box via Animator bool `isOpen`, displays an interaction prompt when entering an NPC/lore trigger zone, and reveals text progressively via coroutine.
  - **Spatial SFX Routing (`AudioManager.PlayClipAt`):** Spawns a temporary spatial `AudioSource` routed explicitly through an `AudioMixerGroup` (`soundEffectMixer`) so volume settings apply consistently to all world sound effects.
  - **Checkpoint & Pitfall Respawn Loop (`Checkpoint.cs` + `DeathZone.cs`):** Falling off an elevated bridge into a misty chasm teleports the player back to the last activated `Checkpoint` (costing 1 HP with brief fade/invulnerability) rather than forcing a full scene reload!
- **Unity Version Compatibility & Outdated APIs:**
  - Unity `2019.3` Built-in RP (pre-URP 2D, pre-Unity 6).
  - Uses legacy `UnityEngine.UI.Text` *(must be replaced with `TMPro.TextMeshProUGUI` in Coelethe)*.
  - Uses `rb.velocity` and legacy `Input.GetAxis` / `Input.GetButtonDown`.
- **Potential Applications in Coelethe:**
  - **Introspective Dialogue & Lore Shrine System:** You confirmed Coelethe tells its psychological story through **dialogue boxes, short cutscenes, and environmental storytelling** (e.g., reading the carved Nature Runestones or speaking with forest inhabitants). Adapting the `TriggerZone → DialogueSequenceSO → Queue<DialogueLine> → TMP Typewriter UI` flow fits Coelethe's narrative vision directly!
  - **Chasm Respawn (`DeathZone` + Nature Shrine `Checkpoint`):** Essential for `LivingForest_Sample.unity` and future elevated bridge stages where falling into the waterfall abyss should return the active character to the last Emerald Shrine checkpoint.
  - **`AudioMixer`-Routed Combat & Ambient Audio:** Separating `Master` / `Music` / `Ambience` (waterfalls, forest wind) / `SFX` (wood staff swings, leaf bursts, Nature Orb).
- **Limitations & Risks (Critical Anti-Patterns to Avoid):**
  - ** pervasive Singleton Coupling:** Nearly every script (`PlayerMovement.instance`, `PlayerHealth.instance`, `DialogueManager.instance`, `Inventory.instance`) exposes a mutable static singleton. In Coelethe — which features **4 playable characters and unpredictable mid-fight switching** — player components must NEVER be singletons!
  - **Physics Timestep Bug (`PlayerMovement.cs` L42 & L68):** Multiplies `Input.GetAxis * moveSpeed * Time.fixedDeltaTime` inside `Update()` and feeds that into `Vector3.SmoothDamp` inside `FixedUpdate()`, making movement speed break if `fixedDeltaTime` changes.
  - **GC-Heavy Typewriter (`DialogueManager.cs` L64):** `dialogueText.text += letter` allocates a new string every frame. In Coelethe, set the full string once on `TextMeshProUGUI` and increment `tmp.maxVisibleCharacters`!
  - **Non-Physics Enemy Movement (`EnemyPatrol.cs` L22):** Moves colliders via `transform.Translate` in `Update()`, bypassing 2D physics collision resolution.

---

### 2.4 `mbacallado/unity-2d-fundamentals`
- **URL:** `https://github.com/mbacallado/unity-2d-fundamentals`
- **License:** **No License Detected** *(Course C# code is All Rights Reserved; visual sprites are Kenney CC0 — neither code nor Kenney sprites should be copied into Coelethe).*
- **Verified Unity Version:** `6000.0.57f1` (Unity 6.0 LTS, per `README.md`).
- **Course Structure & Relevant Scripts:**
  - Domain-grouped folders under `Assets/Scripts/`: `Player/` (`Player.cs`, `PlayerMovement.cs`, `PlayerHealth.cs`), `Enemy/` (`EnemyMovement.cs`, `EnemyHealth.cs`, `EnemyWeakness.cs`), `Items/` (`Door.cs`, `Heart.cs`, `NailsActivator.cs`), `Generator/` (`EnemyGenerator.cs`, `KeyGenerator.cs`), `Managers/` (`EventsManager.cs`, `GameManager.cs`, `UIManager.cs`), plus level mechanics (`CameraTrigger.cs`, `FallingPlatform.cs`, `GravityZone.cs`, `Teleport.cs`, `DeathZone.cs`, `Jump.cs`).
- **Useful Implementation Techniques:**
  - **Subfolder Domain Organization (`Scripts/Player`, `Scripts/Enemies`, `Scripts/Environment`, `Scripts/UI`, `Scripts/Core`):** Cleaner than keeping all scripts flat in one folder as Coelethe grows. *(Note: Coelethe already has empty `Enemies/`, `Environment/`, `Player/` subfolders under `Assets/_Project/Scripts/` ready for clean organization when desired, preserving `.meta` files!)*
  - **Zone-Based Camera Framing (`CameraTrigger.cs`):** Trigger volumes that adjust camera look-ahead, vertical offset, or zoom when entering a towering Living-Tree vista, boss arena, or tight interior sanctuary.
  - **Interactive Environmental Mechanics:** Crumbling/falling moss branches (`FallingPlatform`), locked organic gates/runes (`Door`/`Key`), and interior doorway transitions (`Teleport`).
- **Unity Version Compatibility & Outdated APIs:**
  - Despite targeting Unity `6000.0.57f1` and bundling `InputSystem_Actions.inputactions`, the C# scripts still rely on legacy `Input.GetAxis("Horizontal")` and `Input.GetKey(KeyCode.Space)`.
- **Potential Applications in Coelethe:**
  - **`CameraZoneTrigger` for Atmospheric Composition:** Smoothly panning or zooming `CameraFollow` upward when Umaria crosses a high Living-Tree bridge overlooking waterfalls and distant twilight ruins, then tightening framing during combat arenas!
  - **Respawning Crumbling Branch Platforms:** Organic branches that tremble (pixel shake + falling leaf particles from `NatureVfxFactory`), give way after `0.6s`, and regrow with glowing green nature energy `3.5s` later (instead of calling `Destroy(parent)` permanently like `FallingPlatform.cs`).
- **Limitations & Risks (Severe Cautionary Bugs Found in Source):**
  - **`Rigidbody2D` Moved in `LateUpdate()` (`PlayerMovement.cs` L19 & L34):** Mutating `rb.position += speed * Time.deltaTime * ...` inside `LateUpdate()` runs *after* physics and animation, causing severe physics jitter and wall tunneling.
  - **Fragile Trigger-Only Jump Reset (`Jump.cs` L31 & L45):** Uses continuous `Input.GetKey(KeyCode.Space)` and resets `isJumping = false` only on `OnTriggerEnter2D` checking `collision.tag == "Ground"` (`==` instead of `CompareTag`). Walking off a ledge allows mid-air jumping, and overlapping two ground tiles can lock jumping completely.
  - **Static Event Memory Leaks (`EventsManager.cs`):** Exposes `public static event` delegates without cleanup on scene reload; any destroyed subscriber that forgets to unsubscribe causes `MissingReferenceException` bugs.

---

### 2.5 `VladimirVaize/Unity-Developer-Roadmap`
- **URL:** `https://github.com/VladimirVaize/Unity-Developer-Roadmap`
- **License:** **`MIT License`** *(permissive open-source educational license).*
- **Verified Unity Version Compatibility:** **Unity 6 Ready** *(actively maintained through 2026; Topic `67-Physics2D` explicitly uses Unity 6's `rb.linearVelocity` and `rb.angularVelocity`)*.
- **Course Structure & Main Topics:**
  - 100 modular topics across 12 engineering tiers (`01-Basic-Level`, `02-UI-&-Data`, `03-Advanced-C#`, `04-Graphics-&-Visuals`, `05-Architecture`, `06-Testing`, `07-Physics-And-Platforms`, `08-Audio`, `09-Optimization-and-Build`, `10-Version-Control`, `11-Post-processing`, `12-Advanced-Topics`), each pairing theory documentation with practical C# tasks and reference solutions.
- **High-Impact Topics & Techniques for Coelethe:**
  1. **Topic 29 — `ScriptableObject` (Data-Driven Configs & Replacing Singletons):**
     - Decoupling character stats, combo tables, skill definitions, enemy configs, and dialogue chapters into `.asset` files (`CharacterProfileSO`, `EnemyStatsSO`, `DialogueAssetSO`).
  2. **Topic 49 — `Sprite Shape and Tilemap`:**
     - Using Unity `Grid` + `Tilemap` + `TilemapCollider2D` (`Used By Composite`) + `CompositeCollider2D` (`Rigidbody2D` set to `Static`) to merge hundreds of `32×32` ground tiles into **one seamless, zero-seam collision polygon**.
  3. **Topic 56 — `State Pattern` (Finite State Machine):**
     - Extracting tangled player/enemy state booleans (`isAttacking`, `isCasting`, `knockbackTimer`, `isDialogueOpen`) into explicit, modular states (`IdleState`, `LocomotionState`, `AirborneState`, `ComboAttackState`, `SkillCastState`, `HurtState`).
  4. **Topic 58 — `Event Model` & Topic 54 — `MVC / MVP`:**
     - Instance-scoped C# `event Action<T>` or `ScriptableObject` Event Channels keeping gameplay logic 100% decoupled from `CoeletheHUD` and audio/VFX listeners.
  5. **Topic 62 — `Object Pool` & Topic 36 — `Garbage Collector`:**
     - Zero-allocation combat loops (pre-allocated `Collider2D[]` overlap buffers — already used in Coelethe's `PlayerMovement` and `SwordHitbox`! — paired with `ObjectPool<T>` for projectiles and VFX).
  6. **Topic 76–78 — `AudioSource`, `AudioMixer`, & `Adaptive Music`:**
     - Multi-bus audio mixing and smooth music stem crossfading to reflect psychological/emotional shifts across Coelethe's characters.
  7. **Topic 96 — `New Input System` (Action Maps):**
     - Dedicated `Gameplay`, `Dialogue`, and `UI` Action Maps in `InputSystem_Actions.inputactions` so UI/dialogue states cleanly disable combat inputs without scattered `if (IsPaused)` checks.
- **Limitations & Risks:**
  - Broad 100-topic encyclopedia (includes 3D-only HDRP, DOTS/ECS, Netcode/Photon multiplayer, and UI Toolkit); Coelethe must stay focused on lightweight, maintainable **2D Action-Platformer** patterns and avoid over-engineering (e.g., no DOTS, no heavy DI frameworks, no unnecessary packages per Development Rule #6).

---

## 3. Side-by-Side Comparison Against Current Coelethe Architecture

| Subsystem | Tutorial Repositories Typical Approach | Current Coelethe Implementation (`Unity 6000.6.6f1`) | Evaluation & Next Evolution for Coelethe |
| :--- | :--- | :--- | :--- |
| **Player Movement & Jump** | `rb.velocity` or `AddForce`; `OverlapCircle` or trigger tag ground check; often missing coyote/buffer/apex control. | `PlayerMovement.cs`: Unity 6 `rb.linearVelocity`, `MoveTowards` accel/decel, coyote time, jump buffer, variable jump cut, apex hang, max fall clamp, inset `OverlapBox`, zero-friction `PhysicsMaterial2D`, Walk/Run modes. | **Coelethe is significantly stronger.** Next small upgrade: add **`Down + Space` one-way platform drop-through** (`PlatformEffector2D`). |
| **Input Handling** | Hardcoded legacy `Input.GetAxis` / `Input.GetKey`, or unfinished `CallbackContext` stubs. | Hybrid polling (`UnityEngine.InputSystem` `Keyboard.current`/`Gamepad.current`/`Mouse.current` + legacy `Input` fallback). `Assets/InputSystem_Actions.inputactions` exists but is unused. | Migrate cleanly to a single **`CoeletheInputReader`** backed by `InputSystem_Actions.inputactions` (`Gameplay` / `Dialogue` / `UI` Action Maps). |
| **Combat & Skills** | Basic single-button bullet `Instantiate` stub (`matskse`) or enemy head-stomp (`TUTOUNITYFR`, `mbacallado`). | `PlayerAttack.cs` (3-hit timed combo + input buffer + separate-layer slash VFX), `SwordHitbox.cs` (`Overlap` + `HashSet` dedup + HitStop + Shake), `UmariaSkillController.cs` + `UmariaNatureProjectile.cs` (Nature Orb + CC slow). | **Coelethe is far more advanced.** Next upgrades: **Object Pooling** for `UmariaNatureProjectile`/VFX, and modular **`ICharacterSkillModule` + `CharacterProfileSO`** to prepare for the 4 playable characters & mid-fight switching! |
| **Enemy AI** | Waypoint `transform.Translate` (`TUTOUNITYFR`), top-down rotation (`longndt`), or wall-raycast force patrol (`matskse`). | `EnemyAI.cs`: `Rigidbody2D` horizontal chase within `detectionRange`, knockback stun, organic squash-bounce, `ApplySlow` nature crowd-control. | Upgrade `EnemyAI.cs` with **Idle Waypoint/Ledge Patrol + Wall & Cliff-Edge Raycast Sensors** (inspired by `matskse` + `VladimirVaize` FSM) so Slimes patrol platforms naturally without walking off cliffs! |
| **Level & Tilemap Workflow** | Individual prefabs or `Grid` + `Tilemap` + `CompositeCollider2D` (`VladimirVaize` Topic 49). | `Prototype.unity` uses `Platform_Stone_01` (7 child `BoxCollider2D`s); `LivingForest_Sample.unity` uses grouped `SpriteRenderer` tiles + unified `BoxCollider2D` / `PlatformEffector2D`. | Adopt Unity **`Grid` + `Tilemap` + `CompositeCollider2D` + `RuleTile`** (`com.unity.2d.tilemap.extras` `9.0.1` is *already installed* in Coelethe!) so you can paint Living Forest levels effortlessly in the Tile Palette! |
| **Narrative, Checkpoints & Camera Zones** | `DialogueManager` queue (`TUTOUNITYFR`), `Checkpoint`/`DeathZone` (`TUTOUNITYFR`), `CameraTrigger` (`mbacallado`). | Not yet implemented in Coelethe (`GameOver` currently reloads the whole scene; camera uses fixed offset + look-ahead). | **High-value additions for Coelethe:** `ScriptableObject`-driven **TMP Dialogue Box**, **Emerald Shrine Checkpoints + Chasm Respawn (`DeathZone`)**, and **`CameraZoneTrigger`** vistas! |

---

## 4. Unity 6 (`6000.6.6f1`) API Translation Checklist

Whenever adapting patterns from older Unity `2019.3`–`2022.3` references into Coelethe, enforce these Unity 6.6 rules:

| Legacy / Outdated Tutorial API | Unity `6000.6.6f1` Standard Used in Coelethe |
| :--- | :--- |
| `rb.velocity` | `rb.linearVelocity` |
| `rb.isKinematic = true` | `rb.bodyType = RigidbodyType2D.Kinematic` |
| `Object.FindObjectOfType<T>()` / `FindFirstObjectByType<T>()` | `Object.FindAnyObjectByType<T>()` *(or explicit Inspector / event wiring)* |
| `Physics2D.OverlapCollider(collider, filter, array)` | `collider.Overlap(filter, array)` |
| `TextureImporter.spritesheet` *(Editor)* | `ISpriteEditorDataProvider` via `SpriteDataProviderFactories` |
| `UnityEngine.UI.Text` | `TMPro.TextMeshProUGUI` *(with `maxVisibleCharacters` for typewriter reveal)* |
| `collision.tag == "Ground"` | `collision.CompareTag("Ground")` *(or `LayerMask` bitmask check)* |
| `Instantiate` / `Destroy` in hot combat loops | `UnityEngine.Pool.ObjectPool<T>` |

---

## 5. Recommended Technical Roadmap for Coelethe (Awaiting Approval)

Based on this evaluation, here are the highest-value, zero-bloat technical improvements we can adapt into Coelethe next (in recommended priority order):

1. **Unity Tilemap + `RuleTile` + `CompositeCollider2D` Palette Setup** *(from `VladimirVaize` Topic 49, leveraging Coelethe's already-installed `com.unity.2d.tilemap.extras`)*:
   - Convert `LivingForest_GroundTiles.png` into a drag-and-paint **Unity Tile Palette + Mossy Earth/Bridge `RuleTile`** with `TilemapCollider2D` + `CompositeCollider2D` + **One-Way Platform Drop-Through (`Down + Space`)**.
2. **Smarter Platform-Aware Enemy Patrol & Ledge/Wall Sensors** *(adapted from `matskse` raycast debounce + `VladimirVaize` Topic 56 FSM)*:
   - Upgrade `EnemyAI.cs` into a clean `Patrol → Chase → Hurt/Slowed` state loop with forward wall raycasts and downward cliff-edge raycasts so enemies patrol bridges/ledges naturally without walking into walls or falling off cliffs.
3. **Emerald Shrine Checkpoints, Chasm `DeathZone` Respawn & `CameraZoneTrigger`** *(adapted from `TUTOUNITYFR` & `mbacallado`)*:
   - Activate the Living Forest's glowing Emerald Crystal Shrines as checkpoints, respawn Umaria cleanly if she falls off an elevated bridge into the waterfall chasm, and support atmospheric camera vista framing zones.
4. **Introspective `ScriptableObject` Dialogue & Environmental Lore System** *(adapted from `TUTOUNITYFR` Queue flow + `VladimirVaize` Topic 29 `ScriptableObject`, modernized with `TextMeshProUGUI.maxVisibleCharacters`)*:
   - Let Umaria interact (`F` / `Up` / Gamepad `Y`) with carved Nature Runestones, shrines, and NPCs to display atmospheric Coelethe dialogue boxes (supporting the opening personality questionnaire and multi-playthrough introspective storytelling).
5. **`CharacterProfileSO` & `UnityEngine.Pool` Foundation for 4-Character Switching** *(from `VladimirVaize` Topics 29, 56, 62 & `longndt` pooling concepts)*:
   - Prepare a data-driven `CharacterProfileSO` so Umaria and the other three playable characters can hot-swap cleanly mid-fight on a single persistent `Player` root, alongside pooled projectiles/VFX.
