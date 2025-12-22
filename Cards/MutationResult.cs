namespace VaultFever.Cards;

/// <summary>
/// Types of mutation outcomes.
/// </summary>
public enum MutationType
{
    /// <summary>
    /// Beneficial mutation that improves the card.
    /// </summary>
    Positive,
    
    /// <summary>
    /// Harmful mutation that weakens the card.
    /// </summary>
    Negative,
    
    /// <summary>
    /// Severe mutation with major effects (positive or negative).
    /// </summary>
    Extreme,
    
    /// <summary>
    /// Fatal radiation exposure resulting in card death.
    /// </summary>
    Death,
    
    /// <summary>
    /// No mutation occurred.
    /// </summary>
    None
}

/// <summary>
/// Result of a mutation attempt on a card.
/// </summary>
public class MutationResult
{
    /// <summary>
    /// The type of mutation that occurred.
    /// </summary>
    public MutationType Type { get; set; }
    
    /// <summary>
    /// Description of the mutation effect.
    /// </summary>
    public string Description { get; set; } = string.Empty;
    
    /// <summary>
    /// Whether this mutation triggered an abomination transformation.
    /// </summary>
    public bool TriggeredAbomination { get; set; }
    
    /// <summary>
    /// Statistical changes applied (e.g., "+2 Attack", "-1 Health").
    /// </summary>
    public Dictionary<string, int> StatChanges { get; set; } = new();
    
    /// <summary>
    /// New ability gained from this mutation (if any).
    /// </summary>
    public IAbility? GainedAbility { get; set; }
    
    /// <summary>
    /// Creates a new mutation result.
    /// </summary>
    public MutationResult(MutationType type, string description)
    {
        Type = type;
        Description = description;
    }
}
