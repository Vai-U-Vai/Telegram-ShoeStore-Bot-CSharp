using Shoes_Telegram_bot_WpfApp.ShoesStorage;
using Shoes_Telegram_bot_WpfApp.Structure;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Telegram.Bot.Types;

namespace Shoes_Telegram_bot_WpfApp.Comands
{
    internal class SearchCommand : ICommand
    {
        private readonly IProductService<Shoes> _shoesService;
        private readonly Func<Message, string, Stream?, string?, Task> _sendMessage;
        public SearchCommand(IProductService<Shoes> shoesService, Func<Message, string, Stream?, string?, Task> sendMessage)
        {
            _shoesService = shoesService;
            _sendMessage = sendMessage;
        }
        public async Task ExecuteAsync(Message message)
        {
            // Парсинг аргументов команды (например, название, размер, фирма)
            //    var input = message.Text.Substring("/search".Length).Trim();
            //    var parts = input.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            //    if (parts.Length < 3)
            //    {
            //        await _sendMessage(message, "Неправильный формат команды. Используйте: /search [название] [размер] [фирма]", null, null);
            //        return;
            //    }

            //    string name = parts[0];
            //    string size = parts[1];
            //    string firm = parts[2];

            //    var nameSpec = new NamesSpecification(name);
            //    var sizeSpec = new SizeSpecification(size);
            //    var firmSpec = new FirmSpecification(firm);

            //    var criteria = SpecificationFactory<Shoes>.CreateNameSizeFirmSpecification(name, size, firm);

            //    // Вызов метода поиска в ProductService
            //    var searchResults = await _shoesService.FindAsync(criteria);

            //    // Отправка результатов пользователю
            //    string resultMessage = "Результаты поиска:\n";
            //    foreach (var result in searchResults)
            //    {
            //        resultMessage += $"{result.Id}, {result.Name}, {result.Sizes}, {result.Firm}, {result.Stores}\n";
            //    }

            //    await _sendMessage(message, resultMessage, null, null);
            //}
        }
    }
}
