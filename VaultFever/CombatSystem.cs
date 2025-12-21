namespace VaultFever;

/// <summary>
/// Simple enemy AI and combat logic
/// </summary>
public class Enemy
{
    public string Name { get; set; }
    public int MaxHealth { get; set; }
    public int CurrentHealth { get; set; }
    public List<Card> Hand { get; private set; }
    public Deck EnemyDeck { get; private set; }

    public Enemy(string name, int maxHealth)
    {
        Name = name;
        MaxHealth = maxHealth;
        CurrentHealth = maxHealth;
        Hand = new List<Card>();
        EnemyDeck = new Deck();
    }

    public bool IsAlive => CurrentHealth > 0;

    public void TakeDamage(int damage)
    {
        CurrentHealth -= damage;
        if (CurrentHealth < 0) CurrentHealth = 0;
    }

    public void DrawCards(int count)
    {
        for (int i = 0; i < count; i++)
        {
            Card? card = EnemyDeck.DrawCard();
            if (card != null)
            {
                Hand.Add(card);
            }
        }
    }

    public override string ToString()
    {
        return $"{Name} [HP: {CurrentHealth}/{MaxHealth}]";
    }
}

/// <summary>
/// Manages turn-based card combat between player and enemy
/// </summary>
public class CombatSystem
{
    private Player player;
    private Enemy enemy;
    private Random random;
    private const int STARTING_HAND_SIZE = 5;
    private const int DRAW_PER_TURN = 1;

    public CombatSystem(Player player, Enemy enemy)
    {
        this.player = player;
        this.enemy = enemy;
        this.random = new Random();
    }

    public void StartCombat()
    {
        Console.WriteLine("\n=== COMBAT START ===");
        Console.WriteLine($"{player} vs {enemy}");
        Console.WriteLine("==================\n");

        // Draw starting hands
        player.DrawCards(STARTING_HAND_SIZE);
        enemy.DrawCards(STARTING_HAND_SIZE);
    }

    public bool PlayerTurn()
    {
        player.ResetEnergy();
        player.DrawCards(DRAW_PER_TURN);

        bool turnActive = true;
        while (turnActive)
        {
            Console.WriteLine($"\n--- YOUR TURN ---");
            Console.WriteLine(player.ToString());
            Console.WriteLine(enemy.ToString());
            Console.WriteLine("\nYour Hand:");
            
            for (int i = 0; i < player.Hand.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {player.Hand[i]}");
            }

            Console.WriteLine($"\n{player.Hand.Count + 1}. End Turn");
            Console.Write("Choose action: ");

            string? input = Console.ReadLine();
            if (int.TryParse(input, out int choice))
            {
                if (choice > 0 && choice <= player.Hand.Count)
                {
                    Card selectedCard = player.Hand[choice - 1];
                    if (player.CanPlayCard(selectedCard))
                    {
                        player.SpendEnergy(selectedCard.Cost);
                        player.Hand.RemoveAt(choice - 1);
                        
                        Console.WriteLine($"\nYou play {selectedCard.Name}!");
                        enemy.TakeDamage(selectedCard.Attack);
                        Console.WriteLine($"{enemy.Name} takes {selectedCard.Attack} damage!");
                        
                        player.PlayerDeck.Discard(selectedCard);
                        
                        if (!enemy.IsAlive)
                        {
                            Console.WriteLine($"\n{enemy.Name} defeated!");
                            return true; // Enemy defeated
                        }
                        // Continue turn - player can play more cards
                    }
                    else
                    {
                        Console.WriteLine("Not enough energy!");
                    }
                }
                else
                {
                    // End turn chosen
                    turnActive = false;
                }
            }
            else
            {
                // Invalid input, end turn
                turnActive = false;
            }
        }

        return false; // Turn ended, enemy still alive
    }

    public bool EnemyTurn()
    {
        Console.WriteLine($"\n--- ENEMY TURN ---");
        
        // Simple AI: play a random card if available
        if (enemy.Hand.Count > 0)
        {
            int cardIndex = random.Next(enemy.Hand.Count);
            Card selectedCard = enemy.Hand[cardIndex];
            enemy.Hand.RemoveAt(cardIndex);
            
            Console.WriteLine($"{enemy.Name} plays {selectedCard.Name}!");
            player.TakeDamage(selectedCard.Attack);
            Console.WriteLine($"You take {selectedCard.Attack} damage!");
            
            enemy.EnemyDeck.Discard(selectedCard);
        }
        else
        {
            Console.WriteLine($"{enemy.Name} has no cards to play!");
        }

        enemy.DrawCards(DRAW_PER_TURN);

        if (!player.IsAlive)
        {
            Console.WriteLine("\nYou have been defeated!");
            return true;
        }

        return false;
    }

    public void EndCombat()
    {
        player.DiscardHand();
        Console.WriteLine("\n=== COMBAT END ===\n");
    }
}
