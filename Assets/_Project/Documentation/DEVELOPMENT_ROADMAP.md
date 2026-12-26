# COELETHE — Development Roadmap

> **Created:** 2026-12-22  
> **Guiding Principle:** Stabilize existing systems and pixel-art pipeline first, establish character architecture second, then expand combat, content, and atmosphere.

---

## 1. Completed vs. Planned Feature Matrix

| Feature Area | Completed / In Project | Incomplete / Broken | Planned (Not Started) |
| :--- | :--- | :--- | :--- |
| **Player Movement** | Acceleration/deceleration, coyote time, jump buffer, variable jump height, fall gravity, `OverlapBox` foot ground check | — | Separate Walk & Run (Run default), New Input System migration |
| **Player Combat** | `PlayerAttack` state machine + fallback hitbox window, symmetrical `SwordHitbox` with per-swing deduplication, `PlayerAnimationEvents` bridge | Umaria's 6-frame attack animation & animation events not yet imported | Timed ground combo system, Umaria nature-magic/healing/CC abilities + mixed pixel-art/particle VFX, ranged character's shooter system, knockback & hitstop |
| **Health & Game Loop** | `PlayerHealth` (i-frames, blink, smooth HUD bar), `EnemyHealth` (HP bar, adaptive hit flash), `GameManager` Game Over & Restart (`Prototype.unity` in Build Settings) | — | Opening introspective questionnaire (opposite-personality start), multi-playthrough unlock tracking, checkpoints, pause menu, scene transitions |
| **Characters** | Umaria Idle (12f) & Walking (8f @ 12 FPS) pixel art | Umaria missing Run (default), Jump, 6f Attack, Ability, Hurt, Death; Characters #2–#4 in concept phase | Complete 4-character ensemble (including dedicated Ranged character), lore-driven & unpredictable mid-fight character switching |
| **Enemies & AI** | `Enemy_Basic` Slime prefab, 1D horizontal chase, contact damage, `EnemySpawner` script | `Enemy_Basic` prefab out of sync with scene overrides; spawned enemies have null `playerTarget`; Slime unanimated | Slime animations, 2D range + line-of-sight/patrol AI, enemy attacks, additional enemy archetypes & bosses |
| **Art & Pixel Pipeline** | Custom Umaria sprites, Slime sprites, Fantasy Decore, Stone tiles, custom HP bar & heart | Mixed PPU (`32` vs `100`), non-uniform scales, Bilinear/Normal compression on 7 textures, duplicate/empty animation files | Unified PPU standard, clean Krita sprite pipeline, Tilemap levels, parallax/atmospheric 2D lighting |
| **Audio & Polish** | Empty `Audio/` folder | — | Music, ambient soundscapes, combat/footstep/UI SFX, particle VFX |

---

## 2. Technical Debt Summary

1. **Critical Runtime Bugs:** `PlayerAttack` infinite coroutine wait, `Prototype.unity` missing from Build Settings, `PlayerMovement` tile-seam ungrounding, `PlayerAttack` inverted facing check.
2. **Asset & Metadata Clutter:** 6 unused/duplicate/empty Umaria animation files, 2 broken legacy clips (`Player_Idle.anim`, `Player_Run.anim`), broken recovery scene (`Assets/_Recovery/0.unity`), empty `Assets/_gitignore/` folder.
3. **Code Hygiene:** 6 C# scripts saved as Windows-1254 instead of UTF-8; filename/class mismatches (`Player Movement.cs`, `SwordHitBox.cs`); flat scripts folder despite existing `Player/`, `Enemies/`, `Environment/` subfolders; unused `InputSystem_Actions.inputactions`.
4. **Pixel Density Debt:** Mixed PPU (`32` vs `100`) compensated by arbitrary non-uniform Transform scales (`2.1218×2.1966`, `3.3757×3.5392`, `4.7547`), plus Bilinear filtering / compression on pixel art.

---

## 3. Prioritized Development Milestones

### Milestone 0 — Stabilization & Cleanup *(Completed 2026-12-22 — Uncommitted per User Request)*
*Goal: Make the current `Prototype.unity` build cleanly playable, reliable, and free of technical traps without altering creative direction.*
1. **[Done]** Added `Assets/_Project/Scenes/Prototype.unity` to `EditorBuildSettings.asset` (index 0) so `GameManager.RestartLevel()` works.
2. **[Done]** Fixed `PlayerAttack.cs` soft-lock (Animator state/parameter checks + timeout + fallback timed hitbox window), fixed inverted `facingLeft`, and removed hardcoded `-0.7f` hitbox offset in `SwordHitBox.cs`.
3. **[Done]** Replaced `PlayerMovement.cs` collision-exit ground detection with `Physics2D.OverlapBox` foot check + added `Ground` layer (Layer 7) in `TagManager.asset`.
4. **[Done]** Synced `Enemy_Basic.prefab` scale/collider, fixed `EnemyHealt` typo, added `EnemyAI` runtime player lookup, and fixed `EnemyHealth.HitFlash()` visibility on untinted sprites.
5. **[Done]** Standardized 6 game textures to `Point` filter & `Compression: None`, and fixed `Umaria_Walking_Animation.anim` (all 8 frames @ `12 FPS`, `0.67s` loop).
6. **[Done]** Converted all 6 Windows-1254 C# scripts to UTF-8 and guarded Animator parameter calls in `PlayerMovement` & `PlayerHealth`.
7. **[Preserved Intact]** Kept all existing animation files (`Player_Idle.anim`, `Player_Run.anim`, `Umaria_Idle.anim`, `UmriaCartCurt.anim`, `Umaria_Walking.anim`) and `Assets/_Recovery/0.unity` untouched per creator direction, and kept `Player Movement.cs` / `SwordHitBox.cs` filenames unchanged to preserve `.meta` GUIDs.

### Milestone 1 — Vertical Slice Polish & Pixel-Art Standardization
*Goal: Establish unified `PPU = 32` pixel density, clean combat/movement feel, and a solid prefab/input foundation.*
1. Standardize all character, enemy, tile, and decor sprites on **`PPU = 32`** (`Scale 1, 1, 1`, `640×360` virtual pixel-perfect camera reference = exact 3× integer scaling on 1080p) and adjust `Prototype.unity` / prefab scales & colliders cleanly.
2. Create a proper `Player` prefab in `Assets/_Project/Prefabs/Player/` and move HUD Canvas out of `Player` into a dedicated UI hierarchy.
3. Add `Global Light 2D` to `Prototype.unity` to prepare for atmospheric URP 2D lighting.
4. Animate `enemy_Slime.png` (9-frame clip + AnimatorController) and refine enemy hit feedback/knockback.
5. Implement **separate Walk and Run locomotion** (Run as default) and a **timed ground melee combo** framework in `PlayerAttack`, ready for Umaria's 6-frame horizontal attack strip + separate green nature-energy VFX layer (pixel-art overlay + Unity 2D particles).
6. Migrate gameplay input cleanly to Unity's **New Input System** (`InputSystem_Actions.inputactions`) for keyboard + gamepad support.

### Milestone 2 — Ensemble Character Architecture & Mid-Fight Switching
*Goal: Support all 4 playable characters, Umaria's nature-magic kit, the Ranged character's shooter kit, and seamless lore-driven + unpredictable mid-fight switching.*
1. Design a **persistent Player root + swappable `CharacterProfile` (`ScriptableObject`)** & ability module architecture so switching mid-fight preserves camera, enemy targets, and encounter state cleanly.
2. Implement **Umaria's** full kit: wood-based timed melee combo, healing & crowd-control nature-magic abilities, and mixed pixel-art + 2D particle green organic VFX.
3. Implement the **Ranged / Shooter Character's** aiming, projectile, and ranged skill subsystem.
4. Build the **Character Switch Controller** supporting both scripted lore switches and unpredictable mid-combat switches.
5. Implement Characters #3 & #4 as their concepts and pixel art finalize.

### Milestone 3 — Opening Questionnaire, Levels & Narrative Delivery
*Goal: Deliver Coelethe's introspective loop across handcrafted chapters, Metroidvania-style zones, and multiple playthroughs.*
1. Build the **Opening Introspective Questionnaire** system that evaluates player answers, assigns the **opposite-personality starting character**, and persists playthrough/unlock state.
2. Build Unity **Tilemap** (`Grid` + `TilemapCollider2D` + `CompositeCollider2D`) handcrafted stages/chapters and Metroidvania-style interconnected areas (starting with Umaria's lush tree-home environment).
3. Implement stage-dependent storytelling tools: **dialogue box system**, **short cutscene sequencer** (Unity Timeline), and **environmental storytelling** triggers.
4. Integrate URP 2D atmospheric lighting, parallax backgrounds, and full audio (music, ambient nature soundscapes, combat/UI SFX).
