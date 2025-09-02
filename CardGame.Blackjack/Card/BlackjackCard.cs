using CardGame.Core.Abstracts;

namespace CardGame.Blackjack.Card;

public class BlackjackCard : BaseCard<PlayingCardType>
{
    /// <summary>
    /// Initializes a new instance of the BlackjackCard class.
    /// </summary>
    /// <param name="value">The card's type, containing its suit and face value.</param>
    public BlackjackCard(PlayingCardType value)
        // The constructor now generates the display name and passes it to the base class.
        : base($"{value.FaceValue} of {value.Suit}", value)
    {
    }
}