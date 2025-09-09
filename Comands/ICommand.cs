using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Telegram.Bot.Types;

namespace Shoes_Telegram_bot_WpfApp.Comands
{
    public interface ICommand
    {
        Task ExecuteAsync(Message message);

    }
}
