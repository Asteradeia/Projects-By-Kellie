namespace VaultFever.Cards.Abilities;

/// <summary>
/// Increases attack power but may cause random targeting.
/// </summary>
public class FeralAbility : IAbility
{
    public string AbilityId => "feral";
    public string Name => "Feral";
    public string Description => "Increased attack but attacks randomly";
    
    private readonly int _attackBonus;
    
    /// <summary>
    /// Creates a new feral ability.
    /// </summary>
    /// <param name="attackBonus">Bonus attack damage</param>
    public FeralAbility(int attackBonus = 2)
    {
        _attackBonus = Math.Max(0, attackBonus);
    }
    
    public void OnActivate(Card owner, Card? target, CombatContext context)
    {
        // Feral behavior is passive - handled by combat system
        // This method is called to apply the feral state
        if (owner.IsDead)
            return;
            
        // Temporarily boost attack (combat system should add this bonus)
        // The actual random targeting is handled by the combat system
    }
    
    public bool CanActivate(Card owner, CombatContext context)
    {
        return !owner.IsDead;
    }
    
    /// <summary>
    /// Gets the attack bonus provided by this ability.
    /// </summary>
    public int GetAttackBonus()
    {
        return _attackBonus;
    }
}
