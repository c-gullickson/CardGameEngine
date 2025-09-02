using System.Collections.Generic;
using CardGame.Core.Interfaces;

namespace CardGame.Core.Abstracts
{
    public class Player<TCard, THandValue, TAction> : IPlayer<TCard, THandValue, TAction>
        where TAction : System.Enum
    {
        private readonly List<IHand<TCard, THandValue>> _hands = new List<IHand<TCard, THandValue>>(); 
        
        public string Name { get; }
        
        public IEnumerable<IHand<TCard, THandValue>> Hands => _hands.AsReadOnly();
        public IAi<TAction, THandValue> AiLogic { get; }
        
        
        /// <summary>
        /// Add a new hand to the player.
        /// </summary>
        /// <param name="hand"></param>
        public void AddHand(IHand<TCard, THandValue> hand)
        {
            _hands.Add(hand);
        }

        /// <summary>
        /// Remove all hands from the player.
        /// </summary>
        public void ClearHands()
        {
            _hands.Clear();
        }


        /// <summary>
        /// Initializes a new instance of the Player class.
        /// </summary>
        /// <param name="name">The name of the player.</param>
        /// <param name="initialHand">The first hand given to the player</param>
        /// <param name="aiLogic">The AI logic for the player. Can be null for human players.</param>
        public Player(string name, IHand<TCard, THandValue> initialHand, IAi<TAction, THandValue> aiLogic = null)
        {
            Name = name;
            _hands.Add(initialHand); // A player always starts with one hand.
            AiLogic = aiLogic;
        }
    }
}