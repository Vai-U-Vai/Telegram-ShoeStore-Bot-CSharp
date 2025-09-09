using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Telegram.Bot;
using Telegram.Bot.Types;

namespace Shoes_Telegram_bot_WpfApp.TelegramBot.CallBackCommands
{
    public class KeepAllFindedMessagesCallbackCommand : ICallbackCommand
    {
        private readonly ButtonFactory _buttonFactory;
        public KeepAllFindedMessagesCallbackCommand(ButtonFactory buttonFactory)
        {
            _buttonFactory = buttonFactory;
        }
        public async Task ExecuteAsync(ITelegramBotClient botClient, CallbackQuery callbackQuery, UserState userState, string data)
        {
            await botClient.AnswerCallbackQueryAsync(callbackQuery.Id);
            if (callbackQuery.Data == null)
            {
                return; // Если нет данных, выходим.
            }
            if (!MessageIdStorage.IsKeepAllChecked)
            {
            MessageIdStorage.IsKeepAllChecked = true;
            }
            else
            {
                MessageIdStorage.IsKeepAllChecked = false;
            }
            MessageIdStorage.KeepAllFindedMessages();
            await _buttonFactory.UpdateAllKeepDeleteSingleSearchResultButton(botClient, callbackQuery.Message!.Chat.Id);
        }
    }
}
