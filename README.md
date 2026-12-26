# Coelethe

> A **2D Pixel Art Action Platformer** combining fast-paced **hack-and-slash combat**, **ranged shooter mechanics**, and **character-driven storytelling**, built in **Unity 6 (URP)** and **C#**.

Coelethe explores themes of **inner self, internal conflict, and self-discovery**—designed around **four planned playable characters**, each bringing a distinct identity, combat style, and skill set tied to their personal struggle.

---

## Game Overview

| Detail | Description |
| :--- | :--- |
| **Genre** | 2D Action Platformer · Hack-and-Slash · Shooter |
| **Engine** | Unity 6 (Universal Render Pipeline – 2D) |
| **Language** | C# |
| **Art Style** | 2D Pixel Art (crafted with Krita & custom sprite sheets) |
| **Playable Characters** | 4 (planned) — currently developing **Umaria** |
| **Status** | In Active Development |

---

## Story, Theme & World

Coelethe connects character identity, combat feel, and environmental storytelling:

- **Inner Conflict & Self-Discovery:** Enemies and environments are designed to mirror the characters' internal struggles rather than relying solely on dialogue.
- **Four-Character Ensemble (No Single Fixed Protagonist):** An opening introspective questionnaire assigns the player the character with the **opposite personality**; the remaining three unlock across story stages, with character switching evolving from lore-driven swaps to **unpredictable mid-fight transitions**.
- **Umaria (Active Playable Character):** Friendly, nature-bound character tied to biological life and organic energy—wielding a **wood-based weapon** (branch/staff-like form) for timed close-range combos alongside **nature magic abilities (healing & crowd control)** with green organic VFX. *(Dedicated shooter/ranged mechanics belong to a separate planned playable character.)*
- **Atmospheric Worlds:** Hybrid handcrafted chapters and Metroidvania-style interconnected zones—currently prototyping the **Living Forest** biome (`LivingForest_Sample.unity`), where tree-like structures serve as homes.

---

## Implemented Systems & Gameplay Mechanics

- **Responsive 2D Character Controller (`PlayerMovement.cs`):** Tuned side-scrolling platforming physics, jumping, and smooth Animator transitions (Idle, Run, Jump, Attack).
- **Melee & Nature-Magic Combat (`PlayerAttack.cs`, `SwordHitbox.cs`, `PlayerAnimationEvents.cs`, `UmariaSkillController.cs`, `UmariaNatureProjectile.cs`):** Animation-driven timed melee combos with Umaria's wood-based weapon, nature-magic abilities (healing & crowd control), and tactile **HitStop** impact feedback (`HitStop.cs`).
- **Enemy AI & Encounters (`EnemyAI.cs`, `EnemyHealth.cs`, `EnemyContactDamage.cs`, `EnemySpawner.cs`):** Patrol/aggro behaviors, health bars, damage pipelines, and contact damage handling.
- **Atmosphere & Procedural VFX (`LivingForestAtmosphere.cs`, `NatureVfxFactory.cs`, `ParallaxLayer.cs`):** Multi-layer parallax backgrounds, ambient forest lighting/particles, and runtime-generated nature VFX.
- **World Systems & HUD (`CheckpointShrine.cs`, `ChasmDeathZone.cs`, `CameraFollow.cs`, `CameraZoneTrigger.cs`, `CoeletheHUD.cs`, `GameManager.cs`):** Checkpoint shrines, zone-based camera framing, respawn logic, and a custom in-game HUD.
- **Custom Unity Editor Tooling (`LivingForestAssetBuilder.cs`, `UmariaAnimatorWiring.cs`):** Automated asset-building and Animator controller wiring utilities.

---

## Art Direction

Built in detailed **2D Pixel Art** using **Krita**, emphasizing:
- Consistent character proportions and pixel density across frames
- Cleanly aligned sprite sheets for fluid Idle, Run, Jump, and Attack cycles
- High readability between player silhouettes, enemy designs, and atmospheric backgrounds

---

## Project Structure

```text
Assets/_Project/
├── Animations/     # Character & enemy animation clips and Animator controllers
├── Art/            # Pixel-art sprites, tilesets, palettes, UI, and VFX assets
├── Documentation/  # Design docs, architecture notes, and roadmap
├── Editor/         # Custom Unity Editor automation scripts
├── Prefabs/        # Reusable gameplay prefabs
├── Scenes/         # LivingForest_Sample & Prototype scenes
└── Scripts/        # Core C# gameplay, combat, AI, VFX, camera, and HUD systems
```

---

## Tech Stack

- **Engine:** Unity 6 (2D URP)
- **Language:** C#
- **Art & Animation:** Krita, Aseprite, Unity Animator, Sprite Sheets
- **Version Control:** Git & GitHub

---

## Getting Started

1. Clone this repository.
2. Open the project folder in **Unity Hub** (Unity 6).
3. Load `Assets/_Project/Scenes/LivingForest_Sample.unity` (or `Prototype.unity`) and press **Play**.
