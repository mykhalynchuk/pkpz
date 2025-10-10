using System;
using System.Linq;

namespace Program
{
    class Program
    {
        static int[][] CreateArray(int rows)
        {
            Random rnd = new Random();
            int[][] arr = new int[rows][];
            for (int i = 0; i < rows; i++)
            {
                arr[i] = new int[i + 2];
                for (int j = 0; j < arr[i].Length; j++)
                {
                    arr[i][j] = rnd.Next(-10, 10);
                }
            }
            return arr;
        }

        
        static void PrintArray(int[][] arr)
        {
            for (int i = 0; i < arr.Length; i++)
            {
                for (int j = 0; j < arr[i].Length; j++)
                {
                    Console.Write($"{arr[i][j],5}");
                }
                Console.WriteLine();
            }
        }

       
        static int[] CalculateProducts(int[][] arr)
        {
            int maxCols = arr.Max(r => r.Length);
            int[] products = new int[maxCols];

            for (int col = 0; col < maxCols; col++)
            {
                int prod = 1;
                for (int row = 0; row < arr.Length; row++)
                {
                    if (col < arr[row].Length)
                    {
                        prod *= arr[row][col];
                    }
                }
                products[col] = prod;
            }
            return products;
        }

        
        static void PrintProducts(int[] products)
        {
            for (int i = 0; i < products.Length; i++)
            {
                Console.WriteLine($"Стовпець {i}: {products[i]}");
            }
        }
        static void Main()
        {
            Console.Write("Введіть кількість рядків масиву: ");
            int rows = int.Parse(Console.ReadLine());

            int[][] arr = CreateArray(rows);     
            Console.WriteLine("\nМатриця:");

            int[] products = CalculateProducts(arr);  
            Console.WriteLine("\nДобутки по стовпцях:");
            PrintProducts(products);             
        }

        

    }
}
