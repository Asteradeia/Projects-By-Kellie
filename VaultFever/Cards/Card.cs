using System;
using System.Collections.Generic;

namespace VaultFever.Cards
{
    /// <summary>
    /// Represents a card in the battle system.
    /// Cards can be used by both the player and enemies.
    /// </summary>
    public class Card
    {
        /// <summary>
        /// Unique identifier for the card.
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// Display name of the card.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Flavor text describing the card.
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Attack damage value.
        /// </summary>
        public int Attack { get; set; }

        /// <summary>
        /// Health/durability value.
        /// </summary>
        public int Health { get; set; }

        /// <summary>
        /// Current health (can be damaged during combat).
        /// </summary>
        public int CurrentHealth { get; set; }

        /// <summary>
        /// Resource cost to play the card.
        /// </summary>
        public int Cost { get; set; }

        /// <summary>
        /// Special abilities this card has.
        /// </summary>
        public List<CardAbility> Abilities { get; set; }

        /// <summary>
        /// Temporary status effects on this card.
        /// </summary>
        public List<StatusEffect> StatusEffects { get; set; }

        /// <summary>
        /// Card rarity level.
        /// </summary>
        public CardRarity Rarity { get; set; }

        public Card(string id, string name, string description, int attack, int health, int cost, CardRarity rarity = CardRarity.Common)
        {
            Id = id;
            Name = name;
            Description = description;
            Attack = attack;
            Health = health;
            CurrentHealth = health;
            Cost = cost;
            Rarity = rarity;
            Abilities = new List<CardAbility>();
            StatusEffects = new List<StatusEffect>();
        }

        /// <summary>
        /// Create a copy of this card.
        /// </summary>
        /// <returns>A new card instance with the same properties</returns>
        public Card Clone()
        {
            var clone = new Card(Id, Name, Description, Attack, Health, Cost, Rarity);
            clone.Abilities.AddRange(Abilities);
            return clone;
        }

        /// <summary>
        /// Deal damage to this card.
        /// </summary>
        /// <param name="damage">Amount of damage to deal</param>
        /// <returns>True if the card is destroyed (health <= 0)</returns>
        public bool TakeDamage(int damage)
        {
            CurrentHealth -= damage;
            return CurrentHealth <= 0;
        }

        /// <summary>
        /// Heal this card.
        /// </summary>
        /// <param name="amount">Amount to heal</param>
        public void Heal(int amount)
        {
            CurrentHealth = Math.Min(CurrentHealth + amount, Health);
        }

        /// <summary>
        /// Apply a status effect to this card.
        /// </summary>
        /// <param name="effect">The status effect to apply</param>
        public void ApplyStatusEffect(StatusEffect effect)
        {
            StatusEffects.Add(effect);
        }

        /// <summary>
        /// Remove expired status effects.
        /// </summary>
        public void UpdateStatusEffects()
        {
            StatusEffects.RemoveAll(effect => effect.Duration <= 0);
            foreach (var effect in StatusEffects)
            {
                effect.Duration--;
            }
        }

        /// <summary>
        /// Reset the card to its original state.
        /// </summary>
        public void Reset()
        {
            CurrentHealth = Health;
            StatusEffects.Clear();
        }
    }

    /// <summary>
    /// Types of card abilities.
    /// </summary>
    public enum CardAbility
    {
        None,
        Poison,        // Deals damage over time
        Lifesteal,     // Heals when dealing damage
        Shield,        // Reduces incoming damage
        Thorns,        // Reflects damage back
        FirstStrike,   // Attacks first in combat
        Regenerate,    // Heals over time
        Splash,        // Damages multiple targets
        Stun,          // Prevents enemy from attacking
        Draw,          // Draws additional cards
        Mutate         // Randomly changes stats
    }

    /// <summary>
    /// Card rarity levels.
    /// </summary>
    public enum CardRarity
    {
        Common,
        Uncommon,
        Rare,
        Epic,
        Legendary
    }

    /// <summary>
    /// Temporary status effect that can be applied to cards.
    /// </summary>
    public class StatusEffect
    {
        public string Name { get; set; }
        public StatusEffectType Type { get; set; }
        public int Magnitude { get; set; }
        public int Duration { get; set; }

        public StatusEffect(string name, StatusEffectType type, int magnitude, int duration)
        {
            Name = name;
            Type = type;
            Magnitude = magnitude;
            Duration = duration;
        }
    }

    /// <summary>
    /// Types of status effects.
    /// </summary>
    public enum StatusEffectType
    {
        Buff,          // Increases stats
        Debuff,        // Decreases stats
        DamageOverTime,
        HealOverTime,
        Stun,
        Shield
    }
}
