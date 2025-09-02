using System.Collections.Generic;

namespace CardGame.Core.Interfaces
{
    public interface IDeck<TCard>
    {
        void LoadDeck(IEnumerable<TCard> cardsToLoad);
        void ShuffleDeck();

        TCard DrawCard();
        
        int CardsRemaining { get; }
    }
}