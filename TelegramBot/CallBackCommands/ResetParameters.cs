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
    internal class ResetParameters : ICallbackCommand
    {
        public async Task ExecuteAsync(ITelegramBotClient botClient, CallbackQuery callbackQuery, UserState userState, string data)
        {
            await botClient.AnswerCallbackQueryAsync(callbackQuery.Id);
            userState.Reset();
            if(MessageIdStorage.SearchMenuIItemId != -1)
            {
                try
                {
                await botClient.DeleteMessageAsync(callbackQuery.Message!.Chat.Id, MessageIdStorage.SearchMenuIItemId);
                    MessageIdStorage.SearchMenuIItemId = -1;
                }catch(Exception ex)
                {
                    await MyLogger.LogErrorAsync(ex);
                }
            }
            if (MessageIdStorage.InfoMessageId != -1)
            {
                await Change.Message(botClient,callbackQuery.Message!.Chat.Id, MessageInfo.Text, MessageInfo.SEARCH_PARAMETERS_CLEARED, (id,text) =>
                {
                    MessageIdStorage.InfoMessageId = id;
                    MessageInfo.Text = text;
                });
            }
            else
            {
                var message = await botClient.SendTextMessageAsync(
               chatId: callbackQuery.Message!.Chat.Id,
               text: MessageInfo.SEARCH_PARAMETERS_CLEARED
               );
                MessageIdStorage.InfoMessageId = message.MessageId;
                MessageInfo.Text = MessageInfo.SEARCH_PARAMETERS_CLEARED;
            }
        }
    }
}
