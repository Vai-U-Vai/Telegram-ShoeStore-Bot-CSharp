using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shoes_Telegram_bot_WpfApp.ShoesStorage
{
    public class Store
    {
        public int StoreId { get; set; }
        public string Name { get; set; }
        public string Location { get; set; }
        public virtual ICollection<ShoeSize>? ShoeSizes { get; set; }
        // Другие свойства

        // Навигационное свойство для связи "многие к одному" с обувью
        public int? ShoesId { get; set; }
        public Shoes? Shoes { get; set; }
        //public Store(string name, string location)
        //{
        //    Name = name;
        //    Location = location;
        //}
    }
}
