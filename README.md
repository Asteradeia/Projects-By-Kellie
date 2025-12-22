# Vault Fever — Phase 2: Mutations, Encounters & Advanced Card Abilities

A dark, radiation-soaked card game where survival means embracing mutation and horror. Phase 2 implements advanced mechanics including mutation systems, abomination transformations, and dynamic encounters.

## Table of Contents
- [Overview](#overview)
- [Phase 2 Features](#phase-2-features)
- [Installation & Setup](#installation--setup)
- [Mutation System](#mutation-system)
- [Abilities](#abilities)
- [Encounters](#encounters)
- [Combat System](#combat-system)
- [Save System](#save-system)
- [Configuration](#configuration)
- [Testing](#testing)
- [Architecture](#architecture)

## Overview

Vault Fever is a Unity-portable card game with rogue-like elements. Players manage a deck of cards representing survivors in a post-apocalyptic wasteland. Phase 2 introduces radiation exposure, mutation mechanics, and horrific transformations.

## Phase 2 Features

### Mutation System
- **Per-Card Radiation Tracking**: Each card accumulates mutations from radiation exposure
- **Mutation Outcomes**: Positive, Negative, Extreme, or Death
- **Configurable Probabilities**: Fine-tune mutation chances for game balance
- **Abomination Transformation**: Cards that exceed mutation threshold become abominations

### Abominations
When a card accumulates 3+ mutations (configurable), it transforms into an abomination with:
- **Stat Boosts**: Increased attack and health
- **Behavioral Changes**: 
  - **Mindless**: May attack randomly (even allies)
  - **Unstable**: Takes self-damage each turn
  - **Radiating**: Mutates nearby cards
- **Zero Humanity**: Complete loss of moral compass

### Advanced Abilities

Six new card abilities with unique mechanics:

1. **Extra Limb** - Attack twice in a single turn
2. **Infectious** - Instant-kill on hit (configurable chance)
3. **Cannibalize** - Sacrifice friendly card to absorb stats (reduces humanity)
4. **Parasitic** - Drain health from enemies each turn
5. **Feral** - Increased attack with random targeting
6. **Decay** - Gradual health loss over time

### Encounters

Three special encounter types:

1. **Irradiation Chamber**
   - Expose cards to radiation
   - Risk mutation for potential power gains
   - Can trigger abomination transformation

2. **Cannibal Settlement**
   - Accept feast: Gain Cannibalize ability, lose humanity
   - Inspect: Search for resources and clues
   - Refuse: Leave safely

3. **Gambler's Den**
   - Wager cards, health, or resources
   - Deterministic outcomes (seeded RNG for testing)
   - Win: Enhanced rewards / Lose: Permanent losses

### Enhanced Combat
- Ability activation during combat
- Abomination behavior (random attacks, self-damage, radiation aura)
- Death events for gamemaster card claiming
- Multi-target and passive ability support

## Installation & Setup

### Requirements
- .NET 8.0 SDK or later
- Compatible with Unity (no hard Unity dependencies)

### Build

```bash
# Clone the repository
git clone https://github.com/Asteradeia/Projects-By-Kellie.git
cd Projects-By-Kellie

# Restore packages
dotnet restore

# Build
dotnet build

# Run tests
dotnet test
```

## Mutation System

### Basic Usage

```csharp
using VaultFever.Cards;

// Create mutation system with custom config
var config = new MutationConfig
{
    PositiveMutationChance = 0.3,
    NegativeMutationChance = 0.4,
    ExtremeMutationChance = 0.2,
    DeathChance = 0.1,
    AbominationThreshold = 3
};

var mutationSystem = new MutationSystem(config, seed: 42); // seed for deterministic results

// Apply radiation to a card
var card = new Card("Survivor", attack: 5, health: 10);
var result = mutationSystem.ApplyRadiation(card, radiationAmount: 1);

// Check result
switch (result.Type)
{
    case MutationType.Positive:
        Console.WriteLine($"Mutation success! {result.Description}");
        break;
    case MutationType.Death:
        Console.WriteLine("Card died from radiation!");
        break;
}

// Check for abomination
if (result.TriggeredAbomination)
{
    Console.WriteLine($"Card transformed! {Abomination.GetTraitDescription(card)}");
}
```

### Mutation Results

Each radiation exposure returns a `MutationResult` with:
- `Type`: Positive, Negative, Extreme, Death, or None
- `Description`: Narrative text describing what happened
- `StatChanges`: Dictionary of stat modifications
- `GainedAbility`: Any ability granted by mutation
- `TriggeredAbomination`: Whether transformation occurred

## Abilities

### Registering Abilities

```csharp
using VaultFever.Cards.Abilities;

var mutationSystem = new MutationSystem();

// Register abilities for mutation grants
mutationSystem.RegisterAbility(new ExtraLimbAbility());
mutationSystem.RegisterAbility(new InfectiousAbility(killChance: 0.8));
mutationSystem.RegisterAbility(new ParasiticAbility(drainAmount: 2));
```

### Custom Abilities

Implement the `IAbility` interface:

```csharp
public class MyCustomAbility : IAbility
{
    public string AbilityId => "my_ability";
    public string Name => "My Ability";
    public string Description => "Does something cool";
    
    public void OnActivate(Card owner, Card? target, CombatContext context)
    {
        // Implement ability effect
    }
    
    public bool CanActivate(Card owner, CombatContext context)
    {
        return !owner.IsDead;
    }
}
```

## Encounters

### Using Encounters

```csharp
using VaultFever.World.Encounters;

// Create encounter
var irradiationChamber = new IrradiationChamber();

// Show choices to player
var choices = irradiationChamber.GetChoices();
foreach (var choice in choices)
{
    Console.WriteLine($"{choice.Text}: {choice.Description}");
}

// Player makes choice
var selectedCard = playerDeck[0];
irradiationChamber.SetSelectedCard(selectedCard);

// Execute encounter
var context = new EncounterContext(seed: 42)
{
    MutationSystem = mutationSystem,
    PlayerDeck = playerDeck
};

var outcome = irradiationChamber.ExecuteChoice(0, context);
Console.WriteLine(outcome.NarrativeText);
```

## Combat System

### Basic Combat

```csharp
using VaultFever.Cards;

var config = new MutationConfig();
var context = new CombatContext(config, seed: 42);
var mutationSystem = new MutationSystem(config, seed: 42);

// Set up teams
context.FriendlyCards.Add(new Card("Warrior", 5, 15));
context.EnemyCards.Add(new Card("Raider", 4, 12));

var combatSystem = new CombatSystem(context, mutationSystem);

// Subscribe to death events
combatSystem.OnCardDeath += (card) => 
{
    Console.WriteLine($"{card.Name} has died!");
    // Gamemaster can claim dead cards
    gamemasterDeck.Add(card);
};

// Run combat turns
while (!combatSystem.IsCombatOver())
{
    combatSystem.ExecuteTurn();
}

if (combatSystem.DidFriendlyWin())
{
    Console.WriteLine("Victory!");
}
```

## Save System

### Saving and Loading

```csharp
using VaultFever.Saves;
using VaultFever.Cards.Abilities;

// Create ability registry
var abilityRegistry = new Dictionary<string, IAbility>
{
    ["extra_limb"] = new ExtraLimbAbility(),
    ["infectious"] = new InfectiousAbility(),
    ["cannibalize"] = new CannibalizeAbility(),
    // ... register all abilities
};

var saveSystem = new SaveSystem(abilityRegistry);

// Create game state
var gameState = new GameState
{
    PlayerDeck = playerDeck,
    Resources = new Dictionary<string, int>
    {
        ["food"] = 25,
        ["medicine"] = 10
    },
    MutationConfig = customConfig
};

// Save
saveSystem.SaveGame(gameState, "save01.json");

// Load
var loadedState = saveSystem.LoadGame("save01.json");
```

### Save Data Includes
- All card stats and mutation counts
- Abomination flags (IsAbomination, IsMindless, IsUnstable, IsRadiating)
- Card abilities
- Player resources
- Dead cards (for gamemaster)
- Mutation configuration

## Configuration

### MutationConfig Properties

```csharp
var config = new MutationConfig
{
    // Mutation outcome probabilities (0.0 to 1.0)
    PositiveMutationChance = 0.3,    // 30% chance
    NegativeMutationChance = 0.4,    // 40% chance
    ExtremeMutationChance = 0.2,     // 20% chance
    DeathChance = 0.1,               // 10% chance
    
    // Abomination settings
    AbominationThreshold = 3,         // Mutations needed for transformation
    MindlessChance = 0.5,             // Chance of random attacks
    RandomAttackChance = 0.3,         // Chance to attack allies when mindless
    SelfDamageChance = 0.2            // Chance to self-damage when unstable
};
```

### Balancing Tips

- **Lower AbominationThreshold** (e.g., 2): More abominations, faster horror escalation
- **Higher PositiveMutationChance**: Encourages risk-taking with radiation
- **Higher DeathChance**: Punishes radiation exposure, creates tension
- **MindlessChance**: Balance between controllable and chaotic abominations

## Testing

### Run All Tests

```bash
dotnet test
```

### Run Specific Test Category

```bash
# Mutation tests
dotnet test --filter FullyQualifiedName~MutationTests

# Gambler tests (deterministic)
dotnet test --filter FullyQualifiedName~GamblerTests

# Save/Load tests
dotnet test --filter FullyQualifiedName~SaveLoadTests
```

### Test Coverage

- **MutationTests**: All mutation outcomes, abomination triggers
- **AbominationTests**: Behavioral traits and targeting
- **AbilityTests**: All 6 abilities
- **CombatSystemTests**: Combat flow, ability integration
- **EncounterTests**: All 3 encounter types
- **GamblerTests**: Deterministic wagering outcomes
- **SaveLoadTests**: Complete serialization round-trips

## Architecture

### Project Structure

```
VaultFever/
├── Cards/
│   ├── Card.cs                    # Core card class with mutation tracking
│   ├── MutationSystem.cs          # Mutation manager
│   ├── MutationConfig.cs          # Configuration
│   ├── Abomination.cs             # Abomination helper methods
│   ├── CombatSystem.cs            # Combat resolution
│   ├── CombatContext.cs           # Combat state
│   ├── IAbility.cs                # Ability interface
│   ├── IMutationApplier.cs        # Mutation interface
│   └── Abilities/
│       ├── ExtraLimbAbility.cs
│       ├── InfectiousAbility.cs
│       ├── CannibalizeAbility.cs
│       ├── ParasiticAbility.cs
│       ├── FeralAbility.cs
│       └── DecayAbility.cs
├── World/
│   └── Encounters/
│       ├── IEncounter.cs          # Encounter interface
│       ├── EncounterContext.cs    # Encounter state
│       ├── IrradiationChamber.cs
│       ├── CannibalSettlement.cs
│       └── GamblerEncounter.cs
├── Saves/
│   ├── GameState.cs               # Complete game state
│   └── SaveSystem.cs              # JSON serialization
└── Tests/
    ├── MutationTests.cs
    ├── AbominationTests.cs
    ├── AbilityTests.cs
    ├── CombatSystemTests.cs
    ├── EncounterTests.cs
    ├── GamblerTests.cs
    └── SaveLoadTests.cs
```

### Design Principles

- **Unity-Portable**: No hard Unity dependencies
- **Event-Driven**: Decoupled systems via events (e.g., OnCardDeath)
- **Interface-Based**: Extensible via IAbility, IEncounter, IMutationApplier
- **Configurable**: MutationConfig for designer control
- **Deterministic**: Seeded RNG for testing and replay
- **Serializable**: Complete save/load support

## Extending the System

### Adding New Abilities

1. Create class implementing `IAbility`
2. Register with MutationSystem
3. Add to ability registry for save/load
4. Create unit tests

### Adding New Encounters

1. Implement `IEncounter`
2. Define choices via `GetChoices()`
3. Implement outcome logic in `ExecuteChoice()`
4. Create tests for all choice paths

### Adding New Mutation Outcomes

1. Extend `MutationType` enum
2. Add outcome handler in `MutationSystem`
3. Update configuration with new probability
4. Add tests for new outcome

## License

[Add your license here]

## Credits

**Phase 2 Development**: Advanced mechanics, mutation system, encounters, and ability framework.

**Game Design**: Radiation-based progression, horror theming, abomination mechanics.