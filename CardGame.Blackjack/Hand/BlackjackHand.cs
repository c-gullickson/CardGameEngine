using CardGame.Blackjack.Card;
using CardGame.Blackjack.Utility.Enum;
using CardGame.Core.Models;

namespace CardGame.Blackjack.Hand;

public class BlackjackHand: BaseHand<BlackjackCard, int>
{
    /// <summary>
    /// Calculates the best possible value of the hand in Blackjack.
    /// Aces are counted as 11 unless doing so would cause a bust, in which case they are counted as 1.
    /// </summary>
    public override int Value
    {
        get
        {
            // The _cards collection is inherited from BaseHand.
            // We can use LINQ to easily calculate the sum.
            int total = _cards.Sum(card => (int)card.Value.FaceValue);
            
            // Count how many Aces are in the hand.
            int aceCount = _cards.Count(card => card.Value.FaceValue == FaceValue.Ace);

            // If the total is over 21 and we have Aces,
            // convert each Ace's value from 11 to 1 until the total is 21 or less.
            while (total > 21 && aceCount > 0)
            {
                total -= 10; // This is equivalent to changing an Ace's value from 11 to 1.
                aceCount--;
            }

            return total;
        }
    }
}