using System;
using System.Threading;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Введите ширину улитки:");
        int width = int.Parse(Console.ReadLine());

        Console.WriteLine("Введите высоту улитки:");
        int height = int.Parse(Console.ReadLine());

        Console.WriteLine("Введите направление рисования (0 - по часовой, 1 - против часовой):");
        int direction = int.Parse(Console.ReadLine());

        // Создаем двумерный массив для рисования улитки
        char[,] spiral = new char[height, width];

        // Инициализируем каждый элемент массива символом пробела
        for (int i = 0; i < height; i++)
        {
            for (int j = 0; j < width; j++)
            {
                spiral[i, j] = ' ';
            }
        }

        int row = 0;
        int col = 0;
        int currentNum = 1;
        int maxNum = width * height;

        // Заполняем массив числами, двигаясь по спирали
        while (currentNum <= maxNum)
        {
            // Движение вправо
            while (col < width && spiral[row, col] == ' ')
            {
                spiral[row, col] = '#';
                col++;
                currentNum++;
                Thread.Sleep(100); // Задержка для анимации
                Console.Clear();
                PrintSpiral(spiral);

            }
            col--;
            row++;

            // Движение вниз
            while (row < height && spiral[row, col] == ' ')
            {
                spiral[row, col] = '#';
                row++;
                currentNum++;
                Thread.Sleep(100); // Задержка для анимации
                Console.Clear();
                PrintSpiral(spiral);
            }
            row--;
            col--;

            // Движение влево
            while (col >= 0 && spiral[row, col] == ' ')
            {
                spiral[row, col] = '#';
                col--;
                currentNum++;
                Thread.Sleep(100); // Задержка для анимации
                Console.Clear();
                PrintSpiral(spiral);
            }
            col++;
            row--;

            // Движение вверх
            while (row >= 0 && spiral[row, col] == ' ')
            {
                spiral[row, col] = '#';
                row--;
                currentNum++;
                Thread.Sleep(100); // Задержка для анимации
                Console.Clear();
                PrintSpiral(spiral);
            }
            row++;
            col++;
        }
    }

    // Функция для печати двумерного массива
    static void PrintSpiral(char[,] spiral)
    {
        int height = spiral.GetLength(0);
        int width = spiral.GetLength(1);

        for (int i = 0; i < height; i++)
        {
            for (int j = 0; j < width; j++)
            {
                Console.Write(spiral[i, j]);
            }
            Console.WriteLine();
        }
    }
}