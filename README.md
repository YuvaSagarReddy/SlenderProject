# SlenderBulletsV2

A Unity-based survival horror game inspired by Slender Man, featuring a first-person perspective with flashlight mechanics, enemy AI, and collectible pages. Created for a group class project. 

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


---

**Enjoy the horror experience!** 🎃👻
