using System;
using System.Collections.Generic;
using System.Linq;

namespace VaultFever.Puzzles
{
    /// <summary>
    /// A puzzle where the player must combine specific items to solve it.
    /// Example: Crafting, chemistry, assembling mechanisms.
    /// </summary>
    public class ItemCombinationPuzzle : BasePuzzle
    {
        private List<string> _requiredItems;
        private List<string> _currentItems;
        private bool _orderMatters;
        private string _resultItem;

        /// <summary>
        /// Items required to solve the puzzle.
        /// </summary>
        public IReadOnlyList<string> RequiredItems => _requiredItems.AsReadOnly();

        /// <summary>
        /// Items currently placed in the puzzle.
        /// </summary>
        public IReadOnlyList<string> CurrentItems => _currentItems.AsReadOnly();

        /// <summary>
        /// Whether the order of items matters.
        /// </summary>
        public bool OrderMatters => _orderMatters;

        /// <summary>
        /// The item created when the puzzle is solved.
        /// </summary>
        public string ResultItem => _resultItem;

        public ItemCombinationPuzzle(string id, string name, string description, 
            List<string> requiredItems, string resultItem, bool orderMatters = false,
            PuzzleDifficulty difficulty = PuzzleDifficulty.Medium, int maxAttempts = 0)
            : base(id, name, description, difficulty, maxAttempts)
        {
            _requiredItems = new List<string>(requiredItems);
            _currentItems = new List<string>();
            _orderMatters = orderMatters;
            _resultItem = resultItem;

            SetupHints();
        }

        /// <summary>
        /// Add an item to the combination.
        /// </summary>
        /// <param name="itemId">ID of the item to add</param>
        /// <returns>True if the item was added</returns>
        public bool AddItem(string itemId)
        {
            if (State == PuzzleState.Solved || State == PuzzleState.Failed)
            {
                return false;
            }

            _currentItems.Add(itemId);
            State = PuzzleState.InProgress;
            return true;
        }

        /// <summary>
        /// Remove an item from the combination.
        /// </summary>
        /// <param name="itemId">ID of the item to remove</param>
        /// <returns>True if the item was removed</returns>
        public bool RemoveItem(string itemId)
        {
            return _currentItems.Remove(itemId);
        }

        /// <summary>
        /// Clear all items from the combination.
        /// </summary>
        public void ClearItems()
        {
            _currentItems.Clear();
            if (State == PuzzleState.InProgress && _currentItems.Count == 0)
            {
                State = PuzzleState.Unsolved;
            }
        }

        /// <summary>
        /// Check if the current combination matches the required combination.
        /// </summary>
        /// <param name="solution">Ignored for this puzzle type</param>
        /// <returns>True if the combination is correct</returns>
        protected override bool CheckSolution(string solution)
        {
            if (_currentItems.Count != _requiredItems.Count)
            {
                return false;
            }

            if (_orderMatters)
            {
                // Check if items match in exact order
                for (int i = 0; i < _requiredItems.Count; i++)
                {
                    if (_currentItems[i] != _requiredItems[i])
                    {
                        return false;
                    }
                }
                return true;
            }
            else
            {
                // Check if all required items are present (order doesn't matter)
                var requiredCopy = new List<string>(_requiredItems);
                foreach (var item in _currentItems)
                {
                    if (!requiredCopy.Remove(item))
                    {
                        return false; // Item not in required list
                    }
                }
                return requiredCopy.Count == 0; // All required items were found
            }
        }

        /// <summary>
        /// Attempt to solve the puzzle with the current item combination.
        /// </summary>
        /// <returns>True if the puzzle was solved</returns>
        public bool AttemptSolution()
        {
            return Attempt(string.Empty); // Solution check uses current items
        }

        /// <summary>
        /// Get the number of correctly placed items.
        /// </summary>
        /// <returns>Number of correct items</returns>
        public int GetCorrectItemCount()
        {
            int count = 0;

            if (_orderMatters)
            {
                for (int i = 0; i < Math.Min(_currentItems.Count, _requiredItems.Count); i++)
                {
                    if (_currentItems[i] == _requiredItems[i])
                    {
                        count++;
                    }
                }
            }
            else
            {
                var requiredCopy = new List<string>(_requiredItems);
                foreach (var item in _currentItems)
                {
                    if (requiredCopy.Remove(item))
                    {
                        count++;
                    }
                }
            }

            return count;
        }

        /// <summary>
        /// Set up hints based on the puzzle difficulty.
        /// </summary>
        private void SetupHints()
        {
            AddHint($"You need {_requiredItems.Count} items to solve this puzzle.");

            if (Difficulty <= PuzzleDifficulty.Medium)
            {
                AddHint($"One of the required items is: {_requiredItems[0]}");
            }

            if (Difficulty == PuzzleDifficulty.Easy && _requiredItems.Count > 1)
            {
                AddHint($"Another required item is: {_requiredItems[1]}");
            }

            if (_orderMatters)
            {
                AddHint("The order in which you combine the items matters!");
            }
            else
            {
                AddHint("The order doesn't matter, just get all the right items.");
            }
        }

        /// <summary>
        /// Get progress information for this puzzle.
        /// </summary>
        /// <returns>Progress description</returns>
        public override string GetProgress()
        {
            string progress = base.GetProgress();
            progress += $"\nRequired items: {_requiredItems.Count}";
            progress += $"\nCurrent items: {_currentItems.Count}";
            
            if (_currentItems.Count > 0)
            {
                progress += $"\nCorrect items: {GetCorrectItemCount()}";
            }

            if (_orderMatters)
            {
                progress += "\n[Order matters]";
            }

            return progress;
        }

        /// <summary>
        /// Reset the puzzle to its initial state.
        /// </summary>
        public override void Reset()
        {
            base.Reset();
            _currentItems.Clear();
        }

        /// <summary>
        /// Create a common example item combination puzzle.
        /// </summary>
        /// <returns>Example puzzle instance</returns>
        public static ItemCombinationPuzzle CreateExample()
        {
            var requiredItems = new List<string>
            {
                "power_cell",
                "circuit_board",
                "copper_wire"
            };

            return new ItemCombinationPuzzle(
                "repair_terminal",
                "Repair the Terminal",
                "The old terminal is broken. You need to find the right components to repair it. " +
                "Looking at the exposed circuitry, you can see what's missing...",
                requiredItems,
                "working_terminal",
                orderMatters: false,
                difficulty: PuzzleDifficulty.Medium
            );
        }
    }
}
