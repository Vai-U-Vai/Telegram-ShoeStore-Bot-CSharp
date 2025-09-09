using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Shoes_Telegram_bot_WpfApp.ShoesStorage;
using Shoes_Telegram_bot_WpfApp.Structure;
using Shoes_Telegram_bot_WpfApp.TelegramBot;
using Telegram.Bot;
using Telegram.Bot.Types;

namespace Shoes_Telegram_bot_WpfApp.Comands
{
    // Класс, который получает запросы и выбирает соответствующую команду для выполнения
    public class CommandInvoker
    {
        private readonly ButtonFactory _buttonFactory;
        private readonly ITelegramBotClient _bottClient;
        private readonly Dictionary<string, ICommand> _commands;
        private readonly Func<Message, string, Stream, string?, Task> _sendMessage;
        private readonly IProductService<Shoes> _shoesService;
        public CommandInvoker(IProductService<Shoes> shoesService, Func<Message, string, Stream, string?, Task> sendMessage, Dictionary<string, ICommand> commands, ButtonFactory buttonFactory, ITelegramBotClient bottClient)
        {
            _bottClient = bottClient;
            _buttonFactory = buttonFactory;
            _commands = commands;
            _sendMessage = sendMessage;
            _shoesService = shoesService;
            RegisterCommands();
        }

        public void RegisterCommand(string commandName, ICommand command)
        {
            _commands[commandName] = command;
        }

        public async Task ExecuteCommandAsync(string commandName, Message message)
        {
            if (_commands.ContainsKey(commandName))
            {
                await _commands[commandName].ExecuteAsync(message);
            }
        }
        private void RegisterCommands()
        {
            RegisterCommand("/start", new StartCommand(_sendMessage!, _buttonFactory, _bottClient));
            RegisterCommand("/getall", new GetAllShoesCommand(_shoesService, _sendMessage!));
            RegisterCommand("/foto", new GetFotoCommand(_sendMessage!));
            RegisterCommand("/search", new SearchCommand(_shoesService, _sendMessage!));
        }
    }
}
