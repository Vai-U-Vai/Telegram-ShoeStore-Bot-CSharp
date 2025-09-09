using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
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
    internal class NameCallbackCommand : ICallbackCommand
    {
        private ButtonFactory _buttonFactory;
        private IProductService<Shoes> _shoesService;
        private ValidValuesStorage _validValues;
        public NameCallbackCommand(ButtonFactory buttonFactory, IProductService<Shoes> shoesService, ValidValuesStorage validValues)
        {
            _buttonFactory = buttonFactory;
            _shoesService = shoesService;
            _validValues = validValues;
        }
        public async Task ExecuteAsync(ITelegramBotClient botClient, CallbackQuery callbackQuery,
                                                UserState userState, string data)
        {
            await botClient.AnswerCallbackQueryAsync(callbackQuery.Id);
            userState.Stage = UserState.SearchStage.ChoosingName;

            if (string.IsNullOrEmpty(data))
            {
                if (userState.SelectedSeason.IsNullOrEmpty())
                {
                await _validValues.SetAllNames(_shoesService);
                }
                else
                {
                    await _validValues.SetSeasonNames(_shoesService, userState.SelectedSeason!);
                }
                userState.AvailableNames = (List<string>)_validValues.AllNames;
                if (MessageIdStorage.SearchMenuIItemId == -1)
                {
                await _buttonFactory.SendNameOptionsAsync(botClient, callbackQuery.Message!.Chat.Id,
                    userState.AvailableNames, userState);
                }
                else
                {
                    await _buttonFactory.RemoveInlineKeyboardAsync(botClient, callbackQuery.Message!.Chat.Id, MessageIdStorage.SearchMenuIItemId);
                    await _buttonFactory.SendNameOptionsAsync(botClient, callbackQuery.Message.Chat.Id,
                    userState.AvailableNames, userState);                   
                }
            }
            else
            {
                if (userState.AvailableNames.Contains(data))
                {
                    if (userState.SelectedNames.Contains(data))
                    {
                        userState.SelectedNames.Remove(data);
                    }
                    else
                    {
                        userState.SelectedNames.Add(data);
                      // userState.Stage = UserState.SearchStage.ReadyToSearch;
                    }
                    await _buttonFactory.UpdateNameOptionsAsync(botClient, callbackQuery.Message!.Chat.Id,
                       userState.AvailableNames, userState);
                }           
            }
        }
    }
}
