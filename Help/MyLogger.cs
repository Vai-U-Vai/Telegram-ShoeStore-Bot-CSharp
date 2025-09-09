using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shoes_Telegram_bot_WpfApp.Help
{
    public static class MyLogger
    {
        public static async Task LogErrorAsync(Exception ex)
        {
            try
            {
                // Определение пути к файлу журнала
                string logFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "errorLog.txt");

                // Создание сообщения об ошибке
                string errorMessage = $"Время: {DateTime.Now}\nОшибка: {ex.Message}\nStackTrace: {ex.StackTrace}\n\n";

                // Запись сообщения об ошибке в файл
                await File.AppendAllTextAsync(logFilePath, errorMessage);
            }catch (Exception)
            {
                // Логирование ошибки в лог-файле не должно мешать основной работе
            }
        }
        public static async Task LogInfoAsync(string message)
        {
            string logFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "errorLog.txt");
            try
            {
                string logMessage = $"INFO: {DateTime.Now}: {message}{Environment.NewLine}";
                await File.AppendAllTextAsync(logFilePath, logMessage);
            }
            catch (Exception ex)
            {
                // Если логирование не удалось, можно зафиксировать ошибку где-то еще
                Console.WriteLine($"Ошибка при логировании: {ex.Message}");
            }
        }
    }
}
