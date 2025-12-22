using VaultFever.Cards;
using VaultFever.Cards.Abilities;
using Xunit;

namespace VaultFever.Tests;

/// <summary>
/// Tests for card abilities.
/// </summary>
public class AbilityTests
{
    [Fact]
    public void ExtraLimbAbility_AllowsTwoAttacks()
    {
        // Arrange
        var ability = new ExtraLimbAbility();
        var attacker = new Card("Mutant", 5, 10);
        var target = new Card("Enemy", 3, 8);
        var context = new CombatContext(seed: 42);
        
        // Act
        ability.OnActivate(attacker, target, context);
        var canAttackAgain = ability.CanAttackAgain();
        
        // Assert
        Assert.True(canAttackAgain);
        Assert.Equal(3, target.Health); // 8 - 5 = 3
    }
    
    [Fact]
    public void InfectiousAbility_WithGuaranteedKill_KillsTarget()
    {
        // Arrange
        var ability = new InfectiousAbility(killChance: 1.0);
        var attacker = new Card("Infected", 2, 10);
        var target = new Card("Victim", 5, 20);
        var context = new CombatContext(seed: 42);
        
        // Act
        ability.OnActivate(attacker, target, context);
        
        // Assert
        Assert.True(target.IsDead);
        Assert.Equal(0, target.Health);
    }
    
    [Fact]
    public void InfectiousAbility_WithZeroChance_DoesNotKill()
    {
        // Arrange
        var ability = new InfectiousAbility(killChance: 0.0);
        var attacker = new Card("Infected", 2, 10);
        var target = new Card("Victim", 5, 20);
        var context = new CombatContext(seed: 42);
        
        // Act
        ability.OnActivate(attacker, target, context);
        
        // Assert
        Assert.False(target.IsDead);
        Assert.Equal(20, target.Health); // No damage from infectious
    }
    
    [Fact]
    public void CannibalizeAbility_AbsorbsStatsAndKillsTarget()
    {
        // Arrange
        var ability = new CannibalizeAbility();
        var cannibal = new Card("Cannibal", 5, 10);
        var victim = new Card("Victim", 6, 12);
        var context = new CombatContext(seed: 42);
        context.FriendlyCards.Add(cannibal);
        context.FriendlyCards.Add(victim);
        
        var initialAttack = cannibal.Attack;
        var initialHealth = cannibal.MaxHealth;
        var initialHumanity = cannibal.Humanity;
        
        // Act
        ability.OnActivate(cannibal, victim, context);
        
        // Assert
        Assert.True(victim.IsDead);
        Assert.True(cannibal.Attack > initialAttack); // Absorbed attack
        Assert.True(cannibal.MaxHealth > initialHealth); // Absorbed health
        Assert.True(cannibal.Humanity < initialHumanity); // Lost humanity
    }
    
    [Fact]
    public void CannibalizeAbility_CannotActivateWithoutFriendly()
    {
        // Arrange
        var ability = new CannibalizeAbility();
        var cannibal = new Card("Cannibal", 5, 10);
        var context = new CombatContext(seed: 42);
        context.FriendlyCards.Add(cannibal);
        
        // Act
        var canActivate = ability.CanActivate(cannibal, context);
        
        // Assert
        Assert.False(canActivate); // No other friendly cards to cannibalize
    }
    
    [Fact]
    public void ParasiticAbility_DrainsHealthFromTarget()
    {
        // Arrange
        var ability = new ParasiticAbility(drainAmount: 3);
        var parasite = new Card("Parasite", 2, 10);
        parasite.Health = 7; // Damaged
        var target = new Card("Host", 5, 15);
        var context = new CombatContext(seed: 42);
        context.EnemyCards.Add(target);
        
        // Act
        ability.OnActivate(parasite, target, context);
        
        // Assert
        Assert.Equal(12, target.Health); // 15 - 3 = 12
        Assert.Equal(10, parasite.Health); // 7 + 3 = 10 (capped at max)
    }
    
    [Fact]
    public void FeralAbility_ProvidesAttackBonus()
    {
        // Arrange
        var ability = new FeralAbility(attackBonus: 3);
        
        // Act
        var bonus = ability.GetAttackBonus();
        
        // Assert
        Assert.Equal(3, bonus);
    }
    
    [Fact]
    public void DecayAbility_DamagesOwnerEachTurn()
    {
        // Arrange
        var ability = new DecayAbility(damagePerTurn: 2);
        var decayingCard = new Card("Decaying", 5, 10);
        var context = new CombatContext(seed: 42);
        
        // Act
        ability.OnActivate(decayingCard, null, context);
        
        // Assert
        Assert.Equal(8, decayingCard.Health); // 10 - 2 = 8
    }
    
    [Fact]
    public void DecayAbility_CanKillOwner()
    {
        // Arrange
        var ability = new DecayAbility(damagePerTurn: 5);
        var decayingCard = new Card("Decaying", 5, 3);
        var context = new CombatContext(seed: 42);
        
        // Act
        ability.OnActivate(decayingCard, null, context);
        
        // Assert
        Assert.True(decayingCard.IsDead);
        Assert.Equal(0, decayingCard.Health);
    }
}
