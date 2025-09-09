using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Serilog;
using Shoes_Telegram_bot_WpfApp.Comands;
using Shoes_Telegram_bot_WpfApp.Connect;
using Shoes_Telegram_bot_WpfApp.ShoesStorage;
using Shoes_Telegram_bot_WpfApp.Structure;
using Shoes_Telegram_bot_WpfApp.TelegramBot;
using System.Configuration;
using System.Data;
using System.IO;
using System.Windows;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.InputFiles;

namespace Shoes_Telegram_bot_WpfApp
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
    }


}
