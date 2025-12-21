using System;
using System.Collections.Generic;

namespace VaultFever.Dialogue
{
    /// <summary>
    /// Type of dialogue node.
    /// </summary>
    public enum DialogueNodeType
    {
        Statement,  // NPC speaks, no player response needed
        Question,   // Player can choose from multiple responses
        Branch,     // Branching point based on game state
        End,        // Conversation ends
        Action      // Triggers a game action
    }

    /// <summary>
    /// Represents a single node in a dialogue tree.
    /// </summary>
    public class DialogueNode
    {
        /// <summary>
        /// Unique identifier for this node.
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// Type of dialogue node.
        /// </summary>
        public DialogueNodeType Type { get; set; }

        /// <summary>
        /// The speaker's name (NPC name or "Player").
        /// </summary>
        public string Speaker { get; set; }

        /// <summary>
        /// The dialogue text.
        /// </summary>
        public string Text { get; set; }

        /// <summary>
        /// Available response options for the player.
        /// </summary>
        public List<DialogueChoice> Choices { get; set; }

        /// <summary>
        /// ID of the next node (for linear dialogue).
        /// </summary>
        public string? NextNodeId { get; set; }

        /// <summary>
        /// Conditions that must be met to reach this node.
        /// Dictionary of flag name to required value.
        /// </summary>
        public Dictionary<string, bool> Conditions { get; set; }

        /// <summary>
        /// Story flags to set when this node is reached.
        /// Dictionary of flag name to value to set.
        /// </summary>
        public Dictionary<string, bool> SetFlags { get; set; }

        /// <summary>
        /// Action to trigger when this node is reached (e.g., "give_item:rusty_key").
        /// </summary>
        public string? Action { get; set; }

        /// <summary>
        /// Whether this node has been visited.
        /// </summary>
        public bool Visited { get; set; }

        public DialogueNode(string id, DialogueNodeType type, string speaker, string text)
        {
            Id = id;
            Type = type;
            Speaker = speaker;
            Text = text;
            Choices = new List<DialogueChoice>();
            Conditions = new Dictionary<string, bool>();
            SetFlags = new Dictionary<string, bool>();
            Visited = false;
        }

        /// <summary>
        /// Add a choice to this dialogue node.
        /// </summary>
        /// <param name="choice">The choice to add</param>
        public void AddChoice(DialogueChoice choice)
        {
            Choices.Add(choice);
        }

        /// <summary>
        /// Check if the conditions for this node are met.
        /// </summary>
        /// <param name="storyFlags">Current story flags</param>
        /// <returns>True if all conditions are met</returns>
        public bool CheckConditions(Dictionary<string, bool> storyFlags)
        {
            foreach (var condition in Conditions)
            {
                if (!storyFlags.TryGetValue(condition.Key, out bool value) || value != condition.Value)
                {
                    return false;
                }
            }
            return true;
        }

        /// <summary>
        /// Mark this node as visited.
        /// </summary>
        public void Visit()
        {
            Visited = true;
        }
    }

    /// <summary>
    /// Represents a dialogue choice available to the player.
    /// </summary>
    public class DialogueChoice
    {
        /// <summary>
        /// The text displayed for this choice.
        /// </summary>
        public string Text { get; set; }

        /// <summary>
        /// ID of the dialogue node this choice leads to.
        /// </summary>
        public string NextNodeId { get; set; }

        /// <summary>
        /// Conditions that must be met for this choice to be available.
        /// </summary>
        public Dictionary<string, bool> Conditions { get; set; }

        /// <summary>
        /// Story flags to set when this choice is selected.
        /// </summary>
        public Dictionary<string, bool> SetFlags { get; set; }

        /// <summary>
        /// Whether this choice is currently available.
        /// </summary>
        public bool IsAvailable { get; set; }

        public DialogueChoice(string text, string nextNodeId)
        {
            Text = text;
            NextNodeId = nextNodeId;
            Conditions = new Dictionary<string, bool>();
            SetFlags = new Dictionary<string, bool>();
            IsAvailable = true;
        }

        /// <summary>
        /// Check if this choice is available based on conditions.
        /// </summary>
        /// <param name="storyFlags">Current story flags</param>
        /// <returns>True if the choice is available</returns>
        public bool CheckAvailability(Dictionary<string, bool> storyFlags)
        {
            foreach (var condition in Conditions)
            {
                if (!storyFlags.TryGetValue(condition.Key, out bool value) || value != condition.Value)
                {
                    IsAvailable = false;
                    return false;
                }
            }
            IsAvailable = true;
            return true;
        }
    }
}
