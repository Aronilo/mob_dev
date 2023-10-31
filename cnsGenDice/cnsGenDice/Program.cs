using System;
using System.Collections.Generic;

public class DiceRoller
{
    public static (List<int> rolls, int total) RollDice(int numDice, int numSides = 6, params int[] sides)
    {
        if (numDice <= 0)
        {
            throw new ArgumentException("Number of dice must be positive");
        }

        if (numSides <= 0)
        {
            throw new ArgumentException("Number of sides must be positive");
        }

        if (sides.Length != numSides)
        {
            throw new ArgumentException("Number of sides must match the number of elements in the sides array");
        }

        Random random = new Random();
        List<int> rolls = new List<int>();
        int total = 0;

        for (int i = 0; i < numDice; i++)
        {
            int roll = sides[random.Next(numSides)];
            rolls.Add(roll);
            total += roll;
        }

        return (rolls, total);
    }
}

class Program
{
    static void Main(string[] args)
    {
        // Пример 1: Подбрасывание 3 кубиков с 6 гранями по умолчанию
        var result1 = DiceRoller.RollDice(3);
        Console.WriteLine($"Rolls: {string.Join(", ", result1.rolls)}, Total: {result1.total}");

        // Пример 2: Подбрасывание 2 кубиков с 4 гранями (значения на гранях: 1, 2, 3, 4)
        var result2 = DiceRoller.RollDice(2, 4, 1, 2, 3, 4);
        Console.WriteLine($"Rolls: {string.Join(", ", result2.rolls)}, Total: {result2.total}");

        // Пример 3: Подбрасывание 5 кубиков с 8 гранями (значения на гранях: 1, 3, 5, 7, 9, 11, 13, 15)
        var result3 = DiceRoller.RollDice(5, 8, 1, 3, 5, 7, 9, 11, 13, 15);
        Console.WriteLine($"Rolls: {string.Join(", ", result3.rolls)}, Total: {result3.total}");
    }
}