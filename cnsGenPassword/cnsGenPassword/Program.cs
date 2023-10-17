using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace PasswordGenerator
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Добро пожаловать в генератор паролей!");

            Console.Write("Введите длину пароля: ");
            int length = int.Parse(Console.ReadLine());

            Console.Write("Включить заглавные буквы? (да/нет): ");
            bool includeUpperCase = Console.ReadLine().ToLower() == "да";

            Console.Write("Включить строчные буквы? (да/нет): ");
            bool includeLowerCase = Console.ReadLine().ToLower() == "да";

            Console.Write("Включить цифры? (да/нет): ");
            bool includeDigits = Console.ReadLine().ToLower() == "да";

            Console.Write("Включить специальные символы? (да/нет): ");
            bool includeSpecialChars = Console.ReadLine().ToLower() == "да";

            Console.Write("Введите количество сгенерированных паролей: ");
            int count = int.Parse(Console.ReadLine());

            List<string> passwords = GeneratePasswords(length, includeUpperCase, includeLowerCase, includeDigits,
                includeSpecialChars, count);

            Console.WriteLine("Сгенерированные пароли:");
            foreach (string password in passwords)
            {
                Console.WriteLine(password);
            }
        }

        static List<string> GeneratePasswords(int length, bool includeUpperCase, bool includeLowerCase, bool includeDigits,
            bool includeSpecialChars, int count)
        {
            const string upperCaseLetters = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            const string lowerCaseLetters = "abcdefghijklmnopqrstuvwxyz";
            const string digits = "0123456789";
            const string specialChars = "!@#$%^&*()_+";


            StringBuilder characters = new StringBuilder();
            if (includeUpperCase)
                characters.Append(upperCaseLetters);
            if (includeLowerCase)
                characters.Append(lowerCaseLetters);
            if (includeDigits)
                characters.Append(digits);
            if (includeSpecialChars)
                characters.Append(specialChars);

            Random random = new Random();
            List<string> passwords = new List<string>();

            for (int i = 0; i < count; i++)
            {
                StringBuilder password = new StringBuilder();

                for (int j = 0; j < length; j++)
                {
                    int index = random.Next(characters.Length);
                    password.Append(characters[index]);
                }

                passwords.Add(password.ToString());
            }

            return passwords;
        }
    }
}
