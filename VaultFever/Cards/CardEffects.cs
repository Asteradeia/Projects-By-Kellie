using System;
using System.Collections.Generic;

namespace VaultFever.Cards
{
    /// <summary>
    /// Interface for card effect implementations.
    /// </summary>
    public interface ICardEffect
    {
        string Name { get; }
        string Description { get; }
        void Apply(Card source, Card? target, CombatContext context);
    }

    /// <summary>
    /// Context information for combat effects.
    /// </summary>
    public class CombatContext
    {
        public List<Card> PlayerCards { get; set; }
        public List<Card> EnemyCards { get; set; }
        public int PlayerHealth { get; set; }
        public int EnemyHealth { get; set; }

        public CombatContext()
        {
            PlayerCards = new List<Card>();
            EnemyCards = new List<Card>();
        }
    }

    /// <summary>
    /// Factory for creating card effects based on abilities.
    /// </summary>
    public static class CardEffects
    {
        /// <summary>
        /// Get the appropriate effect implementation for a card ability.
        /// </summary>
        /// <param name="ability">The card ability type</param>
        /// <returns>Effect implementation</returns>
        public static ICardEffect GetEffect(CardAbility ability)
        {
            return ability switch
            {
                CardAbility.Poison => new PoisonEffect(),
                CardAbility.Lifesteal => new LifestealEffect(),
                CardAbility.Shield => new ShieldEffect(),
                CardAbility.Thorns => new ThornsEffect(),
                CardAbility.FirstStrike => new FirstStrikeEffect(),
                CardAbility.Regenerate => new RegenerateEffect(),
                CardAbility.Splash => new SplashEffect(),
                CardAbility.Stun => new StunEffect(),
                CardAbility.Draw => new DrawEffect(),
                CardAbility.Mutate => new MutateEffect(),
                _ => new NoEffect()
            };
        }
    }

    /// <summary>
    /// No effect (default).
    /// </summary>
    public class NoEffect : ICardEffect
    {
        public string Name => "None";
        public string Description => "No special effect";

        public void Apply(Card source, Card? target, CombatContext context)
        {
            // No effect
        }
    }

    /// <summary>
    /// Poison effect: Deals damage over time to target.
    /// </summary>
    public class PoisonEffect : ICardEffect
    {
        public string Name => "Poison";
        public string Description => "Inflicts poison, dealing 2 damage per turn for 3 turns";

        public void Apply(Card source, Card? target, CombatContext context)
        {
            if (target != null)
            {
                var effect = new StatusEffect("Poison", StatusEffectType.DamageOverTime, 2, 3);
                target.ApplyStatusEffect(effect);
            }
        }
    }

    /// <summary>
    /// Lifesteal effect: Heals source when dealing damage.
    /// </summary>
    public class LifestealEffect : ICardEffect
    {
        public string Name => "Lifesteal";
        public string Description => "Heals for 50% of damage dealt";

        public void Apply(Card source, Card? target, CombatContext context)
        {
            if (target != null)
            {
                int healAmount = source.Attack / 2;
                source.Heal(healAmount);
            }
        }
    }

    /// <summary>
    /// Shield effect: Reduces incoming damage.
    /// </summary>
    public class ShieldEffect : ICardEffect
    {
        public string Name => "Shield";
        public string Description => "Reduces incoming damage by 2 for 2 turns";

        public void Apply(Card source, Card? target, CombatContext context)
        {
            var effect = new StatusEffect("Shield", StatusEffectType.Shield, 2, 2);
            source.ApplyStatusEffect(effect);
        }
    }

    /// <summary>
    /// Thorns effect: Reflects damage back to attacker.
    /// </summary>
    public class ThornsEffect : ICardEffect
    {
        public string Name => "Thorns";
        public string Description => "Reflects 1 damage back to attackers";

        public void Apply(Card source, Card? target, CombatContext context)
        {
            if (target != null)
            {
                target.TakeDamage(1);
            }
        }
    }

    /// <summary>
    /// First Strike effect: Attacks before opponent.
    /// </summary>
    public class FirstStrikeEffect : ICardEffect
    {
        public string Name => "First Strike";
        public string Description => "Attacks before the opponent can respond";

        public void Apply(Card source, Card? target, CombatContext context)
        {
            // Handled by combat system turn order
        }
    }

    /// <summary>
    /// Regenerate effect: Heals over time.
    /// </summary>
    public class RegenerateEffect : ICardEffect
    {
        public string Name => "Regenerate";
        public string Description => "Heals 1 health per turn for 3 turns";

        public void Apply(Card source, Card? target, CombatContext context)
        {
            var effect = new StatusEffect("Regenerate", StatusEffectType.HealOverTime, 1, 3);
            source.ApplyStatusEffect(effect);
        }
    }

    /// <summary>
    /// Splash effect: Damages multiple targets.
    /// </summary>
    public class SplashEffect : ICardEffect
    {
        public string Name => "Splash";
        public string Description => "Deals 1 damage to all enemy cards";

        public void Apply(Card source, Card? target, CombatContext context)
        {
            foreach (var card in context.EnemyCards)
            {
                if (card != target)
                {
                    card.TakeDamage(1);
                }
            }
        }
    }

    /// <summary>
    /// Stun effect: Prevents target from attacking.
    /// </summary>
    public class StunEffect : ICardEffect
    {
        public string Name => "Stun";
        public string Description => "Prevents target from attacking for 1 turn";

        public void Apply(Card source, Card? target, CombatContext context)
        {
            if (target != null)
            {
                var effect = new StatusEffect("Stun", StatusEffectType.Stun, 1, 1);
                target.ApplyStatusEffect(effect);
            }
        }
    }

    /// <summary>
    /// Draw effect: Draws additional cards.
    /// </summary>
    public class DrawEffect : ICardEffect
    {
        public string Name => "Draw";
        public string Description => "Draw 1 additional card";

        public void Apply(Card source, Card? target, CombatContext context)
        {
            // Handled by combat system when card is played
        }
    }

    /// <summary>
    /// Mutate effect: Randomly changes card stats.
    /// </summary>
    public class MutateEffect : ICardEffect
    {
        public string Name => "Mutate";
        public string Description => "Randomly changes attack and health by ±2";

        private Random _random = new Random();

        public void Apply(Card source, Card? target, CombatContext context)
        {
            Card cardToMutate = target ?? source;
            int attackChange = _random.Next(-2, 3); // -2 to +2
            int healthChange = _random.Next(-2, 3);

            cardToMutate.Attack = Math.Max(0, cardToMutate.Attack + attackChange);
            cardToMutate.Health = Math.Max(1, cardToMutate.Health + healthChange);
            cardToMutate.CurrentHealth = Math.Min(cardToMutate.CurrentHealth, cardToMutate.Health);
        }
    }
}
