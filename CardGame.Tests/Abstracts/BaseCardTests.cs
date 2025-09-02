
using CardGame.Core.Abstracts;
using CardGame.Tests.Models;
using Xunit;

namespace CardGame.Tests.Abstracts
{


    public class BaseCardTests
    {
        [Fact]
        public void Constructor_ShouldSetSuitAndValue()
        {
            // Arrange
            var suit = "Hearts";
            var value = "Ace";

            // Act
            var card = new TestCard(suit, value);

            // Assert
            Assert.Equal(suit, card.DisplayName);
            Assert.Equal(value, card.Value);
        }

        [Fact]
        public void ToString_ShouldReturnCorrectFormat()
        {
            // Arrange
            var suit = "Spades";
            var value = "King";
            var card = new TestCard(suit, value);
            var expectedString = "Spades";

            // Act
            var result = card.ToString();

            // Assert
            Assert.Equal(expectedString, result);
        }
    }
}
