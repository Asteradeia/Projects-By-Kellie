# Vault Fever

A text-based card battle adventure game set in a post-apocalyptic vault. Inspired by Inscryption, this is a minimum viable game prototype featuring turn-based card combat and exploration.

## Features

### Core Gameplay
- **Card Battle System**: Turn-based combat with attack, health, and energy mechanics
- **Deck Management**: Draw cards, shuffle, and manage discard pile
- **Room Exploration**: Navigate through connected vault rooms
- **Enemy AI**: Simple but effective combat opponents
- **Save/Load System**: Preserve your progress with JSON saves

### Game Content
- 8 unique player cards with varying stats
- 5 interconnected vault rooms
- 3 enemy types with unique decks
- Post-apocalyptic theme and atmosphere

## How to Play

### Building and Running
```bash
cd VaultFever
dotnet build
dotnet run
```

### Game Controls
During exploration:
1. View connected rooms
2. Move to another room
3. View inventory
4. Save game
5. Quit

During combat:
- Select cards from your hand to play (costs energy)
- Each card has Attack, Health, and Cost stats
- Defeat enemies to clear rooms and progress

### Game Flow
1. Start in the Vault Entrance
2. Explore connected rooms
3. Fight enemies in Combat rooms
4. Reach and clear the Control Center to win
5. Save your progress at any time

## Project Structure

```
/VaultFever
├── Card.cs           - Card definition with stats
├── Deck.cs           - Deck management (draw, shuffle, discard)
├── Player.cs         - Player stats, hand, inventory
├── Room.cs           - Room types and connections
├── CombatSystem.cs   - Combat logic and enemy AI
├── GameState.cs      - Game state management
├── SaveSystem.cs     - JSON save/load functionality
├── GameManager.cs    - Main game loop and logic
├── Program.cs        - Entry point
└── README.md         - This file
```

## Game Mechanics

### Energy System
- Players start each turn with 3 energy
- Cards cost energy to play
- Plan your turns carefully!

### Combat
- Draw 5 cards at combat start
- Draw 1 card per turn
- Play cards to attack the enemy
- Enemy plays cards each turn
- First to reach 0 health loses

### Rooms
- **Safe**: No combat, safe to explore
- **Combat**: Must defeat enemy to clear
- **Puzzle**: (Not yet implemented)

## Future Enhancements

This is an MVP. Future versions could include:
- Card abilities and special effects
- More complex puzzle rooms
- Dialogue system
- Multiple save slots
- Enhanced UI
- More cards and enemies
- Boss battles
- Card upgrades

## Technical Details

- **Language**: C# 10
- **Framework**: .NET 10
- **Architecture**: Object-oriented with clear separation of concerns
- **Save Format**: JSON for easy debugging and editing

## License

This is a personal project by Kellie.
