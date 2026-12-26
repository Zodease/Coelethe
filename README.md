# Coelethe

A 2D action-platformer prototype built in **Unity (URP)** and **C#**, set in the atmospheric **Living Forest** biome featuring the protagonist **Umaria**.

## Key Features

- **Responsive 2D Character Controller (`PlayerMovement.cs`):** Tuned movement physics, jumping, animations, and event-driven combat transitions.
- **Melee & Nature Skill Combat (`PlayerAttack.cs`, `SwordHitbox.cs`, `UmariaSkillController.cs`, `UmariaNatureProjectile.cs`):** Sword combo/hitbox detection, ranged nature projectiles, and tactile **HitStop** impact feedback (`HitStop.cs`).
- **Enemy AI & Encounters (`EnemyAI.cs`, `EnemyHealth.cs`, `EnemyContactDamage.cs`, `EnemySpawner.cs`):** Patrol/aggro behaviors, health/damage pipelines, and contact damage handling.
- **Atmosphere & Procedural VFX (`LivingForestAtmosphere.cs`, `NatureVfxFactory.cs`, `ParallaxLayer.cs`):** Layered parallax backgrounds, ambient forest effects, and runtime-generated nature particle VFX.
- **World Systems & HUD (`CheckpointShrine.cs`, `ChasmDeathZone.cs`, `CameraFollow.cs`, `CameraZoneTrigger.cs`, `CoeletheHUD.cs`, `GameManager.cs`):** Checkpoint shrines, zone-based camera framing, respawn logic, and a custom in-game HUD.
- **Custom Unity Editor Tooling (`LivingForestAssetBuilder.cs`, `UmariaAnimatorWiring.cs`):** Automated asset pipeline and Animator controller wiring utilities.

## Project Structure

```text
Assets/_Project/
├── Animations/     # Character & enemy animation clips and controllers
├── Art/            # Sprites, tilesets, palettes, UI, and VFX assets
├── Editor/         # Unity Editor automation scripts
├── Prefabs/        # Reusable gameplay prefabs
├── Scenes/         # Prototype & LivingForest_Sample scenes
└── Scripts/        # Core C# gameplay, AI, VFX, camera, and HUD systems
```

## Tech Stack

- **Engine:** Unity (Universal Render Pipeline – 2D)
- **Language:** C#

## Getting Started

1. Clone this repository.
2. Open the project folder in **Unity Hub**.
3. Open `Assets/_Project/Scenes/LivingForest_Sample.unity` (or `Prototype.unity`) and press **Play**.
