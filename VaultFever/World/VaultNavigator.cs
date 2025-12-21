using System;
using System.Collections.Generic;
using System.Numerics;
using VaultFever.Core;

namespace VaultFever.World
{
    /// <summary>
    /// Manages navigation through the vault's room system.
    /// Tracks player position and handles room transitions.
    /// </summary>
    public class VaultNavigator
    {
        private Dictionary<string, Room> _rooms;
        private Room? _currentRoom;
        private Vector3 _playerPosition;
        private Stack<string> _roomHistory;

        /// <summary>
        /// All rooms in the vault.
        /// </summary>
        public IReadOnlyDictionary<string, Room> Rooms => _rooms;

        /// <summary>
        /// The room the player is currently in.
        /// </summary>
        public Room? CurrentRoom => _currentRoom;

        /// <summary>
        /// Player's current 3D position.
        /// </summary>
        public Vector3 PlayerPosition => _playerPosition;

        /// <summary>
        /// History of visited room IDs.
        /// </summary>
        public IReadOnlyCollection<string> RoomHistory => _roomHistory;

        public VaultNavigator()
        {
            _rooms = new Dictionary<string, Room>();
            _roomHistory = new Stack<string>();
            _playerPosition = Vector3.Zero;
        }

        /// <summary>
        /// Initialize the vault with a default room layout.
        /// </summary>
        public void InitializeVault()
        {
            // Create example vault structure
            CreateExampleVault();

            // Start in the first room
            if (_rooms.ContainsKey("entrance"))
            {
                EnterRoom("entrance");
            }
        }

        /// <summary>
        /// Add a room to the vault.
        /// </summary>
        /// <param name="room">The room to add</param>
        public void AddRoom(Room room)
        {
            _rooms[room.Id] = room;
        }

        /// <summary>
        /// Get a room by its ID.
        /// </summary>
        /// <param name="roomId">The room's ID</param>
        /// <returns>The room or null if not found</returns>
        public Room? GetRoom(string roomId)
        {
            return _rooms.TryGetValue(roomId, out var room) ? room : null;
        }

        /// <summary>
        /// Move the player to a different room.
        /// </summary>
        /// <param name="roomId">ID of the room to enter</param>
        /// <returns>True if the room transition was successful</returns>
        public bool EnterRoom(string roomId)
        {
            var room = GetRoom(roomId);
            if (room == null)
            {
                return false;
            }

            if (!room.IsAccessible())
            {
                return false;
            }

            // Leave current room
            if (_currentRoom != null)
            {
                _roomHistory.Push(_currentRoom.Id);
            }

            // Enter new room
            _currentRoom = room;
            _playerPosition = room.Position;
            room.Visit();

            // Trigger room entered event
            EventSystem.Instance.TriggerEvent(new GameEvent(GameEventType.RoomEntered, room));

            return true;
        }

        /// <summary>
        /// Move in a specific direction from the current room.
        /// </summary>
        /// <param name="direction">The direction to move</param>
        /// <returns>True if movement was successful</returns>
        public bool Move(string direction)
        {
            if (_currentRoom == null)
            {
                return false;
            }

            var nextRoomId = _currentRoom.GetConnection(direction);
            if (nextRoomId == null)
            {
                return false;
            }

            return EnterRoom(nextRoomId);
        }

        /// <summary>
        /// Go back to the previous room.
        /// </summary>
        /// <returns>True if backtracking was successful</returns>
        public bool GoBack()
        {
            if (_roomHistory.Count == 0)
            {
                return false;
            }

            var previousRoomId = _roomHistory.Pop();
            var previousRoom = GetRoom(previousRoomId);
            
            if (previousRoom == null)
            {
                return false;
            }

            _currentRoom = previousRoom;
            _playerPosition = previousRoom.Position;

            EventSystem.Instance.TriggerEvent(new GameEvent(GameEventType.RoomEntered, previousRoom));

            return true;
        }

        /// <summary>
        /// Get available movement options from the current room.
        /// </summary>
        /// <returns>List of available directions</returns>
        public List<string> GetAvailableDirections()
        {
            if (_currentRoom == null)
            {
                return new List<string>();
            }

            return _currentRoom.GetAvailableDirections();
        }

        /// <summary>
        /// Find all rooms of a specific type.
        /// </summary>
        /// <param name="type">The room type to find</param>
        /// <returns>List of matching rooms</returns>
        public List<Room> FindRoomsByType(RoomType type)
        {
            var result = new List<Room>();
            foreach (var room in _rooms.Values)
            {
                if (room.Type == type)
                {
                    result.Add(room);
                }
            }
            return result;
        }

        /// <summary>
        /// Get the distance between two rooms (Manhattan distance).
        /// </summary>
        /// <param name="roomId1">First room ID</param>
        /// <param name="roomId2">Second room ID</param>
        /// <returns>Distance between rooms or -1 if rooms not found</returns>
        public float GetDistance(string roomId1, string roomId2)
        {
            var room1 = GetRoom(roomId1);
            var room2 = GetRoom(roomId2);

            if (room1 == null || room2 == null)
            {
                return -1;
            }

            return Vector3.Distance(room1.Position, room2.Position);
        }

        /// <summary>
        /// Create an example vault layout for demonstration.
        /// </summary>
        private void CreateExampleVault()
        {
            // Entrance
            var entrance = new Room("entrance", "Vault Entrance", 
                "A heavy blast door stands before you, partially open. The air is stale and cold. Emergency lights flicker overhead, casting eerie shadows on the corroded metal walls.",
                RoomType.Safe, new Vector3(0, 0, 0));
            entrance.AddObject(new InteractableObject("entrance_terminal", "Wall Terminal",
                "A dusty computer terminal mounted on the wall. The screen flickers with static.",
                ObjectType.Terminal, new Vector3(1, 0, 0)));
            AddRoom(entrance);

            // Main corridor
            var corridor = new Room("main_corridor", "Main Corridor",
                "A long corridor stretches before you. Overhead pipes drip with condensation. You can hear distant metallic groans echoing through the vault.",
                RoomType.Empty, new Vector3(0, 0, 10));
            AddRoom(corridor);

            // Storage room
            var storage = new Room("storage", "Storage Room",
                "Shelves line the walls, mostly empty. A few scattered supplies remain, covered in decades of dust.",
                RoomType.Treasure, new Vector3(-10, 0, 10));
            storage.AddObject(new InteractableObject("supply_crate", "Supply Crate",
                "A sealed metal crate with faded warning labels.",
                ObjectType.Container, new Vector3(-10, 0, 10)));
            storage.Items.Add("rusty_key");
            AddRoom(storage);

            // Combat room
            var security = new Room("security", "Security Checkpoint",
                "Automated defenses activate as you enter. Red warning lights pulse menacingly.",
                RoomType.Combat, new Vector3(10, 0, 10));
            security.Enemies.Add("security_drone");
            AddRoom(security);

            // Puzzle room
            var control = new Room("control_room", "Control Room",
                "Banks of ancient computers and control panels. A door at the far end is sealed with a complex lock mechanism.",
                RoomType.Puzzle, new Vector3(0, 0, 20));
            control.PuzzleId = "control_lock";
            AddRoom(control);

            // Connect rooms
            entrance.AddConnection("north", "main_corridor");
            corridor.AddConnection("south", "entrance");
            corridor.AddConnection("west", "storage");
            corridor.AddConnection("east", "security");
            corridor.AddConnection("north", "control_room");
            storage.AddConnection("east", "main_corridor");
            security.AddConnection("west", "main_corridor");
            control.AddConnection("south", "main_corridor");
        }

        /// <summary>
        /// Clear the room history.
        /// </summary>
        public void ClearHistory()
        {
            _roomHistory.Clear();
        }
    }
}
