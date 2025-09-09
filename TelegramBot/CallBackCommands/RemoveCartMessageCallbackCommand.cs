using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Telegram.Bot;
using Telegram.Bot.Types;

namespace Shoes_Telegram_bot_WpfApp.TelegramBot.CallBackCommands
{
    internal class RemoveCartMessageCallbackCommand : ICallbackCommand
    {
        public async Task ExecuteAsync(ITelegramBotClient botClient, CallbackQuery callbackQuery, UserState userState, string data)
        {
            await botClient.AnswerCallbackQueryAsync(callbackQuery.Id);
           await MessageIdStorage.DeleteCartItemMessageByKeyAsync(botClient, callbackQuery.Message!.Chat.Id, data);
            MessageIdStorage.Cart.Remove(data);
        }
    }
}
