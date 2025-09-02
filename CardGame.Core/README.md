# Blackjack.Service

A modular, reusable, and framework-agnostic .NET service for handling the core logic of a Blackjack game. This library is designed to be injected into any front-end application, such as a console app, a Unity game, or a web application, with minimal effort.

## Core Concepts

The service is built around a set of interfaces that define the primary components of a card game. This "dependency inversion" principle allows the game logic to be completely decoupled from the presentation layer.

-   `ICard`: Represents a single, generic game card. It only needs a value and a display name, making it adaptable for any card game.
-   `IDeck`: Manages a collection of `ICard` objects. Its sole responsibilities are to hold, shuffle, and deal cards. It does **not** create cards, allowing them to be loaded from any source (hard-coded, JSON file, database, Unity ScriptableObject, etc.).
-   `IHand`: Represents a player's or dealer's hand. It holds cards and contains the game-specific logic for calculating the hand's value (e.g., handling Aces in Blackjack).
-   `IAi`: Defines a contract for an AI player's decision-making process, allowing for different strategies to be easily swapped (e.g., a simple dealer AI vs. a more complex player AI).


## Project Structure

The project is organized to clearly separate contracts (interfaces) from their concrete implementations.

-   `Interfaces/`: Contains all the public contracts (`ICard`, `IDeck`, `IHand`, `IAi`). Your application should primarily depend on these.
-   `Models/`: Contains concrete data models, such as `PlayingCard` and the `Suit`/`Rank` enums.
-   `Services/` (or `Implementations/`): Contains the concrete logic classes that implement the interfaces, such as `DeckService`, `Hand`, and `DealerAi`.

---

## Getting Started: Integration Guide

To use this service in your project (e.g., a Unity game or another .NET application), follow these steps.

### 1. Add the DLL Reference

Compile the `Blackjack.Service` project. This will produce a `Blackjack.Service.dll` file (usually in the `bin/Debug` or `bin/Release` folder).

-   **For Unity:** Drag and drop `Blackjack.Service.dll` into your `Assets` folder (a `Plugins` or `Libs` subfolder is recommended).
-   **For other .NET Projects:** Add a reference to the `Blackjack.Service.dll` file.

### 2. Basic Usage Example

The following example shows how to set up a standard 52-card deck and start a game. This code could live in a `GameManager` script in Unity or the `Main` method of a console app.





## Extensibility

The power of this service lies in its flexibility.

### Creating Custom Cards

You can create any type of card, as long as it implements `ICard`. For example, a simple monster card for a different game:



You would then create a list of these `MonsterCard` objects and pass them to `_deck.Load()`. The `DeckService` will manage them without any changes.

### Creating Custom AI

Create a new class that implements `IAi` to define a different behavior. For example, a "cautious" player AI that stands on a lower value.

