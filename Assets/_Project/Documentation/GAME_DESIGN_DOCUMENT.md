# COELETHE — Game Design Document (GDD)

> **Status:** Living Document (Updated with Creator-Confirmed Canon on 2026-12-22)  
> **Project Engine:** Unity 6 (`6000.6.6f1`), URP 2D  
> **Genre:** 2D Pixel-Art Action Platformer (Platforming, Hack-and-Slash Melee, Ranged/Shooter Mechanics, Character-Driven Introspective Adventure)

---

## 1. High-Level Vision & Identity

**Confirmed Creative Direction:**
- **Coelethe** is a 2D pixel-art action platformer combining responsive platforming, timed-combo melee combat, character-specific ranged/shooter mechanics, and character-driven gameplay.
- The game revolves around **psychological and introspective themes**: the inner self, personal struggles, identity, and the relationship between different aspects of being.
- **There is no single fixed main protagonist.** Instead, the game features an ensemble of **four (4) playable characters**, each tied to distinct personality traits, abilities, and introspective arcs.
- Atmosphere, pixel-art detail, and narrative cohesion are foundational—mechanics and environments exist to serve the emotional and psychological journey.

---

## 2. Narrative Structure, Opening Choice & Replayability

### Confirmed Narrative Pillars
- **Opening Introspective Questionnaire (Character Selection):**
  - At the start of a playthrough, the game asks the player a series of introspective questions.
  - Based on the player's answers, the game assigns the player to **start with the character whose personality is the opposite of the player's own**.
- **Multi-Playthrough Discovery:**
  - The deeper introspective themes of each character are unlocked across **different playthroughs**, primarily driven by the choices made at the start of the game.
  - Throughout the game, players also uncover character-specific stories and personality traits across different stages.
- **Character Unlocks & Mid-Fight Switching:**
  - The remaining playable characters unlock at different stages of the story.
  - **Character switching is dynamic and narrative-linked:**
    - Earlier/contextually, switching occurs **according to the lore**.
    - **Later in the game**, switching becomes **unpredictable** and can occur **mid-combat within the same fighting scene**—reinforcing the psychological/identity themes directly through gameplay.
- **Storytelling Methods (Stage-Dependent):**
  - Dialogue boxes
  - Short cutscenes
  - Environmental storytelling

### Unresolved Design Questions `[Unresolved]`
- Exact question list and personality-mapping logic for the opening questionnaire.
- Exact narrative rules governing when unpredictable mid-fight switching triggers (e.g., boss phases, emotional triggers, timers, or combat thresholds).
- Specific lore and world details for Characters #2, #3, and #4.

---

## 3. World & Level Structure

### Confirmed Design
- **Hybrid Level Structure:** Primarily **handcrafted stages/chapters**, interwoven with **some Metroidvania-style interconnected areas**.
- **Environmental Identity:** Detailed pixel-art worlds matching each character's thematic roots (e.g., Umaria's lush living world where tree-like structures serve as homes).

### Unresolved Design Questions `[Unresolved]`
- Total number of planned chapters/stages and which areas use Metroidvania-style backtracking/ability gates.
- Checkpoint, healing, and save-slot architecture (especially across multiple playthroughs).

---

## 4. Core Gameplay Loop

### Currently Implemented Prototype Loop `[Confirmed in Prototype.unity]`
1. Player spawns on stone platforms (`Platform_Stone_01`) inside `Prototype.unity` using Umaria's sprites.
2. Player traverses platforms with acceleration/deceleration, coyote time, jump buffering, variable jump height, and heavier fall gravity (`PlayerMovement`).
3. Enemies (`Enemy_Basic`, Slime) chase within horizontal detection range (`6f`) and deal periodic contact damage (`EnemyContactDamage`).
4. Player performs melee attacks (`PlayerAttack` + `SwordHitbox`, currently using a fallback timed window until Umaria's 6-frame attack animation is wired).
5. Player takes damage with invulnerability frames, visual flash/blink, smoothed HUD health bar (`PlayerHealth`), and Game Over / Restart loop (`GameManager`).

### Planned Full Gameplay Loop `[Confirmed Target]`
1. **Start of Playthrough:** Complete opening introspective questions → start with the opposite-personality character.
2. **Explore & Progress:** Navigate handcrafted chapters and Metroidvania-style zones, absorbing story via dialogue boxes, short cutscenes, and environmental storytelling.
3. **Combat:** Chain timed ground melee combos, weave character-specific magic/healing/CC (e.g., Umaria) or ranged/shooter skills (dedicated ranged character), and adapt to lore-driven and later **unpredictable mid-fight character switches**.
4. **Unlock & Replay:** Unlock the other characters across story milestones; replay with different opening choices to explore each character's introspective arc.

---

## 5. Movement & Combat Mechanics

### Movement `[Confirmed]`
- **Separate Walk and Run states**, with **Running as the default locomotion** (and Walking as a distinct slower/contextual movement).
- Platforming responsiveness includes acceleration/deceleration, coyote time (`0.12s`), jump buffering (`0.12s`), variable jump height, and fall gravity multiplier (`2x`).

### Combat `[Confirmed]`
- **Ground Attacks:** Chained as a **timed combo** (timing windows between attacks advance the combo sequence).
- **Character-Differentiated Combat Kits:**
  - **Umaria:** Wood-based weapon (branch/staff-like); close-range physical combat combined with **magic/nature-based abilities**, primarily **healing and crowd-control themed**, with green organic VFX (mixed hand-drawn pixel-art overlays + Unity 2D particles).
  - **Ranged / Shooter Character (Unnamed):** Carries the game's **shooter / ranged attack and skill mechanics** (shooter mechanics are **not** tied to Umaria).
  - **Characters #3 & #4:** Distinct combat kits currently in concept phase.
- **Mid-Combat Switching Requirement:** Combat architecture must support instant, seamless character transitions mid-fight without breaking enemy AI targets, camera follow, HP/status state, or active hitboxes.

### Unresolved Design Questions `[Unresolved]`
- Shared vs. per-character HP/resource pools during mid-fight switches.
- Exact combo hit count and air-attack rules per character.
- Combat feel parameters: knockback, hitstop, screen shake, and enemy stagger rules.

---

## 6. Art & Technical Pixel Standard

### Confirmed Art Direction
- **Style:** Detailed 2D Pixel Art for characters, NPCs, and environments.
- **Authoring Tools:** Hand-drawn workflow using **Krita** and **Aseprite**.
- **Unity Import Standard:**
  - `Texture Type`: Sprite (2D and UI)
  - `Sprite Mode`: Multiple (for strips/sheets)
  - `Filter Mode`: Point
  - `Compression`: None
  - Horizontal strips with Trim disabled and no spacing (`64×96` for Umaria).
- **Recommended Project-Wide Pixels Per Unit (`PPU`):** **`PPU = 32`** (adopted as technical recommendation for detailed characters, NPCs, and environments—see `TECHNICAL_ARCHITECTURE.md` for full rationale).

### Audio Direction `[Not Yet Started]`
- `Assets/_Project/Audio/` is currently empty. Music, ambient soundscapes, and combat/UI SFX specifications remain `[Unresolved]`.
