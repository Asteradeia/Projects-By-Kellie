using VaultFever.Cards;
using Xunit;

namespace VaultFever.Tests;

/// <summary>
/// Tests for abomination behavior and transformation.
/// </summary>
public class AbominationTests
{
    [Fact]
    public void ShouldAttackRandomly_WhenMindless_ReturnsTrue()
    {
        // Arrange
        var config = new MutationConfig { RandomAttackChance = 1.0 }; // Force random attack
        var context = new CombatContext(config, seed: 42);
        var abomination = new Card("Abomination", 10, 20)
        {
            IsAbomination = true,
            IsMindless = true
        };
        
        // Act
        var shouldAttackRandomly = Abomination.ShouldAttackRandomly(abomination, context);
        
        // Assert
        Assert.True(shouldAttackRandomly);
    }
    
    [Fact]
    public void ShouldAttackRandomly_WhenNotMindless_ReturnsFalse()
    {
        // Arrange
        var context = new CombatContext(seed: 42);
        var abomination = new Card("Abomination", 10, 20)
        {
            IsAbomination = true,
            IsMindless = false
        };
        
        // Act
        var shouldAttackRandomly = Abomination.ShouldAttackRandomly(abomination, context);
        
        // Assert
        Assert.False(shouldAttackRandomly);
    }
    
    [Fact]
    public void ApplySelfDamage_WhenUnstable_DamagesCard()
    {
        // Arrange
        var config = new MutationConfig { SelfDamageChance = 1.0 }; // Force self-damage
        var context = new CombatContext(config, seed: 42);
        var abomination = new Card("Unstable", 10, 20)
        {
            IsAbomination = true,
            IsUnstable = true
        };
        var initialHealth = abomination.Health;
        
        // Act
        Abomination.ApplySelfDamage(abomination, context);
        
        // Assert
        Assert.True(abomination.Health < initialHealth);
    }
    
    [Fact]
    public void ApplySelfDamage_WhenNotUnstable_NoEffect()
    {
        // Arrange
        var context = new CombatContext(seed: 42);
        var abomination = new Card("Stable", 10, 20)
        {
            IsAbomination = true,
            IsUnstable = false
        };
        var initialHealth = abomination.Health;
        
        // Act
        Abomination.ApplySelfDamage(abomination, context);
        
        // Assert
        Assert.Equal(initialHealth, abomination.Health);
    }
    
    [Fact]
    public void SelectMindlessTarget_SelectsFromAllCards()
    {
        // Arrange
        var context = new CombatContext(seed: 42);
        var attacker = new Card("Mindless", 10, 20) { IsMindless = true };
        var ally = new Card("Ally", 5, 10);
        var enemy = new Card("Enemy", 5, 10);
        var allCards = new List<Card> { attacker, ally, enemy };
        
        // Act
        var target = Abomination.SelectMindlessTarget(attacker, allCards, context);
        
        // Assert
        Assert.NotNull(target);
        Assert.NotEqual(attacker.Id, target.Id); // Should not target self
    }
    
    [Fact]
    public void SelectMindlessTarget_WhenNotMindless_ReturnsNull()
    {
        // Arrange
        var context = new CombatContext(seed: 42);
        var attacker = new Card("Normal", 10, 20) { IsMindless = false };
        var allCards = new List<Card> { attacker };
        
        // Act
        var target = Abomination.SelectMindlessTarget(attacker, allCards, context);
        
        // Assert
        Assert.Null(target);
    }
    
    [Fact]
    public void GetTraitDescription_WithTraits_ReturnsDescription()
    {
        // Arrange
        var abomination = new Card("Abomination", 10, 20)
        {
            IsAbomination = true,
            IsMindless = true,
            IsRadiating = true
        };
        
        // Act
        var description = Abomination.GetTraitDescription(abomination);
        
        // Assert
        Assert.Contains("Mindless", description);
        Assert.Contains("Radiating", description);
    }
    
    [Fact]
    public void GetTraitDescription_WithoutAbomination_ReturnsEmpty()
    {
        // Arrange
        var normalCard = new Card("Normal", 5, 10);
        
        // Act
        var description = Abomination.GetTraitDescription(normalCard);
        
        // Assert
        Assert.Empty(description);
    }
    
    [Fact]
    public void TransformationThreshold_MultipleConfigs_WorksCorrectly()
    {
        // Test with threshold 3
        var config3 = new MutationConfig { AbominationThreshold = 3, PositiveMutationChance = 1.0 };
        var mutationSystem3 = new MutationSystem(config3, seed: 42);
        var card3 = new Card("Test", 5, 10);
        
        mutationSystem3.ApplyRadiation(card3);
        mutationSystem3.ApplyRadiation(card3);
        Assert.False(card3.IsAbomination); // Not yet
        
        mutationSystem3.ApplyRadiation(card3);
        Assert.True(card3.IsAbomination); // Now transformed
        
        // Test with threshold 5
        var config5 = new MutationConfig { AbominationThreshold = 5, PositiveMutationChance = 1.0 };
        var mutationSystem5 = new MutationSystem(config5, seed: 42);
        var card5 = new Card("Test", 5, 10);
        
        for (int i = 0; i < 4; i++)
        {
            mutationSystem5.ApplyRadiation(card5);
        }
        Assert.False(card5.IsAbomination); // Not yet
        
        mutationSystem5.ApplyRadiation(card5);
        Assert.True(card5.IsAbomination); // Now transformed
    }
}
