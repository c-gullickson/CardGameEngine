using CardGame.Blackjack.Utility.Enum;
using CardGame.Core.Abstracts;
using CardGame.Core.Interfaces;

namespace CardGame.Blackjack.AI;

public class CautiousPlayerAi : BaseAi<BlackjackAction, int>
{
    public CautiousPlayerAi() : base("Cautious AI")
    {
    }

    /// <summary>
    /// Only look to its own hand to determine if a Hit or Stand action should be performed
    /// </summary>
    /// <param name="ownHand"></param>
    /// <param name="gameState"></param>
    /// <returns></returns>
    public override BlackjackAction GetAction(IValuable<int> ownHand, IGameState gameState)
    {
        if (ownHand.Value >= 16)
        {
            return BlackjackAction.Stand;
        }

        return BlackjackAction.Hit;    }
}