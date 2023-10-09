//Console.ForegroundColor = ConsoleColor.Red;
//Console.BackgroundColor = ConsoleColor.White;
//Console.WriteLine("Red text on White background");
//Console.ResetColor();

foreach (var color in Enum.GetValues<ConsoleColor>())
{
    Console.ForegroundColor = color;
    Console.Write(Console.ForegroundColor.ToString() + " ");
}

Console.ResetColor();
Console.WriteLine();

foreach (var colorText in Enum.GetValues<ConsoleColor>())
{
    foreach (var colorBack in Enum.GetValues<ConsoleColor>())
    {
        Console.ForegroundColor = colorText;
        Console.BackgroundColor = colorBack;
        Console.Write("Text");
    }
    Console.WriteLine();
}

Console.ResetColor();