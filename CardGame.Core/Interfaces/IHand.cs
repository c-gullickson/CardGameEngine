using System.Collections.Generic;

namespace CardGame.Core.Interfaces
{
    public interface IHand<TCard, THandValue> : IValuable<THandValue>
    {
        /// <summary>
        /// A read-only collection of the cards in the hand.
        /// </summary>
        IEnumerable<TCard> Cards { get; }
        
        /// <summary>
        /// The calculated value of the hand according to game rules.
        /// </summary>
        THandValue Value { get; }

        /// <summary>
        /// Adds a single card to the hand.
        /// </summary>
        /// <param name="card">The card to be added.</param>
        void AddCard(TCard card);

        /// <summary>
        /// Removes a single card from the hand.
        /// </summary>
        /// <param name="card"></param>
        bool RemoveCard(TCard card);
        
        /// <summary>
        /// Removes all cards from the hand.
        /// </summary>
        void Clear();
    }

    public interface IValuable<out TValue>
    {
        TValue Value { get; }
    }
}