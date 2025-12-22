namespace VaultFever.Cards;

/// <summary>
/// Core mutation manager that handles radiation exposure and card mutations.
/// </summary>
public class MutationSystem : IMutationApplier
{
    private readonly MutationConfig _config;
    private readonly Random _random;
    private readonly Dictionary<string, IAbility> _abilityRegistry;
    
    /// <summary>
    /// Creates a new mutation system.
    /// </summary>
    /// <param name="config">Mutation configuration</param>
    /// <param name="seed">Random seed for deterministic results (optional)</param>
    public MutationSystem(MutationConfig? config = null, int? seed = null)
    {
        _config = config ?? MutationConfig.Default;
        _random = seed.HasValue ? new Random(seed.Value) : new Random();
        _abilityRegistry = new Dictionary<string, IAbility>();
    }
    
    /// <summary>
    /// Registers an ability that can be granted through mutations.
    /// </summary>
    public void RegisterAbility(IAbility ability)
    {
        _abilityRegistry[ability.AbilityId] = ability;
    }
    
    /// <summary>
    /// Applies radiation exposure to a card and returns the mutation result.
    /// </summary>
    public MutationResult ApplyRadiation(Card card, int radiationAmount = 1)
    {
        if (card.IsDead)
        {
            return new MutationResult(MutationType.None, "Card is already dead");
        }
        
        // Increment mutation count
        card.MutationCount += radiationAmount;
        
        // Determine mutation type based on probabilities
        var roll = _random.NextDouble();
        MutationResult result;
        
        if (roll < _config.DeathChance)
        {
            result = ApplyDeathMutation(card);
        }
        else if (roll < _config.DeathChance + _config.ExtremeMutationChance)
        {
            result = ApplyExtremeMutation(card);
        }
        else if (roll < _config.DeathChance + _config.ExtremeMutationChance + _config.NegativeMutationChance)
        {
            result = ApplyNegativeMutation(card);
        }
        else
        {
            result = ApplyPositiveMutation(card);
        }
        
        // Check for abomination transformation
        if (ShouldTransformToAbomination(card) && !card.IsAbomination)
        {
            TransformToAbomination(card);
            result.TriggeredAbomination = true;
        }
        
        return result;
    }
    
    /// <summary>
    /// Checks if a card should transform into an abomination.
    /// </summary>
    public bool ShouldTransformToAbomination(Card card)
    {
        return card.MutationCount >= _config.AbominationThreshold && !card.IsDead;
    }
    
    /// <summary>
    /// Transforms a card into an abomination with behavioral changes.
    /// </summary>
    public void TransformToAbomination(Card card)
    {
        card.IsAbomination = true;
        
        // Apply abomination traits based on configuration
        if (_random.NextDouble() < _config.MindlessChance)
        {
            card.IsMindless = true;
        }
        
        if (_random.NextDouble() < _config.SelfDamageChance)
        {
            card.IsUnstable = true;
        }
        
        if (_random.NextDouble() < 0.5) // 50% chance to radiate
        {
            card.IsRadiating = true;
        }
        
        // Boost stats but reduce humanity
        card.Attack += 3;
        card.MaxHealth += 5;
        card.Health = card.MaxHealth;
        card.Humanity = 0;
    }
    
    private MutationResult ApplyPositiveMutation(Card card)
    {
        var roll = _random.Next(4);
        var result = new MutationResult(MutationType.Positive, "");
        
        switch (roll)
        {
            case 0:
                card.Attack += 2;
                result.StatChanges["attack"] = 2;
                result.Description = "Muscles bulge with unnatural strength! +2 Attack";
                break;
            case 1:
                card.MaxHealth += 3;
                card.Health += 3;
                result.StatChanges["maxHealth"] = 3;
                result.Description = "Flesh thickens and hardens! +3 Max Health";
                break;
            case 2:
                card.Attack += 1;
                card.MaxHealth += 1;
                card.Health += 1;
                result.StatChanges["attack"] = 1;
                result.StatChanges["maxHealth"] = 1;
                result.Description = "Radiation enhances physical form! +1 Attack, +1 Max Health";
                break;
            case 3:
                // Grant an ability if available
                if (_abilityRegistry.Count > 0 && !card.Abilities.Any(a => a.AbilityId == "extra_limb"))
                {
                    var ability = _abilityRegistry.Values.FirstOrDefault(a => a.AbilityId == "extra_limb");
                    if (ability != null)
                    {
                        card.Abilities.Add(ability);
                        result.GainedAbility = ability;
                        result.Description = "A mutated limb sprouts forth! Gained Extra Limb ability";
                    }
                    else
                    {
                        card.Attack += 1;
                        result.StatChanges["attack"] = 1;
                        result.Description = "Radiation courses through veins! +1 Attack";
                    }
                }
                else
                {
                    card.Attack += 1;
                    result.StatChanges["attack"] = 1;
                    result.Description = "Radiation courses through veins! +1 Attack";
                }
                break;
        }
        
        return result;
    }
    
    private MutationResult ApplyNegativeMutation(Card card)
    {
        var roll = _random.Next(3);
        var result = new MutationResult(MutationType.Negative, "");
        
        switch (roll)
        {
            case 0:
                card.Attack = Math.Max(1, card.Attack - 1);
                result.StatChanges["attack"] = -1;
                result.Description = "Muscles atrophy and weaken! -1 Attack";
                break;
            case 1:
                card.MaxHealth = Math.Max(1, card.MaxHealth - 2);
                card.Health = Math.Min(card.Health, card.MaxHealth);
                result.StatChanges["maxHealth"] = -2;
                result.Description = "Flesh withers and decays! -2 Max Health";
                break;
            case 2:
                card.Humanity = Math.Max(0, card.Humanity - 20);
                result.StatChanges["humanity"] = -20;
                result.Description = "Mind fragments under radiation! -20 Humanity";
                break;
        }
        
        return result;
    }
    
    private MutationResult ApplyExtremeMutation(Card card)
    {
        var roll = _random.Next(2);
        var result = new MutationResult(MutationType.Extreme, "");
        
        if (roll == 0)
        {
            // Extreme positive
            card.Attack += 4;
            card.MaxHealth += 6;
            card.Health = card.MaxHealth;
            result.StatChanges["attack"] = 4;
            result.StatChanges["maxHealth"] = 6;
            result.Description = "EXTREME MUTATION! Flesh bubbles and reforms! +4 Attack, +6 Max Health";
        }
        else
        {
            // Extreme negative
            card.Attack = Math.Max(1, card.Attack - 2);
            card.MaxHealth = Math.Max(1, card.MaxHealth - 3);
            card.Health = Math.Min(card.Health, card.MaxHealth);
            card.Humanity = Math.Max(0, card.Humanity - 40);
            result.StatChanges["attack"] = -2;
            result.StatChanges["maxHealth"] = -3;
            result.StatChanges["humanity"] = -40;
            result.Description = "CATASTROPHIC MUTATION! Body contorts grotesquely! -2 Attack, -3 Max Health, -40 Humanity";
        }
        
        return result;
    }
    
    private MutationResult ApplyDeathMutation(Card card)
    {
        card.IsDead = true;
        card.Health = 0;
        
        return new MutationResult(MutationType.Death, 
            "Fatal radiation exposure! The card collapses into ash and bone.");
    }
}
