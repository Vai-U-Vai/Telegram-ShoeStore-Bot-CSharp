using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shoes_Telegram_bot_WpfApp.Help
{
    public static class IsValid
    {
        public static bool Item(string item, List<string> selectedItems)
        {
            if (selectedItems.Contains(item))
            {
                return true;
            }    
            return false;
        }
    }
}
