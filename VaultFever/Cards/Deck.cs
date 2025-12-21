using System;
using System.Collections.Generic;

namespace VaultFever.Cards
{
    /// <summary>
    /// Manages a collection of cards with draw, discard, and shuffle mechanics.
    /// </summary>
    public class Deck
    {
        private List<Card> _drawPile;
        private List<Card> _hand;
        private List<Card> _discardPile;
        private Random _random;
        private int _maxHandSize;

        /// <summary>
        /// Cards in the draw pile.
        /// </summary>
        public IReadOnlyList<Card> DrawPile => _drawPile.AsReadOnly();

        /// <summary>
        /// Cards currently in hand.
        /// </summary>
        public IReadOnlyList<Card> Hand => _hand.AsReadOnly();

        /// <summary>
        /// Cards in the discard pile.
        /// </summary>
        public IReadOnlyList<Card> DiscardPile => _discardPile.AsReadOnly();

        /// <summary>
        /// Maximum number of cards that can be held in hand.
        /// </summary>
        public int MaxHandSize
        {
            get => _maxHandSize;
            set => _maxHandSize = value;
        }

        /// <summary>
        /// Total number of cards across all piles.
        /// </summary>
        public int TotalCards => _drawPile.Count + _hand.Count + _discardPile.Count;

        public Deck(int maxHandSize = 10)
        {
            _drawPile = new List<Card>();
            _hand = new List<Card>();
            _discardPile = new List<Card>();
            _random = new Random();
            _maxHandSize = maxHandSize;
        }

        /// <summary>
        /// Add a card to the deck (goes to discard pile by default).
        /// </summary>
        /// <param name="card">The card to add</param>
        public void AddCard(Card card)
        {
            _discardPile.Add(card.Clone());
        }

        /// <summary>
        /// Add multiple cards to the deck.
        /// </summary>
        /// <param name="cards">The cards to add</param>
        public void AddCards(IEnumerable<Card> cards)
        {
            foreach (var card in cards)
            {
                AddCard(card);
            }
        }

        /// <summary>
        /// Shuffle the discard pile back into the draw pile.
        /// </summary>
        public void ShuffleDiscardIntoDraw()
        {
            _drawPile.AddRange(_discardPile);
            _discardPile.Clear();
            Shuffle();
        }

        /// <summary>
        /// Shuffle the draw pile.
        /// </summary>
        public void Shuffle()
        {
            // Fisher-Yates shuffle algorithm
            int n = _drawPile.Count;
            while (n > 1)
            {
                n--;
                int k = _random.Next(n + 1);
                Card temp = _drawPile[k];
                _drawPile[k] = _drawPile[n];
                _drawPile[n] = temp;
            }
        }

        /// <summary>
        /// Draw a card from the draw pile to the hand.
        /// Automatically shuffles discard pile if draw pile is empty.
        /// </summary>
        /// <returns>The drawn card, or null if deck is completely empty</returns>
        public Card? Draw()
        {
            // Check if hand is full
            if (_hand.Count >= _maxHandSize)
            {
                return null;
            }

            // If draw pile is empty, shuffle discard into it
            if (_drawPile.Count == 0)
            {
                if (_discardPile.Count == 0)
                {
                    return null; // No cards left
                }
                ShuffleDiscardIntoDraw();
            }

            // Draw the top card
            Card card = _drawPile[0];
            _drawPile.RemoveAt(0);
            _hand.Add(card);
            return card;
        }

        /// <summary>
        /// Draw multiple cards.
        /// </summary>
        /// <param name="count">Number of cards to draw</param>
        /// <returns>List of drawn cards</returns>
        public List<Card> DrawMultiple(int count)
        {
            var drawn = new List<Card>();
            for (int i = 0; i < count; i++)
            {
                var card = Draw();
                if (card != null)
                {
                    drawn.Add(card);
                }
                else
                {
                    break; // Can't draw any more
                }
            }
            return drawn;
        }

        /// <summary>
        /// Play a card from hand (moves it to discard pile).
        /// </summary>
        /// <param name="card">The card to play</param>
        /// <returns>True if the card was successfully played</returns>
        public bool PlayCard(Card card)
        {
            if (_hand.Contains(card))
            {
                _hand.Remove(card);
                _discardPile.Add(card);
                return true;
            }
            return false;
        }

        /// <summary>
        /// Discard a card from hand without playing it.
        /// </summary>
        /// <param name="card">The card to discard</param>
        /// <returns>True if the card was successfully discarded</returns>
        public bool DiscardCard(Card card)
        {
            if (_hand.Contains(card))
            {
                _hand.Remove(card);
                _discardPile.Add(card);
                return true;
            }
            return false;
        }

        /// <summary>
        /// Discard all cards from hand.
        /// </summary>
        public void DiscardHand()
        {
            _discardPile.AddRange(_hand);
            _hand.Clear();
        }

        /// <summary>
        /// Reset the deck to initial state (all cards in draw pile).
        /// </summary>
        public void Reset()
        {
            _drawPile.AddRange(_hand);
            _drawPile.AddRange(_discardPile);
            _hand.Clear();
            _discardPile.Clear();
            
            // Reset all cards to their original state
            foreach (var card in _drawPile)
            {
                card.Reset();
            }
            
            Shuffle();
        }

        /// <summary>
        /// Remove a card completely from the deck.
        /// </summary>
        /// <param name="cardId">ID of the card to remove</param>
        /// <returns>True if card was found and removed</returns>
        public bool RemoveCard(string cardId)
        {
            // Try to remove from each pile
            var removed = _drawPile.RemoveAll(c => c.Id == cardId) > 0;
            removed |= _hand.RemoveAll(c => c.Id == cardId) > 0;
            removed |= _discardPile.RemoveAll(c => c.Id == cardId) > 0;
            return removed;
        }
    }
}
