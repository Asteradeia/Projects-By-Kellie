namespace VaultFever.Cards.Abilities;

/// <summary>
/// Drains health from target over time and transfers it to owner.
/// </summary>
public class ParasiticAbility : IAbility
{
    public string AbilityId => "parasitic";
    public string Name => "Parasitic";
    public string Description => "Drain health from enemies each turn";
    
    private readonly int _drainAmount;
    
    /// <summary>
    /// Creates a new parasitic ability.
    /// </summary>
    /// <param name="drainAmount">Amount of health to drain per turn</param>
    public ParasiticAbility(int drainAmount = 1)
    {
        _drainAmount = Math.Max(1, drainAmount);
    }
    
    public void OnActivate(Card owner, Card? target, CombatContext context)
    {
        if (target == null || target.IsDead)
            return;
            
        // Drain health from target
        var actualDrain = Math.Min(_drainAmount, target.Health);
        target.TakeDamage(actualDrain);
        
        // Transfer to owner
        owner.Heal(actualDrain);
    }
    
    public bool CanActivate(Card owner, CombatContext context)
    {
        return !owner.IsDead && context.EnemyCards.Any(c => !c.IsDead);
    }
}
