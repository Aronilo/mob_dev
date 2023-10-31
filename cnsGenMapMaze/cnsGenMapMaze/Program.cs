using System;

public class MazeGenerator
{
    public static void GenerateMaze(int height, int width, (int x, int y)? start = null, (int x, int y)? end = null)
    {
        if (height <= 0 || width <= 0)
        {
            throw new ArgumentException("Height and width must be positive numbers");
        }

        char[,] maze = new char[height, width];

        // Заполняем лабиринт стенами
        for (int i = 0; i < height; i++)
        {
            for (int j = 0; j < width; j++)
            {
                maze[i, j] = '▓';
            }
        }

        // Генерируем начальную и конечную точки
        Random random = new Random();

        (int x, int y) startPoint = start ?? (random.Next(height), 0);
        (int x, int y) endPoint = end ?? (random.Next(height), width - 1);

        // Устанавливаем начальную и конечную точки в лабиринте
        maze[startPoint.x, startPoint.y] = '~';
        maze[endPoint.x, endPoint.y] = '$';

        // Выводим лабиринт в консоль
        for (int i = 0; i < height; i++)
        {
            for (int j = 0; j < width; j++)
            {
                Console.Write(maze[i, j]);
            }
            Console.WriteLine();
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        // Пример 1: Лабиринт размером 5x5, начальная и конечная точки выбираются случайно
        MazeGenerator.GenerateMaze(5, 5);

        Console.WriteLine();

        // Пример 2: Лабиринт размером 10x10, начальная точка (2, 2), конечная точка выбирается случайно
        MazeGenerator.GenerateMaze(10, 10, (2, 2));

        Console.WriteLine();

        // Пример 3: Лабиринт размером 20x20, начальная точка выбирается случайно, конечная точка (5, 7)
        MazeGenerator.GenerateMaze(20, 20, null, (5, 7));
    }
}
