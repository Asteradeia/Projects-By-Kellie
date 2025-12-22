namespace VaultFever.Cards;

/// <summary>
/// Represents a card in the game with stats, abilities, and mutation tracking.
/// </summary>
public class Card
{
    /// <summary>
    /// Unique identifier for this card instance.
    /// </summary>
    public string Id { get; set; } = Guid.NewGuid().ToString();
    
    /// <summary>
    /// Card name.
    /// </summary>
    public string Name { get; set; } = "Unknown Card";
    
    /// <summary>
    /// Current attack value.
    /// </summary>
    public int Attack { get; set; }
    
    /// <summary>
    /// Current health value.
    /// </summary>
    public int Health { get; set; }
    
    /// <summary>
    /// Maximum health.
    /// </summary>
    public int MaxHealth { get; set; }
    
    /// <summary>
    /// Number of mutations this card has accumulated.
    /// </summary>
    public int MutationCount { get; set; }
    
    /// <summary>
    /// Whether this card has transformed into an abomination.
    /// </summary>
    public bool IsAbomination { get; set; }
    
    /// <summary>
    /// Whether this card is mindless (random targeting).
    /// </summary>
    public bool IsMindless { get; set; }
    
    /// <summary>
    /// Whether this card is unstable (may self-damage).
    /// </summary>
    public bool IsUnstable { get; set; }
    
    /// <summary>
    /// Whether this card radiates (affects nearby cards).
    /// </summary>
    public bool IsRadiating { get; set; }
    
    /// <summary>
    /// Whether this card is dead.
    /// </summary>
    public bool IsDead { get; set; }
    
    /// <summary>
    /// List of abilities this card possesses.
    /// </summary>
    public List<IAbility> Abilities { get; set; } = new();
    
    /// <summary>
    /// Humanity level (0-100), decreased by negative actions like cannibalism.
    /// </summary>
    public int Humanity { get; set; } = 100;
    
    /// <summary>
    /// Creates a new card with base stats.
    /// </summary>
    public Card(string name, int attack, int health)
    {
        Name = name;
        Attack = attack;
        Health = health;
        MaxHealth = health;
    }
    
    /// <summary>
    /// Serializes the card to a dictionary for save/load.
    /// </summary>
    public Dictionary<string, object> Serialize()
    {
        return new Dictionary<string, object>
        {
            ["id"] = Id,
            ["name"] = Name,
            ["attack"] = Attack,
            ["health"] = Health,
            ["maxHealth"] = MaxHealth,
            ["mutationCount"] = MutationCount,
            ["isAbomination"] = IsAbomination,
            ["isMindless"] = IsMindless,
            ["isUnstable"] = IsUnstable,
            ["isRadiating"] = IsRadiating,
            ["isDead"] = IsDead,
            ["humanity"] = Humanity,
            ["abilities"] = Abilities.Select(a => a.AbilityId).ToList()
        };
    }
    
    /// <summary>
    /// Deserializes a card from a dictionary.
    /// </summary>
    public static Card Deserialize(Dictionary<string, object> data, Dictionary<string, IAbility> abilityRegistry)
    {
        var card = new Card(
            data["name"].ToString() ?? "Unknown",
            Convert.ToInt32(data["attack"]),
            Convert.ToInt32(data["health"])
        )
        {
            Id = data["id"].ToString() ?? Guid.NewGuid().ToString(),
            MaxHealth = Convert.ToInt32(data["maxHealth"]),
            MutationCount = Convert.ToInt32(data["mutationCount"]),
            IsAbomination = Convert.ToBoolean(data["isAbomination"]),
            IsMindless = Convert.ToBoolean(data["isMindless"]),
            IsUnstable = Convert.ToBoolean(data["isUnstable"]),
            IsRadiating = Convert.ToBoolean(data["isRadiating"]),
            IsDead = Convert.ToBoolean(data["isDead"]),
            Humanity = Convert.ToInt32(data["humanity"])
        };
        
        // Restore abilities
        if (data.ContainsKey("abilities") && data["abilities"] is List<object> abilityIds)
        {
            foreach (var abilityId in abilityIds)
            {
                if (abilityId != null && abilityRegistry.TryGetValue(abilityId.ToString()!, out var ability))
                {
                    card.Abilities.Add(ability);
                }
            }
        }
        
        return card;
    }
    
    /// <summary>
    /// Takes damage and updates health.
    /// </summary>
    public void TakeDamage(int amount)
    {
        Health -= amount;
        if (Health <= 0)
        {
            Health = 0;
            IsDead = true;
        }
    }
    
    /// <summary>
    /// Heals the card up to max health.
    /// </summary>
    public void Heal(int amount)
    {
        Health = Math.Min(Health + amount, MaxHealth);
    }
}
