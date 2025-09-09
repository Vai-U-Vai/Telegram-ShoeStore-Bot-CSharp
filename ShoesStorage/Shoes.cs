using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shoes_Telegram_bot_WpfApp.ShoesStorage
{
    public class Shoes
    {

        public int Id { get; set; }
        public string? Article { get; set; } = string.Empty;
        public string? Name { get; set; } = string.Empty;
        public string? Firm {  get; set; } = string.Empty;
        public string? Season { get; set; } = string.Empty;
        public string? Gender { get; set; } = string.Empty;        
       // public string Size { get; set; }
        public string? Picture { get; set; } = string.Empty;
        public string? Title { get; set; } = string.Empty;
        //public Shoes(string article, string name, string season, string gender, string firm)
        //{
        //    Article = article;
        //    Name = name;
        //    Season = season;
        //    Gender = gender;
        //    Firm = firm;           
        //}
        // Навигационное свойство для связи "один ко многим" с магазинами
        public virtual ICollection<Store>? Stores { get; set; }
        public virtual ICollection<ShoeSize>? ShoeSizes { get; set; }               
        public virtual ICollection<Size>? Sizes { get; set; }               
    }
}
