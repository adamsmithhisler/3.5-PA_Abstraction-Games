
/*******************************************************************
 * Name: Adam Smithhisler
 * Date: November 29, 2026
 * Assignment: SDC320 Week 3 PA - Abstraction
 *
 * Spinner is a concrete BoardGame class.
 * It implements the rules for starting and taking turns
 * in a game that uses a spinner for movement.
 *******************************************************************/

public class Spinner : BoardGame
{
    public Spinner(
        string name,
        int numPlayers,
        int maxMove)
        : base(name, numPlayers, maxMove)
    {
    }

    public override string StartGame()
    {
        return "To start the game, all players spin the spinner. "
             + "The player whose spin is closest to 10 goes first.";
    }

    public override string StartTurn()
    {
        return string.Format(
            "To start a turn, the player spins the spinner "
            + "and moves up to {0} spaces.",
            MaxMove);
    }
}
