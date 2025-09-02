
using System.Linq;
using CardGame.Core.Models;
using CardGame.Tests.Models;
using Xunit;

namespace CardGame.Tests.Abstracts
{
    // Concrete class for testing the abstract BaseHand
    public class TestHand : BaseHand<TestCard, int>
    {
        // For testing purposes, we can just return the number of cards as the value.
        public override int Value => _cards.Count;
    }

    public class BaseHandTests
    {
        [Fact]
        public void AddCard_ShouldAddCardToHand()
        {
            // Arrange
            var hand = new TestHand();
            var card = new TestCard("Hearts", "Ace");

            // Act
            hand.AddCard(card);

            // Assert
            Assert.Single(hand.Cards);
            Assert.Equal(card, hand.Cards.First());
        }

        [Fact]
        public void AddCard_ShouldNotAddNullCard()
        {
            // Arrange
            var hand = new TestHand();

            // Act
            hand.AddCard(null);

            // Assert
            Assert.Empty(hand.Cards);
        }

        [Fact]
        public void Clear_ShouldRemoveAllCardsFromHand()
        {
            // Arrange
            var hand = new TestHand();
            hand.AddCard(new TestCard("Hearts", "Ace"));
            hand.AddCard(new TestCard("Spades", "King"));

            // Act
            hand.Clear();

            // Assert
            Assert.Empty(hand.Cards);
        }

        [Fact]
        public void RemoveCard_ShouldRemoveExistingCard()
        {
            // Arrange
            var hand = new TestHand();
            var cardToRemove = new TestCard("Hearts", "Ace");
            var otherCard = new TestCard("Spades", "King");
            hand.AddCard(cardToRemove);
            hand.AddCard(otherCard);

            // Act
            var result = hand.RemoveCard(cardToRemove);

            // Assert
            Assert.True(result);
            Assert.Single(hand.Cards);
            Assert.Equal(otherCard, hand.Cards.First());
        }

        [Fact]
        public void RemoveCard_ShouldReturnFalseForNonExistingCard()
        {
            // Arrange
            var hand = new TestHand();
            var cardInHand = new TestCard("Hearts", "Ace");
            var cardNotInHand = new TestCard("Spades", "King");
            hand.AddCard(cardInHand);

            // Act
            var result = hand.RemoveCard(cardNotInHand);

            // Assert
            Assert.False(result);
            Assert.Single(hand.Cards);
        }
        
        [Fact]
        public void RemoveCard_ShouldReturnFalseForNullCard()
        {
            // Arrange
            var hand = new TestHand();
            hand.AddCard(new TestCard("Hearts", "Ace"));

            // Act
            var result = hand.RemoveCard(null);

            // Assert
            Assert.False(result);
            Assert.Single(hand.Cards);
        }

        [Fact]
        public void Value_ShouldReturnCorrectValueFromImplementation()
        {
            // Arrange
            var hand = new TestHand();
            hand.AddCard(new TestCard("Hearts", "Ace"));
            hand.AddCard(new TestCard("Spades", "King"));

            // Act
            var value = hand.Value;

            // Assert
            Assert.Equal(2, value);
        }
    }
}
