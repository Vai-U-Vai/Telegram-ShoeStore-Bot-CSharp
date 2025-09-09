using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Telegram.Bot.Types;
using Telegram.Bot;
using System.IO;
using Shoes_Telegram_bot_WpfApp.TelegramBot;

namespace Shoes_Telegram_bot_WpfApp.Comands
{
    internal class StartCommand : ICommand
    {
        private readonly ButtonFactory _buttonFactory;
        private readonly ITelegramBotClient _bottClient;
        private readonly Func<Message, string,Stream?, string?, Task> _sendMessage;
        public StartCommand(Func<Message, string, Stream?, string?, Task> sendMessage, ButtonFactory buttonFactory, ITelegramBotClient botClient)
        {
            _bottClient = botClient;
            _buttonFactory = buttonFactory;
            _sendMessage = sendMessage;
        }

        public async Task ExecuteAsync(Message message)
        {
            Stream? photoStream = null; // Поток изображения, может быть null
            string? photoUrl = null; // URL изображения, может быть null
            await _sendMessage.Invoke(message, "Привет! Я бот, который поможет вам с выбором обуви", photoStream, photoUrl);
            await _buttonFactory.SendMainMenuAsync(_bottClient, message.Chat.Id);

        }

    }
}
