using Avalonia.Controls;
using Avalonia.Interactivity;
using System;
using System.Text;
using System.Linq;

namespace Lab3Task3;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void OnDeleteChars(object? sender, RoutedEventArgs e)
    {
        string input = InputBox.Text ?? "";
        char[] chars = input.ToCharArray();
        string result = new string(chars.Distinct().ToArray());
        

       OutputText.Text = result;

    }
}