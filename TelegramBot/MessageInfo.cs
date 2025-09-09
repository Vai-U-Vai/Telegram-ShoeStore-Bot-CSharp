using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shoes_Telegram_bot_WpfApp.TelegramBot
{
    public static class MessageInfo
    {
        public static string Text { get; set; } = string.Empty;
        public const string SEARCH_PARAMETERS_CLEARED = "Параметры поиска очищены";
        public const string UNKNOWN_COMMAND = "Неизвестная команда";
        public const string NOTHING_FOUND = "Ничего не найдено";
        public const string PHOTO_NOT_FOUND = "Фото не найдено";
        public const string CART_IS_EMPTY = "Корзина пуста";
    }
}
