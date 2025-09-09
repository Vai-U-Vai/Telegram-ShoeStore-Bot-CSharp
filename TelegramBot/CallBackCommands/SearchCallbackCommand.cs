using Microsoft.EntityFrameworkCore;
using Serilog.Core;
using Shoes_Telegram_bot_WpfApp.Help;
using Shoes_Telegram_bot_WpfApp.ShoesStorage;
using Shoes_Telegram_bot_WpfApp.Structure;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using Telegram.Bot;
using Telegram.Bot.Exceptions;
using Telegram.Bot.Types;
using Telegram.Bot.Types.InputFiles;
using static Azure.Core.HttpHeader;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Shoes_Telegram_bot_WpfApp.TelegramBot.CallBackCommands
{
    public class SearchCallbackCommand : ICallbackCommand
    {
        private IProductService<Shoes> _shoesService;
        private ButtonFactory _buttonFactory;

        public SearchCallbackCommand(IProductService<Shoes> shoesService, ButtonFactory buttonFactory)
        {
            _shoesService = shoesService;
            _buttonFactory = buttonFactory;
        }
        public async Task ExecuteAsync(ITelegramBotClient botClient, CallbackQuery callbackQuery,
            UserState userState, string data)
        {
            await botClient.AnswerCallbackQueryAsync(callbackQuery.Id);
            try
            {
                if (MessageIdStorage.InfoMessageId != -1)
                {
                    await botClient.DeleteMessageAsync(callbackQuery.Message!.Chat.Id, MessageIdStorage.InfoMessageId);
                    MessageIdStorage.InfoMessageId = -1;
                }
            }
            catch (Exception ex)
            {
                await MyLogger.LogErrorAsync(ex);
            }
            // Проверяем, выбраны ли какие-либо условия
            bool noFiltersApplied = string.IsNullOrEmpty(userState.SelectedSeason) &&
                                    string.IsNullOrEmpty(userState.SelectedGender) &&
                                    string.IsNullOrEmpty(userState.SelectedSize) &&
                                    (userState.SelectedNames == null || !userState.SelectedNames.Any()) &&
                                    (userState.SelectedFirms == null || !userState.SelectedFirms.Any());

            var shoesList = await _shoesService.FindAsync(userState.SelectedSeason,
             userState.SelectedGender,
             userState.SelectedSize,
             userState.SelectedNames,
             userState.SelectedFirms
            );
            string detailedMessage = "";
            if (shoesList.Any())
            {
                try
                {
                    if (MessageIdStorage.SearchMenuIItemId != -1)
                    {
                        await _buttonFactory.RemoveInlineKeyboardAsync(botClient, callbackQuery.Message!.Chat.Id, MessageIdStorage.SearchMenuIItemId);
                        MessageIdStorage.SearchMenuIItemId = -1;
                    }
                }
                catch (Exception ex)
                {
                    await MyLogger.LogErrorAsync(ex);
                }
                try
                {
                    if (MessageIdStorage.MainSearchMenuId != -1)
                    {
                        await _buttonFactory.RemoveInlineKeyboardAsync(botClient, callbackQuery.Message!.Chat.Id, MessageIdStorage.MainSearchMenuId);
                        MessageIdStorage.MainSearchMenuId = -1;
                    }
                }
                catch (Exception ex)
                {
                    await MyLogger.LogErrorAsync(ex);
                }


                // Если фильтры не выбраны, выводим только список обуви
                if (noFiltersApplied)
                {
                    // Группируем обувь по Id, чтобы избежать повторений
                    var shoesGrouped = shoesList.GroupBy(shoe => shoe.Id)
                                                .Select(group => group.First()); // Получаем первый элемент из каждой группы

                    // Формируем список сообщений
                    var messages = new List<string>();
                    var messageBuilder = new StringBuilder();

                    foreach (var shoe in shoesGrouped)
                    {
                        var storeNames = await _shoesService.GetStoresByShoeIdAsync(shoe.Id);
                        string storesString = string.Join(", ", storeNames);
                        string shoeInfo = $"{shoe.Name} {shoe.Firm} - Магазины: {storesString}\n";

                        if (messageBuilder.Length + shoeInfo.Length > 4096) // Ограничение Telegram на длину сообщения
                        {
                            messages.Add(messageBuilder.ToString()); // Добавляем сообщение в список
                            messageBuilder.Clear(); // Очищаем билдер
                        }

                        messageBuilder.Append(shoeInfo);
                    }

                    if (messageBuilder.Length > 0)
                    {
                        messages.Add(messageBuilder.ToString()); // Добавляем последнее сообщение
                    }

                    // Отправляем сообщения
                    foreach (var message in messages)
                    {
                        try
                        {
                            var mes = await botClient.SendTextMessageAsync(
                                 chatId: callbackQuery.Message!.Chat.Id,
                                 text: message
                             );
                            //MessageIdStorage.AddId(MessageKeys.SHOES_LIST_WITHOUT_PICTURES, mes.MessageId, IdTypes.DiscriptionId);
                        }
                        catch (Exception ex)
                        {
                            await MyLogger.LogErrorAsync(ex);
                            if (MessageIdStorage.ErrorMessageId == -1)
                            {
                                await botClient.SendTextMessageAsync(
                                   chatId: callbackQuery.Message!.Chat.Id,
                                   text: ErrorMessage.ERROR_ECCURRED);
                            }
                            else
                            {
                                await Change.WhithDelete(botClient, callbackQuery.Message!.Chat.Id, MessageIdStorage.ErrorMessageId, ErrorMessage.ERROR_ECCURRED, id => MessageIdStorage.ErrorMessageId = id);
                            }
                        }
                    }
                }
                else
                {
                    // Группируем обувь по Id, чтобы избежать повторений
                    var shoesGrouped = shoesList.GroupBy(shoe => shoe.Id);

                    foreach (var shoeGroup in shoesGrouped)
                    {
                        var shoe = shoeGroup.First(); // Выбираем один объект обуви из группы
                        var shoeSizeInfo = await _shoesService.GetConditionSizesAsync(shoe.Id, shoe.Name, userState.SelectedGender, userState.SelectedSize, shoe.Firm);

                        detailedMessage = string.Join("\n", shoeSizeInfo.Select(info =>
                           $"Размер: {info.SizeName}, Пол: {info.Gender}, Магазин: {info.StoreName}"
                       ));

                        // Формируем описание для каждой пары обуви
                        string messageText = $"{shoe.Name} {shoe.Firm}";

                        // Определение пути к папке с изображениями
                        string projectRootDirectory = Directory.GetParent(AppDomain.CurrentDomain.BaseDirectory)!.Parent!.Parent!.Parent!.FullName;

                        string imagesDirectory = Path.Combine(projectRootDirectory, "Shoes_Pictures");

                        // Определение пути к конкретному изображению
                        string photoPath = Path.Combine(imagesDirectory, shoe.Picture!);
                        // Отправляем фото с описанием
                        var shoeMessageKey = shoe.Id.ToString();
                        if (System.IO.File.Exists(photoPath))
                        {
                            try
                            {
                                using (var photoStream = System.IO.File.OpenRead(photoPath)) // Если фото хранится локально
                                {
                                    var sentPhoto = await botClient.SendPhotoAsync(
                                        chatId: callbackQuery.Message!.Chat.Id,
                                        photo: new InputOnlineFile(photoStream),
                                        caption: messageText
                                    );
                                    MessageIdStorage.AddId(shoeMessageKey, sentPhoto.MessageId, IdTypes.PhotoId);                                  
                        MessageIdStorage.AddPhotoPath(shoeMessageKey,photoPath);
                                }
                                if (detailedMessage == "")
                                {
                                    detailedMessage = MessageInfo.NOTHING_FOUND;
                                }
                                await _buttonFactory.SendKeepDeleteSingleSearchResultButtons(botClient, callbackQuery.Message!.Chat.Id, shoeMessageKey, detailedMessage);
                            }
                            catch (Exception ex)
                            {
                                if (MessageIdStorage.ErrorMessageId == -1)
                                {
                                    var error = await botClient.SendTextMessageAsync(
                                   chatId: callbackQuery.Message!.Chat.Id,
                                   text: ErrorMessage.PHOTO_SEND_FAILD
                               );
                                    MessageIdStorage.ErrorMessageId = error.MessageId;
                                }
                                else
                                {
                                    await Change.WhithDelete(
                                        botClient,
                                        callbackQuery.Message!.Chat.Id,
                                        MessageIdStorage.ErrorMessageId,
                                       ErrorMessage.PHOTO_SEND_FAILD,
                                        id => MessageIdStorage.ErrorMessageId = id
                                        );
                                }
                                // Логирование ошибки при отправке фото
                                await MyLogger.LogErrorAsync(ex);
                                // Отправка сообщения пользователю о проблеме

                            }
                        }
                        else
                        {
                            // Отправка сообщения пользователю, если файл не найден
                            if (MessageIdStorage.InfoMessageId == -1)
                            {
                                var mes = await botClient.SendTextMessageAsync
                                 (
                                 chatId: callbackQuery.Message!.Chat.Id,
                                 text: MessageInfo.PHOTO_NOT_FOUND
                                 );
                                MessageIdStorage.InfoMessageId = mes.MessageId;
                                MessageInfo.Text = MessageInfo.PHOTO_NOT_FOUND;
                            }
                            else
                            {
                                await Change.Message(botClient, callbackQuery.Message!.Chat.Id, MessageInfo.Text, MessageInfo.PHOTO_NOT_FOUND, (id, text) =>
                                {
                                    MessageIdStorage.InfoMessageId = id;
                                    MessageInfo.Text = text;
                                });
                            }

                        }
                    }
                    await _buttonFactory.SendKeepDelAllSearchResultButton(botClient, callbackQuery.Message!.Chat.Id);
                }

            }
            else
            {
                detailedMessage = MessageInfo.NOTHING_FOUND;
                if (MessageIdStorage.InfoMessageId != -1)
                {
                    await Change.Message(botClient, callbackQuery.Message!.Chat.Id, MessageInfo.Text, detailedMessage, (id, text) =>
                    {
                        MessageIdStorage.InfoMessageId = id;
                        MessageInfo.Text = text;
                    });
                }
                else
                {
                    var sentMessage = await botClient.SendTextMessageAsync(
                                      chatId: callbackQuery.Message!.Chat.Id,
                                        text: detailedMessage
                                        );
                    MessageIdStorage.InfoMessageId = sentMessage.MessageId;
                }
            }
        }
    }
}
