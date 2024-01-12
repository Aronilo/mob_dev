using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        Console.Write("Введите ширину прямоугольника: ");
        int width = int.Parse(Console.ReadLine());

        Console.Write("Введите высоту прямоугольника: ");
        int height = int.Parse(Console.ReadLine());

        List<ConsoleColor> colors = new List<ConsoleColor> { ConsoleColor.Red, ConsoleColor.Green, ConsoleColor.Blue };
        Console.WriteLine("Введите список цветов (каждый цвет на новой строке, для завершения введите пустую строку):");
        string colorInput = Console.ReadLine();
        while (!string.IsNullOrEmpty(colorInput))
        {
            ConsoleColor color = (ConsoleColor)Enum.Parse(typeof(ConsoleColor), colorInput, true);
            colors.Add(color);
            colorInput = Console.ReadLine();
        }

        Console.Write("Введите символ рисования: ");
        char symbol = char.Parse(Console.ReadLine());

        DrawNestedRectangles(width, height, colors, symbol);
    }

    static void DrawNestedRectangles(int width, int height, List<ConsoleColor> colors, char symbol)
    {
        int colorIndex = 0;

        for (int i = 0; i < height; i++)
        {
            ConsoleColor color = colors[colorIndex];
            Console.ForegroundColor = color;

            for (int j = 0; j < width; j++)
            {
                Console.Write(symbol);
            }

            Console.WriteLine();

            colorIndex = (colorIndex + 1) % colors.Count;
        }

        Console.ResetColor();
    }
}
