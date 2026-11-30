
/*******************************************************************
 * Name: Adam Smithhisler
 * Date: November 29, 2026
 * Assignment: SDC320 Week 3 PA - Abstraction
 *
 * Dice is a concrete BoardGame class.
 * It provides the rules for starting and taking turns
 * in a game that uses dice for movement.
 *******************************************************************/

public class Dice : BoardGame
{
    public Dice(
        string name,
        int numPlayers,
        int maxMove)
        : base(name, numPlayers, maxMove)
    {
    }

    public override string StartGame()
    {
        return "To start the game, all players roll one die. "
             + "The player with the highest roll goes first.";
    }

    public override string StartTurn()
    {
        return string.Format(
            "To start a turn, the player rolls the dice "
            + "and moves up to {0} spaces.",
            MaxMove);
    }
}
