using Avalonia.Controls;
using System;

namespace lab5_task1;

public partial class MainWindow : Window
{
    private Planet planet = new Planet();

    public MainWindow()
    {
        InitializeComponent();
    }

    private void OnShowClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        try
        {
            planet.Name = NameBox.Text ?? "Unknown";
            planet.Type = TypeBox.Text ?? "Unknown";
            planet.Mass = double.Parse(MassBox.Text ?? "0");
            planet.Radius = double.Parse(RadiusBox.Text ?? "0");
            planet.DistanceFromSun = double.Parse(DistanceBox.Text ?? "0");
            planet.NumberOfMoons = int.Parse(MoonsBox.Text ?? "0");
            planet.HasLife = LifeBox.IsChecked ?? false;

            OutputText.Text = planet.GetInfo();
        }
        catch (Exception ex)
        {
            OutputText.Text = $" Помилка: {ex.Message}";
        }
    }

    private void OnSaveClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        try
        {
            planet.SaveToFile("planet.txt");
            OutputText.Text = " Дані успішно збережено у файл planet.txt";
        }
        catch (Exception ex)
        {
            OutputText.Text = $"️ Помилка збереження: {ex.Message}";
        }
    }
}