# Quick Start Guide - Vault Fever

This guide will help you understand and run the Vault Fever game systems.

## Prerequisites

- .NET 6.0 SDK or later
- Any C# IDE (Visual Studio, VS Code, Rider) or command line

## Building the Project

```bash
cd VaultFever
dotnet restore
dotnet build
```

## Project Structure

```
VaultFever/
├── Core/           - Event system and game manager
├── Cards/          - Card battle system
├── World/          - Vault navigation and rooms
├── Puzzles/        - Puzzle framework
├── Dialogue/       - NPC dialogue system
├── Player/         - Player character and inventory
├── Saves/          - Save/load system
└── Examples/       - Usage examples
```

## Running the Example

The `GameExample.cs` file demonstrates all systems working together. While this is a library project, you can create a console application to run it:

### Option 1: Create a Console App

1. Create a new console project:
```bash
dotnet new console -n VaultFeverDemo
cd VaultFeverDemo
```

2. Add reference to VaultFever:
```bash
dotnet add reference ../VaultFever/VaultFever.csproj
```

3. In `Program.cs`:
```csharp
using VaultFever.Examples;

GameExample.RunExample();
```

4. Run:
```bash
dotnet run
```

### Option 2: Integration with Unity

1. Copy all `.cs` files to your Unity project's `Assets/Scripts/` folder
2. Replace `System.Numerics.Vector3` with `UnityEngine.Vector3` in:
   - `Room.cs`
   - `InteractableObject.cs`
   - `VaultNavigator.cs`
3. Create MonoBehaviour wrappers for the managers
4. Use the systems in your Unity game logic

## Basic Usage Examples

### Initialize the Game

```csharp
using VaultFever.Core;

var game = GameManager.Instance;
game.Initialize();
game.StartNewGame(Difficulty.Normal);
```

### Card Combat

```csharp
using VaultFever.Cards;

// Create player and enemy decks
var combat = new CombatSystem(playerDeck, enemyDeck);
combat.StartCombat();

// Play a card
combat.PlayCard(selectedCard, targetIndex);
combat.ExecuteCombat();
combat.EndTurn();
```

### Room Navigation

```csharp
using VaultFever.World;

var navigator = new VaultNavigator();
navigator.InitializeVault();

// Move through rooms
navigator.Move("north");

// Interact with objects
var room = navigator.CurrentRoom;
var obj = room.FindObject("terminal");
obj?.Interact();
```

### Puzzle Solving

```csharp
using VaultFever.Puzzles;

// Code lock
var puzzle = new CodeLockPuzzle("safe", "Safe Lock", 
    "Enter the code", "1234", PuzzleDifficulty.Medium);

if (puzzle.Attempt("1234")) {
    Console.WriteLine("Puzzle solved!");
}

// Item combination
var itemPuzzle = new ItemCombinationPuzzle("craft", "Crafting",
    "Combine items", new List<string> { "item1", "item2" }, "result");

itemPuzzle.AddItem("item1");
itemPuzzle.AddItem("item2");
itemPuzzle.AttemptSolution();
```

### Dialogue

```csharp
using VaultFever.Dialogue;

var manager = new DialogueManager();
var npc = new NPC("id", "NPC Name", "Description", "startNode");

manager.StartDialogue(npc);
manager.ChooseOption(0);
```

### Save/Load

```csharp
using VaultFever.Saves;

var saveSystem = new SaveSystem();

// Save
var gameState = new GameState {
    Player = player,
    Navigator = navigator
};
saveSystem.SaveGame(gameState, slot: 1);

// Load
var loaded = saveSystem.LoadGame(slot: 1);
```

## Event System

Subscribe to game events for reactive programming:

```csharp
EventSystem.Instance.Subscribe(GameEventType.CombatStart, (evt) => {
    Console.WriteLine("Combat started!");
});

EventSystem.Instance.Subscribe(GameEventType.PuzzleSolved, (evt) => {
    var puzzle = evt.Data as BasePuzzle;
    Console.WriteLine($"Solved: {puzzle.Name}");
});
```

## Creating Custom Content

### Custom Cards

```csharp
var card = new Card("id", "Name", "Description", 
    attack: 3, health: 2, cost: 2, CardRarity.Rare);
card.Abilities.Add(CardAbility.Poison);
deck.AddCard(card);
```

### Custom Puzzles

```csharp
public class MyPuzzle : BasePuzzle {
    protected override bool CheckSolution(string solution) {
        // Your puzzle logic
        return solution == "correct answer";
    }
}
```

### Custom Rooms

```csharp
var room = new Room("id", "Name", "Description", 
    RoomType.Combat, new Vector3(0, 0, 0));

room.AddConnection("north", "other_room_id");
room.AddObject(new InteractableObject("obj_id", "Name", 
    "Description", ObjectType.Container, new Vector3(0, 0, 0)));

navigator.AddRoom(room);
```

## Tips

1. **Event-Driven Design**: Use the EventSystem to communicate between systems
2. **Modular Architecture**: Each system is independent and can be used separately
3. **Extensibility**: Extend base classes (BasePuzzle, Card, etc.) for custom behavior
4. **Save Often**: Use the save system to persist game state
5. **Example Cards**: Check Player.cs for starter deck examples

## Common Patterns

### Game Loop

```csharp
void Update(float deltaTime) {
    GameManager.Instance.Update(deltaTime);
    
    // Process player input
    // Update UI
    // Check win/lose conditions
}
```

### Combat Loop

```csharp
while (combat.Result == CombatResult.Ongoing) {
    if (combat.IsPlayerTurn) {
        // Player chooses card
        combat.PlayCard(card);
    }
    combat.ExecuteCombat();
    combat.EndTurn();
}
```

### Exploration Loop

```csharp
while (exploring) {
    var room = navigator.CurrentRoom;
    
    // Show room info
    // Get player input
    
    if (playerWantsToMove) {
        navigator.Move(direction);
    } else if (playerWantsToInteract) {
        var obj = room.FindObject(objectId);
        obj?.Interact();
    }
}
```

## Next Steps

1. Review the comprehensive README.md for detailed documentation
2. Explore the Examples/GameExample.cs for working code
3. Check XML documentation comments in each class
4. Start integrating with your chosen game engine
5. Extend the systems for your specific game needs

## Support

For questions or issues:
- Review the main README.md
- Check XML documentation in source files
- Examine the GameExample.cs demonstrations

Happy game development! 🎮
