using Prakt8.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Prakt8
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private ObservableCollection<Training> _trainings = new ObservableCollection<Training>();

        public MainWindow()
        {
            InitializeComponent();
            TrainingsList.ItemsSource = _trainings;
            UpdateStatus();
        }

        private void UpdateStatus()
        {
            StatusText.Text = "Записано тренировок: " + _trainings.Count;
        }

        private void AddTraining_Click(object sender, RoutedEventArgs e)
        {
            TrainingWindow win = new TrainingWindow(null);
            win.Owner = this;
            if (win.ShowDialog() == true && win.Result != null)
            {
                _trainings.Add(win.Result);
                UpdateStatus();
            }
        }

        private void EditTraining_Click(object sender, RoutedEventArgs e)
        {
            Training selected = TrainingsList.SelectedItem as Training;
            if (selected == null)
            {
                MessageBox.Show("Выберите тренировку для изменения.", "Внимание");
                return;
            }

            TrainingWindow win = new TrainingWindow(selected.Clone());
            win.Owner = this;
            if (win.ShowDialog() == true && win.Result != null)
            {
                int index = _trainings.IndexOf(selected);
                _trainings[index] = win.Result;
                UpdateStatus();
            }
        }

        private void DeleteTraining_Click(object sender, RoutedEventArgs e)
        {
            Training selected = TrainingsList.SelectedItem as Training;
            if (selected == null)
            {
                MessageBox.Show("Выберите тренировку для удаления.", "Внимание");
                return;
            }

            if (MessageBox.Show("Удалить тренировку «" + selected.Type + "» от " + selected.DateText + "?",
                "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                _trainings.Remove(selected);
                UpdateStatus();
            }
        }
    }
}

