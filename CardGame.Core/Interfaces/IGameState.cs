namespace CardGame.Core.Interfaces
{
    /// <summary>
    /// A marker interface representing the state of the game.
    /// Concrete game libraries will implement this to provide context to the AI.
    /// </summary>
    public interface IGameState
    {
        // This is a marker interface, so it has no members.
        // It exists purely for strong typing in the IAi interface.
    }
}