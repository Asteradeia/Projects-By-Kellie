namespace VaultFever.Cards.Abilities;

/// <summary>
/// Allows sacrificing a friendly card to absorb its stats.
/// </summary>
public class CannibalizeAbility : IAbility
{
    public string AbilityId => "cannibalize";
    public string Name => "Cannibalize";
    public string Description => "Sacrifice a friendly card to absorb its stats";
    
    public void OnActivate(Card owner, Card? target, CombatContext context)
    {
        if (target == null || target.IsDead || target.Id == owner.Id)
            return;
            
        // Absorb stats from target
        var attackGain = target.Attack / 2; // Absorb half the attack
        var healthGain = target.MaxHealth / 2; // Absorb half the max health
        
        owner.Attack += attackGain;
        owner.MaxHealth += healthGain;
        owner.Health += healthGain;
        
        // Reduce humanity for cannibalism
        owner.Humanity = Math.Max(0, owner.Humanity - 30);
        
        // Kill the sacrificed card
        target.Health = 0;
        target.IsDead = true;
    }
    
    public bool CanActivate(Card owner, CombatContext context)
    {
        // Can activate if there's at least one other living friendly card
        return !owner.IsDead && context.FriendlyCards.Any(c => !c.IsDead && c.Id != owner.Id);
    }
}
