namespace VaultFever.Cards;

/// <summary>
/// Context information for combat actions and ability triggers.
/// </summary>
public class CombatContext
{
    /// <summary>
    /// Random number generator for deterministic combat resolution.
    /// </summary>
    public Random Random { get; set; }
    
    /// <summary>
    /// Current turn number.
    /// </summary>
    public int TurnNumber { get; set; }
    
    /// <summary>
    /// All friendly cards in combat.
    /// </summary>
    public List<Card> FriendlyCards { get; set; } = new();
    
    /// <summary>
    /// All enemy cards in combat.
    /// </summary>
    public List<Card> EnemyCards { get; set; } = new();
    
    /// <summary>
    /// The mutation configuration being used.
    /// </summary>
    public MutationConfig MutationConfig { get; set; }
    
    /// <summary>
    /// Creates a new combat context.
    /// </summary>
    public CombatContext(MutationConfig? config = null, int? seed = null)
    {
        Random = seed.HasValue ? new Random(seed.Value) : new Random();
        MutationConfig = config ?? MutationConfig.Default;
    }
}
