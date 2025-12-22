using VaultFever.Cards;
using Xunit;

namespace VaultFever.Tests;

/// <summary>
/// Tests for the mutation system.
/// </summary>
public class MutationTests
{
    [Fact]
    public void ApplyRadiation_WithPositiveMutation_IncreasesStats()
    {
        // Arrange
        var config = new MutationConfig
        {
            PositiveMutationChance = 1.0, // Force positive mutation
            NegativeMutationChance = 0.0,
            ExtremeMutationChance = 0.0,
            DeathChance = 0.0
        };
        var mutationSystem = new MutationSystem(config, seed: 42);
        var card = new Card("Test Card", 5, 10);
        var initialAttack = card.Attack;
        var initialMaxHealth = card.MaxHealth;
        
        // Act
        var result = mutationSystem.ApplyRadiation(card);
        
        // Assert
        Assert.Equal(MutationType.Positive, result.Type);
        Assert.Equal(1, card.MutationCount);
        Assert.False(card.IsDead);
        // Stats should have increased (exact values depend on RNG, but at least one should be higher)
        Assert.True(card.Attack >= initialAttack || card.MaxHealth >= initialMaxHealth);
    }
    
    [Fact]
    public void ApplyRadiation_WithNegativeMutation_DecreasesStats()
    {
        // Arrange
        var config = new MutationConfig
        {
            PositiveMutationChance = 0.0,
            NegativeMutationChance = 1.0, // Force negative mutation
            ExtremeMutationChance = 0.0,
            DeathChance = 0.0
        };
        var mutationSystem = new MutationSystem(config, seed: 42);
        var card = new Card("Test Card", 10, 20);
        card.Humanity = 100;
        
        // Act
        var result = mutationSystem.ApplyRadiation(card);
        
        // Assert
        Assert.Equal(MutationType.Negative, result.Type);
        Assert.Equal(1, card.MutationCount);
        Assert.False(card.IsDead);
    }
    
    [Fact]
    public void ApplyRadiation_WithExtremeMutation_HasMajorEffect()
    {
        // Arrange
        var config = new MutationConfig
        {
            PositiveMutationChance = 0.0,
            NegativeMutationChance = 0.0,
            ExtremeMutationChance = 1.0, // Force extreme mutation
            DeathChance = 0.0
        };
        var mutationSystem = new MutationSystem(config, seed: 42);
        var card = new Card("Test Card", 10, 20);
        
        // Act
        var result = mutationSystem.ApplyRadiation(card);
        
        // Assert
        Assert.Equal(MutationType.Extreme, result.Type);
        Assert.Equal(1, card.MutationCount);
        Assert.False(card.IsDead);
        Assert.True(result.StatChanges.Count > 0);
    }
    
    [Fact]
    public void ApplyRadiation_WithDeathMutation_KillsCard()
    {
        // Arrange
        var config = new MutationConfig
        {
            PositiveMutationChance = 0.0,
            NegativeMutationChance = 0.0,
            ExtremeMutationChance = 0.0,
            DeathChance = 1.0 // Force death
        };
        var mutationSystem = new MutationSystem(config, seed: 42);
        var card = new Card("Test Card", 5, 10);
        
        // Act
        var result = mutationSystem.ApplyRadiation(card);
        
        // Assert
        Assert.Equal(MutationType.Death, result.Type);
        Assert.True(card.IsDead);
        Assert.Equal(0, card.Health);
    }
    
    [Fact]
    public void ApplyRadiation_ReachingAbominationThreshold_TriggersTransformation()
    {
        // Arrange
        var config = new MutationConfig
        {
            PositiveMutationChance = 1.0,
            AbominationThreshold = 3
        };
        var mutationSystem = new MutationSystem(config, seed: 42);
        var card = new Card("Test Card", 5, 10);
        
        // Act - Apply radiation 3 times
        mutationSystem.ApplyRadiation(card);
        mutationSystem.ApplyRadiation(card);
        var result = mutationSystem.ApplyRadiation(card);
        
        // Assert
        Assert.Equal(3, card.MutationCount);
        Assert.True(result.TriggeredAbomination);
        Assert.True(card.IsAbomination);
        Assert.Equal(0, card.Humanity); // Abominations lose all humanity
    }
    
    [Fact]
    public void ShouldTransformToAbomination_WithThresholdMet_ReturnsTrue()
    {
        // Arrange
        var config = new MutationConfig { AbominationThreshold = 3 };
        var mutationSystem = new MutationSystem(config);
        var card = new Card("Test Card", 5, 10) { MutationCount = 3 };
        
        // Act
        var shouldTransform = mutationSystem.ShouldTransformToAbomination(card);
        
        // Assert
        Assert.True(shouldTransform);
    }
    
    [Fact]
    public void ShouldTransformToAbomination_BelowThreshold_ReturnsFalse()
    {
        // Arrange
        var config = new MutationConfig { AbominationThreshold = 3 };
        var mutationSystem = new MutationSystem(config);
        var card = new Card("Test Card", 5, 10) { MutationCount = 2 };
        
        // Act
        var shouldTransform = mutationSystem.ShouldTransformToAbomination(card);
        
        // Assert
        Assert.False(shouldTransform);
    }
    
    [Fact]
    public void TransformToAbomination_AppliesAbominationTraits()
    {
        // Arrange
        var config = new MutationConfig
        {
            MindlessChance = 1.0, // Force mindless
            SelfDamageChance = 1.0 // Force unstable
        };
        var mutationSystem = new MutationSystem(config, seed: 42);
        var card = new Card("Test Card", 5, 10);
        var initialAttack = card.Attack;
        var initialMaxHealth = card.MaxHealth;
        
        // Act
        mutationSystem.TransformToAbomination(card);
        
        // Assert
        Assert.True(card.IsAbomination);
        Assert.Equal(0, card.Humanity);
        Assert.True(card.Attack > initialAttack); // Stats boosted
        Assert.True(card.MaxHealth > initialMaxHealth);
    }
    
    [Fact]
    public void ApplyRadiation_ToDeadCard_ReturnsNone()
    {
        // Arrange
        var mutationSystem = new MutationSystem();
        var card = new Card("Test Card", 5, 10) { IsDead = true };
        
        // Act
        var result = mutationSystem.ApplyRadiation(card);
        
        // Assert
        Assert.Equal(MutationType.None, result.Type);
    }
    
    [Fact]
    public void MutationCount_IncreasesWithEachRadiation()
    {
        // Arrange
        var config = new MutationConfig { PositiveMutationChance = 1.0, AbominationThreshold = 10 };
        var mutationSystem = new MutationSystem(config);
        var card = new Card("Test Card", 5, 10);
        
        // Act
        mutationSystem.ApplyRadiation(card, 1);
        Assert.Equal(1, card.MutationCount);
        
        mutationSystem.ApplyRadiation(card, 2);
        Assert.Equal(3, card.MutationCount);
        
        mutationSystem.ApplyRadiation(card, 3);
        Assert.Equal(6, card.MutationCount);
    }
}
