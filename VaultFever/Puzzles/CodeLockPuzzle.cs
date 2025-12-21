using System;

namespace VaultFever.Puzzles
{
    /// <summary>
    /// A code lock puzzle where the player must enter the correct numeric code.
    /// Example: Door keypads, safe combinations, terminal passwords.
    /// </summary>
    public class CodeLockPuzzle : BasePuzzle
    {
        private string _correctCode;
        private int _codeLength;
        private bool _isCaseSensitive;

        /// <summary>
        /// The length of the code.
        /// </summary>
        public int CodeLength => _codeLength;

        public CodeLockPuzzle(string id, string name, string description, string correctCode, 
            PuzzleDifficulty difficulty = PuzzleDifficulty.Medium, int maxAttempts = 3, bool isCaseSensitive = false)
            : base(id, name, description, difficulty, maxAttempts)
        {
            _correctCode = correctCode;
            _codeLength = correctCode.Length;
            _isCaseSensitive = isCaseSensitive;

            // Set up hints based on difficulty
            SetupHints();
        }

        /// <summary>
        /// Check if the provided code matches the correct code.
        /// </summary>
        /// <param name="solution">The code to check</param>
        /// <returns>True if the code is correct</returns>
        protected override bool CheckSolution(string solution)
        {
            if (solution == null)
            {
                return false;
            }

            string userCode = _isCaseSensitive ? solution : solution.ToUpper();
            string correctCode = _isCaseSensitive ? _correctCode : _correctCode.ToUpper();

            return userCode == correctCode;
        }

        /// <summary>
        /// Get a partial match indicator for the attempted code.
        /// Shows how many digits are correct.
        /// </summary>
        /// <param name="attempt">The attempted code</param>
        /// <returns>Number of correct digits in correct positions</returns>
        public int GetPartialMatch(string attempt)
        {
            if (attempt == null || attempt.Length != _codeLength)
            {
                return 0;
            }

            int matches = 0;
            string userCode = _isCaseSensitive ? attempt : attempt.ToUpper();
            string correctCode = _isCaseSensitive ? _correctCode : _correctCode.ToUpper();

            for (int i = 0; i < Math.Min(userCode.Length, correctCode.Length); i++)
            {
                if (userCode[i] == correctCode[i])
                {
                    matches++;
                }
            }

            return matches;
        }

        /// <summary>
        /// Set up hints based on the puzzle difficulty.
        /// </summary>
        private void SetupHints()
        {
            switch (Difficulty)
            {
                case PuzzleDifficulty.Easy:
                    AddHint($"The code is {_codeLength} characters long.");
                    AddHint($"The first character is: {_correctCode[0]}");
                    if (_codeLength > 2)
                    {
                        AddHint($"The last character is: {_correctCode[_codeLength - 1]}");
                    }
                    break;

                case PuzzleDifficulty.Medium:
                    AddHint($"The code is {_codeLength} characters long.");
                    AddHint($"The code contains the character: {_correctCode[_codeLength / 2]}");
                    AddHint("Try looking for clues in the environment.");
                    break;

                case PuzzleDifficulty.Hard:
                    AddHint($"The code is {_codeLength} characters long.");
                    AddHint("Search the area carefully for clues.");
                    AddHint("Think about what might be significant in this vault.");
                    break;

                case PuzzleDifficulty.Expert:
                    AddHint("The answer is hidden somewhere in the vault.");
                    AddHint("Pay attention to details in terminal logs.");
                    AddHint("Sometimes the old ways are the best ways.");
                    break;
            }
        }

        /// <summary>
        /// Get progress information including partial matches.
        /// </summary>
        /// <returns>Progress description</returns>
        public override string GetProgress()
        {
            string progress = base.GetProgress();
            progress += $"\nCode length: {_codeLength}";
            return progress;
        }

        /// <summary>
        /// Create a common example code lock puzzle.
        /// </summary>
        /// <returns>Example puzzle instance</returns>
        public static CodeLockPuzzle CreateExample()
        {
            return new CodeLockPuzzle(
                "vault_door_code",
                "Vault Door Keypad",
                "A numeric keypad guards the sealed door. The display reads: 'ENTER CODE'. " +
                "Scratched into the metal nearby are the faded words: 'When all hope was lost...'",
                "1984",
                PuzzleDifficulty.Medium,
                maxAttempts: 3
            );
        }
    }
}
