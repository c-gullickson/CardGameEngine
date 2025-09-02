
using CardGame.Core.Abstracts;
using CardGame.Core.Interfaces;
using CardGame.Tests.Models;
using Moq;


namespace CardGame.Tests.Abstracts
{
    // Define dummy types for generic constraints
    public class TestHandValue { }

    public class PlayerTests
    {
        [Fact]
        public void Constructor_InitializesPropertiesCorrectly()
        {
            // Arrange
            var initialHandMock = new Mock<IHand<TestCard, TestHandValue>>();
            var aiLogicMock = new Mock<IAi<TestAction, TestHandValue>>();
            var playerName = "Test Player";

            // Act
            var player = new Player<TestCard, TestHandValue, TestAction>(playerName, initialHandMock.Object, aiLogicMock.Object);

            // Assert
            Assert.Equal(playerName, player.Name);
            Assert.Single(player.Hands);
            Assert.Same(initialHandMock.Object, player.Hands.First());
            Assert.Same(aiLogicMock.Object, player.AiLogic);
        }

        [Fact]
        public void Constructor_WithNullAiLogic_InitializesPropertiesCorrectly()
        {
            // Arrange
            var initialHandMock = new Mock<IHand<TestCard, TestHandValue>>();
            var playerName = "Test Player";

            // Act
            var player = new Player<TestCard, TestHandValue, TestAction>(playerName, initialHandMock.Object);

            // Assert
            Assert.Equal(playerName, player.Name);
            Assert.Single(player.Hands);
            Assert.Same(initialHandMock.Object, player.Hands.First());
            Assert.Null(player.AiLogic);
        }

        [Fact]
        public void AddHand_AddsHandToPlayer()
        {
            // Arrange
            var initialHandMock = new Mock<IHand<TestCard, TestHandValue>>();
            var newHandMock = new Mock<IHand<TestCard, TestHandValue>>();
            var player = new Player<TestCard, TestHandValue, TestAction>("Test Player", initialHandMock.Object);

            // Act
            player.AddHand(newHandMock.Object);

            // Assert
            Assert.Equal(2, player.Hands.Count());
            Assert.Contains(newHandMock.Object, player.Hands);
        }

        [Fact]
        public void ClearHands_RemovesAllHandsFromPlayer()
        {
            // Arrange
            var initialHandMock = new Mock<IHand<TestCard, TestHandValue>>();
            var secondHandMock = new Mock<IHand<TestCard, TestHandValue>>();
            var player = new Player<TestCard, TestHandValue, TestAction>("Test Player", initialHandMock.Object);
            player.AddHand(secondHandMock.Object);

            // Act
            player.ClearHands();

            // Assert
            Assert.Empty(player.Hands);
        }
    }
}
