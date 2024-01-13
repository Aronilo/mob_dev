using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        // Ввод параметров с клавиатуры
        Console.Write("Введите количество кубиков: ");
        int numberOfDice = int.Parse(Console.ReadLine());

        Console.Write("Введите количество граней у кубика: ");
        int numberOfSides = int.Parse(Console.ReadLine());

        Console.Write("Введите значения на гранях кубика (через запятую): ");
        string valuesString = Console.ReadLine();
        int[] values = Array.ConvertAll(valuesString.Split(','), int.Parse);

        // Генерация результатов подбрасывания кубиков
        List<int> results = RollDice(numberOfDice, numberOfSides, values);

        // Вывод результатов
        Console.WriteLine("Результаты подбрасывания кубиков:");
        foreach (int result in results)
        {
            Console.WriteLine(result);
        }

        Console.ReadLine();
    }

    static List<int> RollDice(int numberOfDice, int numberOfSides = 6, int[] values = null)
    {
        if (numberOfDice <= 0 || numberOfSides <= 0)
        {
            throw new ArgumentException("Количество кубиков и количество граней должны быть больше нуля.");
        }

        if (values == null)
        {
            // Если значения на гранях не указаны, используем значения от 1 до numberOfSides
            values = new int[numberOfSides];
            for (int i = 0; i < numberOfSides; i++)
            {
                values[i] = i + 1;
            }
        }

        Random random = new Random();
        List<int> results = new List<int>();

        for (int i = 0; i < numberOfDice; i++)
        {
            int randomIndex = random.Next(0, values.Length);
            results.Add(values[randomIndex]);
        }

        return results;
    }
}