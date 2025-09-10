using System;

namespace norbit_praktika_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int N = 5;
            PrintRomb(N);

            
        }

        static void PrintRomb(int diagonalLength)
        {
            int middle = diagonalLength / 2;

            for (int i = 0; i < diagonalLength; i++)
            {
                int spacesBefore = Math.Abs(middle - i);

                Console.Write(new string(' ', spacesBefore));

                if (i == 0 || i == diagonalLength - 1)
                {

                    Console.WriteLine("X");
                }
                else
                {
                    int innerSpaces = diagonalLength - 2 * spacesBefore - 2;

                    if (innerSpaces < 0)
                    {
                        Console.WriteLine("XX");
                    }
                    else
                    {
                        Console.WriteLine("X" + new string(' ', innerSpaces) + "X");
                    }
                }
            }
        }
    }
}

