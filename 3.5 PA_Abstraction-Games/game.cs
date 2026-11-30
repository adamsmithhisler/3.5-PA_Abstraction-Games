
/*******************************************************************
 * Name: Adam Smithhisler
 * Date: November 29, 2026
 * Assignment: SDC320 Week 3 PA - Abstraction
 *
 * Game is the abstract base class for all game types.
 * It stores the name and number of players and defines
 * abstract methods for game and turn behavior.
 *******************************************************************/

public abstract class Game
{
    public string Name { get; set; }
    public int NumPlayers { get; set; }

    protected Game(string name, int numPlayers)
    {
        Name = name;
        NumPlayers = numPlayers;
    }

    public abstract string StartGame();

    public abstract string StartTurn();

    public abstract string EndTurn();

    public override string ToString()
    {
        return string.Format(
            "Welcome to {0}. We have {1} players with us today.\n"
            + "    {2}\n"
            + "    {3}\n"
            + "    {4}",
            Name,
            NumPlayers,
            StartGame(),
            StartTurn(),
            EndTurn());
    }
}
