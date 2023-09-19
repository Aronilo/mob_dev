// See https://aka.ms/new-console-template for more information

Console.WriteLine("Имя:");
//ctrl d копировать строчку
string? name = Console.ReadLine();
//зажимай alt и стрелочками перемещай строку
Console.WriteLine("Город?");
string city = Console.ReadLine();

Console.WriteLine("Имя = " + name + ", город = " + city);
Console.WriteLine("Имя = {0}, город = {1}", name, city);
//лучше использовать вариант ниже
Console.WriteLine($"Имя = {name}, город = {city}");