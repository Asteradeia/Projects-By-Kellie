namespace VaultFever.World.Encounters;

/// <summary>
/// Base interface for world encounters.
/// </summary>
public interface IEncounter
{
    /// <summary>
    /// Unique identifier for this encounter type.
    /// </summary>
    string EncounterId { get; }
    
    /// <summary>
    /// Display name of the encounter.
    /// </summary>
    string Name { get; }
    
    /// <summary>
    /// Description of what the player encounters.
    /// </summary>
    string Description { get; }
    
    /// <summary>
    /// Starts the encounter and returns available choices.
    /// </summary>
    List<EncounterChoice> GetChoices();
    
    /// <summary>
    /// Executes the chosen action and returns the outcome.
    /// </summary>
    EncounterOutcome ExecuteChoice(int choiceIndex, EncounterContext context);
}

/// <summary>
/// Represents a choice available in an encounter.
/// </summary>
public class EncounterChoice
{
    /// <summary>
    /// Display text for the choice.
    /// </summary>
    public string Text { get; set; } = string.Empty;
    
    /// <summary>
    /// Detailed description of what this choice does.
    /// </summary>
    public string Description { get; set; } = string.Empty;
    
    /// <summary>
    /// Whether this choice requires specific conditions to be available.
    /// </summary>
    public bool IsAvailable { get; set; } = true;
}

/// <summary>
/// Result of executing an encounter choice.
/// </summary>
public class EncounterOutcome
{
    /// <summary>
    /// Narrative description of what happened.
    /// </summary>
    public string NarrativeText { get; set; } = string.Empty;
    
    /// <summary>
    /// Whether the encounter was successful.
    /// </summary>
    public bool Success { get; set; }
    
    /// <summary>
    /// Rewards gained from the encounter.
    /// </summary>
    public Dictionary<string, int> Rewards { get; set; } = new();
    
    /// <summary>
    /// Penalties incurred from the encounter.
    /// </summary>
    public Dictionary<string, int> Penalties { get; set; } = new();
}
