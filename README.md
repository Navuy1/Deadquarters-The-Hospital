# Deadquarters: The Hospital

A top-down 2D survival horror game made in Unity. You wake up inside an abandoned hospital overrun by zombies — navigate through rooms and hallways, scavenge items, and survive.

Made by **Team Deadquarters**.

---

## Gameplay

- Top-down 2D movement with shooting mechanics
- Zombie enemies with persistent health and position across scene transitions
- Inventory and item pickup system
- Blood/damage visual effects on the player
- Settings menu with toggles (e.g. blood effects)
- Full title screen, help screen, and death screen

---

## Running the Project in Unity

### Requirements

- **Unity 6** (version `6000.3.7f1`)
  Download via [Unity Hub](https://unity.com/download). When adding a new editor version, search for `6000.3.7f1`.
- **Universal Render Pipeline (URP)** — included in the project, no separate install needed.

### Steps

1. Clone the repository:
   ```bash
   git clone https://github.com/Navuy1/Deadquarters-The-Hospital.git
   ```

2. Open **Unity Hub**, click **Open**, and select the cloned folder.

3. Unity will import all assets on first open — this may take a few minutes.

4. Once loaded, open the **TitleMenu** scene:
   ```
   Assets/Scenes/TitleMenu.unity
   ```

5. Press **Play** in the Unity Editor to run the game.

> **Note:** The main game music file (`The Hospital.wav`) is 73 MB. GitHub will warn about it but the file is included in the repo and will work normally once cloned.

---

## Project Structure

```
Assets/
├── Scenes/           # All game scenes (TitleMenu, MainGame, Death, Levels/)
├── Scripts/          # Core game logic (player, zombies, items, doors, HUD, scene management)
├── CharacterScripts/ # Character controller, IK leg system, zombie movement
├── CharacterSprites/ # Player and zombie sprites
├── Resources/        # Sounds and music
├── ScriptableObjects/# Data definitions for items and zombies
├── VFX/              # Visual effects (blood, lighting)
├── ShaderGraphs/     # Custom shaders (grime effect)
└── TilePalettes/     # Tilemap assets for level design
```

---

## Technical Highlights

- **Persistent game state** — zombie health, positions, and item states are tracked across scene loads using a `Persistent` singleton, so the world remembers what happened in each room.
- **Inverse kinematics** — custom IK leg system (`TSIK.cs`, `Foot.cs`) drives the player character's leg animations procedurally.
- **Spring-based camera** — smooth camera follow using a custom spring physics implementation (`SpringF.cs`, `SpringVec3.cs`).
- **Scriptable Object architecture** — item and zombie data are defined as ScriptableObjects for easy balancing and extension.
- **Unity Input System** — player input is handled via the new Unity Input System with a custom `PlayerInputHandler`.
