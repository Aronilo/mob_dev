using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        // Ввод параметров с клавиатуры
        Console.Write("Введите высоту игрового поля: ");
        int height = int.Parse(Console.ReadLine());

        Console.Write("Введите ширину игрового поля: ");
        int width = int.Parse(Console.ReadLine());

        Console.Write("Введите количество мин: ");
        int numberOfMines = int.Parse(Console.ReadLine());

        // Генерация карты Сапера
        char[,] map = GenerateSapperMap(height, width, numberOfMines);

        // Вывод карты на экран
        Console.WriteLine("Карта Сапера:");
        PrintMap(map);

        Console.ReadLine();
    }

    static char[,] GenerateSapperMap(int height = 9, int width = 9, int numberOfMines = 10, List<(int, int)> mineCoordinates = null, (int, int)? firstMoveCoordinate = null)
    {
        if (height <= 0 || width <= 0 || numberOfMines < 0)
        {
            throw new ArgumentException("Высота и ширина игрового поля должны быть больше нуля, а количество мин не может быть отрицательным.");
        }

        char[,] map = new char[height, width];

        // Заполнение карты пустыми клетками
        for (int i = 0; i < height; i++)
        {
            for (int j = 0; j < width; j++)
            {
                map[i, j] = '0';
            }
        }

        // Расстановка мин
        Random random = new Random();

        if (mineCoordinates == null || mineCoordinates.Count == 0)
        {
            // Если не указаны координаты мин, случайным образом расставляем их
            int minesPlaced = 0;

            while (minesPlaced < numberOfMines)
            {
                int randomRow = random.Next(0, height);
                int randomCol = random.Next(0, width);

                if (map[randomRow, randomCol] != '*')
                {
                    map[randomRow, randomCol] = '*';
                    minesPlaced++;
                }
            }
        }
        else
        {
            // Если указаны координаты мин, расставляем их в соответствии с переданными значениями
            foreach (var coordinate in mineCoordinates)
            {
                int row = coordinate.Item1;
                int col = coordinate.Item2;

                if (row >= 0 && row < height && col >= 0 && col < width)
                {
                    map[row, col] = '*';
                }
            }
        }

        // Подсчет числа мин для каждой клетки
        for (int i = 0; i < height; i++)
        {
            for (int j = 0; j < width; j++)
            {
                if (map[i, j] != '*')
                {
                    int count = CountAdjacentMines(map, i, j);
                    map[i, j] = count.ToString()[0];
                }
            }
        }

        // Если указаны координаты первого хода и эта клетка без мины, открываем ее
        if (firstMoveCoordinate.HasValue)
        {
            int row = firstMoveCoordinate.Value.Item1;
            int col = firstMoveCoordinate.Value.Item2;

            if (row >= 0 && row < height && col >= 0 && col < width && map[row, col] != '*')
            {
                OpenCell(map, row, col);
            }
        }

        return map;
    }

    static int CountAdjacentMines(char[,] map, int row, int col)
    {
        int count = 0;
        int height = map.GetLength(0);
        int width = map.GetLength(1);

        for (int i = -1; i <= 1; i++)
        {
            for (int j = -1; j <= 1; j++)
            {
                int newRow = row + i;
                int newCol = col + j;

                if (newRow >= 0 && newRow < height && newCol >= 0 && newCol < width && map[newRow, newCol] == '*')
                {
                    count++;
                }
            }
        }

        return count;
    }

    static void OpenCell(char[,] map, int row, int col)
    {
        int height = map.GetLength(0);
        int width = map.GetLength(1);

        // Если клетка уже открыта или имеет метку, выходим из функции
        if (map[row, col] != '0')
        {
            return;
        }

        // Открываем текущую клетку и рекурсивно открываем соседние клетки, если они без мины
        map[row, col] = ' ';

        for (int i = -1; i <= 1; i++)
        {
            for (int j = -1; j <= 1; j++)
            {
                int newRow = row + i;
                int newCol = col + j;

                if (newRow >= 0 && newRow < height && newCol >= 0 && newCol < width && map[newRow, newCol] != '*')
                {
                    OpenCell(map, newRow, newCol);
                }
            }
        }
    }

    static void PrintMap(char[,] map)
    {
        int height = map.GetLength(0);
        int width = map.GetLength(1);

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