namespace VaultFever;

/// <summary>
/// Represents the current state of the game
/// </summary>
public enum GameStateType
{
    Exploring,
    InCombat,
    GameOver,
    Victory
}

public class GameState
{
    public GameStateType State { get; set; }
    public Player Player { get; set; }
    public Room CurrentRoom { get; set; }
    public List<Room> AllRooms { get; set; }

    public GameState(Player player, Room startingRoom, List<Room> allRooms)
    {
        Player = player;
        CurrentRoom = startingRoom;
        AllRooms = allRooms;
        State = GameStateType.Exploring;
    }

    public void ChangeState(GameStateType newState)
    {
        State = newState;
    }

    public bool IsGameActive()
    {
        return State != GameStateType.GameOver && State != GameStateType.Victory;
    }
}
