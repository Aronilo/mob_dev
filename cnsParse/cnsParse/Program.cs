// See https://aka.ms/new-console-template for more information

Console.WriteLine("number?");

int value1 = int.Parse(Console.ReadLine());
Console.WriteLine(value1);

//1
//int value2;
//int.tryparse(console.readline(), out value2);

//2
int.TryParse(Console.ReadLine(), out int value2);
Console.WriteLine(value2);

//3
int value3 = Convert.ToInt32(Console.ReadLine());
Console.WriteLine(value3);