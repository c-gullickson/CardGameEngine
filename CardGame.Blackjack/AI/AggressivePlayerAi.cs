using CardGame.Blackjack.Utility.Enum;
using CardGame.Core.Abstracts;
using CardGame.Core.Interfaces;

namespace CardGame.Blackjack.AI;

/// <summary>
/// An AI that plays aggressively, hitting on higher values to chase a better score.
/// </summary>
public class AggressivePlayerAi : BaseAi<BlackjackAction, int>
{
    public AggressivePlayerAi() : base("Aggressive AI")
    {
    }

    /// <summary>
    /// This AI will hit on any hand value of 17 or less, taking more risks than the standard dealer.
    /// </summary>
    public override BlackjackAction GetAction(IValuable<int> ownHand, IGameState gameState)
    {
        if (ownHand.Value <= 17)
        {
            return BlackjackAction.Hit;
        }

        return BlackjackAction.Stand;
    }
}