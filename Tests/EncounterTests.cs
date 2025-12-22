using VaultFever.Cards;
using VaultFever.World.Encounters;
using Xunit;

namespace VaultFever.Tests;

/// <summary>
/// Tests for encounter systems.
/// </summary>
public class EncounterTests
{
    [Fact]
    public void IrradiationChamber_ExposeCard_AppliesMutation()
    {
        // Arrange
        var encounter = new IrradiationChamber();
        var config = new MutationConfig { PositiveMutationChance = 1.0 };
        var mutationSystem = new MutationSystem(config, seed: 42);
        var context = new EncounterContext(seed: 42, config: config)
        {
            MutationSystem = mutationSystem
        };
        
        var testCard = new Card("Test", 5, 10);
        encounter.SetSelectedCard(testCard);
        
        // Act
        var outcome = encounter.ExecuteChoice(0, context); // Choice 0 = expose card
        
        // Assert
        Assert.True(outcome.Success);
        Assert.Equal(1, testCard.MutationCount);
    }
    
    [Fact]
    public void IrradiationChamber_LeaveEncounter_NoMutation()
    {
        // Arrange
        var encounter = new IrradiationChamber();
        var context = new EncounterContext(seed: 42);
        
        // Act
        var outcome = encounter.ExecuteChoice(1, context); // Choice 1 = leave
        
        // Assert
        Assert.True(outcome.Success);
        Assert.Contains("leave", outcome.NarrativeText.ToLower());
    }
    
    [Fact]
    public void CannibalSettlement_AcceptFeast_GainsCannibalizeAbility()
    {
        // Arrange
        var encounter = new CannibalSettlement();
        var context = new EncounterContext(seed: 42);
        var testCard = new Card("Survivor", 5, 10);
        context.PlayerDeck.Add(testCard);
        encounter.SetSelectedCard(testCard);
        
        var initialHumanity = testCard.Humanity;
        
        // Act
        var outcome = encounter.ExecuteChoice(0, context); // Choice 0 = accept feast
        
        // Assert
        Assert.True(outcome.Success);
        Assert.True(testCard.Abilities.Any(a => a.AbilityId == "cannibalize"));
        Assert.True(testCard.Humanity < initialHumanity);
    }
    
    [Fact]
    public void CannibalSettlement_Inspect_MayFindRewards()
    {
        // Arrange
        var encounter = new CannibalSettlement();
        var context = new EncounterContext(seed: 42);
        
        // Act
        var outcome = encounter.ExecuteChoice(1, context); // Choice 1 = inspect
        
        // Assert
        Assert.True(outcome.Success);
        Assert.NotEmpty(outcome.NarrativeText);
    }
    
    [Fact]
    public void CannibalSettlement_Refuse_SafeExit()
    {
        // Arrange
        var encounter = new CannibalSettlement();
        var context = new EncounterContext(seed: 42);
        
        // Act
        var outcome = encounter.ExecuteChoice(2, context); // Choice 2 = refuse
        
        // Assert
        Assert.True(outcome.Success);
        Assert.Contains("decline", outcome.NarrativeText.ToLower());
    }
    
    [Fact]
    public void GetChoices_AllEncounters_ReturnValidChoices()
    {
        // Arrange & Act
        var irradiationChoices = new IrradiationChamber().GetChoices();
        var cannibalChoices = new CannibalSettlement().GetChoices();
        var gamblerChoices = new GamblerEncounter().GetChoices();
        
        // Assert
        Assert.NotEmpty(irradiationChoices);
        Assert.NotEmpty(cannibalChoices);
        Assert.NotEmpty(gamblerChoices);
        
        Assert.All(irradiationChoices, c => Assert.False(string.IsNullOrEmpty(c.Text)));
        Assert.All(cannibalChoices, c => Assert.False(string.IsNullOrEmpty(c.Text)));
        Assert.All(gamblerChoices, c => Assert.False(string.IsNullOrEmpty(c.Text)));
    }
}
