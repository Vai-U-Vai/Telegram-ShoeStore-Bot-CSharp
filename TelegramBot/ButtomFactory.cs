using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.ReplyMarkups;
using System.Threading.Tasks;
using Shoes_Telegram_bot_WpfApp.ShoesStorage;
using Shoes_Telegram_bot_WpfApp.Structure;
using System.ComponentModel.DataAnnotations;
using Microsoft.Extensions.DependencyInjection;
using Telegram.Bot.Exceptions;
using Shoes_Telegram_bot_WpfApp.Help;
using static System.Net.Mime.MediaTypeNames;
using System.Windows.Input;
using Telegram.Bot.Types.InputFiles;

namespace Shoes_Telegram_bot_WpfApp.TelegramBot
{
    public class ButtonFactory
    {
        private ValidValuesStorage _validValues;
        public ButtonFactory(ValidValuesStorage validValues)
        {
            _validValues = validValues;
        }
        public async Task SendMainMenuAsync(ITelegramBotClient botClient, long chatId)
        {

            var mainMenuKeyboard = new ReplyKeyboardMarkup(new[]
                {
                new KeyboardButton("Поиск"),
                new KeyboardButton("Корзина"),
                new KeyboardButton("Акции"),
                new KeyboardButton("Инфо")
            })
            {
                ResizeKeyboard = true,
                OneTimeKeyboard = true
            };

            await botClient.SendTextMessageAsync(
                chatId: chatId,
                text: "Выберите действие в меню",
                replyMarkup: mainMenuKeyboard

            );
        }

        //Метод для обновления главного меню
        //     public async Task UpdateMenuAsync(ITelegramBotClient botClient, long chatId, bool condition)
        //     {
        //         ReplyKeyboardMarkup newMenu;
        //         if (condition)
        //         {
        //             newMenu = new ReplyKeyboardMarkup(new[]
        //             {
        //                 new KeyboardButton[]
        //                 {
        //                      new KeyboardButton("Поиск"),
        //                      new KeyboardButton("Акции"),
        //                      new KeyboardButton("Инфо")
        //                 },
        //                 [
        //                 new KeyboardButton("Что выбрано"),
        //                 new KeyboardButton("Сбросить параметры поиска"),
        //                 ]
        //                 })
        //             {
        //                 ResizeKeyboard = true,
        //                 OneTimeKeyboard = false
        //             };
        //             await botClient.SendTextMessageAsync(
        //             chatId: chatId,
        //             text: "Меню обновлено:",
        //           replyMarkup: newMenu
        //);
        //         }
        //         else
        //         {
        //             await SendMainMenuAsync(botClient, chatId);
        //         }
        //     }


        // ---------------------------------------- Меню поиска по критериям -------------------------------       
        public async Task SendSearchOptionsAsync(ITelegramBotClient botClient, long chatId)
        {
            var userState = UserStateStorage.GetUserState(chatId);
            userState.Stage = UserState.SearchStage.ReadyToChoose;
            InlineKeyboardButton[] inlineKeyboardButtons = [ InlineKeyboardButton.WithCallbackData("Сбросить параметры поиска", "resetParametrs"),
                InlineKeyboardButton.WithCallbackData("Выбранные параметры", "showParametrs")
                ];
            var searchOptionsKeyboard = new InlineKeyboardMarkup(new[]
            {
        [InlineKeyboardButton.WithCallbackData("Сезон", "search_season")],
        [InlineKeyboardButton.WithCallbackData("Пол", "search_gender")],
        [InlineKeyboardButton.WithCallbackData("Размер", "search_size")],
        [InlineKeyboardButton.WithCallbackData("Название", "search_name")],
        [InlineKeyboardButton.WithCallbackData("Фирма", "search_firm")],
        [InlineKeyboardButton.WithCallbackData("Найти", "search")],
        inlineKeyboardButtons,
    });
            //Удаляем все сообщения , которые не отмечены меткой "Оставить"
            try
            {
                await MessageIdStorage.DeleteAllMessagesAsync(botClient, chatId);
                await botClient.DeleteMessageAsync(chatId, MessageIdStorage.AllFindedMessagesButtonId);
                MessageIdStorage.AllFindedMessagesButtonId = -1;
            }
            catch (Exception ex)
            {
                await MyLogger.LogErrorAsync(ex);
            }
            try
            {
                if (MessageIdStorage.MainSearchMenuId != -1)
                {
                    await botClient.EditMessageTextAsync(
                        chatId: chatId,
                        messageId: MessageIdStorage.MainSearchMenuId,
                    text: "Выберите критерий для поиска:",
                            replyMarkup: searchOptionsKeyboard
                        );

                }
                else
                {
                    // Если MessageId == 0, отправляем новое сообщение
                    var sentMessage = await botClient.SendTextMessageAsync(
                        chatId: chatId,
                        text: "Выберите критерий для поиска:",
                        replyMarkup: searchOptionsKeyboard
                    );
                    MessageIdStorage.MainSearchMenuId = sentMessage.MessageId;
                }
                if (MessageIdStorage.CommandMessageId != -1)
                {
                    await botClient.DeleteMessageAsync(chatId, MessageIdStorage.CommandMessageId);
                    MessageIdStorage.CommandMessageId = -1;
                }
            }
            catch (ApiRequestException ex) when (ex.Message.Contains("message to edit not found"))
            {
                await MyLogger.LogErrorAsync(ex);
                var sentMessage = await botClient.SendTextMessageAsync(
                    chatId: chatId,
                    text: "Выберите критерий для поиска:",
                    replyMarkup: searchOptionsKeyboard
                );
                MessageIdStorage.MainSearchMenuId = sentMessage.MessageId;
            }
            catch (Exception ex)
            {
                // Логируем другие возможные ошибки и уведомляем администратора или пользователя, если необходимо
                await MyLogger.LogErrorAsync(ex);
            }
        }



        // ----------------------------------- Выбираем по названиям - ставим галочки ---------------
        public async Task UpdateNameOptionsAsync(ITelegramBotClient botClient, long chatId, IEnumerable<string> shoeNames, UserState userState)
        {
            // Создание инлайн клавиатуры
            var inlineKeyboard = CreateShoeNameKeyboard(shoeNames, userState);
            try
            {
                // Обновление инлайн клавиатуры существующего сообщения
                await botClient.EditMessageReplyMarkupAsync(
                    chatId: chatId,
                    messageId: MessageIdStorage.SearchMenuIItemId,
                    replyMarkup: inlineKeyboard
                );
            }
            catch (ApiRequestException ex) when (ex.Message.Contains("message to edit not found"))
            {
                await MyLogger.LogErrorAsync(ex);
                await botClient.SendTextMessageAsync(
                chatId: chatId,
                text: "Выберите название обуви:",
                    replyMarkup: inlineKeyboard
                    );
            }
            catch (Exception ex)
            {
                await MyLogger.LogErrorAsync(ex);
            }
        }

        // ---------------------------------------- Создаём список названий -------------------------------
        private InlineKeyboardMarkup CreateShoeNameKeyboard(IEnumerable<string> shoeNames, UserState userState)
        {
            const int buttonsPerRow = 3;
            var inlineKeyboardButtons = shoeNames.Select(name =>
                InlineKeyboardButton.WithCallbackData(
                    userState.SelectedNames.Contains(name) ? $"{name} ✓" : name,
                    $"search_name:{name}"
                )).ToList();

            var inlineKeyboardRows = SplitList(inlineKeyboardButtons, buttonsPerRow);
            var nextButtonRow = new List<InlineKeyboardButton> {
        InlineKeyboardButton.WithCallbackData("Меню", "menu"),
        InlineKeyboardButton.WithCallbackData("Дальше", "next"),
        InlineKeyboardButton.WithCallbackData("Найти", "search")
    };
            inlineKeyboardRows.Add(nextButtonRow);

            return new InlineKeyboardMarkup(inlineKeyboardRows);
        }


        public async Task SendNameOptionsAsync(ITelegramBotClient botClient, long chatId,
                                                IEnumerable<string> shoeNames, UserState userState)
        {
            userState.Stage = UserState.SearchStage.ChoosingName;
            // Создание инлайн клавиатуры
            var inlineKeyboard = CreateShoeNameKeyboard(shoeNames, userState);

            // Отправка сообщения с инлайн клавиатурой
            var sentMessage = await botClient.SendTextMessageAsync(
                 chatId: chatId,
                 text: "Выберите название обуви и нажмите <Дальше>:",
                 replyMarkup: inlineKeyboard
             );
            MessageIdStorage.SearchMenuIItemId = sentMessage.MessageId;
        }

        // Метод для разделения списка на подсписки указанного размера
        private List<List<T>> SplitList<T>(List<T> list, int size)
        {
            var splitList = new List<List<T>>();
            for (int i = 0; i < list.Count; i += size)
            {
                splitList.Add(list.GetRange(i, Math.Min(size, list.Count - i)));
            }
            return splitList;
        }

        // ------------------------------------ Пол ---------------------------------------------------
        private InlineKeyboardMarkup CreateShoeGenderKeyboard(UserState userState)
        {
            var maleButtonText = userState.SelectedGender == "Мужские" ? "Мужской ✓" : "Мужской";
            var femaleButtonText = userState.SelectedGender == "Женские" ? "Женский ✓" : "Женский";

            var maleButton = InlineKeyboardButton.WithCallbackData(maleButtonText, "search_gender:Мужские");
            var femaleButton = InlineKeyboardButton.WithCallbackData(femaleButtonText, "search_gender:Женские");

            var searchOptionsKeyboard = new InlineKeyboardMarkup(new[]
            {
    [maleButton],
    [femaleButton],
     [ InlineKeyboardButton.WithCallbackData("Меню", "menu"),
            InlineKeyboardButton.WithCallbackData("Дальше", "next") ],
        new[]{InlineKeyboardButton.WithCallbackData("Найти","search")}
});
            return searchOptionsKeyboard;
        }
        public async Task UpdateGenderOptionsAsync(ITelegramBotClient botClient, long chatId,
                                                 UserState userState)
        {
            var inlineKeyboard = CreateShoeGenderKeyboard(userState);
            try
            {
                await botClient.EditMessageTextAsync(
                    chatId: chatId,
                    messageId: MessageIdStorage.SearchMenuIItemId,
                    text: "Выберите пол:",
                    replyMarkup: inlineKeyboard
                );
            }
            catch (ApiRequestException ex) when (ex.Message.Contains("message to edit not found"))
            {
                await MyLogger.LogErrorAsync(ex);
                await botClient.SendTextMessageAsync(
                chatId: chatId,
                text: "Выберите пол:",
                    replyMarkup: inlineKeyboard
                    );
            }
            catch (Exception ex)
            {
                await MyLogger.LogErrorAsync(ex);
            }


        }
        public async Task SendGenderOptionsAsync(ITelegramBotClient botClient, long chatId, UserState userState)
        {
            userState.Stage = UserState.SearchStage.ChoosingGender;
            var genderOptionsKeyboard = CreateShoeGenderKeyboard(userState);
            var sentMessage = await botClient.SendTextMessageAsync(
                    chatId: chatId,
                    text: "Выберите пол:",
                    replyMarkup: genderOptionsKeyboard
                );
            MessageIdStorage.SearchMenuIItemId = sentMessage.MessageId;
        }
        // ---------------------------------------- Список сезонов -------------------------------
        private InlineKeyboardMarkup CreateSeasonsOptionsKeabord(UserState userState)
        {

            var winter = userState.SelectedSeason == "Зима" ? "Зима ✓" : "Зима";
            var summer = userState.SelectedSeason == "Лето" ? "Лето ✓" : "Лето";
            var spring = userState.SelectedSeason == "Весна" ? "Весна✓" : "Весна";
            var autumn = userState.SelectedSeason == "Осень" ? "Осень✓" : "Осень";
            return new InlineKeyboardMarkup(new[]
           {
        [ InlineKeyboardButton.WithCallbackData(winter, "search_season:Зима") ,
               InlineKeyboardButton.WithCallbackData(summer, "search_season:Лето") ],
        [ InlineKeyboardButton.WithCallbackData(spring, "search_season:Весна"),
                 InlineKeyboardButton.WithCallbackData(autumn, "search_season:Осень") ],

        [ InlineKeyboardButton.WithCallbackData("Меню", "menu") ,
             InlineKeyboardButton.WithCallbackData("Дальше", "next") ],
        new[]{InlineKeyboardButton.WithCallbackData("Найти","search")}
    });
        }
        public async Task UpdateSeasonsOptionsAsync(ITelegramBotClient botClient, long chatId, UserState userState)
        {
            var keabord = CreateSeasonsOptionsKeabord(userState);
            try
            {
                await botClient.EditMessageTextAsync(
                chatId: chatId,
                messageId: MessageIdStorage.SearchMenuIItemId,
                 text: "Выберите сезон:",
                replyMarkup: keabord
                );
            }
            catch (ApiRequestException ex) when (ex.Message.Contains("message to edit not found"))
            {
                await MyLogger.LogErrorAsync(ex);
                await botClient.SendTextMessageAsync(
                chatId: chatId,
                    text: "Выберите сезон:",
                    replyMarkup: keabord
                    );
            }
            catch (Exception ex)
            {
                await MyLogger.LogErrorAsync(ex);
            }
        }
        public async Task SendSeasonOptionsAsync(ITelegramBotClient botClient, long chatId, UserState userState)
        {
            userState.Stage = UserState.SearchStage.ChoosingSeason;
            var seasonOptionsKeyboard = CreateSeasonsOptionsKeabord(userState);

            var sentMessage = await botClient.SendTextMessageAsync(
                chatId: chatId,
                text: "Выберите сезон:",
                replyMarkup: seasonOptionsKeyboard
            );
            MessageIdStorage.SearchMenuIItemId = sentMessage.MessageId;
        }
        // ---------------------------------------- Список размеров -------------------------------
        private InlineKeyboardMarkup CreateSizeKeyboard(IEnumerable<string> sizes, UserState userState)
        {
            var buttonsPerRow = 3;
            var inlineKeyboardButtons = sizes.Select(size =>
            InlineKeyboardButton.WithCallbackData(userState.SelectedSize == size ? $"{size} ✓" : $"{size}", $"search_size:{size}"
            )).ToList();
            var inlineKeyboardRows = SplitList(inlineKeyboardButtons, buttonsPerRow);
            var nextButtonRow = new List<InlineKeyboardButton> {
        InlineKeyboardButton.WithCallbackData("Меню", "menu"),
        InlineKeyboardButton.WithCallbackData("Дальше", "next"),
        InlineKeyboardButton.WithCallbackData("Найти", "search")
    };
            inlineKeyboardRows.Add(nextButtonRow);

            return new InlineKeyboardMarkup(inlineKeyboardRows);
        }
        public async Task SendSizeOptionsAsync(ITelegramBotClient botClient, long chatId, UserState userState)
        {
            userState.Stage = UserState.SearchStage.ChoosingSize;
            var sizeOptionsKeyboard = CreateSizeKeyboard(_validValues.AllSizes!, userState);
            var sentMessage = await botClient.SendTextMessageAsync(
                chatId: chatId,
                text: "Выберите размер:",
                replyMarkup: sizeOptionsKeyboard
                );

            MessageIdStorage.SearchMenuIItemId = sentMessage.MessageId;
        }

        public async Task UpdateSizeOptionsAsync(
                                                ITelegramBotClient botClient,
                                                long chatId,
                                                 UserState userState)
        {
            var sizeKeabord = CreateSizeKeyboard(_validValues.AllSizes!, userState);
            try
            {
                await botClient.EditMessageTextAsync(
                      chatId: chatId,
                      messageId: MessageIdStorage.SearchMenuIItemId,
                      text: "Выберите размер:",
                      replyMarkup: sizeKeabord
                      );
            }
            catch (ApiRequestException ex) when (ex.Message.Contains("message to edit not found"))
            {
                await MyLogger.LogErrorAsync(ex);
                await botClient.SendTextMessageAsync(
                chatId: chatId,
                text: "Выберите размер:",
                    replyMarkup: sizeKeabord
                    );
            }
            catch (Exception ex)
            {
                await MyLogger.LogErrorAsync(ex);
            }
        }

        // ------------------------------------ Фирма -------------------------------------------
        private InlineKeyboardMarkup CreateShoeFirmKeyboard(IEnumerable<string> firmNames, UserState userState)
        {
            const int buttonsPerRow = 3;

            // Создание кнопок из списка названий обуви
            var inlineKeyboardButtons = firmNames.Select(firm => InlineKeyboardButton.WithCallbackData
                (userState.SelectedFirms.Contains(firm) ? $"{firm} ✓" : firm,
                    $"search_firm:{firm}")).ToList();

            // Разделение кнопок на строки по buttonsPerRow
            var inlineKeyboardRows = SplitList(inlineKeyboardButtons, buttonsPerRow);

            // Добавление кнопки "Дальше" в новую строку
            var nextButtonRow = new List<InlineKeyboardButton> {
                InlineKeyboardButton.WithCallbackData("Меню", "menu"),
                InlineKeyboardButton.WithCallbackData("Дальше", "next"),
                InlineKeyboardButton.WithCallbackData("Найти", "search")}
;
            inlineKeyboardRows.Add(nextButtonRow);

            return new InlineKeyboardMarkup(inlineKeyboardRows);
        }
        // ---------------------------------------- Список фирм -------------------------------
        public async Task SendFirmOptionsAsync(ITelegramBotClient botClient, long chatId, IEnumerable<string> firmNames, UserState userState)
        {
            userState.Stage = UserState.SearchStage.ChoosingFirm;
            // Создание инлайн клавиатуры
            var inlineKeyboard = CreateShoeFirmKeyboard(firmNames, userState);

            // Отправка сообщения с инлайн клавиатурой
            var sentMessage = await botClient.SendTextMessageAsync(
                  chatId: chatId,
                  text: "Выберите фирмы и нажмите <Дальше>:",
                  replyMarkup: inlineKeyboard
              );

            MessageIdStorage.SearchMenuIItemId = sentMessage.MessageId;
        }
        // ---------------------------------------- Список фирм ставим галочки -------------------------------
        public async Task UpdateFirmOptionsAsync(ITelegramBotClient botClient, long chatId,
                                        IEnumerable<string> firmNames, UserState userState)
        {
            // Создание инлайн клавиатуры
            var inlineKeyboard = CreateShoeFirmKeyboard(firmNames, userState);
            try
            {
                // Обновление инлайн клавиатуры существующего сообщения
                await botClient.EditMessageReplyMarkupAsync(
                    chatId: chatId,
                    messageId: MessageIdStorage.SearchMenuIItemId,
                    replyMarkup: inlineKeyboard
                );
            }
            catch (ApiRequestException ex) when (ex.Message.Contains("message to edit not found"))
            {
                await MyLogger.LogErrorAsync(ex);
                await botClient.SendTextMessageAsync(
                chatId: chatId,
                text: "Выберите фирму:",
                    replyMarkup: inlineKeyboard
                    );
            }
            catch (Exception ex)
            {
                await MyLogger.LogErrorAsync(ex);
            }
        }

        //Удаление ReplyKeyboardMarkup
        public async Task RemoveKeyboardAsync(ITelegramBotClient botClient, long chatId, string message)
        {
            var removeKeyboard = new ReplyKeyboardRemove();

            await botClient.SendTextMessageAsync(
                chatId: chatId,
                text: message,
                replyMarkup: removeKeyboard
            );
        }
        // Удаление инлайн-клавиатуры
        public async Task RemoveInlineKeyboardAsync(ITelegramBotClient botClient, long chatId, int messageId)
        {
            try
            {
                await botClient.DeleteMessageAsync(
                    chatId: chatId,
                    messageId: messageId
                );
            }
            catch (Exception ex) when (ex is ApiRequestException apiEx && apiEx.ErrorCode == 400)
            {
                // Игнорируем исключение, если сообщение не найдено                                
            }
            catch (Exception ex)
            {
                // Обработка других исключений, которые могут возникнуть
                // Логирование ошибки или уведомление
                await MyLogger.LogErrorAsync(ex);
            }
        }
        //public async Task RemoveMessageAsync(ITelegramBotClient botClient, long chatId, UpdatedMessage updatedMessage)
        //{
        //    //var messageIds = MessageIdStorage.GetIds(shoeMessageKey);

        //    await botClient.DeleteMessageAsync(chatId: chatId, messageId: (int)updatedMessage.PhotoId!);
        //    await botClient.DeleteMessageAsync(chatId: chatId, messageId: (int)updatedMessage.DiscriptionId!);
        //    await RemoveInlineKeyboardAsync(botClient, chatId, messageId: (int)updatedMessage.ButtonsId!);


        //}
        private InlineKeyboardMarkup CreateKeepDelAllSearchResultButton(ITelegramBotClient botClient, long chatId)
        {
            return new InlineKeyboardMarkup(new[]
            {
                InlineKeyboardButton.WithCallbackData("Оставить все" + (MessageIdStorage.IsKeepAllChecked ? " ✓" : ""), "keepAllFindedMessages"),
                InlineKeyboardButton.WithCallbackData("Всё в корзину" + (MessageIdStorage.IsSaveToCartAllChecked? " ✓" : ""), "saveToCartAllFindedMessages"),
                InlineKeyboardButton.WithCallbackData("Удалить все", "delAllFindedMessages")
            });
        }
        public async Task SendKeepDelAllSearchResultButton(ITelegramBotClient botClient, long chatId)
        {

            var clearSaveKeabord = CreateKeepDelAllSearchResultButton(botClient, chatId);
            var message = await botClient.SendTextMessageAsync(
                  chatId: chatId,
                  text: "Выберите действие:",
                  replyMarkup: clearSaveKeabord
                  );
            MessageIdStorage.AllFindedMessagesButtonId = message.MessageId;
        }
        public async Task UpdateAllKeepDeleteSingleSearchResultButton(ITelegramBotClient botClient, long chatId)
        {
            foreach (var pair in MessageIdStorage.GetAllItems())
            {
                var message = pair.Value;
                try
                {
                    await UpdateKeepDeleteSingleSearchResultButton(botClient, chatId, (int)message.ButtonsId!, pair.Key);
                }
                catch (Exception ex)
                {
                    await MyLogger.LogErrorAsync(ex);
                }
            }
            var inlineKeyboard = CreateKeepDelAllSearchResultButton(botClient, chatId);
            try
            {
                await botClient.EditMessageReplyMarkupAsync(
                     chatId: chatId,
                     messageId: MessageIdStorage.AllFindedMessagesButtonId,
                     replyMarkup: inlineKeyboard);
            }
            catch (ApiRequestException ex) when (ex.Message.Contains("message to edit not found"))
            {
                await MyLogger.LogErrorAsync(ex);
                await botClient.SendTextMessageAsync(
                chatId: chatId,
                text: "Выберите действие:",
                    replyMarkup: inlineKeyboard
                    );
            }
            catch (Exception ex)
            {
                await MyLogger.LogErrorAsync(ex);
            }
        }
        //---------------- Создаём кнопи Оставить-Удалить-В корзину -----------------------------
        private InlineKeyboardMarkup CreateKeepDeleteSingleSearchResultButtons(string key)
        {
            var mesId = MessageIdStorage.GetIds(key);
            return new InlineKeyboardMarkup(new[]
            {
        InlineKeyboardButton.WithCallbackData("Оставить" + (mesId.IsKeeped ? " ✓" : ""), $"keep:{key}"),
        InlineKeyboardButton.WithCallbackData("В корзину" + (mesId.IsSaveToCartShoe? " ✓" : ""), $"saveToCart:{key}"),
        InlineKeyboardButton.WithCallbackData("Удалить", $"delFindedMessage:{key}")
    });
        }

        //---------------- Посылаем кнопи Оставить-Удалить-В корзину -----------------------------
        public async Task SendKeepDeleteSingleSearchResultButtons(ITelegramBotClient botClient, long chatId, string key, string detailMessage)
        {
            var initialKeyboard = CreateKeepDeleteSingleSearchResultButtons(key); // По умолчанию кнопки без галочек
            var message = await botClient.SendTextMessageAsync(
                chatId: chatId,
                text: detailMessage,
                replyMarkup: initialKeyboard
            );
            MessageIdStorage.AddDiscription(key, detailMessage);
            MessageIdStorage.AddId(key, message.MessageId, IdTypes.ButtonsId);
        }

        //---------------- Редактируем (ставим галочки) кнопи Оставить-Удалить-В корзину -----------------------------
        public async Task UpdateKeepDeleteSingleSearchResultButton(ITelegramBotClient botClient, long chatId, int messageId, string key)
        {
            var updatedKeyboard = CreateKeepDeleteSingleSearchResultButtons(key); // Обновляем с галочками
            try
            {
                await botClient.EditMessageReplyMarkupAsync(chatId, messageId, updatedKeyboard);
            }
            catch (Exception ex)
            {
                await MyLogger.LogErrorAsync(ex);
            }
        }

        private InlineKeyboardMarkup CreateDeleteItemFromCartButton(string key)
        {
            if (MessageIdStorage.Cart.ContainsKey(key))
            {
                return new InlineKeyboardMarkup(new[]
                {
            InlineKeyboardButton.WithCallbackData("Удалить из корзины", $"delFromCart:{key}")
        });
            }
            // Возвращаем пустую клавиатуру, если ключ не найден
            return new InlineKeyboardMarkup(new InlineKeyboardButton[0]);
        }

        public async Task SendCart(ITelegramBotClient botClient, long chatId)
        {
            MessageIdStorage.IsSaveToCartMenuSent = true;
            if (MessageIdStorage.Cart.Count == 0)
            {
                await Change.Message(botClient, chatId, MessageInfo.Text, MessageInfo.CART_IS_EMPTY, (id, text) =>
                {
                    MessageIdStorage.InfoMessageId = id;
                    MessageInfo.Text = text;
                });               
            }
            else
            {
                foreach (var item in MessageIdStorage.Cart)
                {
                    try
                    {
                        var keaboard = CreateDeleteItemFromCartButton(item.Key);
                        using (var photoStream = System.IO.File.OpenRead(item.Value.CartItem!.PhotoPath)) // Если фото хранится локально
                        {
                            var sentPhoto = await botClient.SendPhotoAsync(
                                chatId: chatId,
                                photo: new InputOnlineFile(photoStream),
                                caption: item.Value.CartItem.PhotoText
                            );
                            MessageIdStorage.Cart[item.Key].PhotoId = sentPhoto.MessageId;
                        }
                      var mes =  await botClient.SendTextMessageAsync(
                    chatId: chatId,
                    text: item.Value.CartItem.Discription!,
                    replyMarkup: keaboard
                    );
                        MessageIdStorage.Cart[item.Key].ButtonsId = mes.MessageId;
                    }
                    catch (Exception ex)
                    {
                        await MyLogger.LogErrorAsync(ex);
                    }
                }
            }
        }
    }
}

