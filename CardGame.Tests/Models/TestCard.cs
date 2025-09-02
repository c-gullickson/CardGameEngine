using CardGame.Core.Abstracts;

namespace CardGame.Tests.Models;

// Concrete class for testing the abstract BaseCard
public class TestCard : BaseCard<string>
{
    public TestCard(string suit, string value) : base(suit, value)
    {
    }
}