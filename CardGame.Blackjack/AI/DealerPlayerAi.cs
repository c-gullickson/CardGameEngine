using CardGame.Blackjack.Utility.Enum;
using CardGame.Core.Abstracts;
using CardGame.Core.Interfaces;

namespace CardGame.Blackjack.AI
{
    /// <summary>
    /// Implements the standard dealer's logic for Blackjack, hitting until 17 or more.
    /// </summary>
    public class DealerAi : BaseAi<BlackjackAction, int>
    {
        /// <summary>
        /// Initializes a new instance of the DealerAi class.
        /// </summary>
        public DealerAi() : base("Standard Dealer")
        {
        }

        /// <summary>
        /// The dealer must hit on any total of 16 or less and must stand on any total of 17 or more.
        /// </summary>
        /// <param name="ownHand">The dealer's own hand.</param>
        /// <param name="gameState">The current game state (not used by this simple AI).</param>
        /// <returns>Hit if the hand value is less than 17; otherwise, Stand.</returns>
        public override BlackjackAction GetAction(IValuable<int> ownHand, IGameState gameState)
        {
            if (ownHand.Value < 17)
            {
                return BlackjackAction.Hit;
            }

            return BlackjackAction.Stand;
        }
    }
}