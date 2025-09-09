using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shoes_Telegram_bot_WpfApp.ShoesStorage
{
    public class ShoeResult
    {
        public int Id { get; set; }
        public string Article { get; set; }
        public string Name { get; set; }
        public string Firm { get; set; }
        public string Season { get; set; }
        public string Gender { get; set; }
        public string Picture { get; set; }
        public string Title { get; set; }
        public string SizeNames { get; set; }
        public int Quantity { get; set; }
        public string StoreName { get; set; }
        public string Location { get; set; }
    }
}
