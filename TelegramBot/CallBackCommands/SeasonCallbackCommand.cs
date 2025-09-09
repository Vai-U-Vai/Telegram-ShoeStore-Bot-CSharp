using System.Threading.Tasks;
using Telegram.Bot;
using Telegram.Bot.Types;

namespace Shoes_Telegram_bot_WpfApp.TelegramBot.CallBackCommands
{
    //Зима  Лето
    //Весна Осень
    //Меню Дальше
    public class SeasonCallbackCommand : ICallbackCommand
    {
        private readonly ButtonFactory _buttonFactory;

        public SeasonCallbackCommand(ButtonFactory buttonFactory)
        {
            _buttonFactory = buttonFactory;
        }

        public async Task ExecuteAsync(ITelegramBotClient botClient, CallbackQuery callbackQuery,
            UserState userState, string data)
        {
            await botClient.AnswerCallbackQueryAsync(callbackQuery.Id);
            userState.Stage = UserState.SearchStage.ChoosingSeason;
            if (callbackQuery.Data == "search_season")
            {
                if(MessageIdStorage.SearchMenuIItemId == -1)
                {
                await _buttonFactory.SendSeasonOptionsAsync(botClient, callbackQuery.Message!.Chat.Id, userState);                   
                }
                else
                {
                    await _buttonFactory.UpdateSeasonsOptionsAsync(botClient, callbackQuery.Message!.Chat.Id, userState);
                }
            }
            else if (!string.IsNullOrEmpty(data))
            {
                string selectedSeason = data;
                // Проверяем, совпадает ли выбранный сезон с текущим
                if (userState.SelectedSeason == selectedSeason)
                {
                    // Если совпадает, убираем выбор (галочку)
                    userState.SelectedSeason = string.Empty;
                }
                else
                {
                    // Если не совпадает, обновляем выбор
                    userState.SelectedSeason = selectedSeason;
                }
                await _buttonFactory.UpdateSeasonsOptionsAsync(botClient, callbackQuery.Message!.Chat.Id, userState);
            }

        }
    }
}
