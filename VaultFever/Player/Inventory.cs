using System;
using System.Collections.Generic;

namespace VaultFever.Player
{
    /// <summary>
    /// Represents an item in the game.
    /// </summary>
    public class Item
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public ItemType Type { get; set; }
        public int Value { get; set; }
        public bool IsQuestItem { get; set; }
        public bool IsStackable { get; set; }
        public int MaxStackSize { get; set; }

        public Item(string id, string name, string description, ItemType type, int value = 0)
        {
            Id = id;
            Name = name;
            Description = description;
            Type = type;
            Value = value;
            IsQuestItem = false;
            IsStackable = false;
            MaxStackSize = 1;
        }
    }

    /// <summary>
    /// Types of items.
    /// </summary>
    public enum ItemType
    {
        Consumable,
        KeyItem,
        Weapon,
        Armor,
        Material,
        Card,
        Misc
    }

    /// <summary>
    /// Manages the player's inventory system.
    /// </summary>
    public class Inventory
    {
        private Dictionary<string, int> _items;
        private int _maxCapacity;
        private int _currency;

        /// <summary>
        /// All items in the inventory with their quantities.
        /// </summary>
        public IReadOnlyDictionary<string, int> Items => _items;

        /// <summary>
        /// Maximum number of unique items the inventory can hold.
        /// </summary>
        public int MaxCapacity
        {
            get => _maxCapacity;
            set => _maxCapacity = value;
        }

        /// <summary>
        /// Current number of unique items in inventory.
        /// </summary>
        public int CurrentCapacity => _items.Count;

        /// <summary>
        /// Player's currency (e.g., caps, credits).
        /// </summary>
        public int Currency
        {
            get => _currency;
            set => _currency = Math.Max(0, value);
        }

        /// <summary>
        /// Event triggered when an item is added.
        /// </summary>
        public event Action<string, int>? OnItemAdded;

        /// <summary>
        /// Event triggered when an item is removed.
        /// </summary>
        public event Action<string, int>? OnItemRemoved;

        public Inventory(int maxCapacity = 50)
        {
            _items = new Dictionary<string, int>();
            _maxCapacity = maxCapacity;
            _currency = 0;
        }

        /// <summary>
        /// Add an item to the inventory.
        /// </summary>
        /// <param name="itemId">ID of the item to add</param>
        /// <param name="quantity">Quantity to add</param>
        /// <returns>True if the item was added successfully</returns>
        public bool AddItem(string itemId, int quantity = 1)
        {
            if (quantity <= 0)
            {
                return false;
            }

            // Check if inventory has space
            if (!_items.ContainsKey(itemId) && CurrentCapacity >= _maxCapacity)
            {
                return false;
            }

            if (_items.ContainsKey(itemId))
            {
                _items[itemId] += quantity;
            }
            else
            {
                _items[itemId] = quantity;
            }

            OnItemAdded?.Invoke(itemId, quantity);
            return true;
        }

        /// <summary>
        /// Remove an item from the inventory.
        /// </summary>
        /// <param name="itemId">ID of the item to remove</param>
        /// <param name="quantity">Quantity to remove</param>
        /// <returns>True if the item was removed successfully</returns>
        public bool RemoveItem(string itemId, int quantity = 1)
        {
            if (quantity <= 0)
            {
                return false;
            }

            if (!_items.ContainsKey(itemId))
            {
                return false;
            }

            if (_items[itemId] < quantity)
            {
                return false;
            }

            _items[itemId] -= quantity;

            if (_items[itemId] <= 0)
            {
                _items.Remove(itemId);
            }

            OnItemRemoved?.Invoke(itemId, quantity);
            return true;
        }

        /// <summary>
        /// Check if the inventory contains an item.
        /// </summary>
        /// <param name="itemId">ID of the item to check</param>
        /// <param name="quantity">Minimum quantity required</param>
        /// <returns>True if the item exists in sufficient quantity</returns>
        public bool HasItem(string itemId, int quantity = 1)
        {
            return _items.TryGetValue(itemId, out int count) && count >= quantity;
        }

        /// <summary>
        /// Get the quantity of an item in the inventory.
        /// </summary>
        /// <param name="itemId">ID of the item</param>
        /// <returns>Quantity of the item, or 0 if not present</returns>
        public int GetItemCount(string itemId)
        {
            return _items.TryGetValue(itemId, out int count) ? count : 0;
        }

        /// <summary>
        /// Clear all items from the inventory.
        /// </summary>
        public void Clear()
        {
            _items.Clear();
        }

        /// <summary>
        /// Get a list of all item IDs in the inventory.
        /// </summary>
        /// <returns>List of item IDs</returns>
        public List<string> GetAllItemIds()
        {
            return new List<string>(_items.Keys);
        }

        /// <summary>
        /// Check if the inventory is full.
        /// </summary>
        /// <returns>True if at maximum capacity</returns>
        public bool IsFull()
        {
            return CurrentCapacity >= _maxCapacity;
        }

        /// <summary>
        /// Add currency to the inventory.
        /// </summary>
        /// <param name="amount">Amount to add</param>
        public void AddCurrency(int amount)
        {
            Currency += amount;
        }

        /// <summary>
        /// Remove currency from the inventory.
        /// </summary>
        /// <param name="amount">Amount to remove</param>
        /// <returns>True if sufficient currency was available</returns>
        public bool RemoveCurrency(int amount)
        {
            if (_currency < amount)
            {
                return false;
            }

            Currency -= amount;
            return true;
        }
    }
}
