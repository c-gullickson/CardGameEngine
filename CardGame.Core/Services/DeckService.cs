using System;
using System.Collections.Generic;
using System.Linq;
using CardGame.Core.Interfaces;

namespace CardGame.Core.Services
{
    public class DeckService<TCard> : IDeck<TCard>
    {
        private Stack<TCard> _cardsInDeck;
        private static readonly Random _rng = new Random();
        
        public DeckService()
        {
            _cardsInDeck = new Stack<TCard>();
        }
        
        public int CardsRemaining => _cardsInDeck.Count;
        
        /// <summary>
        /// Using an enumerable of cards, convert into a shuffled stack of cards.
        /// </summary>
        /// <param name="cardsToLoad"></param>
        public void LoadDeck(IEnumerable<TCard> cardsToLoad)
        {
            _cardsInDeck.Clear();
            
            // A list is needed to perform an efficient shuffle.
            var cardList = cardsToLoad.ToList();
            
            ShuffleList(cardList);

            foreach (var card in cardList)
            {
                _cardsInDeck.Push(card);
            }
        }
        
        /// <summary>
        /// Shuffles the cards currently remaining in the deck.
        /// This is useful for games where you might shuffle the discard pile back in.
        /// </summary>
        public void ShuffleDeck()
        {
            // To shuffle a stack, we must convert it to a list, shuffle, and rebuild.
            var cardList = _cardsInDeck.ToList();
            _cardsInDeck.Clear();

            ShuffleList(cardList);

            foreach (var card in cardList)
            {
                _cardsInDeck.Push(card);
            }
        }

        public TCard DrawCard()
        {
            // The TryPop method is a safe way to get a card without throwing an exception on an empty deck.
            return _cardsInDeck.TryPop(out TCard card) ? card : default;
        }
       
        /// <summary>
        /// Shuffles a list of cards in-place using the Fisher-Yates algorithm.
        /// This is a highly efficient and standard way to ensure a random shuffle.
        /// </summary>
        /// <param name="cards">The list of cards to shuffle.</param>
        private void ShuffleList(IList<TCard> cards)
        {
            int n = cards.Count;
            while (n > 1)
            {
                n--;
                int k = _rng.Next(n + 1);
                // A modern, clean way to swap elements in C#
                (cards[k], cards[n]) = (cards[n], cards[k]);
            }
        }
    }
}