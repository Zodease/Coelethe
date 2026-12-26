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
- **Four Playable Characters (Planned):** Each character is planned to have a unique combat style, animation set, and ability kit reflecting their personal theme.
- **Umaria (Active Prototype):** Agile fighter focused on fast dual-dagger melee combos paired with ranged nature abilities.
- **Atmospheric Biomes:** Mysterious, story-driven pixel-art regions—currently prototyping the **Living Forest** biome (`LivingForest_Sample.unity`).

---

## Implemented Systems & Gameplay Mechanics

- **Responsive 2D Character Controller (`PlayerMovement.cs`):** Tuned side-scrolling platforming physics, jumping, and smooth Animator transitions (Idle, Run, Jump, Attack).
- **Melee & Ranged Combat (`PlayerAttack.cs`, `SwordHitbox.cs`, `PlayerAnimationEvents.cs`, `UmariaSkillController.cs`, `UmariaNatureProjectile.cs`):** Animation-driven dual-dagger melee hit detection, ranged nature projectiles, and tactile **HitStop** impact feedback (`HitStop.cs`).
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
- **Art & Animation:** Krita, Unity Animator, Sprite Sheets
- **Version Control:** Git & GitHub

---

## Getting Started

1. Clone this repository.
2. Open the project folder in **Unity Hub** (Unity 6).
3. Load `Assets/_Project/Scenes/LivingForest_Sample.unity` (or `Prototype.unity`) and press **Play**.
