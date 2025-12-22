using VaultFever.Cards;

namespace VaultFever.World.Encounters;

/// <summary>
/// Irradiation chamber encounter that exposes cards to radiation.
/// </summary>
public class IrradiationChamber : IEncounter
{
    public string EncounterId => "irradiation_chamber";
    public string Name => "Irradiation Chamber";
    public string Description => "A sealed chamber hums with radioactive energy. You could expose one of your cards to the radiation...";
    
    private Card? _selectedCard;
    
    public List<EncounterChoice> GetChoices()
    {
        return new List<EncounterChoice>
        {
            new EncounterChoice
            {
                Text = "Expose a card to radiation",
                Description = "Select one card from your deck or hand to expose to the chamber's radiation. The card will mutate.",
                IsAvailable = true
            },
            new EncounterChoice
            {
                Text = "Leave the chamber",
                Description = "Refuse to risk your cards and leave the chamber safely.",
                IsAvailable = true
            }
        };
    }
    
    /// <summary>
    /// Sets which card to expose to radiation (must be called before ExecuteChoice if choosing option 0).
    /// </summary>
    public void SetSelectedCard(Card card)
    {
        _selectedCard = card;
    }
    
    public EncounterOutcome ExecuteChoice(int choiceIndex, EncounterContext context)
    {
        if (choiceIndex == 0)
        {
            return ExposeCardToRadiation(context);
        }
        else
        {
            return new EncounterOutcome
            {
                NarrativeText = "You decide not to risk your cards and leave the chamber. The door seals behind you with a hiss.",
                Success = true
            };
        }
    }
    
    private EncounterOutcome ExposeCardToRadiation(EncounterContext context)
    {
        if (_selectedCard == null)
        {
            return new EncounterOutcome
            {
                NarrativeText = "Error: No card was selected for radiation exposure.",
                Success = false
            };
        }
        
        if (context.MutationSystem == null)
        {
            return new EncounterOutcome
            {
                NarrativeText = "Error: Mutation system not available.",
                Success = false
            };
        }
        
        // Apply radiation to the selected card
        var mutationResult = context.MutationSystem.ApplyRadiation(_selectedCard, 1);
        
        var outcome = new EncounterOutcome
        {
            Success = mutationResult.Type != MutationType.Death
        };
        
        // Build narrative based on mutation result
        var narrative = $"You push {_selectedCard.Name} into the chamber. Green light bathes the card...\n\n";
        narrative += mutationResult.Description;
        
        if (mutationResult.TriggeredAbomination)
        {
            narrative += $"\n\nHORROR! {_selectedCard.Name} has crossed the threshold and transformed into an ABOMINATION!";
            narrative += $"\n{Abomination.GetTraitDescription(_selectedCard)}";
        }
        
        outcome.NarrativeText = narrative;
        
        return outcome;
    }
}
