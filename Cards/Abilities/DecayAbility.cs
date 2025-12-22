namespace VaultFever.Cards.Abilities;

/// <summary>
/// Causes gradual health loss over time.
/// </summary>
public class DecayAbility : IAbility
{
    public string AbilityId => "decay";
    public string Name => "Decay";
    public string Description => "Loses health each turn due to decay";
    
    private readonly int _damagePerTurn;
    
    /// <summary>
    /// Creates a new decay ability.
    /// </summary>
    /// <param name="damagePerTurn">Amount of damage taken each turn</param>
    public DecayAbility(int damagePerTurn = 1)
    {
        _damagePerTurn = Math.Max(1, damagePerTurn);
    }
    
    public void OnActivate(Card owner, Card? target, CombatContext context)
    {
        if (owner.IsDead)
            return;
            
        // Apply decay damage to owner
        owner.TakeDamage(_damagePerTurn);
    }
    
    public bool CanActivate(Card owner, CombatContext context)
    {
        return !owner.IsDead;
    }
    
    /// <summary>
    /// Gets the damage per turn for this decay.
    /// </summary>
    public int GetDamagePerTurn()
    {
        return _damagePerTurn;
    }
}
