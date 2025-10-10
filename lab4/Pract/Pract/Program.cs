using System;
using System.Linq;
using System.Xml.Schema;

namespace Program
{
    class Program
    {
        static void Main()
        {
            int[,] matrix = new int[4, 5];
            Random rnd = new Random();

            for (int i = 0; i < matrix.GetLength(0) ; i++)
            {
                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    matrix[i, j] = rnd.Next(-20, 20);
                }
            }
            
            Console.WriteLine("Масив:");
            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    Console.Write($"{matrix[i, j], 5}");
                }
                Console.WriteLine();
            }

            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                int maxElem = 0;
                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    
                    if (matrix[i, j] >= maxElem)
                    {
                        maxElem = matrix[i, j];
                    }
                }
                Console.WriteLine($"Максимальний елемент рядка {i+1}: {maxElem} ");
            }

            for (int col = 0; col < 5; col++)
            {
                int sum = 0;
                for (int rowIndex = 0; rowIndex < 4; rowIndex++)
                {
                    sum += matrix[rowIndex, col];
                }
                Console.WriteLine($"Сума елементів стовпця {col+1}: {sum}");
            }

            int negatives = 0;
            foreach (int num in matrix)
            {
                if (num < 0) negatives++;
            }
            Console.WriteLine($"Кількість від'ємних чисел: {negatives}");
        }
    }
}

