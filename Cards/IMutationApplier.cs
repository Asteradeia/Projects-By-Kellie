namespace VaultFever.Cards;

/// <summary>
/// Interface for systems that can apply mutations to cards.
/// </summary>
public interface IMutationApplier
{
    /// <summary>
    /// Applies radiation exposure to a card and returns the mutation result.
    /// </summary>
    /// <param name="card">The card to mutate</param>
    /// <param name="radiationAmount">Amount of radiation exposure (default 1)</param>
    /// <returns>The result of the mutation attempt</returns>
    MutationResult ApplyRadiation(Card card, int radiationAmount = 1);
    
    /// <summary>
    /// Checks if a card should transform into an abomination.
    /// </summary>
    /// <param name="card">The card to check</param>
    /// <returns>True if the card meets abomination criteria</returns>
    bool ShouldTransformToAbomination(Card card);
    
    /// <summary>
    /// Transforms a card into an abomination.
    /// </summary>
    /// <param name="card">The card to transform</param>
    void TransformToAbomination(Card card);
}
