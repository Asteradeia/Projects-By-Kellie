using System;
using System.IO;
using Newtonsoft.Json;

namespace VaultFever.Saves
{
    /// <summary>
    /// Handles saving and loading game state to/from JSON files.
    /// </summary>
    public class SaveSystem
    {
        private const string SaveDirectory = "Saves";
        private const string SaveFileExtension = ".vfsave";
        private const int MaxSaveSlots = 10;

        /// <summary>
        /// JSON serialization settings.
        /// </summary>
        private JsonSerializerSettings _jsonSettings;

        public SaveSystem()
        {
            _jsonSettings = new JsonSerializerSettings
            {
                TypeNameHandling = TypeNameHandling.Auto,
                Formatting = Formatting.Indented,
                ReferenceLoopHandling = ReferenceLoopHandling.Ignore,
                PreserveReferencesHandling = PreserveReferencesHandling.Objects
            };

            EnsureSaveDirectoryExists();
        }

        /// <summary>
        /// Save the game state to a specific slot.
        /// </summary>
        /// <param name="gameState">The game state to save</param>
        /// <param name="slot">Save slot number (0-9)</param>
        /// <returns>True if save was successful</returns>
        public bool SaveGame(GameState gameState, int slot = 0)
        {
            if (slot < 0 || slot >= MaxSaveSlots)
            {
                return false;
            }

            try
            {
                gameState.SaveSlot = slot;
                gameState.SaveTimestamp = DateTime.Now;

                string json = JsonConvert.SerializeObject(gameState, _jsonSettings);
                string filePath = GetSaveFilePath(slot);

                File.WriteAllText(filePath, json);
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving game: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Load a game state from a specific slot.
        /// </summary>
        /// <param name="slot">Save slot number to load (0-9)</param>
        /// <returns>The loaded game state, or null if load failed</returns>
        public GameState? LoadGame(int slot = 0)
        {
            if (slot < 0 || slot >= MaxSaveSlots)
            {
                return null;
            }

            string filePath = GetSaveFilePath(slot);

            if (!File.Exists(filePath))
            {
                return null;
            }

            try
            {
                string json = File.ReadAllText(filePath);
                GameState? gameState = JsonConvert.DeserializeObject<GameState>(json, _jsonSettings);
                return gameState;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading game: {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// Check if a save exists in a specific slot.
        /// </summary>
        /// <param name="slot">Save slot number to check</param>
        /// <returns>True if a save exists in that slot</returns>
        public bool SaveExists(int slot)
        {
            if (slot < 0 || slot >= MaxSaveSlots)
            {
                return false;
            }

            return File.Exists(GetSaveFilePath(slot));
        }

        /// <summary>
        /// Delete a save from a specific slot.
        /// </summary>
        /// <param name="slot">Save slot number to delete</param>
        /// <returns>True if deletion was successful</returns>
        public bool DeleteSave(int slot)
        {
            if (slot < 0 || slot >= MaxSaveSlots)
            {
                return false;
            }

            string filePath = GetSaveFilePath(slot);

            if (!File.Exists(filePath))
            {
                return false;
            }

            try
            {
                File.Delete(filePath);
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting save: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Get information about a save without fully loading it.
        /// </summary>
        /// <param name="slot">Save slot number</param>
        /// <returns>Save summary or null if no save exists</returns>
        public string? GetSaveSummary(int slot)
        {
            var gameState = LoadGame(slot);
            return gameState?.GetSummary();
        }

        /// <summary>
        /// Get all available save slots with their summaries.
        /// </summary>
        /// <returns>Array of save summaries (null for empty slots)</returns>
        public string?[] GetAllSaveSummaries()
        {
            var summaries = new string?[MaxSaveSlots];

            for (int i = 0; i < MaxSaveSlots; i++)
            {
                if (SaveExists(i))
                {
                    summaries[i] = GetSaveSummary(i);
                }
            }

            return summaries;
        }

        /// <summary>
        /// Quick save to a dedicated quick save slot.
        /// </summary>
        /// <param name="gameState">The game state to save</param>
        /// <returns>True if save was successful</returns>
        public bool QuickSave(GameState gameState)
        {
            return SaveGame(gameState, 0); // Slot 0 is reserved for quick save
        }

        /// <summary>
        /// Quick load from the dedicated quick save slot.
        /// </summary>
        /// <returns>The loaded game state, or null if load failed</returns>
        public GameState? QuickLoad()
        {
            return LoadGame(0); // Slot 0 is reserved for quick save
        }

        /// <summary>
        /// Auto save to a dedicated auto save slot.
        /// </summary>
        /// <param name="gameState">The game state to save</param>
        /// <returns>True if save was successful</returns>
        public bool AutoSave(GameState gameState)
        {
            return SaveGame(gameState, 9); // Slot 9 is reserved for auto save
        }

        /// <summary>
        /// Get the file path for a save slot.
        /// </summary>
        /// <param name="slot">Save slot number</param>
        /// <returns>Full file path</returns>
        private string GetSaveFilePath(int slot)
        {
            string fileName = $"save_{slot}{SaveFileExtension}";
            return Path.Combine(SaveDirectory, fileName);
        }

        /// <summary>
        /// Ensure the save directory exists.
        /// </summary>
        private void EnsureSaveDirectoryExists()
        {
            if (!Directory.Exists(SaveDirectory))
            {
                Directory.CreateDirectory(SaveDirectory);
            }
        }

        /// <summary>
        /// Delete all saves.
        /// </summary>
        public void DeleteAllSaves()
        {
            for (int i = 0; i < MaxSaveSlots; i++)
            {
                DeleteSave(i);
            }
        }
    }
}
