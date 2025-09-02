using CardGame.Blackjack.Card;
using CardGame.Blackjack.Hand;
using CardGame.Blackjack.Utility;
using CardGame.Blackjack.Utility.Enum;
using CardGame.Core.Abstracts;
using CardGame.Core.Interfaces;
using CardGame.Core.Services;

namespace Blackjack.Console.Controller;

public class GameController
{
    public IPlayer<BlackjackCard, int, BlackjackAction> Player { get; }
    public IPlayer<BlackjackCard, int, BlackjackAction> AiPlayer { get; }
    private readonly IDeck<BlackjackCard> _deck;

    public GameController(IAi<BlackjackAction, int> ai)
    {
        Player = new Player<BlackjackCard, int, BlackjackAction>("Player", new BlackjackHand());
        AiPlayer = new Player<BlackjackCard, int, BlackjackAction>(ai.Name, new BlackjackHand(), ai);
        _deck = new DeckService<BlackjackCard>();
    }

    /// <summary>
    /// Sets up a new round by creating a deck and dealing the initial two cards.
    /// </summary>
    public void StartNewRound()
    {
        Player.ClearHands();
        Player.AddHand(new BlackjackHand());
        AiPlayer.ClearHands();
        AiPlayer.AddHand(new BlackjackHand());

        
        _deck.LoadDeck(CreateStandardDeck());
        
        // Deal initial cards to the first hand of each player.
        Player.Hands.First().AddCard(_deck.DrawCard());
        AiPlayer.Hands.First().AddCard(_deck.DrawCard());
        Player.Hands.First().AddCard(_deck.DrawCard());
        AiPlayer.Hands.First().AddCard(_deck.DrawCard());
    }

    /// <summary>
    /// Logic to check if the player can double down.
    /// </summary>
    /// <param name="hand"></param>
    /// <returns></returns>
    public bool CanPlayerDoubleDown(IHand<BlackjackCard, int> hand)
    {
        // Rule: Can only double down on the first turn (when hand has 2 cards).
        return hand.Cards.Count() == 2;
    }
    
    /// <summary>
    /// Logic to check if the player can split.
    /// </summary>
    /// <param name="hand"></param>
    /// <returns></returns>
    public bool CanPlayerSplit(IHand<BlackjackCard, int> hand)
    {
        // Rule: Must have exactly two cards, and their face values must be the same.
        if (hand.Cards.Count() != 2) return false;
        
        var firstCard = hand.Cards.ElementAt(0);
        var secondCard = hand.Cards.ElementAt(1);
        
        return firstCard.Value.FaceValue == secondCard.Value.FaceValue;
    }

    
    /// <summary>
    /// The player chooses to hit. A card is drawn and added to their hand.
    /// </summary>
    /// <returns>True if the player has not busted, otherwise false.</returns>
    // The PlayerHit method now needs to know which hand to hit.
    public bool PlayerHit(IHand<BlackjackCard, int> hand)
    {
        hand.AddCard(_deck.DrawCard());
        return hand.Value <= 21;
    }
    
    /// <summary>
    /// The player chooses to double down on a hand.
    /// </summary>
    /// <param name="hand"></param>
    public void PlayerDoubleDown(IHand<BlackjackCard, int> hand)
    {
        // Player gets exactly one more card.
        hand.AddCard(_deck.DrawCard());
    }
    
    /// <summary>
    /// Player chooses to split their hand into multiple hands
    /// </summary>
    /// <param name="handToSplit"></param>
    public void PlayerSplit(IHand<BlackjackCard, int> handToSplit)
    {
        // 1. Create a new hand for the player.
        var newHand = new BlackjackHand();
        
        // 2. Take the second card from the original hand.
        var cardToMove = handToSplit.Cards.ElementAt(1);
        handToSplit.RemoveCard(cardToMove);
        
        // 3. Add that card to the new hand.
        newHand.AddCard(cardToMove);
        
        // 4. Add the new hand to the player's list of hands.
        Player.AddHand(newHand);
        
        // 5. Deal one new card to each of the split hands to complete them.
        handToSplit.AddCard(_deck.DrawCard());
        newHand.AddCard(_deck.DrawCard());
    }

    /// <summary>
    /// Executes the AI's turn, having it draw cards until it decides to stand.
    /// </summary>
    public void PlayAiTurn()
    {
        var aiHand = AiPlayer.Hands.First();
    
        // The dealer's "up-card" is the one that's visible to the player.
        // In our game, this is the second card dealt to the AI.
        var dealerUpCard = aiHand.Cards.ElementAtOrDefault(1);
    
        // Create the game state object for the AI to use.
        var gameState = new BlackjackGameState(dealerUpCard);

        while (aiHand.Value < 21)
        {
            // Pass the game state to the AI.
            var action = AiPlayer.AiLogic.GetAction(aiHand, gameState);
            if (action == BlackjackAction.Stand) break;
            aiHand.AddCard(_deck.DrawCard());
        }
    }

    /// <summary>
    /// Factory method to create a standard 52-card deck.
    /// </summary>
    private static IEnumerable<BlackjackCard> CreateStandardDeck()
    {
        var cards = new List<BlackjackCard>();
        foreach (CardGame.Blackjack.Utility.Enum.Suit s in Enum.GetValues(typeof(CardGame.Blackjack.Utility.Enum.Suit)))
        {
            foreach (CardGame.Blackjack.Utility.Enum.FaceValue fv in Enum.GetValues(typeof(CardGame.Blackjack.Utility.Enum.FaceValue)))
            {
                cards.Add(new BlackjackCard(new PlayingCardType(s, fv)));
            }
        }
        return cards;
    }
}