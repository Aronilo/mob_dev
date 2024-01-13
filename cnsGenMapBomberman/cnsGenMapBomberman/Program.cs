using System;

class cnsGenMapBomberman
{
    private char[,] map;
    private int height;
    private int width;

    public cnsGenMapBomberman(int height, int width)
    {
        this.height = height;
        this.width = width;
        map = new char[height, width];
    }

    public void GenerateEmptyMap()
    {
        for (int i = 0; i < height; i++)
        {
            for (int j = 0; j < width; j++)
            {
                if (i == 0 || i == height - 1 || j == 0 || j == width - 1)
                {
                    map[i, j] = '▓'; // Неразрушаемая стена
                }
                else
                {
                    map[i, j] = ' '; // Свободная клетка
                }
            }
        }
    }

    public void FillMapWithDestroyableWalls()
    {
        Random random = new Random();

        for (int i = 2; i < height - 2; i++)
        {
            for (int j = 2; j < width - 2; j++)
            {
                if (i % 2 == 0 && j % 2 == 0)
                {
                    map[i, j] = '░'; // Разрушаемая стена
                }
            }
        }
    }

    public void PrintMap()
    {
        for (int i = 0; i < height; i++)
        {
            for (int j = 0; j < width; j++)
            {
                Console.Write(map[i, j]);
            }
            Console.WriteLine();
        }
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("Введите высоту игрового поля:");
        int height = int.Parse(Console.ReadLine());

        Console.WriteLine("Введите ширину игрового поля:");
        int width = int.Parse(Console.ReadLine());

        cnsGenMapBomberman mapGenerator = new cnsGenMapBomberman(height, width);
        mapGenerator.GenerateEmptyMap();
        mapGenerator.FillMapWithDestroyableWalls();
        mapGenerator.PrintMap();
    }
}
