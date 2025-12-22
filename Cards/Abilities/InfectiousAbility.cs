namespace VaultFever.Cards.Abilities;

/// <summary>
/// Causes instant death to the target on hit.
/// </summary>
public class InfectiousAbility : IAbility
{
    public string AbilityId => "infectious";
    public string Name => "Infectious";
    public string Description => "Attacks cause immediate death to the target";
    
    private readonly double _killChance;
    
    /// <summary>
    /// Creates a new infectious ability.
    /// </summary>
    /// <param name="killChance">Probability of instant kill (0.0 to 1.0), default 1.0 for guaranteed kill</param>
    public InfectiousAbility(double killChance = 1.0)
    {
        _killChance = Math.Clamp(killChance, 0.0, 1.0);
    }
    
    public void OnActivate(Card owner, Card? target, CombatContext context)
    {
        if (target == null || target.IsDead)
            return;
            
        // Check if infection triggers
        if (context.Random.NextDouble() < _killChance)
        {
            // Instant death
            target.Health = 0;
            target.IsDead = true;
        }
    }
    
    public bool CanActivate(Card owner, CombatContext context)
    {
        return !owner.IsDead;
    }
}
