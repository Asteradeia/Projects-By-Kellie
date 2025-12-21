using System;
using VaultFever.Cards;

namespace VaultFever.Player
{
    /// <summary>
    /// Represents the player character.
    /// </summary>
    public class PlayerCharacter
    {
        /// <summary>
        /// Player's name.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Player's current health.
        /// </summary>
        public int Health { get; set; }

        /// <summary>
        /// Player's maximum health.
        /// </summary>
        public int MaxHealth { get; set; }

        /// <summary>
        /// Player's inventory.
        /// </summary>
        public Inventory Inventory { get; private set; }

        /// <summary>
        /// Player's card deck.
        /// </summary>
        public Deck Deck { get; private set; }

        /// <summary>
        /// Player's current level.
        /// </summary>
        public int Level { get; set; }

        /// <summary>
        /// Player's experience points.
        /// </summary>
        public int Experience { get; set; }

        /// <summary>
        /// Experience needed for next level.
        /// </summary>
        public int ExperienceToNextLevel { get; private set; }

        /// <summary>
        /// Whether the player is alive.
        /// </summary>
        public bool IsAlive => Health > 0;

        /// <summary>
        /// Player statistics.
        /// </summary>
        public PlayerStats Stats { get; private set; }

        /// <summary>
        /// Event triggered when player takes damage.
        /// </summary>
        public event Action<int>? OnDamaged;

        /// <summary>
        /// Event triggered when player is healed.
        /// </summary>
        public event Action<int>? OnHealed;

        /// <summary>
        /// Event triggered when player levels up.
        /// </summary>
        public event Action<int>? OnLevelUp;

        /// <summary>
        /// Event triggered when player dies.
        /// </summary>
        public event Action? OnDeath;

        public PlayerCharacter(string name, int maxHealth = 100)
        {
            Name = name;
            MaxHealth = maxHealth;
            Health = maxHealth;
            Inventory = new Inventory();
            Deck = new Deck();
            Level = 1;
            Experience = 0;
            ExperienceToNextLevel = 100;
            Stats = new PlayerStats();

            InitializeStartingDeck();
        }

        /// <summary>
        /// Deal damage to the player.
        /// </summary>
        /// <param name="damage">Amount of damage</param>
        public void TakeDamage(int damage)
        {
            if (!IsAlive)
            {
                return;
            }

            int actualDamage = Math.Max(0, damage - Stats.Defense);
            Health = Math.Max(0, Health - actualDamage);

            OnDamaged?.Invoke(actualDamage);

            if (!IsAlive)
            {
                Die();
            }
        }

        /// <summary>
        /// Heal the player.
        /// </summary>
        /// <param name="amount">Amount to heal</param>
        public void Heal(int amount)
        {
            if (!IsAlive)
            {
                return;
            }

            int actualHealing = Math.Min(amount, MaxHealth - Health);
            Health += actualHealing;

            OnHealed?.Invoke(actualHealing);
        }

        /// <summary>
        /// Add experience to the player.
        /// </summary>
        /// <param name="amount">Amount of experience to add</param>
        public void AddExperience(int amount)
        {
            Experience += amount;

            while (Experience >= ExperienceToNextLevel)
            {
                LevelUp();
            }
        }

        /// <summary>
        /// Level up the player.
        /// </summary>
        private void LevelUp()
        {
            Level++;
            Experience -= ExperienceToNextLevel;
            ExperienceToNextLevel = (int)(ExperienceToNextLevel * 1.5f);

            // Increase stats on level up
            MaxHealth += 10;
            Health = MaxHealth;
            Stats.Attack += 1;
            Stats.Defense += 1;

            OnLevelUp?.Invoke(Level);
        }

        /// <summary>
        /// Handle player death.
        /// </summary>
        private void Die()
        {
            OnDeath?.Invoke();
        }

        /// <summary>
        /// Restore player to full health.
        /// </summary>
        public void RestoreHealth()
        {
            Health = MaxHealth;
        }

        /// <summary>
        /// Initialize the player's starting deck with basic cards.
        /// </summary>
        private void InitializeStartingDeck()
        {
            // Add some basic starter cards
            var scavenger = new Card("scavenger", "Vault Scavenger", 
                "A desperate survivor, armed with makeshift weapons.", 2, 3, 1, CardRarity.Common);
            
            var defender = new Card("defender", "Vault Defender",
                "Hardened by years of survival in the vault.", 1, 4, 2, CardRarity.Common);
            defender.Abilities.Add(CardAbility.Shield);

            var raider = new Card("raider", "Wasteland Raider",
                "Fierce and unpredictable. Attacks with reckless abandon.", 3, 2, 2, CardRarity.Common);

            var medic = new Card("medic", "Vault Medic",
                "Knowledge of pre-war medicine keeps allies alive.", 1, 2, 2, CardRarity.Common);
            medic.Abilities.Add(CardAbility.Regenerate);

            // Add multiple copies of each card
            for (int i = 0; i < 2; i++)
            {
                Deck.AddCard(scavenger);
                Deck.AddCard(defender);
                Deck.AddCard(raider);
                Deck.AddCard(medic);
            }

            Deck.Reset();
        }

        /// <summary>
        /// Rest to restore health and resources.
        /// </summary>
        public void Rest()
        {
            Heal(MaxHealth / 2);
        }
    }

    /// <summary>
    /// Player statistics.
    /// </summary>
    public class PlayerStats
    {
        public int Attack { get; set; }
        public int Defense { get; set; }
        public int Luck { get; set; }

        public PlayerStats()
        {
            Attack = 5;
            Defense = 2;
            Luck = 1;
        }
    }
}
