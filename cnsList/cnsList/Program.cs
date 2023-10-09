using System.Collections;

ArrayList arrayList = new();
arrayList.Add(3);
arrayList.Add("Hi");
arrayList.Add(3.14);

List<string> cities = new() { "Moscow", "Minsk", "Belgrad" };
cities.Add("Astana");
cities.AddRange(new string[] { "Sevastopol", "Yalta" });

cities.RemoveAt(1);
Console.WriteLine(String.Join(' ', cities));

cities.Sort();
Console.WriteLine(String.Join(' ', cities));