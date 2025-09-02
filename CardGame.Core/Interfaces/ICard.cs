namespace CardGame.Core.Interfaces
{
    /// <summary>
    /// Represents a generic game card with a user-defined value type.
    /// </summary>
    /// <typeparam name="TValue">The type of the card's primary value (e.g., int, string, a custom class).</typeparam>
    public interface ICard<out TValue>
    {
        /// <summary>
        /// The primary value or attribute of the card.
        /// </summary>
        TValue Value { get; }

        /// <summary>
        /// A user-friendly name for displaying the card (e.g., "Ace of Spades").
        /// </summary>
        string DisplayName { get; }
    }
}