using VaultFever.Cards;
using VaultFever.Cards.Abilities;

namespace VaultFever.World.Encounters;

/// <summary>
/// Cannibal settlement encounter with choice-driven consequences.
/// </summary>
public class CannibalSettlement : IEncounter
{
    public string EncounterId => "cannibal_settlement";
    public string Name => "Cannibal Settlement";
    public string Description => "You stumble upon a settlement. Strange smells waft from cooking fires. The inhabitants eye you with hungry interest...";
    
    private Card? _selectedCard;
    
    public List<EncounterChoice> GetChoices()
    {
        return new List<EncounterChoice>
        {
            new EncounterChoice
            {
                Text = "Accept their feast",
                Description = "Join the cannibals in their meal. One of your cards will gain the Cannibalize ability, but lose humanity.",
                IsAvailable = true
            },
            new EncounterChoice
            {
                Text = "Inspect the settlement",
                Description = "Carefully observe the settlement to gather clues and evidence without committing.",
                IsAvailable = true
            },
            new EncounterChoice
            {
                Text = "Refuse and leave",
                Description = "Politely decline and back away from the settlement.",
                IsAvailable = true
            }
        };
    }
    
    /// <summary>
    /// Sets which card will gain the Cannibalize ability (for choice 0).
    /// </summary>
    public void SetSelectedCard(Card card)
    {
        _selectedCard = card;
    }
    
    public EncounterOutcome ExecuteChoice(int choiceIndex, EncounterContext context)
    {
        switch (choiceIndex)
        {
            case 0:
                return AcceptFeast(context);
            case 1:
                return InspectSettlement(context);
            default:
                return RefuseAndLeave(context);
        }
    }
    
    private EncounterOutcome AcceptFeast(EncounterContext context)
    {
        // Select a random card if none specified
        if (_selectedCard == null && context.PlayerDeck.Any())
        {
            var availableCards = context.PlayerDeck.Where(c => !c.IsDead).ToList();
            if (availableCards.Any())
            {
                var index = context.Random.Next(availableCards.Count);
                _selectedCard = availableCards[index];
            }
        }
        
        if (_selectedCard == null)
        {
            return new EncounterOutcome
            {
                NarrativeText = "You have no cards to participate in the feast.",
                Success = false
            };
        }
        
        var outcome = new EncounterOutcome
        {
            Success = true,
            NarrativeText = $"You sit among the cannibals and partake in their dark feast...\n\n"
        };
        
        // Grant Cannibalize ability if not already present
        if (!_selectedCard.Abilities.Any(a => a.AbilityId == "cannibalize"))
        {
            var cannibalizeAbility = new CannibalizeAbility();
            _selectedCard.Abilities.Add(cannibalizeAbility);
            outcome.NarrativeText += $"{_selectedCard.Name} has gained the CANNIBALIZE ability!\n";
        }
        
        // Reduce humanity
        var humanityLoss = 40;
        _selectedCard.Humanity = Math.Max(0, _selectedCard.Humanity - humanityLoss);
        outcome.NarrativeText += $"{_selectedCard.Name} loses {humanityLoss} Humanity. Humanity is now {_selectedCard.Humanity}.";
        outcome.Penalties["humanity"] = humanityLoss;
        
        // Small stat boost as reward
        _selectedCard.Attack += 1;
        _selectedCard.MaxHealth += 2;
        _selectedCard.Health = Math.Min(_selectedCard.Health + 2, _selectedCard.MaxHealth);
        outcome.Rewards["attack"] = 1;
        outcome.Rewards["health"] = 2;
        
        outcome.NarrativeText += $"\nThe dark meal strengthens {_selectedCard.Name}: +1 Attack, +2 Max Health.";
        
        return outcome;
    }
    
    private EncounterOutcome InspectSettlement(EncounterContext context)
    {
        var outcome = new EncounterOutcome
        {
            Success = true,
            NarrativeText = "You carefully observe the settlement from a distance...\n\n"
        };
        
        // Random chance to find useful items or information
        var roll = context.Random.NextDouble();
        
        if (roll < 0.3)
        {
            // Find supplies
            outcome.NarrativeText += "You spot a cache of supplies left unguarded. You take some food and medicine.";
            outcome.Rewards["food"] = context.Random.Next(2, 5);
            outcome.Rewards["medicine"] = context.Random.Next(1, 3);
        }
        else if (roll < 0.6)
        {
            // Gain information
            outcome.NarrativeText += "You overhear conversations about safe routes and dangerous areas. This knowledge will be useful.";
            outcome.Rewards["intelligence"] = 1;
        }
        else
        {
            // Nothing found
            outcome.NarrativeText += "You don't find anything of value, but you learn more about their disturbing practices.";
        }
        
        return outcome;
    }
    
    private EncounterOutcome RefuseAndLeave(EncounterContext context)
    {
        return new EncounterOutcome
        {
            NarrativeText = "You politely decline their offer and back away slowly. They watch you leave with disappointed, hungry eyes.",
            Success = true
        };
    }
}
