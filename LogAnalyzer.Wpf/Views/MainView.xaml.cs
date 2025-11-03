using ControlzEx.Theming;
using LogAnalyzer.Wpf.Services;
using MahApps.Metro.Controls;
using MahApps.Metro.Theming;
using Microsoft.Win32;
using System.Linq;
using System.Windows;

namespace LogAnalyzer.Wpf.Views
{
    public partial class MainView : MetroWindow
    {
        private bool _isDark = true;

        public MainView()
        {
            InitializeComponent();
        }

        // ✅ Переключение темы (Dark/Light)
        private void ToggleTheme_Click(object sender, RoutedEventArgs e)
        {
            _isDark = !_isDark;
            var theme = _isDark ? "Dark.Blue" : "Light.Blue";
            ThemeManager.Current.ChangeTheme(Application.Current, theme);
        }

        // ✅ Открытие окна с графиком логов
        private void ShowChart_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is ViewModels.MainViewModel vm && vm.Events.Any())
            {
                var chartWindow = new ChartsView
                {
                    DataContext = new ViewModels.ChartsViewModel(vm.Events)
                };

                chartWindow.Owner = this;
                chartWindow.ShowDialog();
            }
            else
            {
                MessageBox.Show(
                    "Нет данных для построения графика.",
                    "Информация",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
        }

        // ✅ Экспорт логов в JSON
        private void ExportJson_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is ViewModels.MainViewModel vm && vm.Events.Any())
            {
                var dlg = new SaveFileDialog
                {
                    Filter = "JSON files (*.json)|*.json",
                    FileName = "logs.json"
                };

                if (dlg.ShowDialog() == true)
                {
                    var exporter = new ExportService();
                    exporter.ExportToJson(vm.Events, dlg.FileName);

                    MessageBox.Show(
                        "Экспорт в JSON завершён успешно.",
                        "Готово",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);
                }
            }
            else
            {
                MessageBox.Show(
                    "Нет данных для экспорта.",
                    "Информация",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
        }

        // ✅ Экспорт логов в CSV
        private void ExportCsv_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is ViewModels.MainViewModel vm && vm.Events.Any())
            {
                var dlg = new SaveFileDialog
                {
                    Filter = "CSV files (*.csv)|*.csv",
                    FileName = "logs.csv"
                };

                if (dlg.ShowDialog() == true)
                {
                    var exporter = new ExportService();
                    exporter.ExportToCsv(vm.Events, dlg.FileName);

                    MessageBox.Show(
                        "Экспорт в CSV завершён успешно.",
                        "Готово",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);
                }
            }
            else
            {
                MessageBox.Show(
                    "Нет данных для экспорта.",
                    "Информация",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
        }
    }
}