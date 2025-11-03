using Logger.Core.Infrastructure;
using System;

namespace Logger.TestApp
{
    class Program
    {
        static void Main()
        {
            var logger = LoggerFactory.CreateDefault("TestApp", "1.0.0");

            logger.Trace("Приложение запущено");
            logger.Info("Загрузка данных завершена успешно");
            logger.Warn("Подключение нестабильно");
            logger.Error("Ошибка при чтении файла", new Exception("File not found"));
            logger.Critical("Критическая ошибка", new InvalidOperationException("Fatal failure"));

            Console.WriteLine("✅ Тестовые логи созданы. Проверь папку logs.");
        }
    }
}
