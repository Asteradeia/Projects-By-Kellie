# Vault Fever - Game Demonstration

## Starting the Game

```
=== VAULT FEVER ===
A Card Battle Adventure

Game initialized!
```

## Exploration Phase

```
=== EXPLORATION ===
Vault Entrance 
The heavy vault door looms behind you. Rusted signs point deeper into the facility.
Type: Safe

Player [HP: 100/100, Energy: 3/3, Hand: 0 cards]

Options:
1. View connected rooms
2. Move to another room
3. View inventory
4. Save game
5. Quit

Choose action: 1

Connected Rooms:
1. Medical Corridor (Combat)
```

## Entering Combat

```
Choose action: 2
Select room number: 1

You enter the Medical Corridor...

=== COMBAT START ===
Player [HP: 100/100, Energy: 3/3, Hand: 0 cards] vs Feral Ghoul [HP: 30/30]
==================
```

## Combat Turn Example

```
--- YOUR TURN ---
Player [HP: 100/100, Energy: 3/3, Hand: 5 cards]
Feral Ghoul [HP: 30/30]

Your Hand:
1. Security Bot [ATK: 4, HP: 5/5, Cost: 3]
2. Radroach [ATK: 2, HP: 3/3, Cost: 1]
3. Pipe Wrench [ATK: 3, HP: 2/2, Cost: 1]
4. Med-X Injector [ATK: 2, HP: 3/3, Cost: 1]
5. Combat Shotgun [ATK: 6, HP: 2/2, Cost: 3]

6. End Turn
Choose action: 4

You play Med-X Injector!
Feral Ghoul takes 2 damage!

--- YOUR TURN ---
Player [HP: 100/100, Energy: 2/3, Hand: 4 cards]
Feral Ghoul [HP: 28/30]

Your Hand:
1. Security Bot [ATK: 4, HP: 5/5, Cost: 3]
2. Radroach [ATK: 2, HP: 3/3, Cost: 1]
3. Pipe Wrench [ATK: 3, HP: 2/2, Cost: 1]
4. Combat Shotgun [ATK: 6, HP: 2/2, Cost: 3]

5. End Turn
Choose action: 2

You play Radroach!
Feral Ghoul takes 2 damage!

--- YOUR TURN ---
Player [HP: 100/100, Energy: 1/3, Hand: 3 cards]
Feral Ghoul [HP: 26/30]
```

## Features Demonstrated

### ✅ Core Systems Working
- **Room Navigation**: Move between connected rooms
- **Combat System**: Turn-based card battles
- **Card Play Mechanics**: Play multiple cards per turn (energy permitting)
- **Energy System**: 3 energy per turn, cards cost energy
- **Deck Management**: Draw cards, shuffle, discard pile
- **Enemy AI**: Enemies play random cards each turn
- **Health Tracking**: Both player and enemies track HP
- **Inventory System**: Collect items after victories
- **Save/Load**: JSON-based game state persistence

### 🎮 Gameplay Loop
1. **Explore** vault rooms
2. **Enter** combat rooms
3. **Battle** with cards
4. **Defeat** enemies to clear rooms
5. **Collect** rewards
6. **Progress** through the vault
7. **Save** progress anytime

### 📊 Game Content
- **8 Player Cards**: Varying attack, health, and cost
- **5 Vault Rooms**: Including safe zones and combat areas
- **3 Enemy Types**: Each with unique card decks
- **Post-Apocalyptic Theme**: Vault-dwelling setting

## Victory Condition
Clear all combat rooms and reach the Control Center!

## How to Run
```bash
cd VaultFever
dotnet build
dotnet run
```

Enjoy your card battle adventure in the vault!
