using VaultFever.Cards;

namespace VaultFever.World.Encounters;

/// <summary>
/// Gambler encounter where player can wager cards or resources.
/// </summary>
public class GamblerEncounter : IEncounter
{
    public string EncounterId => "gambler";
    public string Name => "The Gambler";
    public string Description => "A mysterious figure offers you a game of chance. Risk your cards or resources for greater rewards...";
    
    private WagerType _wagerType = WagerType.None;
    private int _wagerAmount;
    private Card? _wageredCard;
    
    public enum WagerType
    {
        None,
        Card,
        Health,
        Resources
    }
    
    public List<EncounterChoice> GetChoices()
    {
        return new List<EncounterChoice>
        {
            new EncounterChoice
            {
                Text = "Wager a card",
                Description = "Risk one of your cards. Win: Gain a mutated copy. Lose: Card is lost.",
                IsAvailable = true
            },
            new EncounterChoice
            {
                Text = "Wager health",
                Description = "Risk health points. Win: Gain resources. Lose: Take damage.",
                IsAvailable = true
            },
            new EncounterChoice
            {
                Text = "Wager resources",
                Description = "Risk your resources. Win: Double your wager. Lose: Lose your wager.",
                IsAvailable = true
            },
            new EncounterChoice
            {
                Text = "Refuse to gamble",
                Description = "Walk away from the gambler.",
                IsAvailable = true
            }
        };
    }
    
    /// <summary>
    /// Sets up a card wager.
    /// </summary>
    public void SetCardWager(Card card)
    {
        _wagerType = WagerType.Card;
        _wageredCard = card;
    }
    
    /// <summary>
    /// Sets up a health wager.
    /// </summary>
    public void SetHealthWager(int amount)
    {
        _wagerType = WagerType.Health;
        _wagerAmount = amount;
    }
    
    /// <summary>
    /// Sets up a resource wager.
    /// </summary>
    public void SetResourceWager(int amount)
    {
        _wagerType = WagerType.Resources;
        _wagerAmount = amount;
    }
    
    public EncounterOutcome ExecuteChoice(int choiceIndex, EncounterContext context)
    {
        if (choiceIndex == 3)
        {
            return new EncounterOutcome
            {
                NarrativeText = "You wisely decline the gambler's offer and walk away. They tip their hat to you.",
                Success = true
            };
        }
        
        // Determine win/loss (50% chance with seeded RNG)
        var won = ResolveWager(context.Random);
        
        switch (choiceIndex)
        {
            case 0:
                return ResolveCardWager(won, context);
            case 1:
                return ResolveHealthWager(won, context);
            case 2:
                return ResolveResourceWager(won, context);
            default:
                return new EncounterOutcome
                {
                    NarrativeText = "Invalid choice.",
                    Success = false
                };
        }
    }
    
    /// <summary>
    /// Resolves the wager with deterministic outcome.
    /// </summary>
    public bool ResolveWager(Random random)
    {
        return random.NextDouble() >= 0.5;
    }
    
    private EncounterOutcome ResolveCardWager(bool won, EncounterContext context)
    {
        if (_wageredCard == null)
        {
            return new EncounterOutcome
            {
                NarrativeText = "Error: No card was wagered.",
                Success = false
            };
        }
        
        var outcome = new EncounterOutcome();
        
        if (won)
        {
            // Win: Create a mutated copy of the card
            var copy = new Card(_wageredCard.Name + " (Enhanced)", _wageredCard.Attack + 2, _wageredCard.MaxHealth + 2);
            copy.MutationCount = 1;
            context.PlayerDeck.Add(copy);
            
            outcome.Success = true;
            outcome.NarrativeText = $"You WIN! The gambler returns {_wageredCard.Name} along with an enhanced copy: {copy.Name}!\n" +
                                   $"The copy has +2 Attack and +2 Health!";
            outcome.Rewards["card"] = 1;
        }
        else
        {
            // Lose: Card is taken
            _wageredCard.IsDead = true;
            context.PlayerDeck.Remove(_wageredCard);
            
            outcome.Success = false;
            outcome.NarrativeText = $"You LOSE! The gambler takes {_wageredCard.Name} with a cruel smile.";
            outcome.Penalties["card"] = 1;
        }
        
        return outcome;
    }
    
    private EncounterOutcome ResolveHealthWager(bool won, EncounterContext context)
    {
        var outcome = new EncounterOutcome();
        var healthWager = _wagerAmount > 0 ? _wagerAmount : 5; // Default 5 health
        
        if (won)
        {
            // Win: Gain resources
            outcome.Success = true;
            outcome.NarrativeText = $"You WIN! The gambler gives you valuable supplies!";
            outcome.Rewards["food"] = context.Random.Next(3, 7);
            outcome.Rewards["medicine"] = context.Random.Next(2, 5);
        }
        else
        {
            // Lose: Take damage to random card
            var livingCards = context.PlayerDeck.Where(c => !c.IsDead).ToList();
            if (livingCards.Any())
            {
                var targetCard = livingCards[context.Random.Next(livingCards.Count)];
                targetCard.TakeDamage(healthWager);
                
                outcome.Success = false;
                outcome.NarrativeText = $"You LOSE! {targetCard.Name} takes {healthWager} damage!";
                outcome.Penalties["health"] = healthWager;
            }
            else
            {
                outcome.Success = false;
                outcome.NarrativeText = "You LOSE, but you have no cards to damage.";
            }
        }
        
        return outcome;
    }
    
    private EncounterOutcome ResolveResourceWager(bool won, EncounterContext context)
    {
        var outcome = new EncounterOutcome();
        var resourceWager = _wagerAmount > 0 ? _wagerAmount : 10; // Default 10 resources
        
        if (won)
        {
            // Win: Double the wager
            outcome.Success = true;
            outcome.NarrativeText = $"You WIN! The gambler doubles your wager!";
            outcome.Rewards["food"] = resourceWager * 2;
        }
        else
        {
            // Lose: Lose the wager
            outcome.Success = false;
            outcome.NarrativeText = $"You LOSE! The gambler takes your {resourceWager} food.";
            outcome.Penalties["food"] = resourceWager;
        }
        
        return outcome;
    }
}
