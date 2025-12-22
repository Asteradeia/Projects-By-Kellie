using VaultFever.Cards;

namespace VaultFever.World.Encounters;

/// <summary>
/// Context information for encounter resolution.
/// </summary>
public class EncounterContext
{
    /// <summary>
    /// The player's current deck of cards.
    /// </summary>
    public List<Card> PlayerDeck { get; set; } = new();
    
    /// <summary>
    /// Cards currently in the player's hand.
    /// </summary>
    public List<Card> PlayerHand { get; set; } = new();
    
    /// <summary>
    /// Player's current resources (e.g., food, ammo).
    /// </summary>
    public Dictionary<string, int> Resources { get; set; } = new();
    
    /// <summary>
    /// Random number generator for deterministic outcomes.
    /// </summary>
    public Random Random { get; set; }
    
    /// <summary>
    /// The mutation system for applying radiation.
    /// </summary>
    public IMutationApplier? MutationSystem { get; set; }
    
    /// <summary>
    /// Configuration for mutations.
    /// </summary>
    public MutationConfig MutationConfig { get; set; }
    
    /// <summary>
    /// Creates a new encounter context.
    /// </summary>
    public EncounterContext(int? seed = null, MutationConfig? config = null)
    {
        Random = seed.HasValue ? new Random(seed.Value) : new Random();
        MutationConfig = config ?? MutationConfig.Default;
    }
}
