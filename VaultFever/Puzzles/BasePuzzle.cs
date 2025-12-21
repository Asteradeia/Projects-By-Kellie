using System;
using System.Collections.Generic;
using VaultFever.Core;

namespace VaultFever.Puzzles
{
    /// <summary>
    /// State of a puzzle.
    /// </summary>
    public enum PuzzleState
    {
        Unsolved,
        InProgress,
        Solved,
        Failed
    }

    /// <summary>
    /// Difficulty level of a puzzle.
    /// </summary>
    public enum PuzzleDifficulty
    {
        Easy,
        Medium,
        Hard,
        Expert
    }

    /// <summary>
    /// Abstract base class for all puzzles in the game.
    /// Extend this class to create custom puzzle types.
    /// </summary>
    public abstract class BasePuzzle
    {
        /// <summary>
        /// Unique identifier for the puzzle.
        /// </summary>
        public string Id { get; protected set; }

        /// <summary>
        /// Display name of the puzzle.
        /// </summary>
        public string Name { get; protected set; }

        /// <summary>
        /// Description of the puzzle.
        /// </summary>
        public string Description { get; protected set; }

        /// <summary>
        /// Current state of the puzzle.
        /// </summary>
        public PuzzleState State { get; protected set; }

        /// <summary>
        /// Difficulty level.
        /// </summary>
        public PuzzleDifficulty Difficulty { get; protected set; }

        /// <summary>
        /// Number of attempts remaining (0 for unlimited).
        /// </summary>
        public int AttemptsRemaining { get; protected set; }

        /// <summary>
        /// Maximum number of attempts allowed.
        /// </summary>
        public int MaxAttempts { get; protected set; }

        /// <summary>
        /// Number of hints available.
        /// </summary>
        public int HintsAvailable { get; protected set; }

        /// <summary>
        /// Hints for solving the puzzle.
        /// </summary>
        protected List<string> Hints { get; set; }

        /// <summary>
        /// Number of hints that have been used.
        /// </summary>
        protected int HintsUsed { get; set; }

        /// <summary>
        /// Reward for solving the puzzle (item ID or other identifier).
        /// </summary>
        public string? Reward { get; set; }

        /// <summary>
        /// Event triggered when the puzzle is solved.
        /// </summary>
        public event Action<BasePuzzle>? OnSolved;

        /// <summary>
        /// Event triggered when the puzzle is failed.
        /// </summary>
        public event Action<BasePuzzle>? OnFailed;

        protected BasePuzzle(string id, string name, string description, PuzzleDifficulty difficulty, int maxAttempts = 0)
        {
            Id = id;
            Name = name;
            Description = description;
            Difficulty = difficulty;
            State = PuzzleState.Unsolved;
            MaxAttempts = maxAttempts;
            AttemptsRemaining = maxAttempts;
            Hints = new List<string>();
            HintsUsed = 0;
            HintsAvailable = 3; // Default 3 hints
        }

        /// <summary>
        /// Attempt to solve the puzzle with the given input.
        /// </summary>
        /// <param name="input">The player's attempt to solve the puzzle</param>
        /// <returns>True if the puzzle was solved</returns>
        public bool Attempt(string input)
        {
            if (State == PuzzleState.Solved || State == PuzzleState.Failed)
            {
                return false;
            }

            State = PuzzleState.InProgress;

            bool isCorrect = CheckSolution(input);

            if (isCorrect)
            {
                State = PuzzleState.Solved;
                OnSolved?.Invoke(this);
                EventSystem.Instance.TriggerEvent(new GameEvent(GameEventType.PuzzleSolved, this));
                return true;
            }
            else
            {
                if (MaxAttempts > 0)
                {
                    AttemptsRemaining--;
                    if (AttemptsRemaining <= 0)
                    {
                        State = PuzzleState.Failed;
                        OnFailed?.Invoke(this);
                        return false;
                    }
                }
                return false;
            }
        }

        /// <summary>
        /// Check if the provided solution is correct.
        /// Must be implemented by derived classes.
        /// </summary>
        /// <param name="solution">The solution to check</param>
        /// <returns>True if the solution is correct</returns>
        protected abstract bool CheckSolution(string solution);

        /// <summary>
        /// Get the next available hint.
        /// </summary>
        /// <returns>A hint string, or null if no hints are available</returns>
        public string? GetHint()
        {
            if (HintsUsed >= HintsAvailable || HintsUsed >= Hints.Count)
            {
                return null;
            }

            string hint = Hints[HintsUsed];
            HintsUsed++;
            return hint;
        }

        /// <summary>
        /// Add a hint to the puzzle.
        /// </summary>
        /// <param name="hint">The hint text</param>
        protected void AddHint(string hint)
        {
            Hints.Add(hint);
        }

        /// <summary>
        /// Reset the puzzle to its initial state.
        /// </summary>
        public virtual void Reset()
        {
            State = PuzzleState.Unsolved;
            AttemptsRemaining = MaxAttempts;
            HintsUsed = 0;
        }

        /// <summary>
        /// Get progress information about the puzzle.
        /// </summary>
        /// <returns>Progress description</returns>
        public virtual string GetProgress()
        {
            string progress = $"State: {State}";
            
            if (MaxAttempts > 0)
            {
                progress += $"\nAttempts remaining: {AttemptsRemaining}/{MaxAttempts}";
            }
            
            progress += $"\nHints used: {HintsUsed}/{HintsAvailable}";
            
            return progress;
        }

        /// <summary>
        /// Check if the puzzle can be attempted.
        /// </summary>
        /// <returns>True if attempts are available</returns>
        public bool CanAttempt()
        {
            return State != PuzzleState.Solved && 
                   State != PuzzleState.Failed && 
                   (MaxAttempts == 0 || AttemptsRemaining > 0);
        }
    }
}
