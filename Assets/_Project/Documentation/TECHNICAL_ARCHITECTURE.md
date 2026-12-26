# COELETHE — Technical Architecture

> **Audit Date:** 2026-12-22  
> **Unity Version:** `6000.6.6f1 (d20c9ac777da)`  
> **Language:** C# (`Assembly-CSharp`)  
> **Render Pipeline:** URP 2D (`com.unity.render-pipelines.universal` `17.6.0`)

---

## 1. Project Folder Structure

```text
Coelethe/
├── Assets/
│   ├── InputSystem_Actions.inputactions      (Default Unity 6 Input System actions; unused by C# scripts)
│   ├── DefaultVolumeProfile.asset
│   ├── UniversalRenderPipelineGlobalSettings.asset
│   ├── Scenes/
│   │   └── SampleScene.unity                 (Default URP 2D template scene; ONLY scene in Build Settings)
│   ├── Settings/                             (URP 2D Renderer, Pipeline Asset, Lit2D Scene Template)
│   ├── TextMesh Pro/                         (TMP Essential Resources)
│   ├── ThirdParty/                           (Empty)
│   ├── _gitignore/                           (Empty folder accidentally inside Assets/)
│   ├── _Recovery/
│   │   └── 0.unity                           (Auto-recovery snapshot of older Prototype scene; 2 missing Bandit GUIDs)
│   └── _Project/
│       ├── Animations/
│       │   ├── Umaria_Idle.controller        (Active player controller — modified locally)
│       │   ├── Umaria_Idle.anim              (Empty)
│       │   ├── Umaria_Walking.anim           (Empty, untracked)
│       │   ├── umaria_walkin.png             (Unused cropped walk sheet, untracked)
│       │   ├── Player_Idle.anim              (Broken — 6 missing GUIDs)
│       │   ├── Player_Run.anim               (Broken — 8 missing GUIDs)
│       │   ├── Umaria_Idle/                  (Idle sprites x2, Idle clip, unused controller, empty UmriaCartCurt.anim)
│       │   └── Umaria_Walking/               (Active walk spritesheet & clip — untracked)
│       ├── Art/
│       │   ├── Coelethe.png                  (High-res protagonist concept/reference sheet)
│       │   ├── Characters/slime/             (enemy_Slime.png)
│       │   ├── Environment/                  (Fantasy Decore.png)
│       │   ├── Sprites/                      (Background.png, EnvironmentTiles.png)
│       │   ├── Tilesets/                     (Empty)
│       │   └── UI/                           (Health_Bar.png, hearth.png)
│       ├── Audio/                            (Empty)
│       ├── Documentation/                    (Project markdown documentation)
│       ├── Materials/                        (Empty)
│       ├── Prefabs/
│       │   ├── Enemy_Basic.prefab
│       │   ├── Enemies/                      (Empty)
│       │   ├── Player/                       (Empty — Player exists only in Prototype.unity, not prefabbed)
│       │   └── Environment/
│       │       ├── Ground_Stone_01.prefab
│       │       ├── Platform_Stone_01.prefab  (Composite of 7 Ground_Stone_01 instances)
│       │       ├── Decor/                    (Empty)
│       │       ├── Platforms/                (Empty)
│       │       ├── Rocks/                    (Empty)
│       │       └── Vegetation/               (Bush_01, Tree_01, Tree_02)
│       ├── Scenes/
│       │   └── Prototype.unity               (Active playable prototype scene)
│       ├── Scripts/                          (All 11 C# scripts sit flat here; Enemies/, Environment/, Player/ are empty)
│       ├── Settings/                         (Empty)
│       └── UI/                               (Empty)
├── Packages/
│   ├── manifest.json
│   └── packages-lock.json
└── ProjectSettings/
```

---

## 2. Script Inventory & Responsibilities

All 11 custom scripts currently reside in `Assets/_Project/Scripts/` (no C# namespaces or custom `.asmdef` files yet):

| Script File | Class Name | Encoding | Responsibility & Key Details |
| :--- | :--- | :--- | :--- |
| `PlayerMovement.cs` | `PlayerMovement` | UTF-8 | Horizontal acceleration/deceleration, coyote time (`0.12s`), jump buffer (`0.12s`), variable jump height, fall gravity multiplier (`2x`), sprite flip (`IsFacingLeft`), guarded Animator updates (`IsMoving`, `AirSpeed`, `Grounded`), `Physics2D.OverlapBox` foot ground check (`Default \| Ground` layers). *(Cleanly renamed from `Player Movement.cs` with `.meta` GUID preserved.)* |
| `PlayerAttack.cs` | `PlayerAttack` | UTF-8 | Left-click attack input, `AttackState` enum (`Idle`, `Attacking`, `Cooldown`), `AttackRoutine()` with Animator state/trigger validation + timeout + fallback timed hitbox window, fixed facing check (`spriteRenderer.flipX`), animation event callbacks (`AnimationHitboxStart` / `AnimationHitboxEnd`). |
| `PlayerAnimationEvents.cs` | `PlayerAnimationEvents` | UTF-8 | Placed on `Player/Visual` (where `Animator` lives) to forward Unity Animation Events (`AnimationHit`, `AnimationHitboxStart`, `AnimationHitboxEnd`) up to `PlayerAttack`. |
| `SwordHitbox.cs` | `SwordHitbox` | UTF-8 | Placed on `Player/Visual/SwordHitBox`. Trigger `Collider2D` enabled during attack windows, symmetrical effective-center mirroring for left/right facing, `HashSet<EnemyHealth>` per-swing deduplication. *(Cleanly renamed from `SwordHitBox.cs` with `.meta` GUID preserved.)* |
| `PlayerHealth.cs` | `PlayerHealth` | UTF-8 | Player HP (`maxHealth = 5`), i-frames (`0.8s`), hit flash & alpha blink, unscaled smoothed HUD health bar, guarded Animator triggers (`Hurt`, `Recover`, `Death`), disables controls and notifies `GameManager.Instance?.GameOver()`. |
| `EnemyAI.cs` | `EnemyAI` | UTF-8 | `[RequireComponent(typeof(Rigidbody2D))]`. Tracks `playerTarget` (auto-discovered via `FindAnyObjectByType<PlayerMovement>()` if unassigned), chases horizontally within `detectionRange` (`6f`), stops at `stopDistance` (`1f`), flips sprite. |
| `EnemyContactDamage.cs` | `EnemyContactDamage` | UTF-8 | Deals contact damage (`damage = 1`) to `PlayerHealth` via `OnCollisionStay2D` throttled by `damageInterval` (`1f`). |
| `EnemyHealth.cs` | `EnemyHealth` | UTF-8 | Enemy HP (`maxHealth = 3`), world-space `Image` health bar fill, adaptive hit flash (`Color.white` on tinted sprites, `untintedHitFlashColor` on untinted sprites), destroys GameObject on death. |
| `EnemySpawner.cs` | `EnemySpawner` | UTF-8 | Spawns `enemyCount` instances of `enemyPrefab` spaced horizontally by `spawnSpacing` in `Start()`. Currently disabled in `Prototype.unity`. |
| `CameraFollow.cs` | `CameraFollow` | UTF-8 | Smoothly lerps `Main Camera` toward `target.position + offset` `(0, 1, -10)` in `LateUpdate()`. |
| `GameManager.cs` | `GameManager` | UTF-8 | Singleton (`GameManager.Instance`), manages `IsGameOver` & `IsPaused` (`Esc` toggle, `Time.timeScale`), registers/auto-creates `CoeletheHUD`, activates `gameOverPanel`/`pausePanel`, handles `R` restart & `RestartLevel()`. |
| `CoeletheHUD.cs` | `CoeletheHUD` | UTF-8 | Decoupled event-driven HUD & Pause Menu overlay (`1920×1080` Scale With Screen Size, Match 0.5): top-left character/HP/stance strip, fading timed-combo badge, toggleable controls hint bar (`H`), and `Esc` Pause Menu (`Resume`, `Restart`, `Toggle Controls`). |
| `HitStop.cs` | `HitStop` | UTF-8 | Pause-safe static `HitStop.Trigger(duration)` impact freeze-frame controller using `WaitForSecondsRealtime`. |

---

## 3. Scene Architecture (`Assets/_Project/Scenes/Prototype.unity`)

### Hierarchy Summary
- **`Player`** (`Rigidbody2D` gravity=3, `CapsuleCollider2D`, `PlayerMovement`, `PlayerAttack`, `PlayerHealth`)
  - **`Visual`** (Scale `2.1218 × 2.1966`, `SpriteRenderer` SortingLayer=`Player`, `Animator` -> `Umaria_Idle.controller`, `PlayerAnimationEvents`)
    - **`SwordHitBox`** (LocalPos `(-0.648, 0.426, 0)`, `BoxCollider2D`, `SwordHitbox`)
  - **`Canvas`** (Screen Space Overlay — hosts `HP_Bar` -> `background_hp`, `dealtdmg_hp`, `Image` [health fill], `hearth`)
- **`Enemy_Basic`** (PrefabInstance of `Enemy_Basic.prefab` with scene overrides: `playerTarget = Player`, Scale `3.3757 × 3.5392`, resized `BoxCollider2D`)
- **`EnemySpawner`** (Currently **inactive** `m_IsActive: 0`, `enemyPrefab = Enemy_Basic`, `enemyCount = 3`, `spawnSpacing = 2.5`, `spawnPoint = null`)
- **`Main Camera`** (`CameraFollow` targeting `Player`)
- **`GameManager`** (references `GameOverPanel`)
- **`GameOverCanvas`** -> `GameOverPanel` (inactive) -> `GameOverText`, `RestartButton` -> `Text (TMP)`
- **`EventSystem`**
- **Environment Prefab Instances:** `Platform_Stone_01` ×3, `Tree_01` ×2, `Tree_02` ×1, `Bush_01` ×2.

### Physics Layers & Sorting Layers (`ProjectSettings/TagManager.asset`)
- **Layers:** `Default` (0), `TransparentFX` (1), `Ignore Raycast` (2), `Water` (4), `UI` (5), `Enemy` (6), `Ground` (7).
- **Tags:** None custom-defined (only Unity defaults).
- **Sorting Layers (back to front):** `Default` -> `Background` -> `Ground` -> `Environment` -> `Player` -> `Enemy` -> `Foreground`.

---

## 4. Recommended Pixel Density & Future Character Architecture

### Project-Wide Pixel Density Standard: **`PPU = 32`** *(Approved Technical Choice)*
Because Coelethe targets **detailed pixel art** for characters, NPCs, and environments, **`PPU = 32`** provides the cleanest mathematical alignment with existing assets:
- **Ground Tiles (`32×32` px, `EnvironmentTiles.png`):** `1.0 × 1.0` Unity world unit at Scale `(1, 1, 1)` (already `PPU = 32`).
- **Detailed Characters (`64×96` px, e.g., Umaria):** `2.0 × 3.0` unit cell (~`2.2` units visible height = just over 2 tiles tall, matching detailed pixel-art action platformers) at Scale `(1, 1, 1)`.
- **Enemies (`32×32` px, `enemy_Slime.png`):** `1.0 × 1.0` unit cell (~`0.78 × 0.47` body) at Scale `(1, 1, 1)`.
- **Vegetation (`Fantasy Decore.png`):** Bushes (`32×28`) = `1.0 × 0.875` units, Trees (`78×79`) = `2.44 × 2.47` units at Scale `(1, 1, 1)` with uniform texel size everywhere.
- **Display Scaling:** Pairs cleanly with a `640×360` virtual pixel-perfect reference (`Camera.orthographicSize = 5.625`), yielding exact **3× integer scaling on 1080p** and **6× on 4K** with zero pixel shimmer.

### Character Switching Architecture (Milestone 2 Target)
Because Coelethe supports both **lore-triggered** and **unpredictable mid-fight character switching**, the player rig should evolve into a **single persistent Player root** (holding `Rigidbody2D`, `Collider2D`, movement, camera target, and enemy target reference) with **hot-swappable `CharacterProfile` (`ScriptableObject`) & combat modules** (melee combo controller, Umaria's nature-magic/healing/CC module, ranged character's shooter module, separate VFX overlay layer, and `AnimatorOverrideController`). This guarantees enemies, camera, and active combat encounters never lose references during mid-fight swaps.

---

## 5. Unity Dependencies & Configuration

### Key Packages (`Packages/manifest.json`)
- **2D Suite:** `com.unity.2d.animation` (`16.0.1`), `com.unity.2d.aseprite` (`6.0.0`), `com.unity.2d.psdimporter` (`15.0.1`), `com.unity.2d.sprite` (`1.0.0`), `com.unity.2d.spriteshape` (`16.0.0`), `com.unity.2d.tilemap` (`1.0.0`), `com.unity.2d.tilemap.extras` (`9.0.1`).
- **Rendering:** `com.unity.render-pipelines.universal` (`17.6.0`).
- **Input:** `com.unity.inputsystem` (`1.20.0`) with `activeInputHandler: 2` (Both Legacy & New Input System enabled).
- **UI & Tools:** `com.unity.ugui` (`2.6.0`), `com.unity.timeline` (`6.6.0`), `com.unity.test-framework` (`1.8.0`), `com.unity.visualscripting` (`1.9.12`), `com.unity.collab-proxy` (`2.13.6`), `com.unity.multiplayer.center` (`2.0.1`).

---

## 6. Remaining Technical Debt (Post-Milestone 0)

1. **Mixed PPU & Non-Uniform Scales:** Tiles use `PPU = 32` while Umaria/Slime/Decor use `PPU = 100` (scheduled for `PPU = 32` unification in Milestone 1).
2. **Missing 2D Light Setup:** `Prototype.unity` has no `Global Light 2D` despite sprites using `Sprite-Lit-Default`.
3. **Mixed Input APIs:** All gameplay scripts use legacy `UnityEngine.Input` while `com.unity.inputsystem` `1.20.0` is installed.
4. **Missing Player Prefab:** `Player` exists only in `Prototype.unity` (`Assets/_Project/Prefabs/Player/` is empty).
5. **Broken Legacy GUIDs (Preserved):** `Player_Idle.anim`, `Player_Run.anim`, and `Assets/_Recovery/0.unity` still reference deleted early assets.
