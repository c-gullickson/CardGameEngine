using CardGame.Blackjack.Card;
using CardGame.Core.Interfaces;

namespace CardGame.Blackjack.Utility;

/// <summary>
/// Provides the game state information needed for a Blackjack AI to make a strategic decision.
/// </summary>
public class BlackjackGameState : IGameState
{
    /// <summary>
    /// The dealer's card that is visible to all players.
    /// </summary>
    public BlackjackCard DealerUpCard { get; }

    public BlackjackGameState(BlackjackCard dealerUpCard)
    {
        DealerUpCard = dealerUpCard;
    }
}