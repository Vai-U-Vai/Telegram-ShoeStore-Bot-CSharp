using Microsoft.Extensions.DependencyInjection;
using Shoes_Telegram_bot_WpfApp.ShoesStorage;
using Shoes_Telegram_bot_WpfApp.Structure;
using Shoes_Telegram_bot_WpfApp.TelegramBot.CallBackCommands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shoes_Telegram_bot_WpfApp.TelegramBot.CallBackCommands
{
    public static class Initialize
    {
        public static Dictionary<string, ICallbackCommand> CallBackCommands(IServiceProvider sp)
        {
            Dictionary<string, ICallbackCommand> commands = new Dictionary<string, ICallbackCommand>
        {
            { "search_season", sp.GetRequiredService<SeasonCallbackCommand>() },
            { "search_gender", sp.GetRequiredService<GenderCallbackCommand>() },
            { "search_name", sp.GetRequiredService<NameCallbackCommand>() },
            { "search_size", sp.GetRequiredService<SizeCallbackCommand>() },
            { "search_firm", sp.GetRequiredService<FirmCallbackCommand>() },
            { "menu", sp.GetRequiredService<MenuCallbackCommand>() },
            { "search", sp.GetRequiredService<SearchCallbackCommand>() },
            { "next", sp.GetRequiredService<NextCallbackCommand>() },
            { "showParametrs", sp.GetRequiredService<ShowParametrs>() },
            { "resetParametrs", sp.GetRequiredService<ResetParameters>() } ,
            {"keep", sp.GetRequiredService<KeepCallbackCommand>()},
            {"keepAllFindedMessages", sp.GetRequiredService<KeepAllFindedMessagesCallbackCommand>()},
            {"saveToCart", sp.GetRequiredService<SaveToCartCallbackCommand>()},
            {"delFindedMessage", sp.GetRequiredService<RemoveFindedMessageCallbackCommand>()},
            {"delAllFindedMessages", sp.GetRequiredService<RemoveAllFindedMessagesCallbackCommand>()},
            {"delFromCart", sp.GetRequiredService<RemoveCartMessageCallbackCommand>()}
        };
            return commands;
        }
    }
}
