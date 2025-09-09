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
    internal class KeepCallbackCommand : ICallbackCommand
    {
        private ButtonFactory _buttonFactory;
        public KeepCallbackCommand(ButtonFactory buttonFactory)
        {
            _buttonFactory = buttonFactory;
        }
        public async Task ExecuteAsync(ITelegramBotClient botClient, CallbackQuery callbackQuery, UserState userState, string data)
        {
            // Обязательно отвечаем на запрос, чтобы кнопки не "зависали".
            await botClient.AnswerCallbackQueryAsync(callbackQuery.Id);
            if (callbackQuery.Data == null)
            {
                return; // Если нет данных, выходим.
            }

            long chatId = callbackQuery.Message!.Chat.Id;
            string[] callbackDataParts = callbackQuery.Data.Split(':');
            string action = callbackDataParts[0];
            string key = callbackDataParts.Length > 1 ? callbackDataParts[1] : "";
            var mesId = MessageIdStorage.GetIds(key);

                    // Логика для кнопки "Оставить"
                    if (mesId.IsKeeped)
                    {
                        mesId.IsKeeped = false;
                    }
                    else
                    {
                        mesId.IsKeeped = true;
                    }
                    await _buttonFactory.UpdateKeepDeleteSingleSearchResultButton(botClient, chatId, (int)mesId.ButtonsId!, key);  
        }
    }
}
