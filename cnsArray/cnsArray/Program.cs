string[] cities = { "Tyla", "Yfa", "Yalta", "Minsk" };
Console.WriteLine(cities[0]);
Console.WriteLine(cities[^1]);
Console.WriteLine(cities.Length);
Console.WriteLine($"Lenght = {cities.Length}");

for (int i = 0; i < cities.Length; i++)
{
    Console.WriteLine(cities[i]);
}
Console.WriteLine();

foreach (var city in cities) Console.WriteLine(city);
Console.WriteLine();

Console.WriteLine(String.Join<string>('\n', cities));
Console.WriteLine();

Array.Resize<string>(ref cities, 10);
cities[5] = "Moscow";
Console.WriteLine(String.Join<string>(' ', cities));