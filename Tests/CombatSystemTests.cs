using VaultFever.Cards;
using VaultFever.Cards.Abilities;
using Xunit;

namespace VaultFever.Tests;

/// <summary>
/// Tests for the combat system.
/// </summary>
public class CombatSystemTests
{
    [Fact]
    public void ExecuteTurn_ProcessesAllCards()
    {
        // Arrange
        var config = new MutationConfig();
        var context = new CombatContext(config, seed: 42);
        var mutationSystem = new MutationSystem(config, seed: 42);
        
        var friendly = new Card("Friendly", 5, 15);
        var enemy = new Card("Enemy", 3, 10);
        
        context.FriendlyCards.Add(friendly);
        context.EnemyCards.Add(enemy);
        
        var combatSystem = new CombatSystem(context, mutationSystem);
        
        // Act
        combatSystem.ExecuteTurn();
        
        // Assert
        Assert.True(enemy.Health < 10 || friendly.Health < 15); // Someone took damage
    }
    
    [Fact]
    public void ExecuteTurn_WithExtraLimb_AttacksTwice()
    {
        // Arrange
        var config = new MutationConfig();
        var context = new CombatContext(config, seed: 42);
        var mutationSystem = new MutationSystem(config, seed: 42);
        
        var friendly = new Card("Attacker", 5, 15);
        friendly.Abilities.Add(new ExtraLimbAbility());
        
        var enemy = new Card("Target", 3, 20);
        
        context.FriendlyCards.Add(friendly);
        context.EnemyCards.Add(enemy);
        
        // Act
        var combatSystem = new CombatSystem(context, mutationSystem);
        combatSystem.ExecuteTurn();
        
        // Assert
        // Enemy should take damage from two attacks (2 * 5 = 10 damage)
        Assert.True(enemy.Health <= 10);
    }
    
    [Fact]
    public void ExecuteTurn_WithInfectious_CanInstantKill()
    {
        // Arrange
        var config = new MutationConfig();
        var context = new CombatContext(config, seed: 42);
        var mutationSystem = new MutationSystem(config, seed: 42);
        
        var friendly = new Card("Infected", 1, 15);
        friendly.Abilities.Add(new InfectiousAbility(killChance: 1.0));
        
        var enemy = new Card("Victim", 10, 100);
        
        context.FriendlyCards.Add(friendly);
        context.EnemyCards.Add(enemy);
        
        var combatSystem = new CombatSystem(context, mutationSystem);
        
        // Act
        combatSystem.ExecuteTurn();
        
        // Assert
        Assert.True(enemy.IsDead);
    }
    
    [Fact]
    public void ExecuteTurn_WithDecay_DamagesSelf()
    {
        // Arrange
        var config = new MutationConfig();
        var context = new CombatContext(config, seed: 42);
        var mutationSystem = new MutationSystem(config, seed: 42);
        
        var decaying = new Card("Decaying", 5, 15);
        decaying.Abilities.Add(new DecayAbility(damagePerTurn: 3));
        
        context.FriendlyCards.Add(decaying);
        context.EnemyCards.Add(new Card("Enemy", 3, 10));
        
        var combatSystem = new CombatSystem(context, mutationSystem);
        
        // Act
        combatSystem.ExecuteTurn();
        
        // Assert
        Assert.True(decaying.Health < 15); // Should have taken decay damage
    }
    
    [Fact]
    public void IsCombatOver_WhenOneSideDefeated_ReturnsTrue()
    {
        // Arrange
        var config = new MutationConfig();
        var context = new CombatContext(config, seed: 42);
        var mutationSystem = new MutationSystem(config, seed: 42);
        
        var friendly = new Card("Friendly", 5, 15);
        var enemy = new Card("Enemy", 3, 10) { IsDead = true };
        
        context.FriendlyCards.Add(friendly);
        context.EnemyCards.Add(enemy);
        
        var combatSystem = new CombatSystem(context, mutationSystem);
        
        // Act
        var isOver = combatSystem.IsCombatOver();
        
        // Assert
        Assert.True(isOver);
    }
    
    [Fact]
    public void DidFriendlyWin_WhenEnemiesDefeated_ReturnsTrue()
    {
        // Arrange
        var config = new MutationConfig();
        var context = new CombatContext(config, seed: 42);
        var mutationSystem = new MutationSystem(config, seed: 42);
        
        var friendly = new Card("Friendly", 5, 15);
        var enemy = new Card("Enemy", 3, 10) { IsDead = true };
        
        context.FriendlyCards.Add(friendly);
        context.EnemyCards.Add(enemy);
        
        var combatSystem = new CombatSystem(context, mutationSystem);
        
        // Act
        var didWin = combatSystem.DidFriendlyWin();
        
        // Assert
        Assert.True(didWin);
    }
    
    [Fact]
    public void OnCardDeath_WhenCardDies_EventFires()
    {
        // Arrange
        var config = new MutationConfig();
        var context = new CombatContext(config, seed: 42);
        var mutationSystem = new MutationSystem(config, seed: 42);
        
        var friendly = new Card("Friendly", 100, 15); // High attack to kill enemy
        var enemy = new Card("Enemy", 3, 1);
        
        context.FriendlyCards.Add(friendly);
        context.EnemyCards.Add(enemy);
        
        var combatSystem = new CombatSystem(context, mutationSystem);
        
        Card? deadCard = null;
        combatSystem.OnCardDeath += (card) => deadCard = card;
        
        // Act
        combatSystem.ExecuteTurn();
        
        // Assert
        Assert.NotNull(deadCard);
        Assert.True(deadCard.IsDead);
    }
}
