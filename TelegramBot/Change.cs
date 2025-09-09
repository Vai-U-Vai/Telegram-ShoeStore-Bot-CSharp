using Shoes_Telegram_bot_WpfApp.Help;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Telegram.Bot;
using Telegram.Bot.Exceptions;
using Telegram.Bot.Types;
using static System.Net.Mime.MediaTypeNames;

namespace Shoes_Telegram_bot_WpfApp.TelegramBot
{
    public delegate void UpdateMessageId(int id, string text);
    public delegate void UpdateErrorMessageId(int id);

    public static class Change
    {
        public static async Task Message(ITelegramBotClient botClient, ChatId chatId,string existingMessageText, string textToSend, UpdateMessageId updateMethod)
        {
            try
            {
              
                if (existingMessageText != textToSend)
                {
                    var sentMessage = await botClient.EditMessageTextAsync(
                        chatId: chatId,
                        messageId: MessageIdStorage.InfoMessageId,
                        text: textToSend
                    );
                    updateMethod(sentMessage.MessageId, textToSend); 
                }
                else
                {
                    await botClient.DeleteMessageAsync(
                        chatId: chatId,
                        messageId: MessageIdStorage.InfoMessageId
                    );
                    var sentMessage = await botClient.SendTextMessageAsync(
                        chatId: chatId,
                        text: textToSend
                    );
                    updateMethod(sentMessage.MessageId, textToSend); 
                }
            }
            catch (ApiRequestException ex) when (ex.Message.Contains("message to edit not found"))
            {
                await MyLogger.LogErrorAsync(ex);
                var mes = await botClient.SendTextMessageAsync(
                chatId: chatId,
                text: textToSend
                    );
                MessageIdStorage.InfoMessageId = mes.MessageId;
            }
            catch (Exception ex)
            {
              await  MyLogger.LogErrorAsync(ex);
            }
        }

        public static async Task WhithDelete(ITelegramBotClient botClient, ChatId chatId,int messageId, string text, UpdateErrorMessageId updateMethod)
        {
            try
            {
                await botClient.DeleteMessageAsync(chatId, messageId);
                var mes = await botClient.SendTextMessageAsync(chatId, text);
                updateMethod(mes.MessageId);
            }
            catch(Exception ex)
            {
               await MyLogger.LogErrorAsync(ex);
            }
        }
    }
}
