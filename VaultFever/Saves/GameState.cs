using System;
using VaultFever.Player;
using VaultFever.World;
using VaultFever.Core;

namespace VaultFever.Saves
{
    /// <summary>
    /// Represents a complete saved game state.
    /// </summary>
    [Serializable]
    public class GameState
    {
        /// <summary>
        /// Player character data.
        /// </summary>
        public PlayerCharacter? Player { get; set; }

        /// <summary>
        /// Vault navigation state.
        /// </summary>
        public VaultNavigator? Navigator { get; set; }

        /// <summary>
        /// Current difficulty setting.
        /// </summary>
        public Difficulty Difficulty { get; set; }

        /// <summary>
        /// Current game phase.
        /// </summary>
        public GamePhase CurrentPhase { get; set; }

        /// <summary>
        /// Total play time in seconds.
        /// </summary>
        public float PlayTime { get; set; }

        /// <summary>
        /// When this save was created.
        /// </summary>
        public DateTime SaveTimestamp { get; set; }

        /// <summary>
        /// Save slot number.
        /// </summary>
        public int SaveSlot { get; set; }

        /// <summary>
        /// Save file version for compatibility.
        /// </summary>
        public string Version { get; set; }

        public GameState()
        {
            Version = "1.0.0";
            SaveTimestamp = DateTime.Now;
            PlayTime = 0;
        }

        /// <summary>
        /// Get a summary of this save for display in save/load menus.
        /// </summary>
        /// <returns>Save summary string</returns>
        public string GetSummary()
        {
            string playerInfo = Player != null ? $"{Player.Name} - Level {Player.Level}" : "Unknown";
            string location = Navigator?.CurrentRoom != null ? Navigator.CurrentRoom.Name : "Unknown Location";
            string timeInfo = $"Play time: {TimeSpan.FromSeconds(PlayTime):hh\\:mm\\:ss}";
            string saveTime = $"Saved: {SaveTimestamp:yyyy-MM-dd HH:mm}";

            return $"Slot {SaveSlot}: {playerInfo}\n{location}\n{timeInfo}\n{saveTime}";
        }
    }
}
