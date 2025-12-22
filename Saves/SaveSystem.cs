using System.Text.Json;
using VaultFever.Cards;

namespace VaultFever.Saves;

/// <summary>
/// Handles saving and loading game state to/from JSON files.
/// </summary>
public class SaveSystem
{
    private readonly Dictionary<string, IAbility> _abilityRegistry;
    
    /// <summary>
    /// Creates a new save system.
    /// </summary>
    public SaveSystem(Dictionary<string, IAbility> abilityRegistry)
    {
        _abilityRegistry = abilityRegistry;
    }
    
    /// <summary>
    /// Saves the game state to a JSON file.
    /// </summary>
    public void SaveGame(GameState state, string filePath)
    {
        var data = state.Serialize(_abilityRegistry);
        var json = JsonSerializer.Serialize(data, new JsonSerializerOptions 
        { 
            WriteIndented = true 
        });
        
        File.WriteAllText(filePath, json);
    }
    
    /// <summary>
    /// Loads the game state from a JSON file.
    /// </summary>
    public GameState LoadGame(string filePath)
    {
        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException($"Save file not found: {filePath}");
        }
        
        var json = File.ReadAllText(filePath);
        var jsonDoc = JsonDocument.Parse(json);
        var data = JsonElementToDictionary(jsonDoc.RootElement);
        
        if (data == null)
        {
            throw new InvalidDataException("Failed to deserialize save file");
        }
        
        return GameState.Deserialize(data, _abilityRegistry);
    }
    
    private Dictionary<string, object> JsonElementToDictionary(JsonElement element)
    {
        var result = new Dictionary<string, object>();
        
        foreach (var property in element.EnumerateObject())
        {
            result[property.Name] = JsonElementToObject(property.Value);
        }
        
        return result;
    }
    
    private object JsonElementToObject(JsonElement element)
    {
        switch (element.ValueKind)
        {
            case JsonValueKind.Number:
                if (element.TryGetInt32(out int intValue))
                    return intValue;
                if (element.TryGetInt64(out long longValue))
                    return longValue;
                return element.GetDouble();
            case JsonValueKind.String:
                return element.GetString() ?? string.Empty;
            case JsonValueKind.True:
            case JsonValueKind.False:
                return element.GetBoolean();
            case JsonValueKind.Array:
                return element.EnumerateArray().Select(JsonElementToObject).ToList();
            case JsonValueKind.Object:
                return JsonElementToDictionary(element);
            case JsonValueKind.Null:
                return null!;
            default:
                return element.ToString() ?? string.Empty;
        }
    }
    
    /// <summary>
    /// Checks if a save file exists.
    /// </summary>
    public bool SaveExists(string filePath)
    {
        return File.Exists(filePath);
    }
    
    /// <summary>
    /// Deletes a save file.
    /// </summary>
    public void DeleteSave(string filePath)
    {
        if (File.Exists(filePath))
        {
            File.Delete(filePath);
        }
    }
}
