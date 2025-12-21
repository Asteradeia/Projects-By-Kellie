using System;
using System.Collections.Generic;
using System.Numerics;

namespace VaultFever.World
{
    /// <summary>
    /// State of an interactable object.
    /// </summary>
    public enum ObjectState
    {
        Inactive,
        Active,
        Used,
        Broken,
        Locked
    }

    /// <summary>
    /// Type of interactable object.
    /// </summary>
    public enum ObjectType
    {
        Container,   // Chests, boxes, lockers
        Terminal,    // Computer terminals
        Door,        // Doors and hatches
        Lever,       // Switches and levers
        Button,      // Buttons
        Item,        // Pickup items
        Decoration,  // Non-functional objects
        Clue         // Story/puzzle clues
    }

    /// <summary>
    /// Represents an object in the game world that the player can interact with.
    /// </summary>
    public class InteractableObject
    {
        /// <summary>
        /// Unique identifier for the object.
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// Display name of the object.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Description shown when examining the object.
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Type of object.
        /// </summary>
        public ObjectType Type { get; set; }

        /// <summary>
        /// Current state of the object.
        /// </summary>
        public ObjectState State { get; set; }

        /// <summary>
        /// Position of the object in 3D space.
        /// </summary>
        public Vector3 Position { get; set; }

        /// <summary>
        /// Whether the object can currently be interacted with.
        /// </summary>
        public bool CanInteract { get; set; }

        /// <summary>
        /// Number of times this object can be interacted with (-1 for unlimited).
        /// </summary>
        public int InteractionsRemaining { get; set; }

        /// <summary>
        /// Items contained in this object (for containers).
        /// </summary>
        public List<string> ContainedItems { get; set; }

        /// <summary>
        /// Required item ID to interact with this object (e.g., key for locked door).
        /// </summary>
        public string? RequiredItem { get; set; }

        /// <summary>
        /// Puzzle ID required to unlock this object.
        /// </summary>
        public string? RequiredPuzzle { get; set; }

        /// <summary>
        /// Custom interaction callback data.
        /// </summary>
        public Dictionary<string, object> InteractionData { get; set; }

        /// <summary>
        /// Event triggered when the object is successfully interacted with.
        /// </summary>
        public event Action<InteractableObject>? OnInteracted;

        public InteractableObject(string id, string name, string description, ObjectType type, Vector3 position)
        {
            Id = id;
            Name = name;
            Description = description;
            Type = type;
            Position = position;
            State = ObjectState.Active;
            CanInteract = true;
            InteractionsRemaining = -1; // Unlimited by default
            ContainedItems = new List<string>();
            InteractionData = new Dictionary<string, object>();
        }

        /// <summary>
        /// Attempt to interact with this object.
        /// </summary>
        /// <param name="hasRequiredItem">Whether the player has the required item (if any)</param>
        /// <param name="puzzleSolved">Whether the required puzzle is solved (if any)</param>
        /// <returns>True if interaction was successful</returns>
        public bool Interact(bool hasRequiredItem = true, bool puzzleSolved = true)
        {
            if (!CanInteract)
            {
                return false;
            }

            if (State == ObjectState.Locked && (!hasRequiredItem || !puzzleSolved))
            {
                return false;
            }

            if (State == ObjectState.Used || State == ObjectState.Broken)
            {
                return false;
            }

            if (InteractionsRemaining == 0)
            {
                return false;
            }

            // Perform interaction
            PerformInteraction();

            // Decrease interactions if limited
            if (InteractionsRemaining > 0)
            {
                InteractionsRemaining--;
                if (InteractionsRemaining == 0)
                {
                    State = ObjectState.Used;
                    CanInteract = false;
                }
            }

            // Trigger event
            OnInteracted?.Invoke(this);

            return true;
        }

        /// <summary>
        /// Examine the object (get detailed information).
        /// </summary>
        /// <returns>Detailed description of the object</returns>
        public string Examine()
        {
            string detail = Description;

            if (State == ObjectState.Locked)
            {
                detail += "\n[The object is locked.]";
                if (!string.IsNullOrEmpty(RequiredItem))
                {
                    detail += $"\n[Requires: {RequiredItem}]";
                }
            }
            else if (State == ObjectState.Used)
            {
                detail += "\n[Already used.]";
            }
            else if (State == ObjectState.Broken)
            {
                detail += "\n[This object is broken.]";
            }

            if (Type == ObjectType.Container && ContainedItems.Count > 0 && State != ObjectState.Locked)
            {
                detail += $"\n[Contains {ContainedItems.Count} item(s)]";
            }

            return detail;
        }

        /// <summary>
        /// Perform the actual interaction logic.
        /// </summary>
        private void PerformInteraction()
        {
            switch (Type)
            {
                case ObjectType.Container:
                    OpenContainer();
                    break;
                case ObjectType.Door:
                    OpenDoor();
                    break;
                case ObjectType.Lever:
                case ObjectType.Button:
                    ActivateSwitch();
                    break;
                case ObjectType.Item:
                    PickupItem();
                    break;
            }
        }

        private void OpenContainer()
        {
            State = ObjectState.Used;
            // Items would be transferred to player inventory
        }

        private void OpenDoor()
        {
            if (State == ObjectState.Locked)
            {
                State = ObjectState.Active;
            }
            // Door opening logic would be handled by room navigation
        }

        private void ActivateSwitch()
        {
            State = State == ObjectState.Active ? ObjectState.Inactive : ObjectState.Active;
            // Switch effects would be handled by custom interaction data
        }

        private void PickupItem()
        {
            State = ObjectState.Used;
            CanInteract = false;
            // Item would be added to player inventory
        }

        /// <summary>
        /// Lock the object.
        /// </summary>
        public void Lock()
        {
            State = ObjectState.Locked;
            CanInteract = false;
        }

        /// <summary>
        /// Unlock the object.
        /// </summary>
        public void Unlock()
        {
            if (State == ObjectState.Locked)
            {
                State = ObjectState.Active;
                CanInteract = true;
            }
        }

        /// <summary>
        /// Add an item to this container.
        /// </summary>
        /// <param name="itemId">ID of the item to add</param>
        public void AddItem(string itemId)
        {
            if (Type == ObjectType.Container)
            {
                ContainedItems.Add(itemId);
            }
        }

        /// <summary>
        /// Remove an item from this container.
        /// </summary>
        /// <param name="itemId">ID of the item to remove</param>
        /// <returns>True if item was found and removed</returns>
        public bool RemoveItem(string itemId)
        {
            return ContainedItems.Remove(itemId);
        }

        /// <summary>
        /// Reset the object to its initial state.
        /// </summary>
        public void Reset()
        {
            State = ObjectState.Active;
            CanInteract = true;
            InteractionsRemaining = -1;
        }
    }
}
