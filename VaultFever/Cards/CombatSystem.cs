using System;
using System.Collections.Generic;
using System.Linq;
using VaultFever.Core;

namespace VaultFever.Cards
{
    /// <summary>
    /// Result of a combat encounter.
    /// </summary>
    public enum CombatResult
    {
        Victory,
        Defeat,
        Ongoing,
        Fled
    }

    /// <summary>
    /// Manages turn-based card combat between player and enemy.
    /// </summary>
    public class CombatSystem
    {
        private Deck _playerDeck;
        private Deck _enemyDeck;
        private List<Card> _playerField;
        private List<Card> _enemyField;
        private int _playerHealth;
        private int _enemyHealth;
        private int _maxPlayerHealth;
        private int _maxEnemyHealth;
        private int _playerResources;
        private int _maxPlayerResources;
        private int _enemyResources;
        private int _maxEnemyResources;
        private int _turn;
        private bool _isPlayerTurn;
        private Random _random;
        private CombatResult _result;

        /// <summary>
        /// Maximum number of cards on the field per side.
        /// </summary>
        public const int MaxFieldSize = 4;

        /// <summary>
        /// Current combat result status.
        /// </summary>
        public CombatResult Result => _result;

        /// <summary>
        /// Current turn number.
        /// </summary>
        public int Turn => _turn;

        /// <summary>
        /// Whether it's currently the player's turn.
        /// </summary>
        public bool IsPlayerTurn => _isPlayerTurn;

        /// <summary>
        /// Player's current health.
        /// </summary>
        public int PlayerHealth => _playerHealth;

        /// <summary>
        /// Enemy's current health.
        /// </summary>
        public int EnemyHealth => _enemyHealth;

        /// <summary>
        /// Player's current resources.
        /// </summary>
        public int PlayerResources => _playerResources;

        /// <summary>
        /// Cards in player's hand.
        /// </summary>
        public IReadOnlyList<Card> PlayerHand => _playerDeck.Hand;

        /// <summary>
        /// Cards on player's field.
        /// </summary>
        public IReadOnlyList<Card> PlayerField => _playerField.AsReadOnly();

        /// <summary>
        /// Cards on enemy's field.
        /// </summary>
        public IReadOnlyList<Card> EnemyField => _enemyField.AsReadOnly();

        public CombatSystem(Deck playerDeck, Deck enemyDeck, int playerHealth = 30, int enemyHealth = 30)
        {
            _playerDeck = playerDeck;
            _enemyDeck = enemyDeck;
            _playerField = new List<Card>();
            _enemyField = new List<Card>();
            _playerHealth = playerHealth;
            _maxPlayerHealth = playerHealth;
            _enemyHealth = enemyHealth;
            _maxEnemyHealth = enemyHealth;
            _maxPlayerResources = 10;
            _maxEnemyResources = 10;
            _playerResources = 1;
            _enemyResources = 1;
            _turn = 0;
            _isPlayerTurn = true;
            _random = new Random();
            _result = CombatResult.Ongoing;
        }

        /// <summary>
        /// Initialize combat and draw starting hands.
        /// </summary>
        public void StartCombat()
        {
            _playerDeck.Reset();
            _enemyDeck.Reset();

            // Draw starting hands
            _playerDeck.DrawMultiple(5);
            _enemyDeck.DrawMultiple(5);

            // Trigger combat start event
            EventSystem.Instance.TriggerEvent(new GameEvent(GameEventType.CombatStart));
        }

        /// <summary>
        /// Start a new turn.
        /// </summary>
        public void StartTurn()
        {
            _turn++;
            
            if (_isPlayerTurn)
            {
                // Restore player resources
                _playerResources = Math.Min(_maxPlayerResources, _turn);
                
                // Draw a card
                _playerDeck.Draw();
                
                // Update status effects on player cards
                UpdateFieldStatusEffects(_playerField);
            }
            else
            {
                // Restore enemy resources
                _enemyResources = Math.Min(_maxEnemyResources, _turn);
                
                // Draw a card
                _enemyDeck.Draw();
                
                // Update status effects on enemy cards
                UpdateFieldStatusEffects(_enemyField);
                
                // Enemy AI takes turn
                ExecuteEnemyTurn();
            }
        }

        /// <summary>
        /// End the current turn.
        /// </summary>
        public void EndTurn()
        {
            _isPlayerTurn = !_isPlayerTurn;
            StartTurn();
        }

        /// <summary>
        /// Player plays a card from hand.
        /// </summary>
        /// <param name="card">The card to play</param>
        /// <param name="targetIndex">Optional target index on enemy field</param>
        /// <returns>True if card was successfully played</returns>
        public bool PlayCard(Card card, int targetIndex = -1)
        {
            if (!_isPlayerTurn || _result != CombatResult.Ongoing)
            {
                return false;
            }

            if (!_playerDeck.Hand.Contains(card))
            {
                return false;
            }

            if (card.Cost > _playerResources)
            {
                return false;
            }

            if (_playerField.Count >= MaxFieldSize)
            {
                return false;
            }

            // Pay cost
            _playerResources -= card.Cost;

            // Play the card
            _playerDeck.PlayCard(card);
            _playerField.Add(card);

            // Apply card abilities
            ApplyCardAbilities(card, targetIndex >= 0 && targetIndex < _enemyField.Count ? _enemyField[targetIndex] : null, true);

            return true;
        }

        /// <summary>
        /// Execute combat phase where cards attack.
        /// </summary>
        public void ExecuteCombat()
        {
            var context = new CombatContext
            {
                PlayerCards = _playerField,
                EnemyCards = _enemyField,
                PlayerHealth = _playerHealth,
                EnemyHealth = _enemyHealth
            };

            // Player cards attack enemy cards
            for (int i = 0; i < _playerField.Count && i < _enemyField.Count; i++)
            {
                var playerCard = _playerField[i];
                var enemyCard = _enemyField[i];

                if (!IsStunned(playerCard))
                {
                    // Apply damage
                    bool enemyDestroyed = enemyCard.TakeDamage(playerCard.Attack);
                    if (enemyDestroyed)
                    {
                        _enemyField.RemoveAt(i);
                        i--;
                    }
                }

                if (i < _enemyField.Count && !IsStunned(enemyCard))
                {
                    bool playerDestroyed = playerCard.TakeDamage(enemyCard.Attack);
                    if (playerDestroyed)
                    {
                        _playerField.RemoveAt(i);
                        i--;
                    }
                }
            }

            // Remaining player cards attack enemy directly
            for (int i = _enemyField.Count; i < _playerField.Count; i++)
            {
                if (!IsStunned(_playerField[i]))
                {
                    _enemyHealth -= _playerField[i].Attack;
                }
            }

            // Remaining enemy cards attack player directly
            for (int i = _playerField.Count; i < _enemyField.Count; i++)
            {
                if (!IsStunned(_enemyField[i]))
                {
                    _playerHealth -= _enemyField[i].Attack;
                }
            }

            CheckWinCondition();
        }

        /// <summary>
        /// Simple enemy AI that plays cards randomly.
        /// </summary>
        private void ExecuteEnemyTurn()
        {
            var enemyHand = _enemyDeck.Hand.ToList();

            // Play cards until out of resources or field is full
            foreach (var card in enemyHand)
            {
                if (card.Cost <= _enemyResources && _enemyField.Count < MaxFieldSize)
                {
                    _enemyResources -= card.Cost;
                    _enemyDeck.PlayCard(card);
                    _enemyField.Add(card);

                    // Apply abilities (random target)
                    int targetIndex = _playerField.Count > 0 ? _random.Next(_playerField.Count) : -1;
                    Card? target = targetIndex >= 0 ? _playerField[targetIndex] : null;
                    ApplyCardAbilities(card, target, false);
                }
            }
        }

        /// <summary>
        /// Apply card abilities when played.
        /// </summary>
        private void ApplyCardAbilities(Card card, Card? target, bool isPlayer)
        {
            var context = new CombatContext
            {
                PlayerCards = isPlayer ? _playerField : _enemyField,
                EnemyCards = isPlayer ? _enemyField : _playerField,
                PlayerHealth = isPlayer ? _playerHealth : _enemyHealth,
                EnemyHealth = isPlayer ? _enemyHealth : _playerHealth
            };

            foreach (var ability in card.Abilities)
            {
                var effect = CardEffects.GetEffect(ability);
                effect.Apply(card, target, context);
            }
        }

        /// <summary>
        /// Update status effects on cards in a field.
        /// </summary>
        private void UpdateFieldStatusEffects(List<Card> field)
        {
            foreach (var card in field)
            {
                // Apply damage/heal over time effects
                foreach (var effect in card.StatusEffects)
                {
                    if (effect.Type == StatusEffectType.DamageOverTime)
                    {
                        card.TakeDamage(effect.Magnitude);
                    }
                    else if (effect.Type == StatusEffectType.HealOverTime)
                    {
                        card.Heal(effect.Magnitude);
                    }
                }

                card.UpdateStatusEffects();
            }

            // Remove destroyed cards
            field.RemoveAll(c => c.CurrentHealth <= 0);
        }

        /// <summary>
        /// Check if a card is stunned.
        /// </summary>
        private bool IsStunned(Card card)
        {
            return card.StatusEffects.Any(e => e.Type == StatusEffectType.Stun);
        }

        /// <summary>
        /// Check if combat has ended.
        /// </summary>
        private void CheckWinCondition()
        {
            if (_playerHealth <= 0)
            {
                _result = CombatResult.Defeat;
                EventSystem.Instance.TriggerEvent(new GameEvent(GameEventType.CombatEnd, _result));
            }
            else if (_enemyHealth <= 0)
            {
                _result = CombatResult.Victory;
                EventSystem.Instance.TriggerEvent(new GameEvent(GameEventType.CombatEnd, _result));
            }
        }

        /// <summary>
        /// Attempt to flee from combat.
        /// </summary>
        /// <returns>True if flee was successful</returns>
        public bool TryFlee()
        {
            // 50% chance to flee
            if (_random.Next(2) == 0)
            {
                _result = CombatResult.Fled;
                EventSystem.Instance.TriggerEvent(new GameEvent(GameEventType.CombatEnd, _result));
                return true;
            }
            return false;
        }
    }
}
