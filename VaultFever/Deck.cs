namespace VaultFever;

/// <summary>
/// Manages a collection of cards with draw, shuffle, and discard functionality
/// </summary>
public class Deck
{
    private List<Card> cards;
    private List<Card> discardPile;
    private Random random;

    public Deck()
    {
        cards = new List<Card>();
        discardPile = new List<Card>();
        random = new Random();
    }

    public void AddCard(Card card)
    {
        cards.Add(card);
    }

    public void Shuffle()
    {
        int n = cards.Count;
        while (n > 1)
        {
            n--;
            int k = random.Next(n + 1);
            Card value = cards[k];
            cards[k] = cards[n];
            cards[n] = value;
        }
    }

    public Card? DrawCard()
    {
        if (cards.Count == 0)
        {
            // Reshuffle discard pile back into deck
            if (discardPile.Count > 0)
            {
                cards.AddRange(discardPile);
                discardPile.Clear();
                Shuffle();
            }
            else
            {
                return null; // No cards available
            }
        }

        if (cards.Count > 0)
        {
            Card card = cards[0];
            cards.RemoveAt(0);
            return card;
        }

        return null;
    }

    public void Discard(Card card)
    {
        discardPile.Add(card);
    }

    public int CardsRemaining => cards.Count;
    public int DiscardPileCount => discardPile.Count;

    public void Reset()
    {
        cards.AddRange(discardPile);
        discardPile.Clear();
        Shuffle();
    }
}
