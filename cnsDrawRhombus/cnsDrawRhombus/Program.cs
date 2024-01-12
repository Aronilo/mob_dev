using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Выберите фигуру:");
        Console.WriteLine("1 - Круг");
        Console.WriteLine("2 - Ромб");
        Console.WriteLine("3 - Треугольник");
        int choice = int.Parse(Console.ReadLine());

        Console.WriteLine("Введите размер фигуры:");
        int size = int.Parse(Console.ReadLine());

        Console.WriteLine("Введите символ для отображения фигуры:");
        char symbol = char.Parse(Console.ReadLine());

        switch (choice)
        {
            case 1:
                DrawCircle(size, symbol);
                break;
            case 2:
                DrawDiamond(size, symbol);
                break;
            case 3:
                DrawTriangle(size, symbol);
                break;
            default:
                Console.WriteLine("Неверный выбор фигуры");
                break;
        }
    }

    static void DrawCircle(int size, char symbol)
    {
        for (int i = -size; i <= size; i++)
        {
            for (int j = -size; j <= size; j++)
            {
                if (i * i + j * j <= size * size)
                {
                    Console.Write(symbol);
                }
                else
                {
                    Console.Write(" ");
                }
            }
            Console.WriteLine();
        }
    }

    static void DrawDiamond(int size, char symbol)
    {
        for (int i = 0; i <= size; i++)
        {
            for (int j = 0; j <= size - i; j++)
            {
                Console.Write(" ");
            }

            for (int j = 0; j <= i; j++)
            {
                Console.Write(symbol);
            }

            for (int j = 0; j < i; j++)
            {
                Console.Write(symbol);
            }

            Console.WriteLine();
        }

        for (int i = size - 1; i >= 0; i--)
        {
            for (int j = 0; j <= size - i; j++)
            {
                Console.Write(" ");
            }

            for (int j = 0; j <= i; j++)
            {
                Console.Write(symbol);
            }

            for (int j = 0; j < i; j++)
            {
                Console.Write(symbol);
            }

            Console.WriteLine();
        }
    }

    static void DrawTriangle(int size, char symbol)
    {
        for (int i = 1; i <= size; i++)
        {
            for (int j = 1; j <= size - i; j++)
            {
                Console.Write(" ");
            }

            for (int j = 1; j <= 2 * i - 1; j++)
            {
                Console.Write(symbol);
            }

            Console.WriteLine();
        }
    }
}
