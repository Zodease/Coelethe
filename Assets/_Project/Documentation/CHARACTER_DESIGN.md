# COELETHE — Character Design Documentation

> **Last Updated:** 2026-12-22  
> **Source of Truth:** Verified strictly against project assets, scripts, scenes, prefabs, Git history, and creator-confirmed specifications.  
> **Important Canon Clarification:** **There is NO single fixed main protagonist, and NO dual-dagger playable character.** `Coelethe.png` was an early placeholder/filler before Umaria's artwork was created.

---

## Roster Overview (4 Playable Characters)

Coelethe features an ensemble of **four (4) playable characters**. At the start of a playthrough, an introspective questionnaire assigns the player the character with the **opposite personality**; the remaining characters unlock across story stages, and switching transitions from lore-driven swaps to **unpredictable mid-fight switches** later in the game.

| Slot | Character | Status | Combat Role | Confirmed Visual Assets | Current In-Game Status |
| :--- | :--- | :--- | :--- | :--- | :--- |
| **1** | **Umaria** | `[Confirmed — Detailed Spec]` | Close-range wood weapon + nature magic (healing & crowd control) | Idle (12f) & Walking (8f) pixel-art strips (`64×96`) | **Active** on `Player/Visual` in `Prototype.unity` (Idle & Walking @ 12 FPS). |
| **2** | *Unnamed Ranged Character* | `[Concept in Progress]` | **Shooter / ranged attacks & skills** | None in repo yet | Not started. |
| **3** | *Unnamed Character #3* | `[Concept in Progress]` | `[Unresolved]` | None in repo yet | Not started. |
| **4** | *Unnamed Character #4* | `[Concept in Progress]` | `[Unresolved]` | None in repo yet | Not started. |

---

## Playable Character 1 — Umaria

> **Rule:** The original Umaria artwork is the ultimate visual reference. Do not redesign her from scratch, discard existing artwork, alter her weapon/visual identity without approval, or replace her living-nature identity with a generic "forest elf" archetype.

### Confirmed Design Decisions
- **Name:** Umaria
- **Personality:** Friendly.
- **Core Identity:** Nature, biological life, and organic energy.
- **World & Environment:** Belongs to a lush, nature-oriented living world where **tree-like structures serve as homes**. Her visual design, attack effects, animations, and environmental interactions reinforce this connection.
- **Perspective & Silhouette:** Slightly angled **three-quarter view**. Preserve her character proportions, silhouette, weapon proportions, hair shape, clothing details, and combat readability.
- **Visual Characteristics (current working concept verified against `Umaria Base Idle_2.png` and `umaria_walking.png`):**
  - Light-blond hair (with organic/leafy detail).
  - Green eyes.
  - Leaf-themed clothing (layered green leaf bodice/skirt, brown boots).
  - A unique **wood-based weapon** (long branch/staff-like form) integral to her identity.
  - Natural, organic appearance connected to her environment; default sprite faces **right**.
  - **Planned Visual Evolution `[Creator Note — 2026-12-22]`:** The current human-featured Umaria sprite is working concept art and is planned to evolve into a **plant-based humanoid character** in the future while preserving her core organic/nature identity and animations.
- **Locomotion Design:**
  - **Separate Walk and Run states**, with **Running as her default ground movement** (Walking is a separate slower/contextual state).
- **Combat Identity & Abilities:**
  - Close-range physical combat with her wood-based weapon + **magic-nature based abilities**.
  - Ability themes: **Healing** and **Crowd Control (CC)** (not a shooter/ranged gun archetype—shooter mechanics belong to another playable character).
  - Ground attacks chain as a **timed combo**.
  - **Green organic visual energy effects**, built as a **mix of hand-drawn pixel-art sprite overlays (kept on a separate layer whenever practical) and Unity 2D particles**.
- **Planned Basic Attack Animation (6-Frame Horizontal Attack):**
  1. **Frame 1:** Preparation
  2. **Frame 2:** Weapon movement begins
  3. **Frame 3:** Swing progression
  4. **Frame 4:** Impact
  5. **Frame 5:** Attack completion
  6. **Frame 6:** Recovery
- **Walking Animation Specification:**
  - **8 frames**, `64 × 96` px cells, **12 FPS**, loop duration **`~0.67s`** (`0.6666667s`), movement speed `5`.
- **Other Planned Animation States:** Idle, Run (default movement), Jump, Attack (timed combo / 6-frame basic), Nature-Magic / Healing / CC casts, Hurt, Death.
- **Art & Export Workflow:**
  - Hand-drawn pixel-art workflow (**Krita** and **Aseprite**).
  - Horizontal PNG strip, Trim disabled, No spacing, `64 × 96` slicing, Sprite Mode: Multiple, Filter Mode: Point, Compression: None.

### Previous Concepts / Early Explorations *(Not Finalized Canon)*
- An earlier design exploration considered visually exposing or channeling nature energy directly through her body during combat presentation. Keep marked as an exploratory concept to compare against her original artwork until explicitly confirmed.

### Umaria Project Asset Audit (Exact File Paths)

| Category | Status | Exact Path(s) & Notes |
| :--- | :--- | :--- |
| **Idle Sprite Strip** | **Confirmed / Active** | `Assets/_Project/Animations/Umaria_Idle/Umaria Base Idle_2.png` (`768×96`, 12 frames @ `64×96`, Point, None, PPU=100). |
| **Idle Sprite Duplicate** | **Present (Unused)** | `Assets/_Project/Animations/Umaria_Idle/Umaria Base Idle_2 1.png` (identical 4,151-byte copy; preserved untouched). |
| **Idle Animation Clip** | **Confirmed / Active** | `Assets/_Project/Animations/Umaria_Idle/Umaria Idle Animation.anim` (12 frames @ 12 FPS, `1.0s` loop). |
| **Walking Sprite Strip** | **Confirmed / Active (Untracked)** | `Assets/_Project/Animations/Umaria_Walking/umaria_walking.png` (`512×96`, 8 frames @ `64×96`, Point, None, PPU=100). |
| **Walking Alternate Crop** | **Present (Unused, Untracked)** | `Assets/_Project/Animations/umaria_walkin.png` (`384×70`, 8 trimmed frames; Point, None). |
| **Walking Animation Clip** | **Confirmed / Active (Fixed in M0)** | `Assets/_Project/Animations/Umaria_Walking/Umaria_Walking_Animation.anim` (all 8 frames `umaria_walking_0..7` @ **12 FPS**, `0.6666667s` loop). |
| **Animator Controller (Active)** | **Active (Modified)** | `Assets/_Project/Animations/Umaria_Idle.controller` (attached to `Player/Visual` in `Prototype.unity`). |
| **Animator Controller (Secondary)** | **Present (Unused)** | `Assets/_Project/Animations/Umaria_Idle/Umaria Base Idle_2_0.controller` (single Idle state). |
| **Placeholder Clips (Preserved)** | **Present (0 curves)** | `Assets/_Project/Animations/Umaria_Idle.anim`, `Assets/_Project/Animations/Umaria_Idle/UmriaCartCurt.anim`, `Assets/_Project/Animations/Umaria_Walking.anim` (kept for recreation). |
| **Aseprite / Krita Source Files** | **Not Inside Unity Repo** | 0 `.ase`/`.aseprite`/`.kra` files currently inside `C:\Users\MUSTAFA\Desktop\Coelethe\Coelethe` (`com.unity.2d.aseprite` `6.0.0` is installed and ready). |
| **Running Sprite Strip** | **Created (Ready for Unity Slice)** | `Assets/_Project/Animations/Umaria_Run/Umaria_Run.png` (`512×96`, 8 frames @ `64×96`, transparent PNG, exact 17-color Umaria palette). |
| **Jump Sprite Strip** | **Created (Ready for Unity Slice)** | `Assets/_Project/Animations/Umaria_Jump/Umaria_Jump.png` (`384×96`, 6 frames @ `64×96`: Crouch, Launch, Rise, Apex, Fall, Land). |
| **Attack Sprite Strip (6f)** | **Created (Ready for Unity Slice)** | `Assets/_Project/Animations/Umaria_Attack/Umaria_Attack.png` (`384×96`, 6 frames @ `64×96`: Preparation, Movement Begins, Swing Progression, Impact, Completion, Recovery). |
| **Attack Nature-Energy VFX Strip** | **Created (Separate Layer)** | `Assets/_Project/Animations/Umaria_Attack/Umaria_Attack_VFX.png` (`384×96`, 6 frames @ `64×96`, green organic energy slash + leaves aligned 1:1 with `Umaria_Attack.png`). |
| **Ability / Hurt / Death Clips** | **Missing** | Healing/CC cast, Hurt, and Death clips still to be created. |
| **Character Prefab** | **Missing** | `Assets/_Project/Prefabs/Player/` is empty; `Player` currently exists only in `Prototype.unity`. |
| **Separate Weapon & Nature-Energy VFX Assets** | **Missing** | Weapon is baked into current sprites; green organic pixel-art VFX overlays + Unity 2D particles to be created. |

---

## Playable Character 2 — Unnamed Ranged / Shooter Character `[Concept in Progress]`

### Confirmed Information
- Holds the game's **shooter / ranged attack and skill mechanics** (distinct from Umaria's close-range + nature-magic kit).
- Name, visual silhouette, personality, and specific ranged abilities are in early concept phase (`[Unresolved]`).

---

## Playable Characters 3 & 4 `[Concept in Progress]`

- Concepts exist in creator notes; names, personalities (forming part of the 4-way personality spectrum for the opening questionnaire), weapons, combat kits, and visuals remain `[Unresolved]` until documented by the creator.

---

## Retired / Non-Canon Early Placeholders

### Dual-Dagger Filler Character (`Assets/_Project/Art/Coelethe.png`) — `[RETIRED FILLER]`
- **Status:** Confirmed by creator as an **early filler/placeholder for Umaria only**—**NOT** a canon playable character or protagonist.
- **Existing Files (Preserved Untouched):** `Assets/_Project/Art/Coelethe.png` (labeled concept sheet), plus legacy clips `Assets/_Project/Animations/Player_Idle.anim` (6 missing GUIDs) and `Assets/_Project/Animations/Player_Run.anim` (8 missing GUIDs).

### Bandits - Pixel Art Pack — `[REMOVED PLACEHOLDER]`
- Third-party `LightBandit` / `HeavyBandit` sprites and controllers added in commit `1eef5ea` and deleted in commit `30bfc4d`.

---

## Enemies (Non-Playable)

### Slime (`Enemy_Basic`) — `[Confirmed Prototype Enemy]`
- **Sprite Sheet:** `Assets/_Project/Art/Characters/slime/enemy_Slime.png` (`288×32`, 9 frames @ `32×32`, Point, Compression: None).
- **Prefab:** `Assets/_Project/Prefabs/Enemy_Basic.prefab` (synced scale/collider in M0; `EnemyAI` auto-targets player via `FindAnyObjectByType<PlayerMovement>()`). Static frame 0 currently; needs AnimationClip.
