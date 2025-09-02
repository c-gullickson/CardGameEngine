using Blackjack.Console.Controller;
using CardGame.Blackjack.AI;
using CardGame.Blackjack.Utility.Enum;
using CardGame.Core.Interfaces;

// --- Main Application Entry Point ---
Console.Title = "Blackjack!";
Console.WriteLine("♠️ ♥️ Welcome to Blackjack! ♦️ ♣️");
Console.WriteLine("==============================");

// 1. AI Selection
IAi<BlackjackAction, int> selectedAi = SelectAi();
var game = new GameController(selectedAi);

// 2. Main Game Loop
bool playAgain = true;
while (playAgain)
{
    game.StartNewRound();
    
    // Player's Turn
    PlayerTurn(game);

    // AI's Turn (if player didn't bust)
    if (game.Player.Hands.Any(hand => hand.Value <= 21))
    {
        game.PlayAiTurn();
    }
    
    // Announce Winner
    AnnounceWinner(game);

    // Ask to play again
    Console.Write("\nPlay another round? (y/n): ");
    playAgain = Console.ReadLine()?.ToLower() == "y";
    Console.Clear();
}

Console.WriteLine("Thanks for playing!");

// --- UI Helper Methods ---

/// <summary>
/// Prompts the user to select an AI opponent.
/// </summary>
static IAi<BlackjackAction, int> SelectAi()
{
    Console.WriteLine("\nChoose your opponent:");
    Console.WriteLine("1. Standard Dealer (Stands on 17)");
    Console.WriteLine("2. Cautious Player (Stands on 16)");
    Console.WriteLine("3. Aggressive Player (Hits on 17)");
    Console.WriteLine("4. Strategic Player (Plays by the dealer's up-card)");
    while (true)
    {
        Console.Write("Enter choice (1-4): ");
        string choice = Console.ReadLine();
        switch (choice)
        {
            case "1": return new DealerAi();
            case "2": return new CautiousPlayerAi();
            case "3": return new AggressivePlayerAi();
            case "4": return new StrategicPlayerAi();
            default:
                Console.WriteLine("Invalid choice. Please try again.");
                break;
        }
    }
}

/// <summary>
/// Manages the player's turn, handling input for hitting or standing.
/// NOW, it iterates through each of the player's hands.
/// </summary>
static void PlayerTurn(GameController game)
{
    // CHANGED: We now loop through a copy of the hands list,
    // as splitting can modify the collection during iteration.
    var handsToPlay = game.Player.Hands.ToList();
    for (int i = 0; i < handsToPlay.Count; i++)
    {
        var currentHand = handsToPlay[i];
        bool isStanding = false;

        while (!isStanding)
        {
            Console.Clear();
            DisplayHands(game, showAiHoleCard: false);
            Console.WriteLine($"\n--- Playing Hand #{i + 1} ---");

            if (currentHand.Value > 21)
            {
                Console.WriteLine("Bust! This hand went over 21.");
                Console.ReadKey(); // Pause to let the user see the result
                break; // Move to the next hand
            }

            // Build the prompt with available actions
            var prompt = new System.Text.StringBuilder("(H)it, (S)tand");
            bool canDouble = game.CanPlayerDoubleDown(currentHand);
            bool canSplit = game.CanPlayerSplit(currentHand);
            if (canDouble) prompt.Append(", (D)ouble Down");
            if (canSplit) prompt.Append(", (P) for Split");
            prompt.Append("? ");
            
            Console.Write(prompt.ToString());
            string choice = Console.ReadLine()?.ToLower();

            switch (choice)
            {
                case "s":
                    isStanding = true;
                    break;
                case "h":
                    game.PlayerHit(currentHand);
                    break;
                case "d" when canDouble:
                    game.PlayerDoubleDown(currentHand);
                    isStanding = true; // Doubling down forces a stand
                    break;
                case "p" when canSplit:
                    game.PlayerSplit(currentHand);
                    // The collection of hands has changed, so we must re-evaluate.
                    // The easiest way is to restart the turn loop with the new list of hands.
                    handsToPlay = game.Player.Hands.ToList();
                    // Reset the index to replay the newly split hand.
                    i--; 
                    isStanding = true; // Exit inner loop to restart outer loop
                    break;
            }
        }
    }
}

/// <summary>
/// Displays the current state of all players' hands.
/// </summary>
static void DisplayHands(GameController game, bool showAiHoleCard)
{
    Console.WriteLine($"--- {game.Player.Name}'s Hands ---");
    int handNum = 1;
    foreach (var hand in game.Player.Hands)
    {
        Console.WriteLine($"  Hand #{handNum++} ({hand.Value})");
        foreach (var card in hand.Cards)
        {
            Console.WriteLine($"    {card.DisplayName}");
        }
    }

    // --- Corrected AI Display Logic ---
    var aiHand = game.AiPlayer.Hands.First();
    Console.WriteLine($"\n--- {game.AiPlayer.Name}'s Hand ({(showAiHoleCard ? aiHand.Value : "??")}) ---");

    var aiCards = aiHand.Cards.ToList();
    for (int i = 0; i < aiCards.Count; i++)
    {
        if (i == 0 && !showAiHoleCard)
        {
            Console.WriteLine("    [Hidden Card]");
        }
        else
        {
            Console.WriteLine($"    {aiCards[i].DisplayName}");
        }
    }
    Console.WriteLine("--------------------------");
}

/// <summary>
/// Compares final scores and declares a winner for each of the player's hands.
/// </summary>
static void AnnounceWinner(GameController game)
{
    Console.Clear();
    Console.WriteLine("--- Final Results ---");
    DisplayHands(game, showAiHoleCard: true);

    var aiHand = game.AiPlayer.Hands.First();
    int aiScore = aiHand.Value;

    Console.WriteLine();
    // CHANGED: Evaluate each player hand against the AI's hand.
    int handNum = 1;
    foreach (var playerHand in game.Player.Hands)
    {
        Console.Write($"Hand #{handNum++}: ");
        int playerScore = playerHand.Value;
        
        if (playerScore > 21) Console.WriteLine($"Bust! {game.AiPlayer.Name} wins.");
        else if (aiScore > 21) Console.WriteLine($"{game.AiPlayer.Name} busted! You win!");
        else if (playerScore > aiScore) Console.WriteLine("You win!");
        else if (aiScore > playerScore) Console.WriteLine($"{game.AiPlayer.Name} wins.");
        else Console.WriteLine("It's a push (a tie)!");
    }
}