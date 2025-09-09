using Shoes_Telegram_bot_WpfApp.ShoesStorage;
using Shoes_Telegram_bot_WpfApp.Structure;
using System.IO;
using System.Text;
using Telegram.Bot.Types;
using File = System.IO.File;

namespace Shoes_Telegram_bot_WpfApp.Comands
{
    internal class GetAllShoesCommand : ICommand
    {
        private readonly IProductService<Shoes> _shoesService;
        private readonly Func<Message, string, Stream?, string?, Task> _sendMessage;   

        public GetAllShoesCommand(IProductService<Shoes> shoesService, Func<Message, string, Stream?, string?, Task> sendMessage)
        {
            _shoesService = shoesService;
            _sendMessage = sendMessage;            
        }

        public async Task ExecuteAsync(Message message)
        {
            var shoesList = await _shoesService.GetAllAsync();
            StringBuilder messageBuilder = new StringBuilder();
            messageBuilder.AppendLine("Список доступной обуви:");
            foreach (var shoes in shoesList)
            {
                messageBuilder.AppendLine($"{shoes.Name}, {shoes.Gender}, {shoes.Season}");               
            }
            string picturesFolderPath = "Shoes_Pictures";
            string imagePath = Path.Combine(picturesFolderPath, "12345.jpg");

            if (File.Exists(imagePath))
            {
                using (var stream = new FileStream(imagePath, FileMode.Open, FileAccess.Read))
                {
                    await _sendMessage(message, messageBuilder.ToString(), stream, null);
                }
            }
            else
            {
                await _sendMessage(message, messageBuilder.ToString(), null, null);
            }
        }
    }
}