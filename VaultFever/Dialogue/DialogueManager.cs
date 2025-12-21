using System;
using System.Collections.Generic;
using VaultFever.Core;

namespace VaultFever.Dialogue
{
    /// <summary>
    /// Manages dialogue conversations and story progression.
    /// </summary>
    public class DialogueManager
    {
        private Dictionary<string, DialogueNode> _allDialogueNodes;
        private Dictionary<string, bool> _storyFlags;
        private DialogueNode? _currentNode;
        private NPC? _currentNPC;
        private Stack<DialogueNode> _dialogueHistory;
        private bool _isInDialogue;

        /// <summary>
        /// All dialogue nodes in the game.
        /// </summary>
        public IReadOnlyDictionary<string, DialogueNode> AllDialogueNodes => _allDialogueNodes;

        /// <summary>
        /// Current story flags.
        /// </summary>
        public IReadOnlyDictionary<string, bool> StoryFlags => _storyFlags;

        /// <summary>
        /// The current active dialogue node.
        /// </summary>
        public DialogueNode? CurrentNode => _currentNode;

        /// <summary>
        /// The NPC currently being talked to.
        /// </summary>
        public NPC? CurrentNPC => _currentNPC;

        /// <summary>
        /// Whether a dialogue conversation is currently active.
        /// </summary>
        public bool IsInDialogue => _isInDialogue;

        /// <summary>
        /// Event triggered when dialogue starts.
        /// </summary>
        public event Action<NPC>? OnDialogueStarted;

        /// <summary>
        /// Event triggered when dialogue ends.
        /// </summary>
        public event Action? OnDialogueEnded;

        /// <summary>
        /// Event triggered when a dialogue action is executed.
        /// </summary>
        public event Action<string>? OnActionTriggered;

        public DialogueManager()
        {
            _allDialogueNodes = new Dictionary<string, DialogueNode>();
            _storyFlags = new Dictionary<string, bool>();
            _dialogueHistory = new Stack<DialogueNode>();
            _isInDialogue = false;
        }

        /// <summary>
        /// Register a dialogue node.
        /// </summary>
        /// <param name="node">The dialogue node to register</param>
        public void RegisterDialogueNode(DialogueNode node)
        {
            _allDialogueNodes[node.Id] = node;
        }

        /// <summary>
        /// Register multiple dialogue nodes.
        /// </summary>
        /// <param name="nodes">The dialogue nodes to register</param>
        public void RegisterDialogueNodes(IEnumerable<DialogueNode> nodes)
        {
            foreach (var node in nodes)
            {
                RegisterDialogueNode(node);
            }
        }

        /// <summary>
        /// Start a dialogue conversation with an NPC.
        /// </summary>
        /// <param name="npc">The NPC to talk to</param>
        /// <returns>True if dialogue started successfully</returns>
        public bool StartDialogue(NPC npc)
        {
            if (_isInDialogue)
            {
                return false;
            }

            string startNodeId = npc.GetStartingDialogue();
            
            // Try the specific starting dialogue, fall back to generic if not found
            if (!_allDialogueNodes.ContainsKey(startNodeId))
            {
                startNodeId = npc.StartingDialogueId;
            }

            if (!_allDialogueNodes.TryGetValue(startNodeId, out var startNode))
            {
                return false;
            }

            _currentNPC = npc;
            _currentNode = startNode;
            _isInDialogue = true;
            _dialogueHistory.Clear();

            npc.Meet();
            ProcessCurrentNode();

            OnDialogueStarted?.Invoke(npc);
            EventSystem.Instance.TriggerEvent(new GameEvent(GameEventType.DialogueStart, npc));

            return true;
        }

        /// <summary>
        /// Choose a dialogue option.
        /// </summary>
        /// <param name="choiceIndex">Index of the choice to select</param>
        /// <returns>True if the choice was valid</returns>
        public bool ChooseOption(int choiceIndex)
        {
            if (!_isInDialogue || _currentNode == null)
            {
                return false;
            }

            if (choiceIndex < 0 || choiceIndex >= _currentNode.Choices.Count)
            {
                return false;
            }

            var choice = _currentNode.Choices[choiceIndex];

            // Check if choice is available
            if (!choice.CheckAvailability(_storyFlags))
            {
                return false;
            }

            // Apply flag changes from the choice
            foreach (var flag in choice.SetFlags)
            {
                SetStoryFlag(flag.Key, flag.Value);
            }

            // Move to next node
            return GoToNode(choice.NextNodeId);
        }

        /// <summary>
        /// Continue to the next dialogue node (for linear dialogue).
        /// </summary>
        /// <returns>True if successfully moved to next node</returns>
        public bool Continue()
        {
            if (!_isInDialogue || _currentNode == null)
            {
                return false;
            }

            if (string.IsNullOrEmpty(_currentNode.NextNodeId))
            {
                EndDialogue();
                return false;
            }

            return GoToNode(_currentNode.NextNodeId);
        }

        /// <summary>
        /// Go to a specific dialogue node.
        /// </summary>
        /// <param name="nodeId">ID of the node to go to</param>
        /// <returns>True if successfully moved to the node</returns>
        public bool GoToNode(string nodeId)
        {
            if (!_allDialogueNodes.TryGetValue(nodeId, out var node))
            {
                return false;
            }

            // Check conditions
            if (!node.CheckConditions(_storyFlags))
            {
                return false;
            }

            // Save current node to history
            if (_currentNode != null)
            {
                _dialogueHistory.Push(_currentNode);
            }

            _currentNode = node;
            ProcessCurrentNode();

            // Check if this ends the dialogue
            if (node.Type == DialogueNodeType.End)
            {
                EndDialogue();
            }

            return true;
        }

        /// <summary>
        /// Process the current dialogue node (apply flags, trigger actions, etc.).
        /// </summary>
        private void ProcessCurrentNode()
        {
            if (_currentNode == null)
            {
                return;
            }

            _currentNode.Visit();

            // Apply flag changes
            foreach (var flag in _currentNode.SetFlags)
            {
                SetStoryFlag(flag.Key, flag.Value);
            }

            // Trigger action if any
            if (!string.IsNullOrEmpty(_currentNode.Action))
            {
                TriggerAction(_currentNode.Action);
            }

            // Update choice availability
            foreach (var choice in _currentNode.Choices)
            {
                choice.CheckAvailability(_storyFlags);
            }
        }

        /// <summary>
        /// End the current dialogue.
        /// </summary>
        public void EndDialogue()
        {
            _isInDialogue = false;
            _currentNode = null;
            _currentNPC = null;
            _dialogueHistory.Clear();

            OnDialogueEnded?.Invoke();
            EventSystem.Instance.TriggerEvent(new GameEvent(GameEventType.DialogueEnd));
        }

        /// <summary>
        /// Set a story flag.
        /// </summary>
        /// <param name="flagName">Name of the flag</param>
        /// <param name="value">Value to set</param>
        public void SetStoryFlag(string flagName, bool value)
        {
            _storyFlags[flagName] = value;
            EventSystem.Instance.TriggerEvent(new GameEvent(GameEventType.StoryTrigger, $"flag_{flagName}_{value}"));
        }

        /// <summary>
        /// Get a story flag value.
        /// </summary>
        /// <param name="flagName">Name of the flag</param>
        /// <returns>Flag value, or false if not set</returns>
        public bool GetStoryFlag(string flagName)
        {
            return _storyFlags.TryGetValue(flagName, out bool value) && value;
        }

        /// <summary>
        /// Trigger a dialogue action.
        /// </summary>
        /// <param name="action">The action string (e.g., "give_item:key")</param>
        private void TriggerAction(string action)
        {
            OnActionTriggered?.Invoke(action);
        }

        /// <summary>
        /// Get available choices for the current dialogue node.
        /// </summary>
        /// <returns>List of available choices</returns>
        public List<DialogueChoice> GetAvailableChoices()
        {
            if (_currentNode == null)
            {
                return new List<DialogueChoice>();
            }

            var availableChoices = new List<DialogueChoice>();
            foreach (var choice in _currentNode.Choices)
            {
                if (choice.IsAvailable)
                {
                    availableChoices.Add(choice);
                }
            }

            return availableChoices;
        }

        /// <summary>
        /// Create example dialogue for demonstration.
        /// </summary>
        public void CreateExampleDialogue()
        {
            var greeting = new DialogueNode("overseer_greeting", DialogueNodeType.Question, "The Overseer",
                "So... another wanderer stumbles into my domain. What brings you to the depths of Vault 13?");
            
            var choice1 = new DialogueChoice("I'm looking for supplies.", "response_supplies");
            var choice2 = new DialogueChoice("What happened here?", "response_history");
            var choice3 = new DialogueChoice("Who are you?", "response_identity");
            
            greeting.AddChoice(choice1);
            greeting.AddChoice(choice2);
            greeting.AddChoice(choice3);

            var responseSupplies = new DialogueNode("response_supplies", DialogueNodeType.Statement, "The Overseer",
                "Supplies? Ha! Everything of value was taken long ago. But... I might know where something remains. For a price.");
            responseSupplies.NextNodeId = "overseer_end";

            var responseHistory = new DialogueNode("response_history", DialogueNodeType.Statement, "The Overseer",
                "This place was meant to be a sanctuary. Instead, it became a tomb. The residents... they didn't make it. Not all of them, anyway.");
            responseHistory.NextNodeId = "overseer_end";

            var responseIdentity = new DialogueNode("response_identity", DialogueNodeType.Statement, "The Overseer",
                "I am what remains. The Overseer. The last keeper of this forsaken vault. I've watched over these halls for longer than you've been alive.");
            responseIdentity.NextNodeId = "overseer_end";

            var end = new DialogueNode("overseer_end", DialogueNodeType.End, "The Overseer",
                "Now leave me. I have work to do.");

            RegisterDialogueNode(greeting);
            RegisterDialogueNode(responseSupplies);
            RegisterDialogueNode(responseHistory);
            RegisterDialogueNode(responseIdentity);
            RegisterDialogueNode(end);
        }
    }
}
