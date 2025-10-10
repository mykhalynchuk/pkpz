using System;

namespace Program
{
    class Program
    {
        static int[,] CreateMatrix(int rows, int cols, int minValue, int maxValue)
        {
            Random rnd = new Random();
            int[,] matrix = new int[rows, cols];

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    matrix[i, j] = rnd.Next(minValue, maxValue);
                }
            }

            return matrix;
        }

        
        static void PrintMatrix(int[,] matrix)
        {
            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    Console.Write(matrix[i, j] + "\t");
                }
                Console.WriteLine();
            }
            Console.WriteLine();
        }

       
        static void FindMinMaxColumns(int[,] matrix, out int min, out int max, out int colMin, out int colMax)
        {
            min = matrix[0, 0];
            max = matrix[0, 0];
            colMin = 0;
            colMax = 0;

            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    if (matrix[i, j] > max)
                    {
                        max = matrix[i, j];
                        colMax = j;
                    }
                    if (matrix[i, j] < min)
                    {
                        min = matrix[i, j];
                        colMin = j;
                    }
                }
            }
        }

        
        static void SwapColumns(int[,] matrix, int col1, int col2)
        {
            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                int temp = matrix[i, col1];
                matrix[i, col1] = matrix[i, col2];
                matrix[i, col2] = temp;
            }
        }

       
        static void Main()
        {
            
            int[,] matrix = CreateMatrix(6, 5, -50, 50);

            
            Console.WriteLine("Початкова матриця:");
            PrintMatrix(matrix);

            
            FindMinMaxColumns(matrix, out int min, out int max, out int colMin, out int colMax);

            Console.WriteLine($"Максимальне значення: {max}. У стовпці {colMax + 1}");
            Console.WriteLine($"Мінімальне значення: {min}. У стовпці {colMin + 1}");

           
            SwapColumns(matrix, colMin, colMax);

           
            Console.WriteLine("Матриця після обміну стовпців:");
            PrintMatrix(matrix);
        }
    }
}
