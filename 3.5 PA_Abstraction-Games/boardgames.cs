
/*******************************************************************
 * Name: Adam Smithhisler
 * Date: November 29, 2026
 * Assignment: SDC320 Week 3 PA - Abstraction
 *
 * BoardGame inherits from Game and remains abstract.
 * It defines the maximum move value and provides the
 * shared EndTurn implementation for board games.
 *******************************************************************/

public abstract class BoardGame : Game
{
    public int MaxMove { get; set; }

    protected BoardGame(
        string name,
        int numPlayers,
        int maxMove)
        : base(name, numPlayers)
    {
        MaxMove = maxMove;
    }

    // The concrete board game will define these behaviors.
    public abstract override string StartGame();

    public abstract override string StartTurn();

    // Shared implementation used by Dice and Spinner.
    public override string EndTurn()
    {
        return "The turn ends when the player moves "
             + "their piece the appropriate number of spaces.";
    }
}
