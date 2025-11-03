using System;
using System.Threading.Tasks;
using System.Windows;
using Logger.Core.Infrastructure;

namespace LogAnalyzer.Wpf
{
    public partial class App : Application
    {
        public static Logger.Core.Infrastructure.Logger AppLogger { get; private set; }

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            AppLogger = (Logger.Core.Infrastructure.Logger)LoggerFactory.CreateDefault("LogAnalyzer", appVersion: "1.0.0");
            AppLogger.Info("Приложение запущено");

            this.DispatcherUnhandledException += (s, exArgs) =>
            {
                AppLogger.Critical("DispatcherUnhandledException", exArgs.Exception);
                exArgs.Handled = true;
                MessageBox.Show("Произошла непредвиденная ошибка. Подробности записаны в лог.");
            };

            AppDomain.CurrentDomain.UnhandledException += (s, exArgs2) =>
            {
                var ex = exArgs2.ExceptionObject as Exception;
                AppLogger.Critical("AppDomain.UnhandledException", ex);
            };

            TaskScheduler.UnobservedTaskException += (s, exArgs3) =>
            {
                AppLogger.Error("TaskScheduler.UnobservedTaskException", exArgs3.Exception);
                exArgs3.SetObserved();
            };

            // ✅ Запускаем главное окно анализатора логов
            var mainWindow = new Views.MainView
            {
                DataContext = new ViewModels.MainViewModel()
            };
            mainWindow.Show();
        }
    }
}
