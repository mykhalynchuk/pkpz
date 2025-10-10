using Avalonia.Controls;
using Avalonia.Interactivity;

namespace MyAvaloniaApp
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            btnClickMe.Click += BtnClickMe_Click;
        }

        private void BtnClickMe_Click(object? sender, RoutedEventArgs e)
        {
            var dialog = new Window
            {
                Width = 200,
                Height = 100,
                Content = new TextBlock { Text = "Привіт, Avalonia!" }
            };
            dialog.ShowDialog(this);
        }
    }
}