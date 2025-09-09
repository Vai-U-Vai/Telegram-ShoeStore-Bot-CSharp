using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shoes_Telegram_bot_WpfApp.ShoesStorage
{
    public class Size
    {
        public int SizeId { get; set; }
        public string SizeName { get; set; }
        public int? QuantityInStock { get; set; } // количество пар
        public virtual ICollection<ShoeSize>? ShoeSizes { get; set; }        
    }
}
