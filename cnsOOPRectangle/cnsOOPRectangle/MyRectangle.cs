namespace labOOPRactangle
{
    internal class MyRectangle
    {
        private int width;
        private int lenght;

        public MyRectangle()
        {
            this.width = 1;
            this.lenght = 1;
        }

        public MyRectangle(int width, int lenght)
        {
            this.width = width;
            this.lenght = lenght;
        }

        internal int GetArea()
        {
            return width * lenght;
        }
    }
}