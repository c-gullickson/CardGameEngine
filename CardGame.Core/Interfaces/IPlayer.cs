using System.Collections.Generic; // Required for IEnumerable

namespace CardGame.Core.Interfaces
{
    /// <summary>
    /// Represents a generic player in a card game.
    /// </summary>
    public interface IPlayer<TCard, THandValue, TAction> where TAction : System.Enum
    {
        string Name { get; }

        /// <summary>
        /// The collection of hands the player is currently playing.
        /// Usually one, but can be more after a split.
        /// </summary>
        // CHANGED: The player now has a collection of hands.
        IEnumerable<IHand<TCard, THandValue>> Hands { get; }

        /// <summary>
        /// The AI logic that governs the player's decisions.
        /// </summary>
        IAi<TAction, THandValue> AiLogic { get; }

        /// <summary>
        /// Add another hand to watch and play
        /// </summary>
        /// <param name="hand"></param>
        void AddHand(IHand<TCard, THandValue> hand);
        
        /// <summary>
        /// Clear all of the cards from all of the hands currently supported by the player
        /// </summary>
        void ClearHands();
    }
}