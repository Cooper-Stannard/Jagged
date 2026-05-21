using System;
using System.Linq;

namespace Jagged
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("How many rows are in the jagged array? ");
            int rows = int.Parse(Console.ReadLine());
            int[][] jaggedArray = new int[rows][];

            for (int i = 0; i < rows; i++)
            {
                Console.Write("Enter a row, separated by spaces: ");
                jaggedArray[i] = Console.ReadLine().Split().Select(int.Parse).ToArray();
            }

            Console.WriteLine("After the funky operation, the resulting array is:");
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < jaggedArray[i].Length; j++)
                {
                    Console.Write($"{jaggedArray[i][j] * (i + j + 1), 5}");
                }
                Console.WriteLine();
            }
        }
    }
}
