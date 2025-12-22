namespace VaultFever.Cards;

/// <summary>
/// Helper class for abomination transformation and behavior management.
/// </summary>
public static class Abomination
{
    /// <summary>
    /// Determines if an abomination should attack randomly this turn.
    /// </summary>
    public static bool ShouldAttackRandomly(Card card, CombatContext context)
    {
        if (!card.IsAbomination || !card.IsMindless)
            return false;
            
        return context.Random.NextDouble() < context.MutationConfig.RandomAttackChance;
    }
    
    /// <summary>
    /// Applies self-damage to an unstable abomination.
    /// </summary>
    public static void ApplySelfDamage(Card card, CombatContext context)
    {
        if (!card.IsAbomination || !card.IsUnstable)
            return;
            
        if (context.Random.NextDouble() < context.MutationConfig.SelfDamageChance)
        {
            var damage = context.Random.Next(1, 4); // 1-3 damage
            card.TakeDamage(damage);
        }
    }
    
    /// <summary>
    /// Applies radiation to nearby cards if this abomination is radiating.
    /// </summary>
    public static void ApplyRadiationAura(Card card, List<Card> nearbyCards, IMutationApplier mutationSystem)
    {
        if (!card.IsAbomination || !card.IsRadiating)
            return;
            
        // Radiate to a random nearby card (friendly or enemy)
        var validTargets = nearbyCards.Where(c => !c.IsDead && c.Id != card.Id).ToList();
        if (validTargets.Any())
        {
            var targetIndex = new Random().Next(validTargets.Count);
            var target = validTargets[targetIndex];
            mutationSystem.ApplyRadiation(target, 1);
        }
    }
    
    /// <summary>
    /// Selects a target for a mindless abomination attack.
    /// Returns a random card from available enemies, or even allies if truly mindless.
    /// </summary>
    public static Card? SelectMindlessTarget(Card attacker, List<Card> allCards, CombatContext context)
    {
        if (!attacker.IsMindless)
            return null;
            
        var validTargets = allCards.Where(c => !c.IsDead && c.Id != attacker.Id).ToList();
        if (!validTargets.Any())
            return null;
            
        var index = context.Random.Next(validTargets.Count);
        return validTargets[index];
    }
    
    /// <summary>
    /// Gets a description of the abomination's traits.
    /// </summary>
    public static string GetTraitDescription(Card card)
    {
        if (!card.IsAbomination)
            return string.Empty;
            
        var traits = new List<string>();
        
        if (card.IsMindless)
            traits.Add("Mindless (attacks randomly)");
        if (card.IsUnstable)
            traits.Add("Unstable (self-damages)");
        if (card.IsRadiating)
            traits.Add("Radiating (mutates nearby cards)");
            
        return traits.Any() 
            ? $"Abomination Traits: {string.Join(", ", traits)}" 
            : "Abomination (no special traits)";
    }
}
