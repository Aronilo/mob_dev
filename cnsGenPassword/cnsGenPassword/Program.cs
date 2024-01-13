using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

class Program
{
    static void Main(string[] args)
    {
        // Ввод параметров с клавиатуры
        Console.Write("Введите количество паролей: ");
        int numberOfPasswords = int.Parse(Console.ReadLine());

        Console.Write("Введите количество символов в пароле: ");
        int passwordLength = int.Parse(Console.ReadLine());

        Console.Write("Использовать цифры в пароле? (да/нет): ");
        bool useDigits = Console.ReadLine().ToLower() == "да";

        Console.Write("Использовать буквы маленькие в пароле? (да/нет): ");
        bool useLowercaseLetters = Console.ReadLine().ToLower() == "да";

        Console.Write("Использовать буквы большие в пароле? (да/нет): ");
        bool useUppercaseLetters = Console.ReadLine().ToLower() == "да";

        Console.Write("Использовать специальные символы в пароле? (да/нет): ");
        bool useSpecialCharacters = Console.ReadLine().ToLower() == "да";

        Console.Write("Введите дополнительные символы (если нет, нажмите Enter): ");
        string additionalCharacters = Console.ReadLine();

        // Генерация паролей
        List<string> passwords = GeneratePasswords(numberOfPasswords, passwordLength, useDigits, useLowercaseLetters, useUppercaseLetters, useSpecialCharacters, additionalCharacters);

        // Вывод сгенерированных паролей
        Console.WriteLine("Сгенерированные пароли:");
        foreach (string password in passwords)
        {
            Console.WriteLine(password);
        }

        Console.ReadLine();
    }

    static List<string> GeneratePasswords(int numberOfPasswords, int passwordLength, bool useDigits, bool useLowercaseLetters, bool useUppercaseLetters, bool useSpecialCharacters, string additionalCharacters)
    {
        if (numberOfPasswords <= 0 || passwordLength <= 0)
        {
            throw new ArgumentException("Количество паролей и длина пароля должны быть больше нуля.");
        }

        List<char> characters = new List<char>();

        if (useDigits)
        {
            characters.AddRange("0123456789");
        }

        if (useLowercaseLetters)
        {
            characters.AddRange("abcdefghijklmnopqrstuvwxyz");
        }

        if (useUppercaseLetters)
        {
            characters.AddRange("ABCDEFGHIJKLMNOPQRSTUVWXYZ");
        }

        if (useSpecialCharacters)
        {
            characters.AddRange("!\"#$%&'()*+,-./:;<=>?@[\\]^_`{|}~");
        }

        characters.AddRange(additionalCharacters);

        Random random = new Random();
        List<string> passwords = new List<string>();

        for (int i = 0; i < numberOfPasswords; i++)
        {
            StringBuilder passwordBuilder = new StringBuilder();

            for (int j = 0; j < passwordLength; j++)
            {
                int randomIndex = random.Next(0, characters.Count);
                passwordBuilder.Append(characters[randomIndex]);
            }

            passwords.Add(passwordBuilder.ToString());
        }

        return passwords;
    }
}