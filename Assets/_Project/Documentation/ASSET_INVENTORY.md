# COELETHE — Asset Inventory

> **Audit Date:** 2026-12-22  
> **Target Pixel-Art Import Standard:** Texture Type = `Sprite (2D and UI)` (`8`), Filter Mode = `Point` (`0`), Compression = `None` (`0`).

---

## 1. Character Art & Sprites

| Asset Path | Dimensions | Slices | Import Settings (Filter / Comp / PPU) | Status & Dependencies |
| :--- | :--- | :---: | :--- | :--- |
| `Assets/_Project/Animations/Umaria_Idle/Umaria Base Idle_2.png` | `768×96` | 13* | Point / None / 100 | **Active.** Used by `Umaria Idle Animation.anim` and `Prototype.unity` (`Player/Visual`). |
| `Assets/_Project/Animations/Umaria_Idle/Umaria Base Idle_2 1.png` | `768×96` | 13* | Point / None / 100 | **Unused Duplicate** (identical 4,151-byte copy of `Umaria Base Idle_2.png`). |
| `Assets/_Project/Animations/Umaria_Walking/umaria_walking.png` | `512×96` | 9* | Point / None / 100 | **Active (Untracked).** Used by `Umaria_Walking_Animation.anim`. Updated to Compression: None in M0. |
| `Assets/_Project/Animations/Umaria_Run/Umaria_Run.png` | `512×96` | 8 frames (`64×96`) | Pending Unity import (set Multiple / Point / None) | **New Working Strip.** 8-frame running sprite strip matching Umaria's exact 17-color palette. |
| `Assets/_Project/Animations/Umaria_Jump/Umaria_Jump.png` | `384×96` | 6 frames (`64×96`) | Pending Unity import (set Multiple / Point / None) | **New Working Strip.** 6-frame Jump/Fall cycle (Crouch, Launch, Rise, Apex, Fall, Land). |
| `Assets/_Project/Animations/Umaria_Attack/Umaria_Attack.png` | `384×96` | 6 frames (`64×96`) | Pending Unity import (set Multiple / Point / None) | **New Working Strip.** 6-frame horizontal wood-weapon attack following documented beat structure. |
| `Assets/_Project/Animations/Umaria_Attack/Umaria_Attack_VFX.png` | `384×96` | 6 frames (`64×96`) | Pending Unity import (set Multiple / Point / None) | **New Working Strip (Separate Layer).** Green organic nature-energy slash & leaf VFX aligned 1:1 with `Umaria_Attack.png`. |
| `Assets/_Project/Animations/umaria_walkin.png` | `384×70` | 9* | Point / None / 100 | **Unused (Untracked).** Tightly cropped variant of walk sheet. Updated to Point + None in M0. |
| `Assets/_Project/Art/Coelethe.png` | `2172×724` | 15* | **Bilinear** / **Normal** / 100 | **Retired Early Filler.** Confirmed by creator as an early placeholder for Umaria (not a canon character). Preserved untouched. |
| `Assets/_Project/Art/Characters/slime/enemy_Slime.png` | `288×32` | 10* | Point / None / 100 | **Active.** Frame 0 used statically by `Enemy_Basic.prefab`. Updated to Point + None in M0; still needs AnimationClip. |

*\*Unity `.meta` slice count includes the root texture ID entry alongside sub-sprites (e.g., 12 frames = 13 entries, 8 frames = 9 entries, 9 frames = 10 entries).*

---

## 2. Animation Clips & Animator Controllers

| Asset Path | Type | Status | References / Notes |
| :--- | :--- | :--- | :--- |
| `Assets/_Project/Animations/Umaria_Idle.controller` | AnimatorController | **Active (Modified)** | Attached to `Player/Visual` in `Prototype.unity`. States: `Umaria Idle Animation` <-> `Umaria_Walking_Animation` via bool `IsMoving`. |
| `Assets/_Project/Animations/Umaria_Idle/Umaria Idle Animation.anim` | AnimationClip | **Active** | 12 frames @ 12 FPS, loops. Valid GUID refs to `Umaria Base Idle_2.png`. |
| `Assets/_Project/Animations/Umaria_Walking/Umaria_Walking_Animation.anim` | AnimationClip | **Active (Fixed in M0)** | All 8 distinct frames (`umaria_walking_0..7`) @ **12 FPS** (`0.6666667s` loop). Refs `umaria_walking.png`. |
| `Assets/_Project/Animations/Umaria_Idle/Umaria Base Idle_2_0.controller` | AnimatorController | **Unused (Modified)** | Single-state idle controller; redundant with `Umaria_Idle.controller`. |
| `Assets/_Project/Animations/Umaria_Idle.anim` | AnimationClip | **Empty / Unused** | 0 keyframes. Historical rename from `HeavyBandit_Jump.anim`. |
| `Assets/_Project/Animations/Umaria_Idle/UmriaCartCurt.anim` | AnimationClip | **Empty / Unused** | 0 keyframes. Typo/test clip; historical rename from `LightBandit_Death.anim`. |
| `Assets/_Project/Animations/Umaria_Walking.anim` | AnimationClip | **Empty / Untracked** | 0 keyframes. |
| `Assets/_Project/Animations/Player_Idle.anim` | AnimationClip | **BROKEN** | 6 **missing sprite GUIDs** (from deleted `Coelethe_Idle_Frames/`). |
| `Assets/_Project/Animations/Player_Run.anim` | AnimationClip | **BROKEN** | 8 **missing sprite GUIDs** (from deleted `runframes/`). |

---

## 3. Environment & UI Art

| Asset Path | Dimensions | Import Settings (Filter / Comp / PPU) | Status & Dependencies |
| :--- | :--- | :--- | :--- |
| `Assets/_Project/Art/Environment/Fantasy Decore.png` | `256×192` | Point / None / 100 | **Active.** 30 sub-sprites (trees, bushes, rocks, logs, flowers, mushrooms, tombstone, grassy ledge). Used by `Bush_01`, `Tree_01`, `Tree_02`. |
| `Assets/_Project/Art/Sprites/EnvironmentTiles.png` | `64×64` | Point / None / **32** | **Active.** 4 sub-sprites (stone/gold tiles). Used by `Ground_Stone_01.prefab`. |
| `Assets/_Project/Art/Sprites/Background.png` | `16×16` | Point / None / **32** | **Unused** in `Prototype.unity`. 16×16 placeholder background tile. Updated to Point + None in M0. |
| `Assets/_Project/Art/UI/Health_Bar.png` | `256×192` | Point / None / 100 | **Active.** 3 sub-sprites (frame/bg/fill). Used by `Player/Canvas/HP_Bar` in `Prototype.unity`. Updated to Point + None in M0. |
| `Assets/_Project/Art/UI/hearth.png` | `64×64` | Point / None / 100 | **Active.** Thorn-wrapped crimson heart icon used in `HP_Bar/hearth`. Updated to Point + None in M0. (Filename typo: `hearth`). |

---

## 4. Prefabs

| Prefab Path | Purpose | Dependencies & Notes |
| :--- | :--- | :--- |
| `Assets/_Project/Prefabs/Enemy_Basic.prefab` | Basic Slime enemy with world-space HP bar | Uses `enemy_Slime.png` (red-tinted), `EnemyHealth`, `EnemyContactDamage`, `EnemyAI`. Scale & `BoxCollider2D` synced in M0; `EnemyAI` auto-finds player at runtime. |
| `Assets/_Project/Prefabs/Environment/Ground_Stone_01.prefab` | Single 1×1 stone ground tile with `BoxCollider2D` | Uses `EnvironmentTiles.png` sprite, SortingLayer=`Ground`. |
| `Assets/_Project/Prefabs/Environment/Platform_Stone_01.prefab` | 7-tile-wide stone platform | Nested prefab containing 7× `Ground_Stone_01.prefab` instances. **Note:** 7 separate `BoxCollider2D`s cause collider seams. |
| `Assets/_Project/Prefabs/Environment/Vegetation/Bush_01.prefab` | Decorative bush prop | Uses `Fantasy Decore.png`, local scale `3.3579` (compensating for PPU=100). |
| `Assets/_Project/Prefabs/Environment/Vegetation/Tree_01.prefab` | Decorative tree variant 1 | Uses `Fantasy Decore.png`, local scale `4.7547`. |
| `Assets/_Project/Prefabs/Environment/Vegetation/Tree_02.prefab` | Decorative tree variant 2 | Uses `Fantasy Decore.png`, local scale `4.7522`. |

---

## 5. Scenes

| Scene Path | Purpose | Status & Health |
| :--- | :--- | :--- |
| `Assets/_Project/Scenes/Prototype.unity` | Main playable development prototype | **Active.** Added to Build Settings (index 0) in M0; no `Global Light 2D` yet. |
| `Assets/_Recovery/0.unity` | Unity auto-recovery snapshot of pre-Umaria `Prototype.unity` | **Legacy Backup.** Contains **2 missing GUIDs** (`LightBandit_AnimController.controller`, `LightBandit.png`). Preserved pending user review. |
| `Assets/Scenes/SampleScene.unity` | Default URP 2D template scene | **Template / Unused.** Currently the only scene registered in `EditorBuildSettings.asset`. |

---

## 6. Audio & Third-Party Assets

- **Audio (`Assets/_Project/Audio/`):** Empty — no music or SFX assets exist yet.
- **Third-Party (`Assets/ThirdParty/`):** Empty.
- **TextMesh Pro (`Assets/TextMesh Pro/`):** Standard Unity TMP Essential Resources (`LiberationSans` font, shaders, EmojiOne).
- **Removed Third-Party Pack:** `Bandits - Pixel Art` was removed in commit `30bfc4d`.
