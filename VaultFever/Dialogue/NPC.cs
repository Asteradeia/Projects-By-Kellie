using System;
using System.Collections.Generic;

namespace VaultFever.Dialogue
{
    /// <summary>
    /// Represents a non-player character with dialogue.
    /// </summary>
    public class NPC
    {
        /// <summary>
        /// Unique identifier for the NPC.
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// Display name of the NPC.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Description of the NPC.
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// ID of the starting dialogue node for this NPC.
        /// </summary>
        public string StartingDialogueId { get; set; }

        /// <summary>
        /// All dialogue trees associated with this NPC.
        /// Key is the dialogue tree ID, value is the root node.
        /// </summary>
        public Dictionary<string, DialogueNode> DialogueTrees { get; set; }

        /// <summary>
        /// Whether the NPC is friendly, neutral, or hostile.
        /// </summary>
        public NPCDisposition Disposition { get; set; }

        /// <summary>
        /// Items this NPC can trade or give.
        /// </summary>
        public List<string> Inventory { get; set; }

        /// <summary>
        /// Custom NPC-specific flags.
        /// </summary>
        public Dictionary<string, bool> NPCFlags { get; set; }

        /// <summary>
        /// Whether the player has met this NPC before.
        /// </summary>
        public bool HasMet { get; set; }

        public NPC(string id, string name, string description, string startingDialogueId, NPCDisposition disposition = NPCDisposition.Neutral)
        {
            Id = id;
            Name = name;
            Description = description;
            StartingDialogueId = startingDialogueId;
            Disposition = disposition;
            DialogueTrees = new Dictionary<string, DialogueNode>();
            Inventory = new List<string>();
            NPCFlags = new Dictionary<string, bool>();
            HasMet = false;
        }

        /// <summary>
        /// Add a dialogue tree to this NPC.
        /// </summary>
        /// <param name="treeId">ID for the dialogue tree</param>
        /// <param name="rootNode">Root node of the tree</param>
        public void AddDialogueTree(string treeId, DialogueNode rootNode)
        {
            DialogueTrees[treeId] = rootNode;
        }

        /// <summary>
        /// Get the appropriate starting dialogue based on game state.
        /// </summary>
        /// <returns>The starting dialogue node ID</returns>
        public string GetStartingDialogue()
        {
            if (!HasMet)
            {
                return StartingDialogueId + "_first";
            }
            return StartingDialogueId;
        }

        /// <summary>
        /// Mark this NPC as met.
        /// </summary>
        public void Meet()
        {
            HasMet = true;
        }

        /// <summary>
        /// Add an item to the NPC's inventory.
        /// </summary>
        /// <param name="itemId">ID of the item to add</param>
        public void AddItem(string itemId)
        {
            Inventory.Add(itemId);
        }

        /// <summary>
        /// Remove an item from the NPC's inventory.
        /// </summary>
        /// <param name="itemId">ID of the item to remove</param>
        /// <returns>True if the item was found and removed</returns>
        public bool RemoveItem(string itemId)
        {
            return Inventory.Remove(itemId);
        }

        /// <summary>
        /// Check if the NPC has a specific item.
        /// </summary>
        /// <param name="itemId">ID of the item to check</param>
        /// <returns>True if the NPC has the item</returns>
        public bool HasItem(string itemId)
        {
            return Inventory.Contains(itemId);
        }

        /// <summary>
        /// Set an NPC-specific flag.
        /// </summary>
        /// <param name="flagName">Name of the flag</param>
        /// <param name="value">Value to set</param>
        public void SetFlag(string flagName, bool value)
        {
            NPCFlags[flagName] = value;
        }

        /// <summary>
        /// Get an NPC-specific flag value.
        /// </summary>
        /// <param name="flagName">Name of the flag</param>
        /// <returns>Flag value, or false if not set</returns>
        public bool GetFlag(string flagName)
        {
            return NPCFlags.TryGetValue(flagName, out bool value) && value;
        }

        /// <summary>
        /// Create an example NPC for demonstration.
        /// </summary>
        /// <returns>Example NPC instance</returns>
        public static NPC CreateExample()
        {
            var npc = new NPC(
                "overseer",
                "The Overseer",
                "A gaunt figure in a tattered vault suit. Their eyes gleam with an unsettling intensity. " +
                "They claim to have been here since the beginning, but the beginning of what?",
                "overseer_greeting",
                NPCDisposition.Neutral
            );

            npc.AddItem("vault_map");
            npc.AddItem("security_badge");

            return npc;
        }
    }

    /// <summary>
    /// NPC disposition towards the player.
    /// </summary>
    public enum NPCDisposition
    {
        Friendly,
        Neutral,
        Suspicious,
        Hostile
    }
}
