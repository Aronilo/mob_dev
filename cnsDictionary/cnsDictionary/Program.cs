// Ключ (уникальный) - значение

Dictionary<int, string> x = new();
x.Add(10, "Kalyga");
x.Add(75, "Moscow");
x.Add(25, "Tyla");
Console.WriteLine(x[75]);

foreach (var item in x)
    Console.WriteLine(item);

foreach (var item in x)
    Console.WriteLine($"key = {item.Key}, value = {item.Value}");