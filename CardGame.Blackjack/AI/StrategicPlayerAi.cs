using CardGame.Blackjack.Utility;
using CardGame.Blackjack.Utility.Enum;
using CardGame.Core.Abstracts;
using CardGame.Core.Interfaces;

namespace CardGame.Blackjack.AI;

/// <summary>
/// An AI that uses a simplified version of Blackjack Basic Strategy.
/// It adjusts its play based on the dealer's visible card.
/// </summary>
public class StrategicPlayerAi : BaseAi<BlackjackAction, int>
{
    public StrategicPlayerAi() : base("Strategic AI")
    {
    }

    /// <summary>
    /// Decides to hit or stand based on its own hand and the dealer's up-card.
    /// </summary>
    public override BlackjackAction GetAction(IValuable<int> ownHand, IGameState gameState)
    {
        var blackjackState = gameState as BlackjackGameState;
        
        // If we don't have game state for some reason, fall back to simple logic.
        if (blackjackState?.DealerUpCard == null)
        {
            return ownHand.Value < 17 ? BlackjackAction.Hit : BlackjackAction.Stand;
        }

        int playerValue = ownHand.Value;
        int dealerUpCardValue = (int)blackjackState.DealerUpCard.Value.FaceValue;

        // Rule 1: If player has 17 or more, always stand. This is a "hard" 17.
        if (playerValue >= 17)
        {
            return BlackjackAction.Stand;
        }

        // Rule 2: If dealer shows a "bust card" (4, 5, or 6), be more conservative.
        // Stand on 12 or higher, as the dealer is more likely to bust themselves.
        if (dealerUpCardValue >= 4 && dealerUpCardValue <= 6)
        {
            return playerValue >= 12 ? BlackjackAction.Stand : BlackjackAction.Hit;
        }
        
        // Rule 3: If dealer shows a strong card (7+ or Ace), we must be more aggressive.
        // Hit on anything 16 or less to try and improve our hand.
        return BlackjackAction.Hit;
    }
}