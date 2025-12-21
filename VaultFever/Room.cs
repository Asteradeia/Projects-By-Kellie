namespace VaultFever;

/// <summary>
/// Represents a room in the vault with a type and connections
/// </summary>
public enum RoomType
{
    Safe,
    Combat,
    Puzzle
}

public class Room
{
    public string Name { get; set; }
    public string Description { get; set; }
    public RoomType Type { get; set; }
    public List<Room> ConnectedRooms { get; private set; }
    public bool IsCleared { get; set; }

    public Room(string name, string description, RoomType type)
    {
        Name = name;
        Description = description;
        Type = type;
        ConnectedRooms = new List<Room>();
        IsCleared = false;
    }

    public void ConnectTo(Room room)
    {
        if (!ConnectedRooms.Contains(room))
        {
            ConnectedRooms.Add(room);
            room.ConnectedRooms.Add(this); // Two-way connection
        }
    }

    public override string ToString()
    {
        string status = IsCleared ? "[CLEARED]" : "";
        return $"{Name} {status}\n{Description}\nType: {Type}";
    }
}
