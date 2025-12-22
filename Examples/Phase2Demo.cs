using VaultFever.Cards;
using VaultFever.Cards.Abilities;

namespace VaultFever.Examples;

/// <summary>
/// Example demonstrating the Phase 2 mutation system.
/// </summary>
public class Phase2Demo
{
    public static void RunDemo()
    {
        Console.WriteLine("=== VAULT FEVER - Phase 2 Demo ===\n");
        
        // Create mutation system
        var config = MutationConfig.Default;
        var mutationSystem = new MutationSystem(config, seed: 42);
        
        // Create a survivor card
        var survivor = new Card("Sarah the Scavenger", attack: 4, health: 12);
        Console.WriteLine($"Created: {survivor.Name} (Attack: {survivor.Attack}, Health: {survivor.Health})\n");
        
        // Apply radiation
        for (int i = 0; i < 4; i++)
        {
            var result = mutationSystem.ApplyRadiation(survivor);
            Console.WriteLine($"Radiation {i + 1}: {result.Description}");
            
            if (result.TriggeredAbomination)
            {
                Console.WriteLine("\nABOMINATION TRANSFORMATION!");
                Console.WriteLine($"Traits: {Abomination.GetTraitDescription(survivor)}");
            }
        }
        
        Console.WriteLine($"\nFinal Stats - Attack: {survivor.Attack}, Health: {survivor.Health}");
        Console.WriteLine($"Mutation Count: {survivor.MutationCount}");
        Console.WriteLine($"Is Abomination: {survivor.IsAbomination}");
    }
}
