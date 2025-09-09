using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Telegram.Bot;
using Telegram.Bot.Types;

namespace Shoes_Telegram_bot_WpfApp.TelegramBot.CallBackCommands
{
    public class ShowParametrs : ICallbackCommand
    {
        public async Task ExecuteAsync(ITelegramBotClient botClient, CallbackQuery callbackQuery, UserState userState, string? data)
        {
            await botClient.AnswerCallbackQueryAsync(callbackQuery.Id);
            if (MessageIdStorage.InfoMessageId != -1)
            {
                
                await Change.Message(botClient, callbackQuery.Message!.Chat.Id, MessageInfo.Text, userState.ToString(), (id, text) =>
                {
                    MessageIdStorage.InfoMessageId = id;
                    MessageInfo.Text = text;
                    });
            }
            else
            {
                var currentText = userState.ToString();
                var message = await botClient.SendTextMessageAsync(
                     chatId: callbackQuery.Message!.Chat.Id,
                     text: currentText
                     );
                MessageIdStorage.InfoMessageId = message.MessageId;
                MessageInfo.Text = currentText;
            }
        }
    }
}
