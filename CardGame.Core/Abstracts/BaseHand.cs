using System.Collections.Generic;
using CardGame.Core.Abstracts;
using CardGame.Core.Interfaces;

namespace CardGame.Core.Models
{
    /// <summary>
    /// An abstract base class for a hand of cards. Provides common functionality
    /// for storing, adding, and clearing cards, while leaving game-specific
    /// value calculation to subclasses.
    /// </summary>
    public abstract class BaseHand<TCard, THandValue> : IHand<TCard, THandValue>
    {
        protected readonly List<TCard> _cards = new List<TCard>();

        public IEnumerable<TCard> Cards => _cards.AsReadOnly();

        /// <summary>
        /// The game-specific value of the hand. This must be implemented
        /// by a concrete subclass (e.g., BlackjackHand, BaccaratHand).
        /// </summary>
        public abstract THandValue Value { get; }

        public virtual void AddCard(TCard card)
        {
            if (card != null)
            {
                _cards.Add(card);
            }
        }

        /// <summary>
        /// Removes all cards from the hand's underlying collection.
        /// </summary>
        public virtual void Clear()
        {
            _cards.Clear();
        }
        
        /// <summary>
        /// Removes a specific card from the hand's underlying collection.
        /// </summary>
        /// <param name="card">The card instance to remove.</param>
        /// <returns>True if the card was found and removed; otherwise, false.</returns>
        public virtual bool RemoveCard(TCard card)
        {
            if (card == null)
            {
                return false;
            }
            
            // List<T>.Remove() returns true if the item is successfully removed.
            return _cards.Remove(card);
        }
    }
}