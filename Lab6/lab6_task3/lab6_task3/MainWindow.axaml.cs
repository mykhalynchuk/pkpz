using Avalonia.Controls;
using Avalonia.Interactivity;
using lab6_task3.Models;
using System;
using System.Globalization;
using System.Text;

namespace lab6_task3
{
    public partial class MainWindow : Window
    {
        private readonly FurnitureCollection _collection = new FurnitureCollection();

        public MainWindow()
        {
            InitializeComponent();
        }

        private void AddBtn_Click(object sender, RoutedEventArgs e)
        {
            if (!TryReadFurnitureFromInputs(out Furniture f, out string error))
            {
                OutputBox.Text = "Помилка: " + error;
                return;
            }

            _collection.Add(f);
            OutputBox.Text = $"Додано: {f.Name}";
            RefreshListBox(_collection);
        }

        private void ClearInputsBtn_Click(object sender, RoutedEventArgs e)
        {
            NameTextBox.Text = "";
            PriceTextBox.Text = "";
            LengthTextBox.Text = "";
            WidthTextBox.Text = "";
            HeightTextBox.Text = "";
        }

        private void SortByPriceBtn_Click(object sender, RoutedEventArgs e)
        {
            var list = _collection.AsList();
            list.Sort(); 
            list.Reverse(); 

            OutputBox.Text = "Список відсортовано за ціною (IComparable, спадання).";
            RefreshListBox(_collection);
        }

        private void SortByMultiBtn_Click(object sender, RoutedEventArgs e)
        {
            var list = _collection.AsList();
            var comparer = new FurnitureComparer(ascending: true);
            list.Sort(comparer);
            list.Reverse(); 

            OutputBox.Text = "Список відсортовано за кількома критеріями (ціна → об'єм → площа).";
            RefreshListBox(_collection);
        }

        private void ShowAllBtn_Click(object sender, RoutedEventArgs e)
        {
            
            var sb = new StringBuilder();
            sb.AppendLine("=== Усі меблі ===");
            foreach (var f in _collection) 
            {
                sb.AppendLine(f.ToString());
            }

            OutputBox.Text = sb.ToString();
            RefreshListBox(_collection);
        }

        private void ClearListBtn_Click(object sender, RoutedEventArgs e)
        {
            _collection.AsList().Clear();
            FurnitureListBox.ItemsSource = null;
            OutputBox.Text = "Список меблів очищено.";
        }

        
        private bool TryReadFurnitureFromInputs(out Furniture furniture, out string error)
        {
            furniture = null;
            error = null;

            string name = NameTextBox.Text?.Trim();
            if (string.IsNullOrWhiteSpace(name))
            {
                error = "Вкажіть назву меблів.";
                return false;
            }

            string priceText = PriceTextBox.Text?.Trim();

           
            if (name.Trim().Equals("тумбочка", StringComparison.OrdinalIgnoreCase))
            {
                
                if (!double.TryParse(LengthTextBox.Text?.Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out double length))
                {
                    error = "Довжина має бути числом.";
                    return false;
                }

                if (!double.TryParse(WidthTextBox.Text?.Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out double width))
                {
                    error = "Ширина має бути числом.";
                    return false;
                }

                if (!double.TryParse(HeightTextBox.Text?.Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out double height))
                {
                    error = "Висота має бути числом.";
                    return false;
                }

                furniture = Furniture.CreateInfinite(name, length, width, height);
                return true;
            }

            
            if (!decimal.TryParse(priceText, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal price))
            {
                error = "Ціна має бути числом (наприклад 199.99).";
                return false;
            }

            if (!double.TryParse(LengthTextBox.Text?.Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out double length2))
            {
                error = "Довжина має бути числом.";
                return false;
            }

            if (!double.TryParse(WidthTextBox.Text?.Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out double width2))
            {
                error = "Ширина має бути числом.";
                return false;
            }

            if (!double.TryParse(HeightTextBox.Text?.Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out double height2))
            {
                error = "Висота має бути числом.";
                return false;
            }

            furniture = new Furniture(name, price, length2, width2, height2);
            return true;
        }

        private void RefreshListBox(FurnitureCollection collection)
        {
            
            FurnitureListBox.ItemsSource = null;
            FurnitureListBox.ItemsSource = collection.AsList();
        }
    }
}
