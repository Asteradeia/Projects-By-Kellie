using VaultFever.Cards;

namespace VaultFever.Saves;

/// <summary>
/// Represents the complete game state that can be saved/loaded.
/// </summary>
public class GameState
{
    /// <summary>
    /// Version of the save format.
    /// </summary>
    public int Version { get; set; } = 1;
    
    /// <summary>
    /// Player's deck of cards.
    /// </summary>
    public List<Card> PlayerDeck { get; set; } = new();
    
    /// <summary>
    /// Cards in the player's hand.
    /// </summary>
    public List<Card> PlayerHand { get; set; } = new();
    
    /// <summary>
    /// Player's resources.
    /// </summary>
    public Dictionary<string, int> Resources { get; set; } = new();
    
    /// <summary>
    /// Current game progress/stage.
    /// </summary>
    public int CurrentStage { get; set; }
    
    /// <summary>
    /// Dead cards that can be claimed by gamemaster.
    /// </summary>
    public List<Card> DeadCards { get; set; } = new();
    
    /// <summary>
    /// Mutation configuration being used.
    /// </summary>
    public MutationConfig MutationConfig { get; set; } = MutationConfig.Default;
    
    /// <summary>
    /// Creates a new game state.
    /// </summary>
    public GameState()
    {
    }
    
    /// <summary>
    /// Serializes the game state to a dictionary.
    /// </summary>
    public Dictionary<string, object> Serialize(Dictionary<string, IAbility> abilityRegistry)
    {
        return new Dictionary<string, object>
        {
            ["version"] = Version,
            ["playerDeck"] = PlayerDeck.Select(c => c.Serialize()).ToList(),
            ["playerHand"] = PlayerHand.Select(c => c.Serialize()).ToList(),
            ["resources"] = Resources,
            ["currentStage"] = CurrentStage,
            ["deadCards"] = DeadCards.Select(c => c.Serialize()).ToList(),
            ["mutationConfig"] = SerializeMutationConfig(MutationConfig)
        };
    }
    
    /// <summary>
    /// Deserializes a game state from a dictionary.
    /// </summary>
    public static GameState Deserialize(Dictionary<string, object> data, Dictionary<string, IAbility> abilityRegistry)
    {
        var state = new GameState
        {
            Version = Convert.ToInt32(data["version"]),
            CurrentStage = Convert.ToInt32(data["currentStage"])
        };
        
        // Deserialize cards
        if (data["playerDeck"] is List<object> deckData)
        {
            state.PlayerDeck = deckData
                .Cast<Dictionary<string, object>>()
                .Select(d => Card.Deserialize(d, abilityRegistry))
                .ToList();
        }
        
        if (data["playerHand"] is List<object> handData)
        {
            state.PlayerHand = handData
                .Cast<Dictionary<string, object>>()
                .Select(d => Card.Deserialize(d, abilityRegistry))
                .ToList();
        }
        
        if (data["deadCards"] is List<object> deadData)
        {
            state.DeadCards = deadData
                .Cast<Dictionary<string, object>>()
                .Select(d => Card.Deserialize(d, abilityRegistry))
                .ToList();
        }
        
        // Deserialize resources
        if (data["resources"] is Dictionary<string, object> resourcesObj)
        {
            state.Resources = resourcesObj.ToDictionary(
                kvp => kvp.Key,
                kvp => Convert.ToInt32(kvp.Value)
            );
        }
        
        // Deserialize mutation config
        if (data.ContainsKey("mutationConfig") && data["mutationConfig"] is Dictionary<string, object> configData)
        {
            state.MutationConfig = DeserializeMutationConfig(configData);
        }
        
        return state;
    }
    
    private Dictionary<string, object> SerializeMutationConfig(MutationConfig config)
    {
        return new Dictionary<string, object>
        {
            ["positiveMutationChance"] = config.PositiveMutationChance,
            ["negativeMutationChance"] = config.NegativeMutationChance,
            ["extremeMutationChance"] = config.ExtremeMutationChance,
            ["deathChance"] = config.DeathChance,
            ["abominationThreshold"] = config.AbominationThreshold,
            ["mindlessChance"] = config.MindlessChance,
            ["randomAttackChance"] = config.RandomAttackChance,
            ["selfDamageChance"] = config.SelfDamageChance
        };
    }
    
    private static MutationConfig DeserializeMutationConfig(Dictionary<string, object> data)
    {
        return new MutationConfig
        {
            PositiveMutationChance = Convert.ToDouble(data["positiveMutationChance"]),
            NegativeMutationChance = Convert.ToDouble(data["negativeMutationChance"]),
            ExtremeMutationChance = Convert.ToDouble(data["extremeMutationChance"]),
            DeathChance = Convert.ToDouble(data["deathChance"]),
            AbominationThreshold = Convert.ToInt32(data["abominationThreshold"]),
            MindlessChance = Convert.ToDouble(data["mindlessChance"]),
            RandomAttackChance = Convert.ToDouble(data["randomAttackChance"]),
            SelfDamageChance = Convert.ToDouble(data["selfDamageChance"])
        };
    }
}
