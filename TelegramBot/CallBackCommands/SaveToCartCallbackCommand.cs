using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Telegram.Bot;
using Telegram.Bot.Types;

namespace Shoes_Telegram_bot_WpfApp.TelegramBot.CallBackCommands
{
    public class SaveToCartCallbackCommand : ICallbackCommand
    {
        private readonly ButtonFactory _buttonFactory;
        public SaveToCartCallbackCommand(ButtonFactory buttonFactory)
        {
            _buttonFactory = buttonFactory;
        }
        public async Task ExecuteAsync(ITelegramBotClient botClient, CallbackQuery callbackQuery, UserState userState, string data)
        {
            await botClient.AnswerCallbackQueryAsync(callbackQuery.Id);
            if (data == null)
            {
                return; // Если нет данных, выходим.
            }
            long chatId = callbackQuery.Message!.Chat.Id;           
            var mesId = MessageIdStorage.GetIds(data);
            if (mesId.IsSaveToCartShoe)
            {
                mesId.IsSaveToCartShoe = false;
            }
            else
            {
                mesId.IsSaveToCartShoe = true;
                MessageIdStorage.Cart.Add(data, mesId);
            }
           
            await _buttonFactory.UpdateKeepDeleteSingleSearchResultButton(botClient,chatId,mesId.ButtonsId, data);
        }
    }
}
