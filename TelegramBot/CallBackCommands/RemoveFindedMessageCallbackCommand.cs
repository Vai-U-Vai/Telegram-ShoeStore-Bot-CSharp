using Microsoft.VisualBasic;
using Shoes_Telegram_bot_WpfApp.Comands;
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
    public class RemoveFindedMessageCallbackCommand : ICallbackCommand
    {
       
        async Task ICallbackCommand.ExecuteAsync(ITelegramBotClient botClient, CallbackQuery callbackQuery, UserState userState, string data)
        {
            await botClient.AnswerCallbackQueryAsync(callbackQuery.Id);
            string[] callbackDataParts = callbackQuery.Data!.Split(':');
            string action = callbackDataParts[0];
            string key = callbackDataParts[1];



            var mesIds = MessageIdStorage.GetIds(key);
            try
            {
                if (mesIds.PhotoId != -1)
                {
                    await botClient.DeleteMessageAsync(callbackQuery.Message!.Chat.Id, mesIds.PhotoId);
                }

                if (mesIds.DiscriptionId.HasValue)
                {
                    await botClient.DeleteMessageAsync(callbackQuery.Message!.Chat.Id, mesIds.DiscriptionId.Value);
                }

                if (mesIds.ButtonsId != -1)
                {
                    await botClient.DeleteMessageAsync(callbackQuery.Message!.Chat.Id, mesIds.ButtonsId);
                }
                // Если сообщений меньше единицы либо одна, то удаляем кнопки с управлением всех удалений
                if (MessageIdStorage.StoreCount <= 1 && MessageIdStorage.AllFindedMessagesButtonId != -1)
                {
                    await botClient.DeleteMessageAsync(callbackQuery.Message!.Chat.Id, MessageIdStorage.AllFindedMessagesButtonId);
                    MessageIdStorage.AllFindedMessagesButtonId = -1;
                }
                // Удаляем информацию из MessageIdStorage
                MessageIdStorage.RemoveId(key);
            }catch(Exception ex)
            {
              await  MyLogger.LogErrorAsync(ex);
            }
        }
    }
}
