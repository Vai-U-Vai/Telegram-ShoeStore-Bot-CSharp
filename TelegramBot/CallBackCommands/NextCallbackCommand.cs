using Microsoft.Extensions.DependencyInjection;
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
    internal class NextCallbackCommand : ICallbackCommand
    {
        private ButtonFactory _buttonFactory;
        private IProductService<Shoes> _shoesService;
        private ValidValuesStorage _validValues;
        public NextCallbackCommand(ButtonFactory buttonFactory, IProductService<Shoes> shoesService,ValidValuesStorage validValues)
        {
            _buttonFactory = buttonFactory;
            _shoesService = shoesService;
            _validValues = validValues;
        }
        public async Task ExecuteAsync(ITelegramBotClient botClient, CallbackQuery callbackQuery, UserState userState, string data)
        {
            await botClient.AnswerCallbackQueryAsync(callbackQuery.Id);
            if (userState.Stage == UserState.SearchStage.ChoosingSeason)
            {
                await _buttonFactory.UpdateGenderOptionsAsync(botClient, callbackQuery.Message!.Chat.Id, userState);
                userState.Stage = UserState.SearchStage.ChoosingGender;
            }
            else if (userState.Stage == UserState.SearchStage.ChoosingGender)
            {
                await _validValues.SetAllSizes(_shoesService);
                userState.AvailableSizes = (List<string>)_validValues.AllSizes;

                await _buttonFactory.UpdateSizeOptionsAsync(botClient, callbackQuery.Message!.Chat.Id, userState);
                userState.Stage = UserState.SearchStage.ChoosingSize;
            }
            else if (userState.Stage == UserState.SearchStage.ChoosingSize)
            {
                await _validValues.SetAllNames(_shoesService);
                userState.AvailableNames = (List<string>)_validValues.AllNames;

                //await _buttonFactory.UpdateNameOptionsAsync(botClient, callbackQuery.Message.Chat.Id,userState.AvailableNames,userState);
                await _buttonFactory.RemoveInlineKeyboardAsync(botClient, callbackQuery.Message!.Chat.Id, MessageIdStorage.SearchMenuIItemId);

                await _buttonFactory.SendNameOptionsAsync(botClient, callbackQuery.Message.Chat.Id,
                userState.AvailableNames, userState);
                userState.Stage = UserState.SearchStage.ChoosingName;
            }
            else if (userState.Stage == UserState.SearchStage.ChoosingName)
            {
                await _validValues.SetAllFirms(_shoesService);
                userState.AvailableFirms = (List<string>)_validValues.AllFirms;

                //await _buttonFactory.UpdateFirmOptionsAsync(botClient, callbackQuery.Message.Chat.Id, userState.AvailableFirms,userState);

                await _buttonFactory.RemoveInlineKeyboardAsync(botClient, callbackQuery.Message!.Chat.Id, MessageIdStorage.SearchMenuIItemId);

                await _buttonFactory.SendFirmOptionsAsync(botClient, callbackQuery.Message.Chat.Id,
                    userState.AvailableFirms, userState);
                userState.Stage = UserState.SearchStage.ChoosingFirm;
            }
            else if (userState.Stage == UserState.SearchStage.ChoosingFirm)
            {
              await  _buttonFactory.UpdateSeasonsOptionsAsync(botClient, callbackQuery.Message!.Chat.Id, userState);
                userState.Stage = UserState.SearchStage.ChoosingSeason;
            }
        }
    }
}
