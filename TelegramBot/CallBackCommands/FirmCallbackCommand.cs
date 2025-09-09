using Microsoft.IdentityModel.Tokens;
using Shoes_Telegram_bot_WpfApp.Help;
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
    public class FirmCallbackCommand : ICallbackCommand
    {
        private ButtonFactory _buttonFactory;
        private IProductService<Shoes> _shoesService;
        private ValidValuesStorage _validValues;

        public FirmCallbackCommand(ButtonFactory buttonFactory, IProductService<Shoes> shoesService, ValidValuesStorage validValues)
        {
            _buttonFactory = buttonFactory;
            _shoesService = shoesService;
            _validValues = validValues;
        }
        public async Task ExecuteAsync(ITelegramBotClient botClient, CallbackQuery callbackQuery,
            UserState userState, string data)
        {
            await botClient.AnswerCallbackQueryAsync(callbackQuery.Id);
            userState.Stage = UserState.SearchStage.ChoosingFirm;


            if (string.IsNullOrEmpty(data))
            {
                if (userState.SelectedSeason.IsNullOrEmpty())
                {
                await _validValues.SetAllFirms(_shoesService);
                }
                else
                {
                    await _validValues.SetSeasonFirms(_shoesService, userState.SelectedSeason!);
                }
                userState.AvailableFirms = (List<string>)_validValues.AllFirms;

                if (MessageIdStorage.SearchMenuIItemId == -1)
                {
                    await _buttonFactory.SendFirmOptionsAsync(botClient, callbackQuery.Message!.Chat.Id,
                        userState.AvailableFirms, userState);                    
                }
                else
                {
                    await _buttonFactory.RemoveInlineKeyboardAsync(botClient, callbackQuery.Message!.Chat.Id, MessageIdStorage.SearchMenuIItemId);

                    await _buttonFactory.SendFirmOptionsAsync(botClient, callbackQuery.Message.Chat.Id,
                        userState.AvailableFirms, userState);
                }
            }
            else
            {
                if (userState.AvailableFirms.Contains(data))
                {
                    if (userState.SelectedFirms.Contains(data))
                    {
                        userState.SelectedFirms.Remove(data);
                    }
                    else
                    {
                        userState.SelectedFirms.Add(data);
                    }
                    await _buttonFactory.UpdateFirmOptionsAsync(botClient, callbackQuery.Message!.Chat.Id,
                       userState.AvailableFirms, userState);
                }
                else
                {
                    await botClient.SendTextMessageAsync(callbackQuery.Message!.Chat.Id, "Выберите фирму из списка!");
                }

            }
        }
    }
}
