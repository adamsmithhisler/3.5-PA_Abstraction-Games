
/*******************************************************************
 * Name: Adam Smithhisler
 * Date: November 29, 2026
 * Assignment: SDC320 Week 3 PA - Abstraction
 *
 * CardGame inherits from Game and adds NumCards.
 * It provides concrete implementations of the methods
 * used to start the game, begin a turn, and end a turn.
 *******************************************************************/

public class CardGame : Game
{
    public int NumCards { get; set; }

    public CardGame(
        string name,
        int numPlayers,
        int numCards)
        : base(name, numPlayers)
    {
        NumCards = numCards;
    }

    public override string StartGame()
    {
        return string.Format(
            "To start the game, deal {0} cards to each player.",
            NumCards);
    }

    public override string StartTurn()
    {
        return "To start a turn, the player to the dealer's "
             + "left draws or plays a card.";
    }

    public override string EndTurn()
    {
        return "The turn ends when the player discards a card.";
    }
}
