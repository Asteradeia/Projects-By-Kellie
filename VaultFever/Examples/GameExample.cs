using System;
using VaultFever.Core;
using VaultFever.Cards;
using VaultFever.Player;
using VaultFever.World;
using VaultFever.Puzzles;
using VaultFever.Dialogue;

namespace VaultFever.Examples
{
    /// <summary>
    /// Demonstrates how to use all the Vault Fever game systems together.
    /// This example shows a complete game flow from initialization to gameplay.
    /// </summary>
    public class GameExample
    {
        /// <summary>
        /// Example of a complete game session.
        /// </summary>
        public static void RunExample()
        {
            Console.WriteLine("=== VAULT FEVER - GAME EXAMPLE ===\n");

            // 1. Initialize Game Manager
            Console.WriteLine("1. Initializing Game Manager...");
            var gameManager = GameManager.Instance;
            gameManager.Initialize();

            // Subscribe to some game events
            EventSystem.Instance.Subscribe(GameEventType.RoomEntered, OnRoomEntered);
            EventSystem.Instance.Subscribe(GameEventType.CombatStart, OnCombatStart);
            EventSystem.Instance.Subscribe(GameEventType.PuzzleSolved, OnPuzzleSolved);

            // 2. Start a New Game
            Console.WriteLine("2. Starting new game...\n");
            gameManager.StartNewGame(Difficulty.Normal);

            var player = gameManager.Player!;
            var navigator = gameManager.Navigator!;

            Console.WriteLine($"Player: {player.Name}");
            Console.WriteLine($"Health: {player.Health}/{player.MaxHealth}");
            Console.WriteLine($"Starting Location: {navigator.CurrentRoom?.Name}\n");

            // 3. Explore the Vault
            Console.WriteLine("3. Exploring the vault...\n");
            ExploreVault(navigator);

            // 4. Example Card Battle
            Console.WriteLine("\n4. Card Battle Example...\n");
            DemonstrateCombat(player);

            // 5. Example Puzzle
            Console.WriteLine("\n5. Puzzle Example...\n");
            DemonstratePuzzle();

            // 6. Example Dialogue
            Console.WriteLine("\n6. Dialogue Example...\n");
            DemonstrateDialogue();

            // 7. Inventory Management
            Console.WriteLine("\n7. Inventory Example...\n");
            DemonstrateInventory(player);

            // 8. Save/Load Example
            Console.WriteLine("\n8. Save/Load Example...\n");
            DemonstrateSaveLoad(gameManager);

            Console.WriteLine("\n=== EXAMPLE COMPLETE ===");
        }

        private static void ExploreVault(VaultNavigator navigator)
        {
            Console.WriteLine($"Current Room: {navigator.CurrentRoom?.Name}");
            Console.WriteLine($"Description: {navigator.CurrentRoom?.Description}");
            
            var directions = navigator.GetAvailableDirections();
            Console.WriteLine($"Available exits: {string.Join(", ", directions)}");

            // Move to a new room
            if (directions.Count > 0)
            {
                Console.WriteLine($"\nMoving {directions[0]}...");
                navigator.Move(directions[0]);
                Console.WriteLine($"Entered: {navigator.CurrentRoom?.Name}");
            }

            // Check for objects in the room
            if (navigator.CurrentRoom?.Objects.Count > 0)
            {
                Console.WriteLine("\nObjects in room:");
                foreach (var obj in navigator.CurrentRoom.Objects)
                {
                    Console.WriteLine($"  - {obj.Name}: {obj.Description}");
                }
            }
        }

        private static void DemonstrateCombat(PlayerCharacter player)
        {
            // Create an enemy deck
            var enemyDeck = new Deck();
            
            var drone = new Card("security_drone", "Security Drone",
                "Automated defense system. Attacks intruders on sight.",
                attack: 2, health: 3, cost: 2, CardRarity.Common);
            
            var turret = new Card("turret", "Vault Turret",
                "Heavy weapons platform. Deals massive damage.",
                attack: 4, health: 2, cost: 3, CardRarity.Uncommon);
            turret.Abilities.Add(CardAbility.FirstStrike);

            enemyDeck.AddCard(drone);
            enemyDeck.AddCard(drone);
            enemyDeck.AddCard(turret);

            // Initialize combat
            var combat = new CombatSystem(player.Deck, enemyDeck, playerHealth: 30, enemyHealth: 20);
            combat.StartCombat();

            Console.WriteLine($"Combat started!");
            Console.WriteLine($"Player Health: {combat.PlayerHealth}");
            Console.WriteLine($"Enemy Health: {combat.EnemyHealth}");
            Console.WriteLine($"Player Hand: {combat.PlayerHand.Count} cards");

            // Simulate a few turns
            for (int turn = 1; turn <= 3 && combat.Result == CombatResult.Ongoing; turn++)
            {
                Console.WriteLine($"\n--- Turn {turn} ---");
                combat.StartTurn();
                
                // Try to play a card if it's player's turn
                if (combat.IsPlayerTurn && combat.PlayerHand.Count > 0)
                {
                    var card = combat.PlayerHand[0];
                    if (card.Cost <= combat.PlayerResources)
                    {
                        Console.WriteLine($"Playing card: {card.Name} (ATK:{card.Attack} HP:{card.Health})");
                        combat.PlayCard(card);
                    }
                }

                combat.ExecuteCombat();
                Console.WriteLine($"Player: {combat.PlayerHealth} HP | Enemy: {combat.EnemyHealth} HP");
            }

            Console.WriteLine($"\nCombat Result: {combat.Result}");
        }

        private static void DemonstratePuzzle()
        {
            // Code Lock Puzzle
            var codePuzzle = CodeLockPuzzle.CreateExample();
            Console.WriteLine($"Puzzle: {codePuzzle.Name}");
            Console.WriteLine($"Description: {codePuzzle.Description}");
            Console.WriteLine($"Difficulty: {codePuzzle.Difficulty}");

            // Get a hint
            var hint = codePuzzle.GetHint();
            Console.WriteLine($"Hint: {hint}");

            // Try wrong code
            Console.WriteLine("\nAttempting code: 0000");
            bool solved = codePuzzle.Attempt("0000");
            Console.WriteLine($"Result: {(solved ? "Correct!" : "Incorrect")}");
            Console.WriteLine(codePuzzle.GetProgress());

            // Try correct code
            Console.WriteLine("\nAttempting code: 1984");
            solved = codePuzzle.Attempt("1984");
            Console.WriteLine($"Result: {(solved ? "Correct!" : "Incorrect")}");
            Console.WriteLine($"Puzzle State: {codePuzzle.State}");

            // Item Combination Puzzle
            Console.WriteLine("\n--- Item Combination Puzzle ---");
            var itemPuzzle = ItemCombinationPuzzle.CreateExample();
            Console.WriteLine($"Puzzle: {itemPuzzle.Name}");
            Console.WriteLine($"Description: {itemPuzzle.Description}");

            itemPuzzle.AddItem("power_cell");
            Console.WriteLine("Added: power_cell");
            Console.WriteLine($"Progress: {itemPuzzle.GetCorrectItemCount()}/{itemPuzzle.RequiredItems.Count}");

            itemPuzzle.AddItem("circuit_board");
            Console.WriteLine("Added: circuit_board");
            Console.WriteLine($"Progress: {itemPuzzle.GetCorrectItemCount()}/{itemPuzzle.RequiredItems.Count}");

            itemPuzzle.AddItem("copper_wire");
            Console.WriteLine("Added: copper_wire");
            
            solved = itemPuzzle.AttemptSolution();
            Console.WriteLine($"Result: {(solved ? "Puzzle Solved!" : "Still missing items")}");
        }

        private static void DemonstrateDialogue()
        {
            var dialogueManager = new DialogueManager();
            dialogueManager.CreateExampleDialogue();

            var npc = NPC.CreateExample();
            Console.WriteLine($"NPC: {npc.Name}");
            Console.WriteLine($"Description: {npc.Description}");

            // Start dialogue
            dialogueManager.StartDialogue(npc);
            
            var currentNode = dialogueManager.CurrentNode;
            if (currentNode != null)
            {
                Console.WriteLine($"\n{currentNode.Speaker}: \"{currentNode.Text}\"");
                
                var choices = dialogueManager.GetAvailableChoices();
                Console.WriteLine("\nYour choices:");
                for (int i = 0; i < choices.Count; i++)
                {
                    Console.WriteLine($"  {i + 1}. {choices[i].Text}");
                }

                // Choose first option
                if (choices.Count > 0)
                {
                    Console.WriteLine($"\nYou chose: {choices[0].Text}");
                    dialogueManager.ChooseOption(0);

                    currentNode = dialogueManager.CurrentNode;
                    if (currentNode != null)
                    {
                        Console.WriteLine($"\n{currentNode.Speaker}: \"{currentNode.Text}\"");
                    }
                }
            }
        }

        private static void DemonstrateInventory(PlayerCharacter player)
        {
            var inventory = player.Inventory;

            Console.WriteLine("Adding items to inventory...");
            inventory.AddItem("rusty_key");
            inventory.AddItem("health_stim", 3);
            inventory.AddItem("ammo", 20);
            inventory.AddCurrency(100);

            Console.WriteLine($"\nInventory Capacity: {inventory.CurrentCapacity}/{inventory.MaxCapacity}");
            Console.WriteLine($"Currency: {inventory.Currency}");
            Console.WriteLine("\nItems:");
            foreach (var item in inventory.Items)
            {
                Console.WriteLine($"  - {item.Key} x{item.Value}");
            }

            // Use an item
            Console.WriteLine("\nUsing health_stim...");
            if (inventory.RemoveItem("health_stim", 1))
            {
                player.Heal(20);
                Console.WriteLine($"Player healed! HP: {player.Health}/{player.MaxHealth}");
            }

            // Check for item
            Console.WriteLine($"\nHas rusty_key? {inventory.HasItem("rusty_key")}");
        }

        private static void DemonstrateSaveLoad(GameManager gameManager)
        {
            // Save the game
            Console.WriteLine("Saving game to slot 1...");
            bool saved = gameManager.SaveGame(slot: 1);
            Console.WriteLine($"Save result: {(saved ? "Success" : "Failed")}");

            // Modify game state
            gameManager.Player!.TakeDamage(10);
            Console.WriteLine($"Player damaged. HP: {gameManager.Player.Health}");

            // Load the game
            Console.WriteLine("\nLoading game from slot 1...");
            bool loaded = gameManager.LoadGame(slot: 1);
            Console.WriteLine($"Load result: {(loaded ? "Success" : "Failed")}");
            Console.WriteLine($"Player HP after load: {gameManager.Player?.Health}");

            // Check save summaries
            var saveSystem = new VaultFever.Saves.SaveSystem();
            var summaries = saveSystem.GetAllSaveSummaries();
            Console.WriteLine("\nAvailable saves:");
            for (int i = 0; i < summaries.Length; i++)
            {
                if (summaries[i] != null)
                {
                    Console.WriteLine($"\nSlot {i}:");
                    Console.WriteLine(summaries[i]);
                }
            }
        }

        // Event handlers
        private static void OnRoomEntered(GameEvent evt)
        {
            var room = evt.Data as Room;
            Console.WriteLine($"[EVENT] Entered room: {room?.Name}");
        }

        private static void OnCombatStart(GameEvent evt)
        {
            Console.WriteLine($"[EVENT] Combat started!");
        }

        private static void OnPuzzleSolved(GameEvent evt)
        {
            var puzzle = evt.Data as BasePuzzle;
            Console.WriteLine($"[EVENT] Puzzle solved: {puzzle?.Name}");
        }
    }
}
