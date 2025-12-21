using System.Text.Json;

namespace VaultFever;

/// <summary>
/// Simple data structure for saving game state
/// </summary>
public class SaveData
{
    public int PlayerHealth { get; set; }
    public int PlayerMaxHealth { get; set; }
    public string CurrentRoomName { get; set; } = "";
    public List<string> Inventory { get; set; } = new List<string>();
    public List<string> ClearedRooms { get; set; } = new List<string>();
}

/// <summary>
/// Handles saving and loading game state to/from JSON
/// </summary>
public class SaveSystem
{
    private const string SAVE_FILE = "savegame.json";

    public static void SaveGame(GameState gameState)
    {
        try
        {
            SaveData saveData = new SaveData
            {
                PlayerHealth = gameState.Player.CurrentHealth,
                PlayerMaxHealth = gameState.Player.MaxHealth,
                CurrentRoomName = gameState.CurrentRoom.Name,
                Inventory = new List<string>(gameState.Player.Inventory),
                ClearedRooms = gameState.AllRooms
                    .Where(r => r.IsCleared)
                    .Select(r => r.Name)
                    .ToList()
            };

            string json = JsonSerializer.Serialize(saveData, new JsonSerializerOptions 
            { 
                WriteIndented = true 
            });
            
            File.WriteAllText(SAVE_FILE, json);
            Console.WriteLine($"\nGame saved to {SAVE_FILE}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error saving game: {ex.Message}");
        }
    }

    public static bool LoadGame(GameState gameState)
    {
        try
        {
            if (!File.Exists(SAVE_FILE))
            {
                Console.WriteLine("No save file found.");
                return false;
            }

            string json = File.ReadAllText(SAVE_FILE);
            SaveData? saveData = JsonSerializer.Deserialize<SaveData>(json);

            if (saveData != null)
            {
                gameState.Player.CurrentHealth = saveData.PlayerHealth;
                gameState.Player.MaxHealth = saveData.PlayerMaxHealth;
                gameState.Player.Inventory.Clear();
                gameState.Player.Inventory.AddRange(saveData.Inventory);

                // Find and set current room
                Room? room = gameState.AllRooms.FirstOrDefault(r => r.Name == saveData.CurrentRoomName);
                if (room != null)
                {
                    gameState.CurrentRoom = room;
                }

                // Mark cleared rooms
                foreach (string roomName in saveData.ClearedRooms)
                {
                    Room? clearedRoom = gameState.AllRooms.FirstOrDefault(r => r.Name == roomName);
                    if (clearedRoom != null)
                    {
                        clearedRoom.IsCleared = true;
                    }
                }

                Console.WriteLine("\nGame loaded successfully!");
                return true;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error loading game: {ex.Message}");
        }

        return false;
    }

    public static bool SaveFileExists()
    {
        return File.Exists(SAVE_FILE);
    }
}
