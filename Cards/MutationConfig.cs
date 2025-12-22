namespace VaultFever.Cards;

/// <summary>
/// Configuration for mutation system probabilities and thresholds.
/// </summary>
public class MutationConfig
{
    /// <summary>
    /// Probability of a positive mutation (0.0 to 1.0).
    /// </summary>
    public double PositiveMutationChance { get; set; } = 0.3;
    
    /// <summary>
    /// Probability of a negative mutation (0.0 to 1.0).
    /// </summary>
    public double NegativeMutationChance { get; set; } = 0.4;
    
    /// <summary>
    /// Probability of an extreme mutation (0.0 to 1.0).
    /// </summary>
    public double ExtremeMutationChance { get; set; } = 0.2;
    
    /// <summary>
    /// Probability of death from radiation (0.0 to 1.0).
    /// </summary>
    public double DeathChance { get; set; } = 0.1;
    
    /// <summary>
    /// Number of mutations required to trigger abomination transformation.
    /// </summary>
    public int AbominationThreshold { get; set; } = 3;
    
    /// <summary>
    /// Chance an abomination attacks randomly instead of strategically (0.0 to 1.0).
    /// </summary>
    public double MindlessChance { get; set; } = 0.5;
    
    /// <summary>
    /// Chance an abomination targets a random ally instead of enemy (0.0 to 1.0).
    /// </summary>
    public double RandomAttackChance { get; set; } = 0.3;
    
    /// <summary>
    /// Chance an abomination damages itself each turn (0.0 to 1.0).
    /// </summary>
    public double SelfDamageChance { get; set; } = 0.2;
    
    /// <summary>
    /// Creates a default configuration with balanced probabilities.
    /// </summary>
    public static MutationConfig Default => new MutationConfig();
}
