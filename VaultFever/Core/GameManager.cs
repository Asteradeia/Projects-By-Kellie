using System;
using VaultFever.Player;
using VaultFever.World;
using VaultFever.Saves;

namespace VaultFever.Core
{
    /// <summary>
    /// Game difficulty settings.
    /// </summary>
    public enum Difficulty
    {
        Easy,
        Normal,
        Hard,
        Nightmare
    }

    /// <summary>
    /// Current state of the game.
    /// </summary>
    public enum GamePhase
    {
        MainMenu,
        Loading,
        Exploration,
        Combat,
        Puzzle,
        Dialogue,
        Paused,
        GameOver
    }

    /// <summary>
    /// Central game manager that coordinates all game systems.
    /// Implements singleton pattern for global access.
    /// </summary>
    public class GameManager
    {
        private static GameManager? _instance;
        private GamePhase _currentPhase;
        private Difficulty _difficulty;
        private PlayerCharacter? _player;
        private VaultNavigator? _navigator;
        private SaveSystem? _saveSystem;
        private bool _isInitialized;

        /// <summary>
        /// Singleton instance of the GameManager.
        /// </summary>
        public static GameManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new GameManager();
                }
                return _instance;
            }
        }

        /// <summary>
        /// Current game phase.
        /// </summary>
        public GamePhase CurrentPhase
        {
            get => _currentPhase;
            private set
            {
                if (_currentPhase != value)
                {
                    _currentPhase = value;
                    OnPhaseChanged();
                }
            }
        }

        /// <summary>
        /// Current difficulty setting.
        /// </summary>
        public Difficulty Difficulty
        {
            get => _difficulty;
            set => _difficulty = value;
        }

        /// <summary>
        /// The player character.
        /// </summary>
        public PlayerCharacter? Player => _player;

        /// <summary>
        /// The vault navigation system.
        /// </summary>
        public VaultNavigator? Navigator => _navigator;

        /// <summary>
        /// Event triggered when game phase changes.
        /// </summary>
        public event Action<GamePhase>? PhaseChanged;

        private GameManager()
        {
            _currentPhase = GamePhase.MainMenu;
            _difficulty = Difficulty.Normal;
            _isInitialized = false;
        }

        /// <summary>
        /// Initialize the game manager and all core systems.
        /// </summary>
        public void Initialize()
        {
            if (_isInitialized)
            {
                return;
            }

            // Initialize save system
            _saveSystem = new SaveSystem();

            // Subscribe to important game events
            EventSystem.Instance.Subscribe(GameEventType.CombatStart, OnCombatStart);
            EventSystem.Instance.Subscribe(GameEventType.CombatEnd, OnCombatEnd);
            EventSystem.Instance.Subscribe(GameEventType.RoomEntered, OnRoomEntered);
            EventSystem.Instance.Subscribe(GameEventType.PlayerDeath, OnPlayerDeath);

            _isInitialized = true;
        }

        /// <summary>
        /// Start a new game with the specified difficulty.
        /// </summary>
        /// <param name="difficulty">The difficulty level for the new game</param>
        public void StartNewGame(Difficulty difficulty = Difficulty.Normal)
        {
            _difficulty = difficulty;

            // Create new player
            _player = new PlayerCharacter("Vault Dweller");

            // Initialize vault navigation
            _navigator = new VaultNavigator();
            _navigator.InitializeVault();

            // Set initial phase
            CurrentPhase = GamePhase.Exploration;

            // Trigger game start event
            EventSystem.Instance.TriggerEvent(new GameEvent(GameEventType.StoryTrigger, "game_start"));
        }

        /// <summary>
        /// Save the current game state.
        /// </summary>
        /// <param name="slot">Save slot number (0-9)</param>
        /// <returns>True if save was successful</returns>
        public bool SaveGame(int slot = 0)
        {
            if (_player == null || _navigator == null || _saveSystem == null)
            {
                return false;
            }

            var gameState = new GameState
            {
                Player = _player,
                Navigator = _navigator,
                Difficulty = _difficulty,
                CurrentPhase = _currentPhase,
                SaveTimestamp = DateTime.Now
            };

            bool success = _saveSystem.SaveGame(gameState, slot);
            
            if (success)
            {
                EventSystem.Instance.TriggerEvent(new GameEvent(GameEventType.GameSaved, slot));
            }

            return success;
        }

        /// <summary>
        /// Load a saved game state.
        /// </summary>
        /// <param name="slot">Save slot number to load (0-9)</param>
        /// <returns>True if load was successful</returns>
        public bool LoadGame(int slot = 0)
        {
            if (_saveSystem == null)
            {
                return false;
            }

            var gameState = _saveSystem.LoadGame(slot);
            if (gameState == null)
            {
                return false;
            }

            _player = gameState.Player;
            _navigator = gameState.Navigator;
            _difficulty = gameState.Difficulty;
            CurrentPhase = gameState.CurrentPhase;

            EventSystem.Instance.TriggerEvent(new GameEvent(GameEventType.GameLoaded, slot));
            return true;
        }

        /// <summary>
        /// Update game logic. Should be called once per frame/tick.
        /// </summary>
        /// <param name="deltaTime">Time elapsed since last update</param>
        public void Update(float deltaTime)
        {
            // Process queued events
            EventSystem.Instance.ProcessEvents();

            // Update systems based on current phase
            switch (_currentPhase)
            {
                case GamePhase.Exploration:
                    // Update exploration logic
                    break;
                case GamePhase.Combat:
                    // Combat updates handled by CombatSystem
                    break;
                case GamePhase.Puzzle:
                    // Puzzle updates handled by PuzzleManager
                    break;
                case GamePhase.Dialogue:
                    // Dialogue updates handled by DialogueManager
                    break;
            }
        }

        /// <summary>
        /// Change the current game phase.
        /// </summary>
        /// <param name="newPhase">The phase to transition to</param>
        public void ChangePhase(GamePhase newPhase)
        {
            CurrentPhase = newPhase;
        }

        /// <summary>
        /// Pause the game.
        /// </summary>
        public void PauseGame()
        {
            if (_currentPhase != GamePhase.Paused && _currentPhase != GamePhase.MainMenu)
            {
                CurrentPhase = GamePhase.Paused;
            }
        }

        /// <summary>
        /// Resume the game from pause.
        /// </summary>
        public void ResumeGame()
        {
            if (_currentPhase == GamePhase.Paused)
            {
                CurrentPhase = GamePhase.Exploration;
            }
        }

        /// <summary>
        /// Reset the game manager. Useful for testing.
        /// </summary>
        public static void Reset()
        {
            _instance = null;
        }

        private void OnPhaseChanged()
        {
            PhaseChanged?.Invoke(_currentPhase);
        }

        private void OnCombatStart(GameEvent evt)
        {
            CurrentPhase = GamePhase.Combat;
        }

        private void OnCombatEnd(GameEvent evt)
        {
            CurrentPhase = GamePhase.Exploration;
        }

        private void OnRoomEntered(GameEvent evt)
        {
            // Handle room entry logic
        }

        private void OnPlayerDeath(GameEvent evt)
        {
            CurrentPhase = GamePhase.GameOver;
        }
    }
}
