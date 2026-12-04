# Dead Air

Dead Air is a 2D top-down survival roguelike game where the player must escape a toxic environment while managing their toxicity level, searching for antidotes, and avoiding hostile creatures.

## Objective

Explore the environment, find antidotes, locate the Escape Point, and obtain the required item to activate it. Once activated, survive long enough to complete the escape process.

The player loses when their toxicity reaches its maximum limit.

## Gameplay

The game consists of four stages, each introducing a different challenge.

- Stage 1: Explore the environment and learn the basic interaction mechanics.
- Stage 2: Toxic air is introduced. The player must monitor their toxicity level and search for antidotes.
- Stage 3: An enemy begins roaming the environment and chases the player when approached. The player must also find a required item for the final escape.
- Stage 4: The enemy continuously chases the player. The player must interact with the Escape Point for 30 seconds while avoiding the enemy.

## Core Mechanics

### Toxicity

Toxicity represents the player's tolerance to the poisonous air. It continuously increases when exposed to toxic air.

As toxicity increases:
- Movement speed decreases.
- Vision becomes increasingly restricted.
- The screen gradually darkens around the edges.

If toxicity reaches 100%, the player loses.

### Sprint

Holding Left Shift allows the player to move 1.5 times faster. However, sprinting also doubles the rate of toxicity accumulation.

### Antidote

Antidotes can be found by searching objects throughout the environment.

- Instantly neutralizes toxicity.
- Provides temporary immunity to toxicity.
- Maximum inventory capacity is 5.
- Has a 20% chance of being found when searching.

Antidotes are limited, so players must manage their usage carefully.

### Enemy

The enemy cannot be defeated and must be avoided.

In Stage 3, it roams around the environment and chases the player when they enter its detection range. It eventually stops chasing when the player gets far enough away.

In Stage 4, it continuously pursues the player and can severely increase toxicity upon contact.

### Escape Point

The player must obtain a required item in Stage 3 before interacting with the Escape Point.

The final interaction takes 30 seconds to complete. The player must avoid the pursuing enemy and manage toxicity during this process.

## Controls

- WASD / Arrow Keys: Move
- Left Mouse Button: Select and interact with objects within range
- Hold Left Shift: Sprint
- Mouse Wheel: Zoom in / out

## How to Play

1. Download or clone this repository.
2. Open the Build folder.
3. Run the Dead Air executable (.exe).
4. The game is ready to play.

No additional installation or configuration is required.

## Technical Information

- Engine: Unity 6000.0.75f1
- Genre: 2D Top-Down Survival
- Programming Language: C#
- Target Platform: Windows

## Technical Design

### Game State and Stage Management

The game uses a single Unity scene for all four stages. Stage progression is managed by a dedicated StageManager rather than loading separate scenes.

GameState manages the overall game lifecycle, including Standby, Playing, Stopped, Win, and Lose. It uses a centralized event system to notify other components when the game state changes.

Each system manages its own reset behavior by listening to these events. This avoids having one central reset function responsible for every gameplay component.

### Component-Based Architecture

Gameplay responsibilities are separated into individual components. For example, ToxicityController manages toxicity, AntidoteInventory handles antidote storage, and EscapePointController manages the final escape interaction.

StageManager coordinates stage progression by listening to events from other gameplay systems.

This keeps individual components focused on their responsibilities and makes them easier to modify independently.

### Event-Driven Communication

C# events are used to communicate important changes between components.

For example, ToxicityController broadcasts toxicity changes through an event. The UI, movement effects, and vision effects subscribe to it and update accordingly.

This allows new effects to be added without modifying the main toxicity logic.

### Interaction System

Interactable objects share a common IInteractable interface, allowing the player to interact with different object types through the same system.

The player uses mouse-based raycasting to select objects and checks whether they are within interaction range.

InteractionProgressHandler manages timed interactions, including searching objects and activating the Escape Point. Interactions are interrupted if the player moves out of range or releases the interaction button.

### Procedural Object Placement

TilemapPositionProvider retrieves available world positions from the grass Tilemap and tracks occupied positions.

SearchableObjectSpawner uses these positions to generate objects randomly while preventing overlapping spawns.

Each run generates:
- 50 empty searchable objects.
- 30 searchable objects containing miscellaneous items.
- 20 searchable objects containing Antidotes.

The Quest Item and Escape Point are generated separately when their respective stages are reached.

### Enemy Behaviour

Enemies have two behaviour modes:

- Roaming: Enemies move around the environment and begin chasing when the player enters their detection range. They stop chasing when the player moves sufficiently far away.
- Always Chase: Enemies continuously pursue the player. This mode is activated in Stage 4.

Enemy behaviour is implemented using Unity components and custom C# logic without an external AI framework.

## Assets & Credits

Visual assets used in this project:

- Pixel Art Top Down - Basic by Cainos (Free Version)

The asset is used for visual purposes only.

## Development

Developed individually as part of the Bumi Studio Technical Test.

Development time: Approximately 6–7 days.

All gameplay programming, mechanics, and integration were implemented independently.

## Future Improvements

Given more development time, I would like to expand the game with:

- Environment walls and improved level layout to create better navigation paths toward objectives.
- Sound effects and background music, which are not currently implemented.
- A minimap to help players navigate the environment.
- More useful items, such as a map revealing the Escape Point location.
- Interactive encounters and environmental events.
- A scoring system that rewards players for searching, even when no items are found. Scores could be saved and exchanged for useful items.
- A more complete main menu.
- A Challenge Mode with higher difficulty, more objectives, and additional enemies with different behaviours.
- Improved enemy AI with more natural movement and less overlapping during pursuit.

## Known Issues

- Gameplay balancing has not been extensively tested. Values such as Antidote drop rates, player movement speed, enemy movement speed, and toxicity accumulation rates may need further adjustments based on playtesting.
- A memory leak warning appears in the Unity Editor when entering Play Mode. The warning originates from a ComputeBuffer allocation in Unity's 2D Animation package (GpuDeformationSystem). Its impact on the standalone build has not been verified.
- Some gameplay bugs may still be present.