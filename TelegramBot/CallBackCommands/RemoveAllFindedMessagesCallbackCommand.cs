using Shoes_Telegram_bot_WpfApp.Help;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Telegram.Bot;
using Telegram.Bot.Types;

namespace Shoes_Telegram_bot_WpfApp.TelegramBot.CallBackCommands
{
    public class RemoveAllFindedMessagesCallbackCommand : ICallbackCommand
    {
        public async Task ExecuteAsync(ITelegramBotClient botClient, CallbackQuery callbackQuery, UserState userState, string data)
        {
            await botClient.AnswerCallbackQueryAsync(callbackQuery.Id);
            try
            {
                await MessageIdStorage.DeleteAllMessagesAsync(botClient, callbackQuery.Message!.Chat.Id);
                await botClient.DeleteMessageAsync(callbackQuery.Message!.Chat.Id, MessageIdStorage.AllFindedMessagesButtonId);
                MessageIdStorage.AllFindedMessagesButtonId = -1;
            }
            catch (Exception ex)
            {
                await MyLogger.LogErrorAsync(ex);
            }           
        }
    }
}
