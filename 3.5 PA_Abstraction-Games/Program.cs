
/*******************************************************************
 * Name: Adam Smithhisler
 * Date: November 29, 2026
 * Assignment: SDC320 Week 3 PA - Abstraction
 *
 * Main application demonstrating abstract classes,
 * inheritance, and polymorphism using three game types.
 *
 * Creates concrete game objects and prints their information
 * through a method accepting the abstract Game type.
 *******************************************************************/

using System;

public class AbstractionPerformanceAssessment
{
    public static void Main(string[] args)
    {
        Console.WriteLine(
            "Adam Smithhisler - Week 3 Abstraction Performance Assessment\n");

        // Create a card game.
        CardGame rummy = new CardGame(
            "Rummy",
            2,
            13);

        // Create a dice-based board game.
        Dice monopoly = new Dice(
            "Monopoly",
            4,
            6);

        // Create a spinner-based board game.
        Spinner life = new Spinner(
            "The Game of Life",
            3,
            10);

        // Display each concrete game through the Game type.
        PrintGameInfo("Card Game Information", rummy);

        PrintGameInfo(
            "Board Game with Dice Game Information",
            monopoly);

        PrintGameInfo(
            "Board Game with Spinner Game Information",
            life);
    }

    // Accepts any concrete class derived from Game.
    private static void PrintGameInfo(
        string heading,
        Game game)
    {
        Console.WriteLine(heading);

        Console.WriteLine(game.ToString());

        Console.WriteLine();
    }
}
