using CardGame.Core.Interfaces;

namespace CardGame.Core.Abstracts
{
    /// <summary>
    /// An abstract base implementation of ICard, providing a common foundation.
    /// </summary>
    public abstract class BaseCard<TValue> : ICard<TValue>
    {
        public TValue Value { get; }
        public string DisplayName { get; }

        protected BaseCard(string displayName, TValue value)
        {
            DisplayName = displayName;
            Value = value;
        }

        public override string ToString()
        {
            return DisplayName;
        }
    }
}