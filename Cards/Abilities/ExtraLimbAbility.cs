namespace VaultFever.Cards.Abilities;

/// <summary>
/// Allows a card to attack twice in a single turn.
/// </summary>
public class ExtraLimbAbility : IAbility
{
    public string AbilityId => "extra_limb";
    public string Name => "Extra Limb";
    public string Description => "Attack twice in a single turn";
    
    private bool _hasAttackedOnce = false;
    
    public void OnActivate(Card owner, Card? target, CombatContext context)
    {
        if (target == null || target.IsDead)
            return;
            
        // Deal damage
        target.TakeDamage(owner.Attack);
        
        // Track that we've used the first attack
        _hasAttackedOnce = true;
    }
    
    public bool CanActivate(Card owner, CombatContext context)
    {
        return !owner.IsDead;
    }
    
    /// <summary>
    /// Resets the attack counter for a new turn.
    /// </summary>
    public void ResetForNewTurn()
    {
        _hasAttackedOnce = false;
    }
    
    /// <summary>
    /// Returns true if this ability allows another attack.
    /// </summary>
    public bool CanAttackAgain()
    {
        return _hasAttackedOnce;
    }
}
