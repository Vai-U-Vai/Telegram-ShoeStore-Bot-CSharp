using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Windows.Controls;


namespace Shoes_Telegram_bot_WpfApp.Utils
{
    public class ImageHelper
    {
        public static async Task<Stream> LoadImageAsync(string imagePath)
        {
            try
            {
                // Проверяем существование файла
                if (!File.Exists(imagePath))
                {
                    Console.WriteLine("Файл с изображением не найден.");
                    return null;
                }

                // Открываем файл изображения
                using (FileStream fileStream = new FileStream(imagePath, FileMode.Open, FileAccess.Read))
                {
                    // Создаем MemoryStream для передачи изображения
                    MemoryStream memoryStream = new MemoryStream();
                    await fileStream.CopyToAsync(memoryStream);
                    memoryStream.Seek(0, SeekOrigin.Begin); // Сбрасываем позицию потока
                    return memoryStream;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при загрузке изображения: {ex.Message}");
                return null;
            }
        }

        public static async Task<string> SaveImageAsync(Stream imageStream, string outputPath, ImageFormat format)
        {
            try
            {
                return await Task.Run(() =>
                {
                    using (System.Drawing.Image image = System.Drawing.Image.FromStream(imageStream))
                    {
                        image.Save(outputPath, format);
                        return outputPath;
                    }
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при сохранении изображения: {ex.Message}");
                return null;
            }
        }
    }
}
