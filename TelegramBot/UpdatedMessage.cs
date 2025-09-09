using Shoes_Telegram_bot_WpfApp.Help;
using Shoes_Telegram_bot_WpfApp.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Telegram.Bot;
using Telegram.Bot.Types;

namespace Shoes_Telegram_bot_WpfApp.TelegramBot
{
    public class UpdatedMessage
    {
        public CartItem? CartItem { get; set; }
        public int PhotoId { get; set; } = -1;
        public int? DiscriptionId { get; set; }        
        public int ButtonsId { get; set; } = -1;
        public bool IsKeeped { get; set; } = false;
        public bool IsSaveToCartShoe { get; set; } = false;
    }
    public enum IdTypes
    {
        PhotoId,
        DiscriptionId,
        ButtonsId
    }
}
