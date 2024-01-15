using System;

class MazeGenerator
{
    private const char Wall = '▓';
    private const char Corridor = ' ';
    private const char Start = '~';
    private const char Exit = '$';

    private char[,] maze;
    private int height;
    private int width;
    private Random random;

    public void GenerateMaze(int height, int width, (int, int)? start = null, (int, int)? exit = null)
    {
        if (height <= 0 || width <= 0)
        {
            throw new ArgumentException("Высота и ширина игрового поля должны быть больше нуля.");
        }

        this.height = height;
        this.width = width;
        maze = new char[height, width];
        random = new Random();

        InitializeMaze();

        (int, int) startPoint = start ?? GetRandomPointOnLeftWall();
        (int, int) exitPoint = exit ?? GetRandomPointOnRightWall();

        maze[startPoint.Item1, startPoint.Item2] = Start;
        maze[exitPoint.Item1, exitPoint.Item2] = Exit;

        GenerateRecursiveMaze(startPoint.Item1, startPoint.Item2);
    }

    private void InitializeMaze()
    {
        for (int i = 0; i < height; i++)
        {
            for (int j = 0; j < width; j++)
            {
                maze[i, j] = Wall;
            }
        }
    }

    private (int, int) GetRandomPointOnLeftWall()
    {
        int y = random.Next(height);
        return (y, 0);
    }

    private (int, int) GetRandomPointOnRightWall()
    {
        int y = random.Next(height);
        return (y, width - 1);
    }

    private void GenerateRecursiveMaze(int x, int y)
    {
        maze[x, y] = Corridor;

        int[] directions = { -1, 1 };
        ShuffleArray(directions);

        foreach (int dx in directions)
        {
            int newX = x + dx * 2;

            if (newX >= 0 && newX < height)
            {
                if (maze[newX, y] == Wall)
                {
                    maze[newX, y] = Corridor;
                    maze[newX - dx, y] = Corridor;
                    GenerateRecursiveMaze(newX, y);
                }
            }
        }

        int[] verticalDirections = { -1, 1 };
        ShuffleArray(verticalDirections);

        foreach (int dy in verticalDirections)
        {
            int newY = y + dy * 2;

            if (newY >= 0 && newY < width)
            {
                if (maze[x, newY] == Wall)
                {
                    maze[x, newY] = Corridor;
                    maze[x, newY - dy] = Corridor;
                    GenerateRecursiveMaze(x, newY);
                }
            }
        }
    }

    private void ShuffleArray(int[] array)
    {
        int n = array.Length;
        while (n > 1)
        {
            int k = random.Next(n--);
            int temp = array[n];
            array[n] = array[k];
            array[k] = temp;
        }
    }

    public void PrintMaze()
    {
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
        MazeGenerator generator = new MazeGenerator();

        // Генерация лабиринта размером 7x9
        generator.GenerateMaze(10, 10);

        // Печать лабиринта в консоль
        generator.PrintMaze();
    }
}