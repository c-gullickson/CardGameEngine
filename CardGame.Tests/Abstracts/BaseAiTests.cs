
using CardGame.Core.Abstracts;
using CardGame.Core.Interfaces;
using CardGame.Tests.Models;
using Xunit;

namespace CardGame.Tests.Abstracts
{
    // Concrete class for testing the abstract BaseAi
    public class TestAi : BaseAi<TestAction, int>
    {
        private readonly TestAction _actionToReturn;

        public TestAi(string name, TestAction actionToReturn) : base(name)
        {
            _actionToReturn = actionToReturn;
        }

        public override TestAction GetAction(IValuable<int> ownHand, IGameState gameState)
        {
            return _actionToReturn;
        }
    }

    public class BaseAiTests
    {
        [Fact]
        public void Constructor_ShouldSetName()
        {
            // Arrange
            var name = "Test AI";

            // Act
            var ai = new TestAi(name, TestAction.TestAction1);

            // Assert
            Assert.Equal(name, ai.Name);
        }

        [Fact]
        public void GetAction_ShouldReturnActionFromImplementation()
        {
            // Arrange
            var expectedAction = TestAction.TestAction2;
            var ai = new TestAi("Test AI", expectedAction);

            // Act
            var result = ai.GetAction(null, null); // We can pass nulls since our test implementation doesn't use them

            // Assert
            Assert.Equal(expectedAction, result);
        }
    }
}
