namespace VaultFever;

/// <summary>
/// Represents a card in the game with basic stats
/// </summary>
public class Card
{
    public string Name { get; set; }
    public int Attack { get; set; }
    public int Health { get; set; }
    public int Cost { get; set; }
    public int CurrentHealth { get; set; }

    public Card(string name, int attack, int health, int cost)
    {
        Name = name;
        Attack = attack;
        Health = health;
        CurrentHealth = health;
        Cost = cost;
    }

    public bool IsAlive => CurrentHealth > 0;

    public void TakeDamage(int damage)
    {
        CurrentHealth -= damage;
        if (CurrentHealth < 0) CurrentHealth = 0;
    }

    public void ResetHealth()
    {
        CurrentHealth = Health;
    }

    public Card Clone()
    {
        return new Card(Name, Attack, Health, Cost);
    }

    public override string ToString()
    {
        return $"{Name} [ATK: {Attack}, HP: {CurrentHealth}/{Health}, Cost: {Cost}]";
    }
}
