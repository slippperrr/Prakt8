using Prakt8.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Prakt8
{
    /// <summary>
    /// Логика взаимодействия для TrainingWindow.xaml
    /// </summary>
    public partial class TrainingWindow : Window
    {
        private Training _training;
        private bool _isEdit;

        public Training Result { get; private set; }

        public TrainingWindow(Training existing)
        {
            InitializeComponent();

            _isEdit = existing != null;
            _training = existing != null ? existing : new Training();
            DataContext = _training;

            HeaderText.Text = _isEdit ? "Изменение тренировки" : "Новая тренировка";
            Title = HeaderText.Text;

            if (!string.IsNullOrWhiteSpace(_training.Type))
            {
                var item = TypeCombo.Items.OfType<ComboBoxItem>().FirstOrDefault(i => (string)i.Content == _training.Type);
                if (item != null) TypeCombo.SelectedItem = item;
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            // Получаем выбранный тип
            var cbi = TypeCombo.SelectedItem as ComboBoxItem;
            if (cbi != null) _training.Type = (string)cbi.Content;

            // Проверка на пустые поля
            if (string.IsNullOrWhiteSpace(DurationBox.Text))
            {
                MessageBox.Show("Введите продолжительность тренировки.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(LoadBox.Text))
            {
                MessageBox.Show("Введите нагрузку.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Проверка на число
            int minutes;
            if (!int.TryParse(DurationBox.Text.Trim(), out minutes) || minutes <= 0)
            {
                MessageBox.Show("Продолжительность должна быть положительным числом.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Проверка длины строки
            if (LoadBox.Text.Trim().Length < 3)
            {
                MessageBox.Show("Нагрузка должна содержать минимум 3 символа.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Проверка даты
            if (DatePicker.SelectedDate == null)
            {
                MessageBox.Show("Выберите дату тренировки.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (DatePicker.SelectedDate.Value.Date > DateTime.Today)
            {
                MessageBox.Show("Дата тренировки не может быть из будущего.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Сохранение данных в модель
            _training.Date = DatePicker.SelectedDate.Value;
            _training.DurationMinutes = minutes;
            _training.Load = LoadBox.Text.Trim();
            _training.Description = (DescriptionBox.Text ?? "").Trim();

            Result = _training;
            DialogResult = true;
            Close();
        }
    }
}

