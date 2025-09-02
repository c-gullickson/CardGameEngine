
using System.Collections.Generic;
using System.Linq;
using CardGame.Core.Services;
using Xunit;

namespace CardGame.Tests.Services
{
    public class DeckServiceTests
    {
        private class TestCard
        {
            public int Value { get; set; }
        }

        [Fact]
        public void LoadDeck_ShouldClearExistingDeckAndLoadNewCards()
        {
            // Arrange
            var deckService = new DeckService<TestCard>();
            var initialCards = new List<TestCard> { new TestCard { Value = 1 }, new TestCard { Value = 2 } };
            deckService.LoadDeck(initialCards);
            var newCards = new List<TestCard> { new TestCard { Value = 3 }, new TestCard { Value = 4 } };

            // Act
            deckService.LoadDeck(newCards);

            // Assert
            Assert.Equal(2, deckService.CardsRemaining);
        }

        [Fact]
        public void ShuffleDeck_ShouldReorderCardsInDeck()
        {
            // Arrange
            var deckService = new DeckService<TestCard>();
            var cards = new List<TestCard>
            {
                new TestCard { Value = 1 },
                new TestCard { Value = 2 },
                new TestCard { Value = 3 },
                new TestCard { Value = 4 },
                new TestCard { Value = 5 }
            };
            deckService.LoadDeck(cards);
            var initialOrder = new List<TestCard>();
            while (deckService.CardsRemaining > 0)
            {
                initialOrder.Add(deckService.DrawCard());
            }
            deckService.LoadDeck(cards);

            // Act
            deckService.ShuffleDeck();
            var shuffledOrder = new List<TestCard>();
            while (deckService.CardsRemaining > 0)
            {
                shuffledOrder.Add(deckService.DrawCard());
            }

            // Assert
            Assert.NotEqual(initialOrder.Select(c => c.Value), shuffledOrder.Select(c => c.Value));
        }

        [Fact]
        public void DrawCard_ShouldReturnTopCardAndDecreaseCount()
        {
            // Arrange
            var deckService = new DeckService<TestCard>();
            var cards = new List<TestCard> { new TestCard { Value = 1 }, new TestCard { Value = 2 } };
            deckService.LoadDeck(cards);
            var initialCount = deckService.CardsRemaining;

            // Act
            var drawnCard = deckService.DrawCard();

            // Assert
            Assert.NotNull(drawnCard);
            Assert.Equal(initialCount - 1, deckService.CardsRemaining);
        }

        [Fact]
        public void DrawCard_FromEmptyDeck_ShouldReturnDefault()
        {
            // Arrange
            var deckService = new DeckService<TestCard>();

            // Act
            var drawnCard = deckService.DrawCard();

            // Assert
            Assert.Null(drawnCard);
        }
    }
}
