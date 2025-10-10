using System;
using System.Linq;
using System.Xml.Schema;

namespace MyNamespace
{
    class Program
    {
        static void Main()
        {
            //1.Типи данних та введення
            Console.WriteLine("Hello World!");
            
            Console.WriteLine("Введіть вуше ім'я:");
            string name = Console.ReadLine();
            
            Console.Write("Введіть ваш вік:");
            int age = int.Parse(Console.ReadLine());
            
            Console.WriteLine($"Привіт, {name}!Тобі {age} років.");
            
            //2.Оператори вибору
            if (age < 18)
            {
                Console.WriteLine("Ти ще не повнолітній!");
            }
            else if(age<60)
            {
                Console.WriteLine("Ти дорослий!");
            }
            else
            {
                Console.WriteLine("Ти пенсіонер!");
            }
            
            //switch приклад 
            Console.Write("Введіть номер дня тижня (1-7): ");
            int day = int.Parse(Console.ReadLine());

            switch (day)
            {
                case 1: Console.WriteLine("Понеділок"); break;
                case 2: Console.WriteLine("Вівторок"); break;
                case 3: Console.WriteLine("Середа"); break;
                case 4: Console.WriteLine("Четвер"); break;
                case 5: Console.WriteLine("П’ятниця"); break;
                case 6: Console.WriteLine("Субота"); break;
                case 7: Console.WriteLine("Неділя"); break;
                default: Console.WriteLine("Невірний номер дня"); break;
            }
            
            // Цикл for
            for (int i = 1; i <= 5; i++)
            {
                Console.WriteLine($"i = {i}");
            }
            
            //Цикл while
            int x = 1;
            while ( x<5)
            {
                Console.WriteLine(x);
                x++;
            }
            
            //Одновимірний масив 
            Console.WriteLine("Введіть кількість елементів масиву: ");
            int n = int.Parse(Console.ReadLine());
            int[] numbers = new int[n];

            Random rnd = new Random();
            for (int i = 0; i < n; i++)
            {
                numbers[i] = rnd.Next(-10, 11);
            }
            
            Console.WriteLine("Масив:");
            foreach (int num in numbers  )
            {
                Console.Write(num + "  ");
            }
            
            //Базові операції з масивом
            Array.Sort(numbers);
            Console.WriteLine("Відсортований масив:");
            Console.WriteLine(string.Join(", ", numbers));
            
            Array.Reverse(numbers);
            Console.WriteLine("Масив у зворотньому порядку:");
            Console.WriteLine(string.Join(", ", numbers));
            
            Console.WriteLine("Мінімум:" + numbers.Min());
            Console.WriteLine("Максимум:" + numbers.Max());
            Console.WriteLine("Сума:" +numbers.Sum());
            
            //Двовимірний масив
            int[,] matrix = new int[3, 3];
            for (int i = 0; i<matrix.GetLength(0); i++)
            {
                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    matrix[i, j] = rnd.Next(1, 10);
                }
            }
            
            Console.WriteLine("Двовимірний масив (матриця 3x3):");
            for (int i = 0;  i < matrix.GetLength(0); i++)
            {
                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    Console.Write(matrix[i, j] + "\t");
                }
                Console.WriteLine();
            }
            
            //дзеркальний обмін в одновимірному масиві
            int[] posIndices = numbers.Where ((val, idx) => val >0).Select(())
        }
    } 
}










