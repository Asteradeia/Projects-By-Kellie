using System;
using System.Collections.Generic;
using System.Numerics;

namespace VaultFever.World
{
    /// <summary>
    /// State of a room in the vault.
    /// </summary>
    public enum RoomState
    {
        Locked,
        Unlocked,
        Visited,
        Cleared,
        Active
    }

    /// <summary>
    /// Types of rooms in the vault.
    /// </summary>
    public enum RoomType
    {
        Empty,
        Combat,
        Puzzle,
        Treasure,
        Shop,
        Boss,
        Story,
        Safe
    }

    /// <summary>
    /// Represents a single room in the vault.
    /// </summary>
    public class Room
    {
        /// <summary>
        /// Unique identifier for the room.
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// Display name of the room.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Description of the room.
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Type of room (determines what happens when entered).
        /// </summary>
        public RoomType Type { get; set; }

        /// <summary>
        /// Current state of the room.
        /// </summary>
        public RoomState State { get; set; }

        /// <summary>
        /// 3D position of the room in the vault.
        /// </summary>
        public Vector3 Position { get; set; }

        /// <summary>
        /// Connected rooms (key = direction, value = room ID).
        /// </summary>
        public Dictionary<string, string> Connections { get; set; }

        /// <summary>
        /// Interactive objects in this room.
        /// </summary>
        public List<InteractableObject> Objects { get; set; }

        /// <summary>
        /// Items available in this room.
        /// </summary>
        public List<string> Items { get; set; }

        /// <summary>
        /// Enemies present in this room (for combat rooms).
        /// </summary>
        public List<string> Enemies { get; set; }

        /// <summary>
        /// Puzzle ID if this is a puzzle room.
        /// </summary>
        public string? PuzzleId { get; set; }

        /// <summary>
        /// Whether the room has been explored.
        /// </summary>
        public bool Explored { get; set; }

        /// <summary>
        /// Custom data for special room behaviors.
        /// </summary>
        public Dictionary<string, object> CustomData { get; set; }

        public Room(string id, string name, string description, RoomType type, Vector3 position)
        {
            Id = id;
            Name = name;
            Description = description;
            Type = type;
            Position = position;
            State = RoomState.Unlocked;
            Connections = new Dictionary<string, string>();
            Objects = new List<InteractableObject>();
            Items = new List<string>();
            Enemies = new List<string>();
            Explored = false;
            CustomData = new Dictionary<string, object>();
        }

        /// <summary>
        /// Add a connection to another room.
        /// </summary>
        /// <param name="direction">Direction of the connection (e.g., "north", "south", "door_1")</param>
        /// <param name="roomId">ID of the connected room</param>
        public void AddConnection(string direction, string roomId)
        {
            Connections[direction] = roomId;
        }

        /// <summary>
        /// Check if this room is connected in a specific direction.
        /// </summary>
        /// <param name="direction">The direction to check</param>
        /// <returns>True if a connection exists</returns>
        public bool HasConnection(string direction)
        {
            return Connections.ContainsKey(direction);
        }

        /// <summary>
        /// Get the room ID connected in a specific direction.
        /// </summary>
        /// <param name="direction">The direction to check</param>
        /// <returns>Room ID or null if no connection exists</returns>
        public string? GetConnection(string direction)
        {
            return Connections.TryGetValue(direction, out var roomId) ? roomId : null;
        }

        /// <summary>
        /// Add an interactive object to the room.
        /// </summary>
        /// <param name="obj">The object to add</param>
        public void AddObject(InteractableObject obj)
        {
            Objects.Add(obj);
        }

        /// <summary>
        /// Find an interactive object by ID.
        /// </summary>
        /// <param name="objectId">The object's ID</param>
        /// <returns>The object or null if not found</returns>
        public InteractableObject? FindObject(string objectId)
        {
            return Objects.Find(o => o.Id == objectId);
        }

        /// <summary>
        /// Mark the room as visited.
        /// </summary>
        public void Visit()
        {
            Explored = true;
            if (State == RoomState.Unlocked)
            {
                State = RoomState.Visited;
            }
        }

        /// <summary>
        /// Mark the room as cleared (all objectives completed).
        /// </summary>
        public void Clear()
        {
            State = RoomState.Cleared;
        }

        /// <summary>
        /// Lock the room.
        /// </summary>
        public void Lock()
        {
            State = RoomState.Locked;
        }

        /// <summary>
        /// Unlock the room.
        /// </summary>
        public void Unlock()
        {
            if (State == RoomState.Locked)
            {
                State = RoomState.Unlocked;
            }
        }

        /// <summary>
        /// Check if the room is accessible (not locked).
        /// </summary>
        public bool IsAccessible()
        {
            return State != RoomState.Locked;
        }

        /// <summary>
        /// Get a list of all available directions from this room.
        /// </summary>
        public List<string> GetAvailableDirections()
        {
            return new List<string>(Connections.Keys);
        }
    }
}
