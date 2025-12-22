namespace VaultFever.Cards;

/// <summary>
/// Defines a card ability that can be applied during combat or encounters.
/// </summary>
public interface IAbility
{
    /// <summary>
    /// The unique identifier for this ability type.
    /// </summary>
    string AbilityId { get; }
    
    /// <summary>
    /// Human-readable name of the ability.
    /// </summary>
    string Name { get; }
    
    /// <summary>
    /// Description of what the ability does.
    /// </summary>
    string Description { get; }
    
    /// <summary>
    /// Called when the ability should trigger during combat.
    /// </summary>
    /// <param name="owner">The card that owns this ability</param>
    /// <param name="target">The target card (if applicable)</param>
    /// <param name="context">Combat context information</param>
    void OnActivate(Card owner, Card? target, CombatContext context);
    
    /// <summary>
    /// Checks if this ability can be activated in the current context.
    /// </summary>
    bool CanActivate(Card owner, CombatContext context);
}
