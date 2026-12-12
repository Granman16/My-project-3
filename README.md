Abandon Station

A third-person sci-fi horror game made in Unity. You move through a derelict facility and its sewers, collecting keycards, using computer terminals, avoiding hazards and escaping enemies that hunt you.

>Your goal is now to find out what happened and escape the station by traveling through the Med Bay and sewer to reach the Main hangar.

## Features
- **Third-person platforming:** physics-based movement, an optional double jump and a follow camera
- **Enemy AI:** NavMesh enemies that patrol, spot you with a field of view and line of sight, chase you and attack
- **Health system:** a persistent `GameManager` keeps your health (30 HP) and inventory between scenes
- **Interactables:** items to pick up (keycards), machines, and computer terminals with their own UI
- **Hazards:** gates that move or flash, objects that hurt you, and repeating timed traps
- **Portals:** move you to the next level, and need the right keycard
- **Jumpscares:** a full-screen video plays, then you go back to the main menu

## Controls
| Action   | Keyboard / Mouse |
|----------|------------------|
| Move     | WASD / arrow keys | 
| Jump     | Space            | 
| Interact | E                | 
| Pause    | Backspace        | 

## Levels
| Scene         | Path                         |
|---------------|------------------------------|
| Main menu     | `Assets/Scenes/MainMenu.unity` |
| Level 1       | `Assets/Scenes/level1.unity`   |
| Level 2       | `Assets/Scenes/level2.unity`   |
| Level 3 (sewers) | `Assets/Scenes/Level 3.unity` |

## Getting started
1. Install **Unity 6000.3.24f1** with Unity Hub.
2. Clone the repo:
   git clone https://github.com/Granman16/My-project-3.git
3. In Unity Hub, choose **Add → Add project from disk** and pick the cloned folder.
4. Open `Assets/Scenes/MainMenu.unity` and press **Play**.

## Built with
- Unity 6 with the Universal Render Pipeline (URP 17.3)
- Input System 1.20
- AI Navigation (NavMesh) 2.0
- TextMesh Pro, Timeline

## Project structure
Assets/
├── CustomScripts/   # Gameplay code (player, enemies, UI, interactables)
├── Scenes/          # Main menu and levels
├── Level3/, level2/ # Level-specific assets
├── Prefabs/         # Reusable game objects
└── Materials/       # Custom materials

## Third-party assets
- Modular SciFi MegaKit [Pro]
- Sci-Fi Essentials Kit [Standard]
- Stylized Astronaut
- Tensori Skinless Zombie
- Low Poly Mannequin
- Real Stars Skybox

## Team
- [Grant Simmons / Level Design /Programming / UI Design ]
- [Rowan Hansen / Level Design /Programming]
