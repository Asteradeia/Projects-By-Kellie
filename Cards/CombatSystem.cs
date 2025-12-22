using VaultFever.Cards.Abilities;

namespace VaultFever.Cards;

/// <summary>
/// Manages combat between cards with support for abilities and mutations.
/// </summary>
public class CombatSystem
{
    private readonly CombatContext _context;
    private readonly IMutationApplier _mutationSystem;
    
    /// <summary>
    /// Event fired when a card dies in combat.
    /// </summary>
    public event Action<Card>? OnCardDeath;
    
    /// <summary>
    /// Creates a new combat system.
    /// </summary>
    public CombatSystem(CombatContext context, IMutationApplier mutationSystem)
    {
        _context = context;
        _mutationSystem = mutationSystem;
    }
    
    /// <summary>
    /// Executes a single turn of combat.
    /// </summary>
    public void ExecuteTurn()
    {
        _context.TurnNumber++;
        
        // Process all friendly cards
        foreach (var card in _context.FriendlyCards.Where(c => !c.IsDead).ToList())
        {
            ProcessCardTurn(card, _context.EnemyCards, _context.FriendlyCards);
        }
        
        // Process all enemy cards
        foreach (var card in _context.EnemyCards.Where(c => !c.IsDead).ToList())
        {
            ProcessCardTurn(card, _context.FriendlyCards, _context.EnemyCards);
        }
    }
    
    /// <summary>
    /// Processes a single card's turn.
    /// </summary>
    private void ProcessCardTurn(Card card, List<Card> enemies, List<Card> allies)
    {
        if (card.IsDead)
            return;
            
        // Apply decay if present
        var decayAbility = card.Abilities.OfType<DecayAbility>().FirstOrDefault();
        if (decayAbility != null)
        {
            decayAbility.OnActivate(card, null, _context);
            if (card.IsDead)
            {
                OnCardDeath?.Invoke(card);
                return;
            }
        }
        
        // Apply abomination self-damage if unstable
        if (card.IsAbomination && card.IsUnstable)
        {
            Abomination.ApplySelfDamage(card, _context);
            if (card.IsDead)
            {
                OnCardDeath?.Invoke(card);
                return;
            }
        }
        
        // Select target
        Card? target = SelectTarget(card, enemies, allies);
        
        if (target != null)
        {
            // Perform attack
            ExecuteAttack(card, target);
            
            // Check for extra attack from ExtraLimb ability
            var extraLimbAbility = card.Abilities.OfType<ExtraLimbAbility>().FirstOrDefault();
            if (extraLimbAbility != null && !card.IsDead)
            {
                // Second attack
                var secondTarget = SelectTarget(card, enemies, allies);
                if (secondTarget != null)
                {
                    ExecuteAttack(card, secondTarget);
                }
                extraLimbAbility.ResetForNewTurn();
            }
        }
        
        // Apply radiation aura if abomination is radiating
        if (card.IsAbomination && card.IsRadiating)
        {
            var nearbyCards = new List<Card>();
            nearbyCards.AddRange(enemies.Where(c => !c.IsDead));
            nearbyCards.AddRange(allies.Where(c => !c.IsDead && c.Id != card.Id));
            Abomination.ApplyRadiationAura(card, nearbyCards, _mutationSystem);
        }
        
        // Apply parasitic ability if present
        var parasiticAbility = card.Abilities.OfType<ParasiticAbility>().FirstOrDefault();
        if (parasiticAbility != null && parasiticAbility.CanActivate(card, _context))
        {
            var drainTarget = enemies.Where(c => !c.IsDead).OrderByDescending(c => c.Health).FirstOrDefault();
            if (drainTarget != null)
            {
                parasiticAbility.OnActivate(card, drainTarget, _context);
                if (drainTarget.IsDead)
                {
                    OnCardDeath?.Invoke(drainTarget);
                }
            }
        }
    }
    
    /// <summary>
    /// Selects a target for an attack.
    /// </summary>
    private Card? SelectTarget(Card attacker, List<Card> enemies, List<Card> allies)
    {
        var validEnemies = enemies.Where(c => !c.IsDead).ToList();
        
        if (!validEnemies.Any())
            return null;
            
        // Check if abomination should attack randomly
        if (attacker.IsAbomination && Abomination.ShouldAttackRandomly(attacker, _context))
        {
            // May attack allies or enemies
            var allTargets = new List<Card>();
            allTargets.AddRange(validEnemies);
            allTargets.AddRange(allies.Where(c => !c.IsDead && c.Id != attacker.Id));
            
            if (allTargets.Any())
            {
                var index = _context.Random.Next(allTargets.Count);
                return allTargets[index];
            }
        }
        
        // Normal targeting - select weakest enemy
        return validEnemies.OrderBy(c => c.Health).First();
    }
    
    /// <summary>
    /// Executes an attack from attacker to target.
    /// </summary>
    private void ExecuteAttack(Card attacker, Card target)
    {
        // Calculate damage with feral bonus if applicable
        var damage = attacker.Attack;
        var feralAbility = attacker.Abilities.OfType<FeralAbility>().FirstOrDefault();
        if (feralAbility != null)
        {
            damage += feralAbility.GetAttackBonus();
        }
        
        // Apply damage
        target.TakeDamage(damage);
        
        // Check for infectious ability
        var infectiousAbility = attacker.Abilities.OfType<InfectiousAbility>().FirstOrDefault();
        if (infectiousAbility != null && !target.IsDead)
        {
            infectiousAbility.OnActivate(attacker, target, _context);
        }
        
        // Check if target died
        if (target.IsDead)
        {
            OnCardDeath?.Invoke(target);
        }
    }
    
    /// <summary>
    /// Checks if combat is over (one side has no living cards).
    /// </summary>
    public bool IsCombatOver()
    {
        var friendlyAlive = _context.FriendlyCards.Any(c => !c.IsDead);
        var enemyAlive = _context.EnemyCards.Any(c => !c.IsDead);
        
        return !friendlyAlive || !enemyAlive;
    }
    
    /// <summary>
    /// Returns true if friendly side won.
    /// </summary>
    public bool DidFriendlyWin()
    {
        return _context.FriendlyCards.Any(c => !c.IsDead) && !_context.EnemyCards.Any(c => !c.IsDead);
    }
}
