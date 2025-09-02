namespace CardGame.Core.Interfaces
{
    /// <summary>
    /// Represents a generic AI player that can decide on an action to take.
    /// </summary>
    /// <typeparam name="TAction">The Enum type that defines the possible actions for a specific game.</typeparam>
    public interface IAi<out TAction, in THandValue> where TAction : System.Enum
    {
        /// <summary>
        /// The name of the AI player.
        /// </summary>
        string Name { get; }
        
        /// <summary>
        /// Determines the next action for the AI to take based on its hand and the current game state.
        /// </summary>
        /// <param name="ownHand">The AI's own hand.</param>
        /// <param name="gameState">An object representing the public state of the game (e.g., dealer's up-card, other players' cards).</param>
        /// <returns>A game-specific action from the TAction enum.</returns>
        TAction GetAction(IValuable<THandValue> ownHand, IGameState gameState);
    }
}