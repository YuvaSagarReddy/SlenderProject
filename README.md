# SlenderBulletsV2

A Unity-based survival horror game inspired by Slender Man, featuring a first-person perspective with flashlight mechanics, enemy AI, and collectible pages.

## 🎮 Game Overview

SlenderBulletsV2 is a horror survival game where players must collect pages scattered throughout a dark forest while avoiding the Slender Man. The game features:

- **First-Person Shooter Mechanics**: Shotgun with limited ammunition
- **Dynamic Lighting System**: Flashlight with realistic physics and flickering effects
- **AI Enemy Behavior**: Slender Man with patrol, chase, and attack states
- **Collectible System**: Pages that provide ammunition and trigger win condition
- **Atmospheric Audio**: Immersive sound effects and ambient music

## 🚀 Features

### Core Gameplay
- **Movement System**: Smooth first-person movement with running, walking, and jumping
- **Weapon System**: Shotgun with spread mechanics, reloading, and ammunition management
- **Flashlight Mechanics**: Realistic flashlight with intensity, range, and flickering effects
- **Head Bob System**: Realistic camera movement during player motion

### AI & Enemy Behavior
- **State Machine**: Patrol, Chase, and Attack states for the Slender Man
- **Dynamic Sight Range**: Adjustable detection range based on player actions
- **Teleportation**: Enemy teleports when shot, creating unpredictable encounters
- **Audio Cues**: Chase sounds and hurt effects for immersive gameplay

### UI & Game Management
- **Main Menu**: Start game, volume settings, and credits
- **In-Game UI**: Ammunition counter, page collection progress, and crosshair
- **Win/Lose Conditions**: Victory when all pages collected, defeat when caught
- **Canvas Management**: Dynamic UI updates and screen effects

## 🛠️ Technical Details

### Unity Version
- **Unity Version**: Compatible with Unity 2022.3 LTS and newer
- **Render Pipeline**: Universal Render Pipeline (URP)
- **Platform**: Windows, Mac, Linux

### Key Components

#### Scripts Overview
- **AIBehavior.cs**: Enemy AI with NavMesh pathfinding and state management
- **FPSController.cs**: First-person movement and camera controls
- **LightFade.cs**: Weapon system with shooting, reloading, and lighting effects
- **CollectCounter.cs**: Page collection tracking and UI updates
- **HeadbobSystem.cs**: Realistic camera movement during player motion
- **WeaponSway.cs**: Weapon sway based on mouse movement
- **WeaponSwitching.cs**: Weapon selection system (Flashlight/Shotgun)
- **CanvasController.cs**: Game state management and UI control
- **MainMenu.cs**: Menu navigation and scene management

#### Audio System
- **Chase Sounds**: Dynamic audio when enemy is pursuing player
- **Weapon Audio**: Shotgun firing, reloading, and dry fire sounds
- **Ambient Audio**: Background music and environmental sounds
- **Collection Audio**: Sound effects for page collection

#### Lighting System
- **Dynamic Flashlight**: Adjustable intensity and range
- **Flickering Effects**: Realistic light flickering for atmosphere
- **Light Decay**: Gradual light fade after shooting
- **Environmental Lighting**: Static lights that activate with page collection

## 🎯 Gameplay Mechanics

### Controls
- **WASD**: Movement
- **Mouse**: Look around
- **Left Shift**: Run
- **Space**: Jump
- **Left Click**: Shoot (when weapon equipped)
- **Right Click**: Lower flashlight
- **R**: Reload weapon
- **Q**: Switch weapons
- **Escape**: Return to main menu

### Objectives
1. **Collect Pages**: Find and collect all scattered pages in the forest
2. **Avoid Slender Man**: Stay out of the enemy's sight and attack range
3. **Manage Resources**: Conserve ammunition and flashlight battery
4. **Survive**: Complete the objective before being caught

### Win/Lose Conditions
- **Victory**: Collect all pages to trigger the win screen
- **Defeat**: Get caught by the Slender Man to trigger the lose screen

## 📁 Project Structure

```
SlenderBulletsV2/
├── Assets/
│   ├── Scripts/           # All C# scripts
│   ├── Materials & Textures/  # Game assets
│   ├── SFX/              # Audio files
│   ├── Prop/             # 3D models and prefabs
│   └── Terrain/          # Environment assets
├── Scenes/               # Unity scenes
└── ProjectSettings/      # Unity project configuration
```

## 🔧 Setup Instructions

### Prerequisites
- Unity 2022.3 LTS or newer
- Visual Studio or Visual Studio Code (recommended)

### Installation
1. Clone or download the project
2. Open Unity Hub
3. Click "Add" and select the project folder
4. Open the project in Unity
5. Navigate to `Scenes/SampleScene.unity`
6. Press Play to start the game

### Build Instructions
1. Go to `File > Build Settings`
2. Add the main scene to the build
3. Select your target platform
4. Click "Build" to create the executable

## 🎨 Customization

### Adjusting Difficulty
- Modify `sightRange` and `attackRange` in `AIBehavior.cs`
- Adjust `teleportDistance` for enemy behavior
- Change `walkPointRange` for patrol patterns

### Audio Settings
- Replace audio clips in the `SFX` folder
- Adjust volume levels in the Audio Manager
- Modify pitch randomization in weapon scripts

### Visual Effects
- Customize lighting parameters in `LightFade.cs`
- Adjust head bob intensity in `HeadbobSystem.cs`
- Modify weapon sway in `WeaponSway.cs`

## 🐛 Known Issues & Fixes

### Recent Bug Fixes
- Fixed class name mismatch in `AIBehavior.cs`
- Resolved duplicate raycast logic in `LightFade.cs`
- Fixed position accumulation bug in `HeadbobSystem.cs`
- Added null reference protection in `PaperCollectionSccript.cs`
- Corrected lighting fade conditions in `LightFade.cs`

### Performance Optimization
- Use object pooling for frequently spawned objects
- Optimize lighting calculations for better performance
- Consider LOD (Level of Detail) for distant objects

## 🤝 Contributing

### Code Style Guidelines
- Use clear, descriptive variable names
- Add comments for complex logic
- Follow Unity C# coding conventions
- Test changes thoroughly before committing

### Adding Features
1. Create feature branch from main
2. Implement changes with proper documentation
3. Test thoroughly in Unity
4. Submit pull request with detailed description

## 📄 License

This project is created for educational purposes. Please respect any third-party assets and their respective licenses.

## 🎮 Credits

- **Game Design**: Survival horror mechanics inspired by Slender Man
- **Audio**: Custom sound effects and ambient music
- **Assets**: Unity Asset Store and custom created materials
- **Development**: Unity 3D with C# scripting

## 📞 Support

For issues, questions, or contributions:
1. Check the known issues section above
2. Review the code comments for implementation details
3. Test in Unity to verify functionality
4. Create detailed bug reports with reproduction steps

---

**Enjoy the horror experience!** 🎃👻
