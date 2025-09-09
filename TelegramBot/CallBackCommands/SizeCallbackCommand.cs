using Shoes_Telegram_bot_WpfApp.ShoesStorage;
using Shoes_Telegram_bot_WpfApp.Structure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Telegram.Bot;
using Telegram.Bot.Types;

namespace Shoes_Telegram_bot_WpfApp.TelegramBot.CallBackCommands
{
    internal class SizeCallbackCommand : ICallbackCommand
    {
        private ButtonFactory _buttonFactory;
        private ValidValuesStorage _validValues;
        private IProductService<Shoes> _shoesService;

        public SizeCallbackCommand(ButtonFactory buttonFactory, IProductService<Shoes> shoesService, ValidValuesStorage validValues)
        {
            _buttonFactory = buttonFactory;           
            _shoesService = shoesService;
            _validValues = validValues;
        }
        public async Task ExecuteAsync(ITelegramBotClient botClient, CallbackQuery callbackQuery,
            UserState userState, string data)
        {
            await botClient.AnswerCallbackQueryAsync(callbackQuery.Id);
            userState.Stage = UserState.SearchStage.ChoosingSize;
           
            if (callbackQuery.Data == "search_size")
            {
                await _validValues.SetAllSizes(_shoesService);
                userState.AvailableSizes = (List<string>)_validValues.AllSizes;
                if(MessageIdStorage.SearchMenuIItemId == -1)
                {
                await _buttonFactory.SendSizeOptionsAsync(botClient, callbackQuery.Message!.Chat.Id, userState);
                }
                else
                {
                    await _buttonFactory.UpdateSizeOptionsAsync(botClient, callbackQuery.Message!.Chat.Id, userState);
                }
            }
            else if (callbackQuery.Data!.StartsWith("search_size:"))
            {
                userState.SelectedSize = callbackQuery.Data.Split(':')[1];
                await _buttonFactory.UpdateSizeOptionsAsync(botClient, callbackQuery.Message!.Chat.Id,
                     userState);
            }          

        }
    }
}
