bool isRectangle;

do
{
    isRectangle = false;
    Console.WriteLine("Вы хотите построить прямоугольник? [Y/N] ->");
    isRectangle = Console.ReadLine().ToUpper() == "Y";
    if (!isRectangle) break;

    Console.WriteLine("Высота фигуры?");
    int.TryParse(Console.ReadLine(), out int height);
    
    Console.WriteLine("Ширина фигуры?");
    int.TryParse(Console.ReadLine(), out int width);

    Console.WriteLine("Заполнить фигуру? [Y/N] ->");
    bool isFill = Console.ReadLine().ToUpper() == "Y";
    if (isFill)
    {
        for (int i = 0; i < height; i++)
        {
            for (int j = 0; j < width; j++)
            {
                Console.Write("*");
            }
            Console.WriteLine();
        }
    }
    if (!isFill)
    {
        for (int i = 0; i < height; i++)
        {
            for (int j = 0; j < width; j++)
            {
                if (i == 0 || i == height - 1 || j == 0 || j == width - 1)
                {
                    Console.Write("*");
                }
                else
                {
                    Console.Write(" ");
                }
            }
            Console.WriteLine();
        }
    }


    Console.WriteLine("Повторить? [Y/N] ->");
    isRectangle = Console.ReadLine().ToUpper() == "Y";
    } while (isRectangle);