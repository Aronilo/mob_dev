using System.Drawing;

namespace labOOPRactangle
{
    internal class Programm
    {
        static void Main(string[] args)
        {
            MyRectangle x = new();
            Console.WriteLine(x.GetArea());

            MyRectangle y = new(10, 20);
            Console.WriteLine(y.GetArea());
        }
    }
}