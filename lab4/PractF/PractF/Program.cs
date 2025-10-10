using System;
using System.IO;
using System.Text;
using System.Globalization;
using System.Collections.Generic;

namespace FootballDataApp
{
    class Program
    {
        static void Main(string[] args)
        {
           
           string inputFile = "InputData.txt";
           string outputFile = "OutputData.txt";

            if (!File.Exists(inputFile))
            {
                Console.WriteLine("❌ Помилка: Файл InputData.txt не знайдено!");
                return;
            }
            string[] lines = File.ReadAllLines(inputFile);
            string[,] data = new string[lines.Length, 14];

            for (int i = 0; i < lines.Length; i++)
            {
                string[] parts = lines[i].Split(';');
                for (int j = 0; j < parts.Length; j++)
                {
                    data[i, j] = parts[j];
                }
            }

            using (StreamWriter writer = new StreamWriter(outputFile))
            {
                for (int i = 0; i < lines.Length; i++)
                {
                    int matches = int.Parse(data[i, 13]);
                    if (matches > 50)
                    {
                        writer.WriteLine($"{data[i, 0]} {data[i, 1]} ({data[i, 10]}) - Ігор: {matches}");
                    }
                }
            }
            
            Console.WriteLine("Результати записано у файл OutputData.txt");
            
        }
    }
}

