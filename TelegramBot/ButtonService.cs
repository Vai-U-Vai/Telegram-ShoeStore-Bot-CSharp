using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Telegram.Bot.Types;
using Telegram.Bot;
using Shoes_Telegram_bot_WpfApp.ShoesStorage;
using Shoes_Telegram_bot_WpfApp.Structure;
using Shoes_Telegram_bot_WpfApp.TelegramBot.CallBackCommands;
using Microsoft.IdentityModel.Tokens;
using Microsoft.Extensions.DependencyInjection;
using Shoes_Telegram_bot_WpfApp.Help;

namespace Shoes_Telegram_bot_WpfApp.TelegramBot
{
    public class ButtonService
    {
        private readonly IProductService<Shoes> _shoesService;
        private readonly ButtonFactory _buttonFactory;
        private readonly Dictionary<string, ICallbackCommand> _commands;
        //   private ICallbackCommand _callbackCommand;
        private ITelegramBotClient _botClient;
        private ValidValuesStorage _validValues;
        // private readonly UserState _userState;
        public ButtonService(IServiceProvider sp)
        {
            _buttonFactory = sp.GetRequiredService<ButtonFactory>();
            _shoesService = sp.GetRequiredService<IProductService<Shoes>>();
            _validValues = sp.GetRequiredService<ValidValuesStorage>();
            _commands = Initialize.CallBackCommands(sp);
            _botClient = sp.GetRequiredService<ITelegramBotClient>();
            //  _userState = userState;
        }

        // Обработчик выбора пункта меню Критериев(Сезон, Пол, Название, Размер, Фирма)
        public async Task HandleCallbackQueryAsync(ITelegramBotClient botClient, CallbackQuery callbackQuery)
        {
            await botClient.AnswerCallbackQueryAsync(callbackQuery.Id);
            var userState = UserStateStorage.GetUserState(callbackQuery.Message!.Chat.Id);

            {
                if (MessageIdStorage.ErrorMessageId != -1)
                {
                    try
                    {
                        await botClient.DeleteMessageAsync(callbackQuery.Message.Chat.Id, MessageIdStorage.ErrorMessageId);
                        MessageIdStorage.ErrorMessageId = -1;
                    }
                    catch (Exception ex)
                    {
                        await MyLogger.LogErrorAsync(ex);
                    }
                }
                var separatorIndex = callbackQuery.Data!.IndexOf(':');
                var commandKey = callbackQuery.Data;
                var commandData = string.Empty;

                // Если разделитель найден, разделяем строку на ключ команды и данные
                if (separatorIndex != -1)
                {
                    commandKey = callbackQuery.Data.Substring(0, separatorIndex);
                    commandData = callbackQuery.Data.Substring(separatorIndex + 1);
                }
                if (_commands.TryGetValue(commandKey, out var command))
                {
                    await command.ExecuteAsync(botClient, callbackQuery, userState, commandData);
                }
                else
                {
                    try
                    {
                        if (MessageIdStorage.InfoMessageId != -1)
                        {
                            await Change.Message(botClient, callbackQuery.Message.Chat.Id, MessageInfo.Text, MessageInfo.UNKNOWN_COMMAND, (id, text) =>
                            {
                                MessageIdStorage.InfoMessageId = id;
                                MessageInfo.Text = text;
                            });
                        }
                        else
                        {
                            var message = await botClient.SendTextMessageAsync(
                                      chatId: callbackQuery.Message.Chat.Id,
                                      text: $"{MessageInfo.UNKNOWN_COMMAND} : {commandKey}"
                                  );
                            MessageIdStorage.InfoMessageId = message.MessageId;
                            MessageInfo.Text = $"{MessageInfo.UNKNOWN_COMMAND} : {commandKey}";
                        }
                    }
                    catch (Exception ex)
                    {
                        await MyLogger.LogErrorAsync(ex);
                    }
                }
            }
        }
        private async Task RemoveAllUnnecessary(ITelegramBotClient botClient, Message message)
        {
            if (MessageIdStorage.ErrorMessageId != -1)
            {
                try
                {
                    await botClient.DeleteMessageAsync(message.Chat.Id, MessageIdStorage.ErrorMessageId);
                    MessageIdStorage.ErrorMessageId = -1;
                }
                catch (Exception ex)
                {
                    await MyLogger.LogErrorAsync(ex);
                }
            }
            try
            {
                if (MessageIdStorage.CommandMessageId != -1)
                {
                    await botClient.DeleteMessageAsync(message.Chat.Id, MessageIdStorage.CommandMessageId);
                    MessageIdStorage.CommandMessageId = -1;
                }
            }
            catch (Exception ex)
            {
                await MyLogger.LogErrorAsync(ex);
            }
            try
            {
                if (MessageIdStorage.InfoMessageId != -1)
                {
                    await botClient.DeleteMessageAsync(message.Chat.Id, MessageIdStorage.InfoMessageId);
                    MessageIdStorage.InfoMessageId = -1;
                }
            }
            catch (Exception ex)
            {
                await MyLogger.LogErrorAsync(ex);
            }
            try
            {
                if (MessageIdStorage.IsSaveToCartMenuSent)
                {
                    await MessageIdStorage.DeleteCartMessageAsync(botClient, message.Chat.Id);
                    MessageIdStorage.IsSaveToCartMenuSent = false;
                }
            }
            catch (Exception ex)
            {
                await MyLogger.LogErrorAsync(ex);
            }
            try
            {
                if(MessageIdStorage.MainSearchMenuId != -1)
                {
                    await botClient.DeleteMessageAsync(
                    chatId: message.Chat.Id,
                    messageId: MessageIdStorage.MainSearchMenuId
                );
                    MessageIdStorage.MainSearchMenuId = -1;
                }
            }
            catch (Exception ex)
            {
                await MyLogger.LogErrorAsync(ex);
            }
            try
            {
                if(MessageIdStorage.SearchMenuIItemId != -1)
                {
                    await botClient.DeleteMessageAsync(
                    chatId: message.Chat.Id,
                    messageId: MessageIdStorage.SearchMenuIItemId
                );
                    MessageIdStorage.SearchMenuIItemId = -1;
                }
            }
            catch (Exception ex)
            {
                await MyLogger.LogErrorAsync(ex);
            }
            if(MessageIdStorage.StoreCount != 0)
            {
                await MessageIdStorage.DeleteAllMessagesAsync(botClient, message.Chat.Id);
                await botClient.DeleteMessageAsync(message.Chat.Id, MessageIdStorage.AllFindedMessagesButtonId);
                MessageIdStorage.AllFindedMessagesButtonId = -1;
            }
        }
        // Обработчик выпадающего меню
        public async Task HandleMainMenuAsync(ITelegramBotClient botClient, Message message)
        {
            MessageIdStorage.CommandMessageId = message.MessageId;
            await RemoveAllUnnecessary(botClient, message);

            switch (message.Text)
            {
                case "Поиск":
                    await _buttonFactory.SendSearchOptionsAsync(botClient, message.Chat.Id);
                    break;
                case "Корзина":
                    await _buttonFactory.SendCart(botClient, message.Chat.Id);
                    break;
                case "Акции":
                    // Обработка запроса на акции
                    await botClient.SendTextMessageAsync(message.Chat.Id, "Здесь будут показаны текущие акции.");
                    break;
                case "Инфо":
                    // Обработка запроса на информацию
                    await botClient.SendTextMessageAsync(message.Chat.Id, "Здесь будет предоставлена информация о боте.");
                    break;
            }
        }
    }

}
