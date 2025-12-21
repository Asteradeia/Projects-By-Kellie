namespace VaultFever;

/// <summary>
/// Represents the player with health, resources, hand, and inventory
/// </summary>
public class Player
{
    public int MaxHealth { get; set; }
    public int CurrentHealth { get; set; }
    public int MaxEnergy { get; set; }
    public int CurrentEnergy { get; set; }
    public List<Card> Hand { get; private set; }
    public List<string> Inventory { get; private set; }
    public Deck PlayerDeck { get; private set; }

    public Player(int maxHealth = 100, int maxEnergy = 3)
    {
        MaxHealth = maxHealth;
        CurrentHealth = maxHealth;
        MaxEnergy = maxEnergy;
        CurrentEnergy = maxEnergy;
        Hand = new List<Card>();
        Inventory = new List<string>();
        PlayerDeck = new Deck();
    }

    public bool IsAlive => CurrentHealth > 0;

    public void TakeDamage(int damage)
    {
        CurrentHealth -= damage;
        if (CurrentHealth < 0) CurrentHealth = 0;
    }

    public void Heal(int amount)
    {
        CurrentHealth += amount;
        if (CurrentHealth > MaxHealth) CurrentHealth = MaxHealth;
    }

    public void ResetEnergy()
    {
        CurrentEnergy = MaxEnergy;
    }

    public bool CanPlayCard(Card card)
    {
        return CurrentEnergy >= card.Cost;
    }

    public void SpendEnergy(int amount)
    {
        CurrentEnergy -= amount;
        if (CurrentEnergy < 0) CurrentEnergy = 0;
    }

    public void DrawCards(int count)
    {
        for (int i = 0; i < count; i++)
        {
            Card? card = PlayerDeck.DrawCard();
            if (card != null)
            {
                Hand.Add(card);
            }
        }
    }

    public void DiscardHand()
    {
        foreach (var card in Hand)
        {
            PlayerDeck.Discard(card);
        }
        Hand.Clear();
    }

    public void AddToInventory(string item)
    {
        Inventory.Add(item);
    }

    public override string ToString()
    {
        return $"Player [HP: {CurrentHealth}/{MaxHealth}, Energy: {CurrentEnergy}/{MaxEnergy}, Hand: {Hand.Count} cards]";
    }
}
