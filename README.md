# XR4 – VR Target Shooting

An individual academic project developed in class using Unity, C# and the Meta XR SDK.

## Overview

A virtual reality target-shooting prototype controlled with VR controllers. The project builds on controller input and adds shooting mechanics, target spawning, collision handling and score tracking.

## Implemented features

- **VR controller input:** maps controller triggers and grips to gameplay actions.
- **Shooting system:** instantiates projectiles and applies an impulse force.
- **Haptic feedback:** triggers controller vibration when shooting.
- **Audio:** plays a shooting sound and allows ambient audio to be muted.
- **Target spawning:** creates targets at randomly selected spawn points on a repeating interval.
- **Collision and scoring:** detects projectile hits, removes targets and updates the score.
- **Laser pointer:** uses a LineRenderer and physics raycast to display a pointing beam.
- **Lighting controls:** toggles scene lights using controller grips.

## Technologies

- Unity 6.0.67f1
- C#
- Meta XR SDK / OVRInput
- Unity Physics and Rigidbody
- LineRenderer and Raycast
- TextMeshPro
- Unity Audio

## Main scripts

| Script | Responsibility |
|---|---|
| `GameInputController.cs` | Maps VR controller inputs to game actions |
| `ShootController.cs` | Spawns projectiles, plays audio and triggers haptics |
| `BulletCollision.cs` | Handles projectile collisions and target hits |
| `TargetSpawner.cs` | Spawns targets at random locations |
| `GameManager.cs` | Tracks and displays the score |
| `LaserPointer.cs` | Renders a laser pointer using a raycast |
| `LightController.cs` | Toggles scene lights from controller input |

## Project context

Individual academic project developed by Yeray Fernandez in class. The code and project structure have been reviewed, but the project has not been recently re-tested in a VR headset.

## Repository

[View the XR4 source code](https://github.com/yerayfjheaky/xr4yferjim470)
