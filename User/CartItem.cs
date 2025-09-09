using Shoes_Telegram_bot_WpfApp.TelegramBot;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shoes_Telegram_bot_WpfApp.User
{
    public class CartItem
    {
        public CartItem() { }
        public CartItem(string path, string text, string dicription)
        {
            PhotoPath = path;
            PhotoText = text;
            Discription = dicription;
        }
        public string PhotoPath { get; set; } = string.Empty;
        public string PhotoText { get; set; } = string.Empty;
        public string Discription { get; set; } = string.Empty;
    }
}
