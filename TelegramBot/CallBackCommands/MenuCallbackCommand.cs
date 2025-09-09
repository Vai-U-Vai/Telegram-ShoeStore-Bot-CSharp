using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Telegram.Bot;
using Telegram.Bot.Types;

namespace Shoes_Telegram_bot_WpfApp.TelegramBot.CallBackCommands
{
    internal class MenuCallbackCommand : ICallbackCommand
    {
        private ButtonFactory _buttonFactory;
        public MenuCallbackCommand(ButtonFactory buttonFactory)
        {
            _buttonFactory = buttonFactory;
        }
        public async Task ExecuteAsync(ITelegramBotClient botClient, CallbackQuery callbackQuery, UserState userState, string data)
        {
            if (MessageIdStorage.SearchMenuIItemId != -1)
            {
                await _buttonFactory.RemoveInlineKeyboardAsync(botClient, callbackQuery.Message!.Chat.Id, MessageIdStorage.SearchMenuIItemId);
                MessageIdStorage.SearchMenuIItemId = -1;
            }
            else
            {
                await _buttonFactory.SendSearchOptionsAsync(botClient, callbackQuery.Message!.Chat.Id);
            }            
        }
    }
}
