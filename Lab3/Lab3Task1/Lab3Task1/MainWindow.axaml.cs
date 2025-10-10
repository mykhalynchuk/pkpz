using Avalonia.Controls;
using Avalonia.Interactivity;
using System;
using System.Text;

namespace Lab3Task1;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void OnShowChars(object? sender, RoutedEventArgs e)
    {
        string input = InputBox.Text ?? "";
        char[] chars = input.ToCharArray();

        int counter = 0;
        for (int i = 0; i < chars.Length; i++)
        {
            if (chars[i] == '@') counter++;
            
        }

        OutputText.Text = counter.ToString();



    }
}