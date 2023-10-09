namespace cnsEnum
{
    internal class Programm
    {
        public enum SingleColor { Red, Green, Blue }

        public enum MultiColor
        {
            Red = 1, //0b_00000_0001
            Green = 2, //0b_00000_0010
            Blue = 4, //0b_00000_0100
        }

        public enum MultiColor2
        {
            Red = 1,
            Green = 1 << 1,
            Blue = 1 << 2,
            Black = 1 << 3,
        }

        static void Main(string[] args)
        {
            SingleColor singleColor;
            singleColor = SingleColor.Red;
            Console.WriteLine(singleColor);
            Console.WriteLine(singleColor.ToString("D"));

            MultiColor multiColor = MultiColor.Red;
            multiColor |= MultiColor.Green;
            multiColor |= MultiColor.Blue;
            multiColor ^= MultiColor.Blue;
            Console.WriteLine(multiColor);
            Console.WriteLine($"Is only Red = {multiColor == MultiColor.Red}");
            Console.WriteLine($"Hsd Red = {multiColor.HasFlag(MultiColor.Red)}");
        }
    }
}