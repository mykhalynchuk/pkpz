using System.Collections.Generic;
using System.Net;
using Avalonia.Controls;
using System;
using System.IO;
using FootballApp.Models;

namespace PractFile;

public partial class MainWindow : Window
{
    private List<Footballer> footbollers = new List<Footballer>();
    private List<Footballer> filtered = new List<Footballer>();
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
            ResultText.Text = "Файл InputData.txt не знайденно!";
            return;
        }

        string[] lines = File.ReadAllLines(inputPath);
        footbollers.Clear();

        foreach (var line in lines)
        {
            string[] parts = line.Split(';');
            if (parts.Length < 14) continue;


            footbollers.Add(new Footballer
            {
                LastName = parts[0],
                FirstName = parts[1],
                Patronymic = parts[2],
                Nationality = parts[3],
                Height = int.Parse(parts[4]),
                Weight = int.Parse(parts[5]),
                BirthDate = new DateTime(int.Parse(parts[6]), int.Parse(parts[7]), int.Parse(parts[8])),
                Phone = parts[9],
                Team = parts[10],
                Number = int.Parse(parts[11]),
                Position = parts[12],
                Goals = int.Parse(parts[13]),
                Matches = int.Parse(parts[14])
            });
        }

        ResultText.Text = $"Прочитанно {footbollers.Count} футболістів.";
        ProcessButton.IsEnabled = true;

    }

    private void ProcessButton_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        filtered = footbollers.FindAll(f => f.Matches > 50);
        if (filtered.Count == 0)
            ResultText.Text = "Немає футболістів із понад 50 матчів.";
        else
        {
            ResultText.Text = "Футболісти з понад 50 матчами :\n\n";
            foreach (var f in filtered)
            {
                ResultText.Text += $"{f.FirstName} ({f.Team}) - {f.Matches} матчів\n";
            }
        }
        SaveButton.IsEnabled = filtered.Count > 0;
    }

    private void SaveButton_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        string outputPath = "OutputData.txt";
        using (StreamWriter sw = new StreamWriter(outputPath))
        {
            foreach (var f in filtered)
            {
                sw.WriteLine($"{f.LastName};{f.FirstName};{f.Team}; {f.Matches}");
            }
        }

        ResultText.Text += "\\ Результат збережено у OutputData.txt";
    }
}
