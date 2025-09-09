using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shoes_Telegram_bot_WpfApp.Structure.Factory
{
    internal interface IServiceFactory
    {
        IProductService<T> CreateService<T>() where T : class;
    }
}
