using Shoes_Telegram_bot_WpfApp.Comands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Telegram.Bot;
using Telegram.Bot.Types;

namespace Shoes_Telegram_bot_WpfApp.TelegramBot.CallBackCommands
{
    internal class GenderCallbackCommand : ICallbackCommand
    {
        private readonly ButtonFactory _buttonFactory;

        public GenderCallbackCommand(ButtonFactory buttonFactory)
        {
            _buttonFactory = buttonFactory;
        }

        public async Task ExecuteAsync(ITelegramBotClient botClient, CallbackQuery callbackQuery,
            UserState userState, string data)
        {
            await botClient.AnswerCallbackQueryAsync(callbackQuery.Id);
            if (callbackQuery.Data == "search_menu")
            {
                userState.Stage = UserState.SearchStage.None;
                await _buttonFactory.SendSearchOptionsAsync(botClient, callbackQuery.Message!.Chat.Id);
            }
            else
            if (callbackQuery.Data == "search_gender")
            {
                if (MessageIdStorage.SearchMenuIItemId == -1)
                {
                    await _buttonFactory.SendGenderOptionsAsync(botClient, callbackQuery.Message!.Chat.Id, userState);                   
                }
                else
                {
                    await _buttonFactory.UpdateGenderOptionsAsync(botClient, callbackQuery.Message!.Chat.Id,
                            userState);
                }
                userState.Stage = UserState.SearchStage.ChoosingGender;
            }
            else if (!string.IsNullOrEmpty(data))
            {
                var selectedGender = data;
                if (userState.SelectedGender == selectedGender)
                {
                    // Если совпадает, убираем выбор (галочку)
                    userState.SelectedGender = string.Empty;
                }
                else
                {
                    // Если не совпадает, обновляем выбор
                    userState.SelectedGender = selectedGender;
                }
                //  userState.SelectedGender = selectedGender == "man" ? "Мужские" : "Женские";
                await _buttonFactory.UpdateGenderOptionsAsync(botClient, callbackQuery.Message!.Chat.Id,
                             userState);
                // await _buttonFactory.SendSearchOptionsAsync(botClient, callbackQuery.Message.Chat.Id);
            }
        }
    }
}
