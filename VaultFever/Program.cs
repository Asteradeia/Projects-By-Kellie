using VaultFever;

/// <summary>
/// Entry point for Vault Fever - A card battle adventure game
/// </summary>
class Program
{
    static void Main(string[] args)
    {
        try
        {
            GameManager game = new GameManager();
            game.Run();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\nAn error occurred: {ex.Message}");
            Console.WriteLine("Please restart the game.");
        }
    }
}
