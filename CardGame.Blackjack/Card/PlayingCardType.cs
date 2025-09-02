using CardGame.Blackjack.Utility.Enum;

namespace CardGame.Blackjack.Card;

public struct PlayingCardType
{
    public Suit Suit { get; }
    public FaceValue FaceValue { get; }
    
    public PlayingCardType(Suit suit, FaceValue value)
    {
        Suit = suit;
        FaceValue = value;
    }
}