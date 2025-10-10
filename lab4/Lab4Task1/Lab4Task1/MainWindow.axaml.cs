using Avalonia.Controls;
using System;
using System.Collections.Generic;
using System.IO;
using PensionApp.Models;

namespace PensionApp.Views
{

    public partial class MainWindow : Window
    {
        private List<Pensioner> pensioners = new List<Pensioner>();
        private List<Pensioner> filtered = new List<Pensioner>(); 

        public MainWindow()
        {
            InitializeComponent(); 
            
            ReadButton.Click += ReadButton_Click;
            ProcessButton.Click += ProcessButton_Click;
            SaveButton.Click += SaveButton_Click;
        }

       
        private void ReadButton_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            string inputPath = "InputData.txt"; 
            if (!File.Exists(inputPath))
            {
                ResultText.Text = " Файл InputData.txt не знайдено!";
                return;
            }

            string[] lines = File.ReadAllLines(inputPath); 
            pensioners.Clear(); 

            foreach (var line in lines)
            {
                string[] parts = line.Split(';'); 
                if (parts.Length < 15) continue; 

                pensioners.Add(new Pensioner
                {
                    LastName = parts[0],
                    FirstName = parts[1],
                    Patronymic = parts[2],
                    Gender = parts[3],
                    Nationality = parts[4],
                    BirthDate = new DateTime(int.Parse(parts[5]), int.Parse(parts[6]), int.Parse(parts[7])),
                    Phone = parts[8],
                    HomeAddress = new Address
                    {
                        PostalCode = parts[9],
                        Country = parts[10],
                        Region = parts[11],
                        District = parts[12],
                        City = parts[13],
                        Street = parts[14],
                        Building = parts[15],
                        Apartment = parts[16]
                    }
                });
            }

            ResultText.Text = $" Прочитано {pensioners.Count} пенсіонерів.";
            ProcessButton.IsEnabled = true; 
        }

        
        private void ProcessButton_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            filtered = pensioners.FindAll(p =>
            {
                
                DateTime retirementDate = p.Gender == "Чоловік"
                    ? p.BirthDate.AddYears(60)
                    : p.BirthDate.AddYears(55);

                
                return (DateTime.Now - retirementDate).TotalDays / 365.25 > 5;
            });

            if (filtered.Count == 0)
                ResultText.Text = "Немає пенсіонерів, які на пенсії понад 5 років.";
            else
            {
                ResultText.Text = "Пенсіонери на пенсії понад 5 років:\n\n";
                foreach (var p in filtered)
                {
                    ResultText.Text +=
                        $"{p.LastName} {p.FirstName} — на пенсії з {(p.Gender == "Чоловік" ? p.BirthDate.AddYears(60).ToShortDateString() : p.BirthDate.AddYears(55).ToShortDateString())}\n";
                }
            }

            SaveButton.IsEnabled = filtered.Count > 0; 
        }

        
        private void SaveButton_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            string outputPath = "OutputData.txt";
            using (StreamWriter sw = new StreamWriter(outputPath))
            {
                foreach (var p in filtered)
                {
                    DateTime retirementDate = p.Gender == "Чоловік"
                        ? p.BirthDate.AddYears(60)
                        : p.BirthDate.AddYears(55);

                    sw.WriteLine($"{p.LastName};{p.FirstName};{retirementDate.ToShortDateString()}");
                }
            }

            ResultText.Text += "\n\nРезультат збережено у OutputData.txt";
        }
    }
}