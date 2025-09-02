using CardGame.Core.Interfaces;

namespace CardGame.Core.Abstracts
{
    /// <summary>
    /// An abstract base class for AI implementations. It provides a common
    /// foundation, such as a name, for all AI players.
    /// </summary>
    /// <typeparam name="TAction">The Enum type defining possible game actions.</typeparam>
    public abstract class BaseAi<TAction, THandValue> : IAi<TAction, THandValue> where TAction : System.Enum
    {
        /// <summary>
        /// The name of the AI player (e.g., "Dealer", "Cautious Player").
        /// </summary>
        public string Name { get; }

        protected BaseAi(string name)
        {
            Name = name;
        }

        /// <summary>
        /// The core decision-making logic that must be implemented by a concrete AI subclass.
        /// </summary>
        public abstract TAction GetAction(IValuable<THandValue> ownHand, IGameState gameState);    }
}