# Vault Fever - Post-Apocalyptic Vault Adventure Game

A modular C# game framework combining card battle mechanics with 3D vault exploration and puzzle-solving, inspired by Inscryption. Designed for easy integration with Unity.

## Game Concept

**Vault Fever** is set in a mysterious post-apocalyptic vault where players explore dark corridors, battle enemies using strategic card combat, solve environmental puzzles, and uncover the vault's dark secrets through dialogue with strange inhabitants.

### Core Gameplay Loop
1. **Explore** - Navigate through interconnected vault rooms
2. **Battle** - Engage in turn-based card battles with vault creatures and security systems
3. **Solve** - Crack codes, combine items, and solve puzzles to progress
4. **Discover** - Interact with NPCs and piece together the vault's story
5. **Progress** - Collect cards, upgrade your deck, and unlock new areas

## Architecture Overview

The codebase is organized into modular systems that communicate through an event-driven architecture:

```
VaultFever/
├── Core/                    # Central game systems
│   ├── EventSystem.cs      # Observer pattern event system
│   └── GameManager.cs      # Main game state coordinator
├── Cards/                   # Card battle system
│   ├── Card.cs             # Card data and properties
│   ├── Deck.cs             # Deck management
│   ├── CardEffects.cs      # Card ability implementations
│   └── CombatSystem.cs     # Turn-based combat
├── World/                   # Vault navigation
│   ├── Room.cs             # Room representation
│   ├── VaultNavigator.cs   # Room traversal system
│   └── InteractableObject.cs # Interactive objects
├── Puzzles/                 # Puzzle framework
│   ├── BasePuzzle.cs       # Abstract puzzle base class
│   ├── CodeLockPuzzle.cs   # Numeric code puzzles
│   └── ItemCombinationPuzzle.cs # Item crafting puzzles
├── Dialogue/                # Story and NPC system
│   ├── DialogueNode.cs     # Dialogue tree nodes
│   ├── DialogueManager.cs  # Conversation management
│   └── NPC.cs              # NPC characters
├── Player/                  # Player systems
│   ├── Player.cs           # Player character
│   └── Inventory.cs        # Item management
└── Saves/                   # Persistence
    ├── GameState.cs        # Serializable game state
    └── SaveSystem.cs       # JSON save/load system
```

## System Documentation

### 1. Event System

**Purpose**: Decoupled communication between game systems using the Observer pattern.

**Key Features**:
- Centralized event broadcasting
- Type-safe event categories
- Queued and immediate event processing
- Prevents tight coupling between systems

**Usage Example**:
```csharp
// Subscribe to events
EventSystem.Instance.Subscribe(GameEventType.CombatStart, OnCombatStarted);

// Trigger events
EventSystem.Instance.TriggerEvent(new GameEvent(GameEventType.ItemCollected, "rusty_key"));

// Process queued events (call once per frame/update)
EventSystem.Instance.ProcessEvents();
```

**Event Types**:
- CombatStart, CombatEnd
- RoomEntered
- PuzzleSolved
- ItemCollected
- StoryTrigger
- DialogueStart, DialogueEnd
- PlayerDeath
- GameSaved, GameLoaded

### 2. Card Battle System

**Purpose**: Strategic turn-based card combat with special abilities.

**Key Components**:
- **Card**: Individual card with stats, abilities, and effects
- **Deck**: Manages draw pile, hand, and discard pile
- **CombatSystem**: Handles turn order, card playing, and combat resolution
- **CardEffects**: Implements special abilities (poison, lifesteal, shield, etc.)

**Card Abilities**:
- Poison - Damage over time
- Lifesteal - Heal when dealing damage
- Shield - Reduce incoming damage
- Thorns - Reflect damage
- FirstStrike - Attack first
- Regenerate - Heal over time
- Splash - Area damage
- Stun - Prevent attacks
- Draw - Draw additional cards
- Mutate - Random stat changes

**Combat Flow**:
```csharp
// Initialize combat
var playerDeck = player.Deck;
var enemyDeck = CreateEnemyDeck();
var combat = new CombatSystem(playerDeck, enemyDeck);
combat.StartCombat();

// Player turn
combat.PlayCard(selectedCard, targetIndex);
combat.ExecuteCombat();
combat.EndTurn();

// Check result
if (combat.Result == CombatResult.Victory) {
    // Handle victory
}
```

### 3. Vault Navigation System

**Purpose**: 3D room-based exploration with state tracking.

**Key Features**:
- Graph-based room connections
- 3D positional tracking
- Room state management (locked, visited, cleared)
- Interactive objects in rooms
- Room history for backtracking

**Usage Example**:
```csharp
var navigator = new VaultNavigator();
navigator.InitializeVault();

// Move through rooms
navigator.Move("north");
navigator.Move("east");

// Check current location
var currentRoom = navigator.CurrentRoom;
var availableDirections = navigator.GetAvailableDirections();

// Interact with objects
var terminal = currentRoom.FindObject("terminal_01");
terminal.Interact();
```

**Room Types**:
- Empty - Safe exploration
- Combat - Enemy encounters
- Puzzle - Must solve to progress
- Treasure - Contains loot
- Shop - Trading
- Boss - Major combat
- Story - Narrative events
- Safe - Rest and save points

### 4. Puzzle System

**Purpose**: Extensible puzzle framework for various puzzle types.

**Base Class**: `BasePuzzle`
- State tracking (unsolved, in-progress, solved, failed)
- Attempt limiting
- Hint system
- Event triggers on completion

**Implemented Puzzles**:

**CodeLockPuzzle**:
- Numeric/alphanumeric codes
- Partial match feedback
- Difficulty-based hints
- Attempt limits

```csharp
var puzzle = new CodeLockPuzzle("door_code", "Vault Door", 
    "Enter the 4-digit code", "1984", PuzzleDifficulty.Medium, maxAttempts: 3);

if (puzzle.Attempt("1984")) {
    // Puzzle solved!
}

string hint = puzzle.GetHint();
```

**ItemCombinationPuzzle**:
- Combine items to solve
- Order-sensitive or order-agnostic
- Progressive feedback
- Crafting mechanics

```csharp
var puzzle = new ItemCombinationPuzzle("repair_terminal", "Repair Terminal",
    "Fix the broken terminal", 
    new List<string> { "power_cell", "circuit_board" },
    "working_terminal");

puzzle.AddItem("power_cell");
puzzle.AddItem("circuit_board");
puzzle.AttemptSolution();
```

### 5. Dialogue & Story System

**Purpose**: Branching dialogue trees with consequences.

**Key Components**:
- **DialogueNode**: Individual dialogue lines with choices
- **DialogueChoice**: Player responses with conditions
- **DialogueManager**: Conversation flow control
- **NPC**: Character data and dialogue trees

**Features**:
- Conditional dialogue based on story flags
- Choice consequences
- Flag-based branching
- Action triggers (give items, unlock areas, etc.)
- NPC relationship tracking

**Usage Example**:
```csharp
var dialogueManager = new DialogueManager();
var npc = NPC.CreateExample();

// Start conversation
dialogueManager.StartDialogue(npc);

// Get current dialogue
var currentNode = dialogueManager.CurrentNode;
var choices = dialogueManager.GetAvailableChoices();

// Make choice
dialogueManager.ChooseOption(0);

// Check story flags
if (dialogueManager.GetStoryFlag("overseer_hostile")) {
    // Handle consequences
}
```

### 6. Player System

**Purpose**: Player character state and inventory management.

**PlayerCharacter Features**:
- Health and leveling system
- Experience and progression
- Stats (attack, defense, luck)
- Integrated deck and inventory
- Event callbacks (damaged, healed, level up, death)

**Inventory Features**:
- Item storage with capacity limits
- Stackable and unique items
- Currency management
- Event notifications

**Usage Example**:
```csharp
var player = new PlayerCharacter("Vault Dweller");

// Combat
player.TakeDamage(15);
player.Heal(10);

// Progression
player.AddExperience(50);

// Inventory
player.Inventory.AddItem("rusty_key");
if (player.Inventory.HasItem("rusty_key")) {
    // Use key
    player.Inventory.RemoveItem("rusty_key");
}
```

### 7. Save System

**Purpose**: Serialize complete game state to JSON files.

**Features**:
- 10 save slots (0-9)
- Quick save/load (slot 0)
- Auto save (slot 9)
- Save metadata and summaries
- Version tracking for compatibility

**Usage Example**:
```csharp
var saveSystem = new SaveSystem();

// Save game
var gameState = new GameState {
    Player = player,
    Navigator = navigator,
    Difficulty = Difficulty.Normal
};
saveSystem.SaveGame(gameState, slot: 1);

// Load game
var loadedState = saveSystem.LoadGame(slot: 1);

// Quick save/load
saveSystem.QuickSave(gameState);
var quickLoaded = saveSystem.QuickLoad();

// Check saves
string[] summaries = saveSystem.GetAllSaveSummaries();
```

### 8. Game Manager

**Purpose**: Central coordinator for all game systems.

**Features**:
- Game phase management (menu, exploration, combat, dialogue)
- System initialization
- Save/load coordination
- Game loop updates
- Event subscription management

**Game Flow**:
```csharp
var gameManager = GameManager.Instance;
gameManager.Initialize();

// Start new game
gameManager.StartNewGame(Difficulty.Normal);

// Game loop
while (running) {
    gameManager.Update(deltaTime);
}

// Save/Load
gameManager.SaveGame(slot: 1);
gameManager.LoadGame(slot: 1);
```

## Extending the Systems

### Creating Custom Cards

```csharp
var customCard = new Card("mutant", "Vault Mutant",
    "Twisted by radiation, it craves violence", 
    attack: 4, health: 3, cost: 3, CardRarity.Rare);

customCard.Abilities.Add(CardAbility.Poison);
customCard.Abilities.Add(CardAbility.Regenerate);

player.Deck.AddCard(customCard);
```

### Creating Custom Puzzles

```csharp
public class SequencePuzzle : BasePuzzle {
    private List<int> correctSequence;
    
    protected override bool CheckSolution(string solution) {
        // Parse and validate sequence
        return ValidateSequence(solution);
    }
}
```

### Creating Custom Card Effects

```csharp
public class BurnEffect : ICardEffect {
    public string Name => "Burn";
    public string Description => "Sets target on fire";
    
    public void Apply(Card source, Card target, CombatContext context) {
        // Implement burn logic
        target.ApplyStatusEffect(new StatusEffect("Burn", 
            StatusEffectType.DamageOverTime, 3, 2));
    }
}
```

### Adding New Room Types

```csharp
var laboratoryRoom = new Room("lab_01", "Research Laboratory",
    "Broken equipment and scattered notes hint at dark experiments",
    RoomType.Story, new Vector3(10, 0, 20));

laboratoryRoom.AddObject(new InteractableObject("research_terminal",
    "Research Terminal", "Flickering with corrupted data",
    ObjectType.Terminal, new Vector3(10, 0, 20)));

navigator.AddRoom(laboratoryRoom);
```

## Unity Integration Notes

This codebase is designed with Unity integration in mind:

### Ready for Unity
- ✅ No Unity-specific dependencies
- ✅ Pure C# (.NET 6.0)
- ✅ JSON serialization compatible
- ✅ Event-driven architecture
- ✅ Modular system design

### Integration Steps
1. Import all `.cs` files into Unity project
2. Replace `System.Numerics.Vector3` with `UnityEngine.Vector3`
3. Hook `GameManager.Update()` to Unity's Update loop
4. Connect `EventSystem` to Unity UI events
5. Implement visual representation for cards, rooms, NPCs
6. Add Unity-specific features (audio, animations, 3D models)

### Recommended Unity Components
- **UI**: TextMeshPro for dialogue and card text
- **Rendering**: 3D models for rooms and characters
- **Animation**: Animator controllers for card effects
- **Audio**: Sound effects for combat, puzzles, ambient
- **Persistence**: Use Unity's Application.persistentDataPath for saves

### MonoBehaviour Wrappers

```csharp
public class GameManagerBehaviour : MonoBehaviour {
    void Start() {
        GameManager.Instance.Initialize();
        GameManager.Instance.StartNewGame();
    }
    
    void Update() {
        GameManager.Instance.Update(Time.deltaTime);
    }
}
```

## Example Game Flow

```csharp
// Initialize game
var game = GameManager.Instance;
game.Initialize();
game.StartNewGame(Difficulty.Normal);

// Player explores vault
var navigator = game.Navigator;
navigator.Move("north");

// Encounter puzzle
var room = navigator.CurrentRoom;
if (room.Type == RoomType.Puzzle) {
    var puzzle = CodeLockPuzzle.CreateExample();
    puzzle.OnSolved += (p) => {
        room.Unlock();
        room.Clear();
    };
}

// Enter combat room
if (room.Type == RoomType.Combat) {
    var enemyDeck = CreateEnemyDeck();
    var combat = new CombatSystem(game.Player.Deck, enemyDeck);
    combat.StartCombat();
    // ... combat loop
}

// Talk to NPC
var npc = NPC.CreateExample();
var dialogueManager = new DialogueManager();
dialogueManager.CreateExampleDialogue();
dialogueManager.StartDialogue(npc);

// Save progress
game.SaveGame(slot: 1);
```

## Thematic Content Examples

### Card Themes
- Vault Security (drones, turrets, defense systems)
- Mutated Creatures (radiation-twisted horrors)
- Vault Dwellers (survivors, scavengers, rebels)
- Pre-War Tech (experimental weapons, med-bots)

### Room Themes
- Entrance: Rusted blast doors, flickering emergency lights
- Living Quarters: Abandoned bunks, personal effects scattered
- Security: Automated defenses, surveillance systems
- Research Labs: Failed experiments, hazardous materials
- Storage: Supply caches, locked vaults
- Control Room: Master systems, vault secrets

### NPC Personalities
- The Overseer: Mysterious vault keeper with hidden motives
- The Mechanic: Gruff survivor who knows the vault's systems
- The Scholar: Obsessed with pre-war knowledge
- The Trader: Opportunistic merchant of vault goods
- The Corrupted: Those who've been changed by the vault

### Puzzle Examples
- Reactor codes hidden in terminal logs
- Chemical combinations for locked doors
- Security bypass sequences
- Ancient vault protocols

## Development Best Practices

### SOLID Principles Applied
- **Single Responsibility**: Each class has one clear purpose
- **Open/Closed**: Base classes (BasePuzzle) are extensible
- **Liskov Substitution**: Derived puzzles can replace base puzzle
- **Interface Segregation**: ICardEffect defines minimal interface
- **Dependency Inversion**: Systems depend on abstractions (events)

### Design Patterns Used
- **Singleton**: GameManager, EventSystem (global access)
- **Observer**: Event system (decoupled communication)
- **State**: Game phases, puzzle states
- **Strategy**: Card effects (interchangeable algorithms)
- **Factory**: Card effect creation

### Testing Recommendations
- Unit test puzzle logic
- Test save/load serialization
- Verify event system subscriptions
- Test deck shuffling randomness
- Validate combat math

## Future Expansion Ideas

### Additional Systems
- Crafting system for card creation
- Skill tree for player abilities
- Companion system (AI-controlled allies)
- Multiple vault floors/levels
- Random dungeon generation
- Achievement system
- Leaderboards

### Additional Content
- More card abilities (drain, summon, transform)
- More puzzle types (wire puzzles, pattern matching)
- Environmental hazards
- Boss mechanics (multi-phase fights)
- Branching story paths
- Multiple endings

## License

This is a demonstration project created for educational purposes.

## Credits

Inspired by Inscryption's mysterious card game mechanics and dark atmosphere.

---

**Ready to explore the vault? The mystery awaits...**