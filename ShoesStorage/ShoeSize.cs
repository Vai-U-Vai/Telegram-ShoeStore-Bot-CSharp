using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shoes_Telegram_bot_WpfApp.ShoesStorage
{
    public class ShoeSize
    {
        public int ShoesId { get; set; }
        public int SizeId { get; set; }
        public int? StoreId { get; set; }
        public int QuantityInStock { get; set; } // количество в наличии в конкретном магазине
        public virtual Shoes? Shoes { get; set; }
        public virtual Size? Size { get; set; }
        public virtual Store? Store { get; set; }
    }
}
