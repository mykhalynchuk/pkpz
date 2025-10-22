using Avalonia.Controls;
using Avalonia.Interactivity;
using System;
using System.Text;
using System.Collections.Generic;

namespace lab6_task2
{
    public partial class MainWindow : Window
    {
        private IPerson? _currentPerson;
        private IEnterprise? _currentEnterprise;
        private readonly List<IPerson> _people = new();

        public MainWindow()
        {
            InitializeComponent();
            UpdateParamLabel();
        }

        private void RoleRadio_Checked(object? sender, RoutedEventArgs e)
        {
            UpdateParamLabel();
        }

        private void UpdateParamLabel()
        {
            if (LawyerRadio.IsChecked == true)
                ParamLabel.Text = "Досвід (роки):";
            else
                ParamLabel.Text = "Кількість проєктів:";
        }

        private void CreateBtn_Click(object sender, RoutedEventArgs e)
        {
            string name = NameTextBox.Text?.Trim() ?? "";
            string ageStr = AgeTextBox.Text?.Trim() ?? "";
            string company = CompanyTextBox.Text?.Trim() ?? "";
            string paramStr = ParamTextBox.Text?.Trim() ?? "";

            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(ageStr) || string.IsNullOrEmpty(company) || string.IsNullOrEmpty(paramStr))
            {
                OutputBox.Text = "Помилка: заповніть усі поля.";
                return;
            }

            if (!int.TryParse(ageStr, out int age) || age <= 0)
            {
                OutputBox.Text = "Помилка: Вік має бути позитивним цілим числом.";
                return;
            }

            if (!int.TryParse(paramStr, out int param) || param < 0)
            {
                OutputBox.Text = "Помилка: Параметр має бути невід'ємним цілим числом.";
                return;
            }

            if (LawyerRadio.IsChecked == true)
            {
                var l = new Lawyer(name, age, company, param);
                _currentPerson = l;
                _currentEnterprise = l;
                _people.Add(l);
                OutputBox.Text = $"Створено Юриста: {name}";
            }
            else
            {
                var eng = new Engineer(name, age, company, param);
                _currentPerson = eng;
                _currentEnterprise = eng;
                _people.Add(eng);
                OutputBox.Text = $"Створено Інженера: {name}";
            }

            ShowBtn.IsEnabled = true;
            RunBtn.IsEnabled = true;
            RefreshList();
        }

        private void ShowBtn_Click(object sender, RoutedEventArgs e)
        {
            if (_currentPerson == null || _currentEnterprise == null)
            {
                OutputBox.Text = "Спочатку створіть екземпляр.";
                return;
            }

            var sb = new StringBuilder();
            sb.AppendLine("=== Інформація через інтерфейси ===");
            sb.AppendLine(_currentPerson.GetPersonalInfo());
            sb.AppendLine(_currentPerson.Work());
            sb.AppendLine(_currentEnterprise.GetCompanyInfo());
            sb.AppendLine(_currentEnterprise.PerformDuty());

            OutputBox.Text = sb.ToString();
        }

        private void RunBtn_Click(object sender, RoutedEventArgs e)
        {
            if (_currentPerson == null)
            {
                OutputBox.Text = "Спочатку створіть екземпляр.";
                return;
            }

            var sb = new StringBuilder();
            sb.AppendLine("=== Результати унікальних дій ===");

            if (_currentPerson is Lawyer l)
            {
                sb.AppendLine(l.PrepareCase());
                sb.AppendLine(l.GiveLegalAdvice());
            }
            else if (_currentPerson is Engineer eng)
            {
                sb.AppendLine(eng.DesignSystem());
                sb.AppendLine(eng.RunSimulation());
            }

            OutputBox.Text = sb.ToString();
        }

        private void ClearBtn_Click(object sender, RoutedEventArgs e)
        {
            NameTextBox.Text = "";
            AgeTextBox.Text = "";
            CompanyTextBox.Text = "";
            ParamTextBox.Text = "";
            OutputBox.Text = "";
            _currentPerson = null;
            _currentEnterprise = null;
            ShowBtn.IsEnabled = false;
            RunBtn.IsEnabled = false;
        }

        private void RefreshList()
        {
            PeopleListBox.ItemsSource = null;
            PeopleListBox.ItemsSource = _people;
        }
    }
}
