using VaultFever.Cards;
using VaultFever.Cards.Abilities;
using VaultFever.Saves;
using Xunit;

namespace VaultFever.Tests;

/// <summary>
/// Tests for save/load functionality.
/// </summary>
public class SaveLoadTests
{
    [Fact]
    public void SaveAndLoad_PreservesMutationCounts()
    {
        // Arrange
        var abilityRegistry = CreateAbilityRegistry();
        var saveSystem = new SaveSystem(abilityRegistry);
        
        var card1 = new Card("Mutant", 5, 10) { MutationCount = 2 };
        var card2 = new Card("Warrior", 7, 15) { MutationCount = 0 };
        
        var originalState = new GameState
        {
            PlayerDeck = new List<Card> { card1, card2 },
            CurrentStage = 5
        };
        
        var tempFile = Path.GetTempFileName();
        
        try
        {
            // Act
            saveSystem.SaveGame(originalState, tempFile);
            var loadedState = saveSystem.LoadGame(tempFile);
            
            // Assert
            Assert.Equal(2, loadedState.PlayerDeck.Count);
            Assert.Equal(2, loadedState.PlayerDeck[0].MutationCount);
            Assert.Equal(0, loadedState.PlayerDeck[1].MutationCount);
            Assert.Equal(5, loadedState.CurrentStage);
        }
        finally
        {
            if (File.Exists(tempFile))
                File.Delete(tempFile);
        }
    }
    
    [Fact]
    public void SaveAndLoad_PreservesAbominationFlags()
    {
        // Arrange
        var abilityRegistry = CreateAbilityRegistry();
        var saveSystem = new SaveSystem(abilityRegistry);
        
        var abomination = new Card("Abomination", 10, 20)
        {
            IsAbomination = true,
            IsMindless = true,
            IsUnstable = false,
            IsRadiating = true,
            MutationCount = 5,
            Humanity = 0
        };
        
        var originalState = new GameState
        {
            PlayerDeck = new List<Card> { abomination }
        };
        
        var tempFile = Path.GetTempFileName();
        
        try
        {
            // Act
            saveSystem.SaveGame(originalState, tempFile);
            var loadedState = saveSystem.LoadGame(tempFile);
            
            // Assert
            var loadedCard = loadedState.PlayerDeck[0];
            Assert.True(loadedCard.IsAbomination);
            Assert.True(loadedCard.IsMindless);
            Assert.False(loadedCard.IsUnstable);
            Assert.True(loadedCard.IsRadiating);
            Assert.Equal(5, loadedCard.MutationCount);
            Assert.Equal(0, loadedCard.Humanity);
        }
        finally
        {
            if (File.Exists(tempFile))
                File.Delete(tempFile);
        }
    }
    
    [Fact]
    public void SaveAndLoad_PreservesAbilities()
    {
        // Arrange
        var abilityRegistry = CreateAbilityRegistry();
        var saveSystem = new SaveSystem(abilityRegistry);
        
        var card = new Card("Enhanced", 5, 10);
        card.Abilities.Add(new ExtraLimbAbility());
        card.Abilities.Add(new InfectiousAbility());
        
        var originalState = new GameState
        {
            PlayerDeck = new List<Card> { card }
        };
        
        var tempFile = Path.GetTempFileName();
        
        try
        {
            // Act
            saveSystem.SaveGame(originalState, tempFile);
            var loadedState = saveSystem.LoadGame(tempFile);
            
            // Assert
            var loadedCard = loadedState.PlayerDeck[0];
            Assert.Equal(2, loadedCard.Abilities.Count);
            Assert.Contains(loadedCard.Abilities, a => a.AbilityId == "extra_limb");
            Assert.Contains(loadedCard.Abilities, a => a.AbilityId == "infectious");
        }
        finally
        {
            if (File.Exists(tempFile))
                File.Delete(tempFile);
        }
    }
    
    [Fact]
    public void SaveAndLoad_PreservesResources()
    {
        // Arrange
        var abilityRegistry = CreateAbilityRegistry();
        var saveSystem = new SaveSystem(abilityRegistry);
        
        var originalState = new GameState
        {
            Resources = new Dictionary<string, int>
            {
                ["food"] = 25,
                ["medicine"] = 10,
                ["ammo"] = 15
            }
        };
        
        var tempFile = Path.GetTempFileName();
        
        try
        {
            // Act
            saveSystem.SaveGame(originalState, tempFile);
            var loadedState = saveSystem.LoadGame(tempFile);
            
            // Assert
            Assert.Equal(25, loadedState.Resources["food"]);
            Assert.Equal(10, loadedState.Resources["medicine"]);
            Assert.Equal(15, loadedState.Resources["ammo"]);
        }
        finally
        {
            if (File.Exists(tempFile))
                File.Delete(tempFile);
        }
    }
    
    [Fact]
    public void SaveAndLoad_PreservesDeadCards()
    {
        // Arrange
        var abilityRegistry = CreateAbilityRegistry();
        var saveSystem = new SaveSystem(abilityRegistry);
        
        var deadCard = new Card("Fallen", 5, 10) { IsDead = true, Health = 0 };
        
        var originalState = new GameState
        {
            DeadCards = new List<Card> { deadCard }
        };
        
        var tempFile = Path.GetTempFileName();
        
        try
        {
            // Act
            saveSystem.SaveGame(originalState, tempFile);
            var loadedState = saveSystem.LoadGame(tempFile);
            
            // Assert
            Assert.Single(loadedState.DeadCards);
            Assert.True(loadedState.DeadCards[0].IsDead);
            Assert.Equal(0, loadedState.DeadCards[0].Health);
        }
        finally
        {
            if (File.Exists(tempFile))
                File.Delete(tempFile);
        }
    }
    
    [Fact]
    public void SaveAndLoad_PreservesMutationConfig()
    {
        // Arrange
        var abilityRegistry = CreateAbilityRegistry();
        var saveSystem = new SaveSystem(abilityRegistry);
        
        var customConfig = new MutationConfig
        {
            PositiveMutationChance = 0.5,
            NegativeMutationChance = 0.3,
            AbominationThreshold = 5,
            MindlessChance = 0.7
        };
        
        var originalState = new GameState
        {
            MutationConfig = customConfig
        };
        
        var tempFile = Path.GetTempFileName();
        
        try
        {
            // Act
            saveSystem.SaveGame(originalState, tempFile);
            var loadedState = saveSystem.LoadGame(tempFile);
            
            // Assert
            Assert.Equal(0.5, loadedState.MutationConfig.PositiveMutationChance);
            Assert.Equal(0.3, loadedState.MutationConfig.NegativeMutationChance);
            Assert.Equal(5, loadedState.MutationConfig.AbominationThreshold);
            Assert.Equal(0.7, loadedState.MutationConfig.MindlessChance);
        }
        finally
        {
            if (File.Exists(tempFile))
                File.Delete(tempFile);
        }
    }
    
    [Fact]
    public void SaveExists_WithExistingFile_ReturnsTrue()
    {
        // Arrange
        var abilityRegistry = CreateAbilityRegistry();
        var saveSystem = new SaveSystem(abilityRegistry);
        var tempFile = Path.GetTempFileName();
        
        try
        {
            // Act
            var exists = saveSystem.SaveExists(tempFile);
            
            // Assert
            Assert.True(exists);
        }
        finally
        {
            if (File.Exists(tempFile))
                File.Delete(tempFile);
        }
    }
    
    [Fact]
    public void SaveExists_WithNonExistingFile_ReturnsFalse()
    {
        // Arrange
        var abilityRegistry = CreateAbilityRegistry();
        var saveSystem = new SaveSystem(abilityRegistry);
        var fakePath = Path.Combine(Path.GetTempPath(), "nonexistent_save.json");
        
        // Act
        var exists = saveSystem.SaveExists(fakePath);
        
        // Assert
        Assert.False(exists);
    }
    
    private Dictionary<string, IAbility> CreateAbilityRegistry()
    {
        return new Dictionary<string, IAbility>
        {
            ["extra_limb"] = new ExtraLimbAbility(),
            ["infectious"] = new InfectiousAbility(),
            ["cannibalize"] = new CannibalizeAbility(),
            ["parasitic"] = new ParasiticAbility(),
            ["feral"] = new FeralAbility(),
            ["decay"] = new DecayAbility()
        };
    }
}
