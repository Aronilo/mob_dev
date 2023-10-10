// Стек

using System.Collections;

// Обычный стек

Stack stack = new();
stack.Push("hello");
stack.Push(3.14);
Console.WriteLine($"Смотрим -> {stack.Peek()} ");
Console.WriteLine(stack.Pop());
Console.WriteLine(stack.Pop());

//Обобщенный стек

Stack<int> numpers = new();
numpers.Push(1);
// HW
