# Unity Humanoid FBX Loader System

Runtime humanoid character swapping system for Unity — load characters from JSON, swap with fade transitions, and preserve animation states.

## Quick Start

1. **Open Unity** and let scripts compile.
2. Go to **Tools → Character Loader → Create Placeholder Prefabs** to generate test characters.
3. Go to **Tools → Character Loader → Setup Scene** to auto-build the scene hierarchy.
4. Assign an **Animator Controller** to the `CharacterManager` component in the Inspector.
5. Press **Play** and click the character buttons.

## Project Structure

```
Assets/
├── Resources/
│   ├── characters.json              # Character database (editable)
│   └── Characters/                  # Humanoid prefabs go here
├── Scripts/
│   ├── CharacterData.cs             # JSON data model
│   ├── CharacterManager.cs          # Core loader + swap logic
│   ├── CharacterUIManager.cs        # Auto-generates UI buttons
│   └── Editor/
│       └── CharacterLoaderSetup.cs  # One-click scene setup tool
└── Scenes/
```

## Adding a New Character

1. Import FBX → set Rig to **Humanoid** → create prefab in `Resources/Characters/`.
2. Add entry to `characters.json`:

```json
{
  "id": "mage",
  "name": "Mage Character",
  "prefab_path": "Characters/Mage",
  "humanoid": true
}
```

3. Done — a new button appears automatically at runtime.

## Editor Tools (Tools Menu)

| Menu Item | Description |
|---|---|
| **Setup Scene** | Creates SpawnPoint, CharacterManager, Canvas, Panel, and buttons |
| **Create Placeholder Prefabs** | Generates colored capsules as stand-in prefabs for quick testing |
| **Validate Setup** | Checks all prefabs, JSON, and scene references are correctly configured |

## Requirements

- Unity 2020.3+ (LTS recommended)
- All FBX models must use **Humanoid** rig type
- Materials need **Fade** or **Transparent** rendering mode for transitions
- A shared **Animator Controller** for all characters
