namespace VaultFever;

/// <summary>
/// Manages the main game loop and state transitions
/// </summary>
public class GameManager
{
    private GameState gameState;
    private bool isRunning;

    public GameManager()
    {
        isRunning = false;
        gameState = null!;
    }

    public void InitializeGame()
    {
        Console.WriteLine("=== VAULT FEVER ===");
        Console.WriteLine("A Card Battle Adventure\n");

        // Create player
        Player player = new Player(maxHealth: 100, maxEnergy: 3);
        
        // Add cards to player deck
        player.PlayerDeck.AddCard(new Card("Pipe Wrench", 3, 2, 1));
        player.PlayerDeck.AddCard(new Card("Radroach", 2, 3, 1));
        player.PlayerDeck.AddCard(new Card("Laser Rifle", 5, 1, 2));
        player.PlayerDeck.AddCard(new Card("Security Bot", 4, 5, 3));
        player.PlayerDeck.AddCard(new Card("Stimpak Drone", 1, 4, 1));
        player.PlayerDeck.AddCard(new Card("Vault Dweller", 3, 4, 2));
        player.PlayerDeck.AddCard(new Card("Combat Shotgun", 6, 2, 3));
        player.PlayerDeck.AddCard(new Card("Med-X Injector", 2, 3, 1));
        player.PlayerDeck.Shuffle();

        // Create rooms
        Room entrance = new Room("Vault Entrance", "The heavy vault door looms behind you. Rusted signs point deeper into the facility.", RoomType.Safe);
        Room corridor = new Room("Medical Corridor", "Old hospital beds line the walls. Something moves in the shadows.", RoomType.Combat);
        Room armory = new Room("Armory", "Weapons lockers stand open, mostly empty. One enemy remains.", RoomType.Combat);
        Room reactor = new Room("Reactor Room", "The heart of the vault. Radiation warnings flash weakly.", RoomType.Safe);
        Room control = new Room("Control Center", "The vault's command center. Victory is within reach!", RoomType.Combat);

        // Connect rooms
        entrance.ConnectTo(corridor);
        corridor.ConnectTo(armory);
        corridor.ConnectTo(reactor);
        armory.ConnectTo(control);
        reactor.ConnectTo(control);

        List<Room> allRooms = new List<Room> { entrance, corridor, armory, reactor, control };
        gameState = new GameState(player, entrance, allRooms);

        Console.WriteLine("Game initialized!");
    }

    public void Run()
    {
        isRunning = true;

        // Check for save file
        if (SaveSystem.SaveFileExists())
        {
            Console.Write("\nSave file found. Load game? (y/n): ");
            string? response = Console.ReadLine();
            if (response?.ToLower() == "y")
            {
                InitializeGame(); // Initialize first to create game structure
                SaveSystem.LoadGame(gameState);
            }
            else
            {
                InitializeGame();
            }
        }
        else
        {
            InitializeGame();
        }

        // Main game loop
        while (isRunning && gameState.IsGameActive())
        {
            switch (gameState.State)
            {
                case GameStateType.Exploring:
                    ExplorationPhase();
                    break;
                case GameStateType.InCombat:
                    CombatPhase();
                    break;
                case GameStateType.GameOver:
                case GameStateType.Victory:
                    isRunning = false;
                    break;
            }
        }

        EndGame();
    }

    private void ExplorationPhase()
    {
        Console.WriteLine("\n=== EXPLORATION ===");
        Console.WriteLine(gameState.CurrentRoom);
        Console.WriteLine($"\n{gameState.Player}");

        Console.WriteLine("\nOptions:");
        Console.WriteLine("1. View connected rooms");
        Console.WriteLine("2. Move to another room");
        Console.WriteLine("3. View inventory");
        Console.WriteLine("4. Save game");
        Console.WriteLine("5. Quit");
        Console.Write("\nChoose action: ");

        string? input = Console.ReadLine();
        
        switch (input)
        {
            case "1":
                ShowConnectedRooms();
                break;
            case "2":
                MoveToRoom();
                break;
            case "3":
                ViewInventory();
                break;
            case "4":
                SaveSystem.SaveGame(gameState);
                break;
            case "5":
                isRunning = false;
                break;
            default:
                Console.WriteLine("Invalid choice.");
                break;
        }
    }

    private void ShowConnectedRooms()
    {
        Console.WriteLine("\nConnected Rooms:");
        for (int i = 0; i < gameState.CurrentRoom.ConnectedRooms.Count; i++)
        {
            Room room = gameState.CurrentRoom.ConnectedRooms[i];
            string status = room.IsCleared ? "[CLEARED]" : "";
            Console.WriteLine($"{i + 1}. {room.Name} ({room.Type}) {status}");
        }
    }

    private void MoveToRoom()
    {
        if (gameState.CurrentRoom.ConnectedRooms.Count == 0)
        {
            Console.WriteLine("No connected rooms!");
            return;
        }

        ShowConnectedRooms();
        Console.Write("\nSelect room number: ");
        
        string? input = Console.ReadLine();
        if (int.TryParse(input, out int choice) && choice > 0 && choice <= gameState.CurrentRoom.ConnectedRooms.Count)
        {
            gameState.CurrentRoom = gameState.CurrentRoom.ConnectedRooms[choice - 1];
            Console.WriteLine($"\nYou enter the {gameState.CurrentRoom.Name}...");
            
            // Trigger room events
            if (gameState.CurrentRoom.Type == RoomType.Combat && !gameState.CurrentRoom.IsCleared)
            {
                gameState.ChangeState(GameStateType.InCombat);
            }
            else if (gameState.CurrentRoom.Name == "Control Center" && gameState.CurrentRoom.IsCleared)
            {
                Console.WriteLine("\nYou've cleared the vault! Victory!");
                gameState.ChangeState(GameStateType.Victory);
            }
        }
        else
        {
            Console.WriteLine("Invalid room selection.");
        }
    }

    private void ViewInventory()
    {
        Console.WriteLine("\n=== INVENTORY ===");
        if (gameState.Player.Inventory.Count == 0)
        {
            Console.WriteLine("Empty");
        }
        else
        {
            foreach (string item in gameState.Player.Inventory)
            {
                Console.WriteLine($"- {item}");
            }
        }
    }

    private void CombatPhase()
    {
        // Create enemy based on room
        Enemy enemy = CreateEnemy(gameState.CurrentRoom);
        
        CombatSystem combat = new CombatSystem(gameState.Player, enemy);
        combat.StartCombat();

        bool combatActive = true;
        while (combatActive && gameState.Player.IsAlive && enemy.IsAlive)
        {
            // Player turn
            bool enemyDefeated = combat.PlayerTurn();
            
            if (enemyDefeated || !enemy.IsAlive)
            {
                combatActive = false;
                gameState.CurrentRoom.IsCleared = true;
                Console.WriteLine("\nVictory! You gain a reward.");
                gameState.Player.AddToInventory("Vault Credits");
                break;
            }

            // Enemy turn
            bool playerDefeated = combat.EnemyTurn();
            if (playerDefeated || !gameState.Player.IsAlive)
            {
                combatActive = false;
                gameState.ChangeState(GameStateType.GameOver);
                break;
            }
        }

        combat.EndCombat();
        
        if (gameState.Player.IsAlive)
        {
            gameState.ChangeState(GameStateType.Exploring);
        }
    }

    private Enemy CreateEnemy(Room room)
    {
        Enemy enemy;
        
        switch (room.Name)
        {
            case "Medical Corridor":
                enemy = new Enemy("Feral Ghoul", 30);
                enemy.EnemyDeck.AddCard(new Card("Claw Swipe", 4, 1, 0).Clone());
                enemy.EnemyDeck.AddCard(new Card("Bite", 3, 1, 0).Clone());
                enemy.EnemyDeck.AddCard(new Card("Lunge", 5, 1, 0).Clone());
                break;
            case "Armory":
                enemy = new Enemy("Rogue Sentry Bot", 40);
                enemy.EnemyDeck.AddCard(new Card("Laser Blast", 5, 1, 0).Clone());
                enemy.EnemyDeck.AddCard(new Card("Missile", 6, 1, 0).Clone());
                enemy.EnemyDeck.AddCard(new Card("Shield Bash", 4, 1, 0).Clone());
                break;
            case "Control Center":
                enemy = new Enemy("Vault Overseer AI", 50);
                enemy.EnemyDeck.AddCard(new Card("Security Lockdown", 7, 1, 0).Clone());
                enemy.EnemyDeck.AddCard(new Card("Turret Fire", 5, 1, 0).Clone());
                enemy.EnemyDeck.AddCard(new Card("Override", 6, 1, 0).Clone());
                enemy.EnemyDeck.AddCard(new Card("Defense Protocol", 4, 1, 0).Clone());
                break;
            default:
                enemy = new Enemy("Radroach Swarm", 20);
                enemy.EnemyDeck.AddCard(new Card("Swarm Attack", 3, 1, 0).Clone());
                break;
        }

        enemy.EnemyDeck.Shuffle();
        return enemy;
    }

    private void EndGame()
    {
        Console.WriteLine("\n======================");
        if (gameState.State == GameStateType.Victory)
        {
            Console.WriteLine("CONGRATULATIONS!");
            Console.WriteLine("You have conquered the vault!");
        }
        else if (gameState.State == GameStateType.GameOver)
        {
            Console.WriteLine("GAME OVER");
            Console.WriteLine("You have fallen in the vault...");
        }
        else
        {
            Console.WriteLine("Thanks for playing!");
        }
        Console.WriteLine("======================\n");
    }
}
