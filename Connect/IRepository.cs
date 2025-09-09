using Shoes_Telegram_bot_WpfApp.ShoesStorage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shoes_Telegram_bot_WpfApp.Connect
{
    public interface IRepository<TEntity>
    {
        Task<TEntity?> GetByIdAsync(int id);
        Task<IEnumerable<TEntity>> GetAllAsync();
        Task AddAsync(TEntity entity);
        Task UpdateAsync(TEntity entity);
        Task DeleteAsync(int id);

        Task<IEnumerable<TEntity>> FindAsync(
         string? selectedSeason = null,
         string? selecteddGender = null,
         string? selectedSize = null,
         List<string>? selectedNames = null,
         List<string>? selectedFirms = null
        );
        Task<IEnumerable<string?>> GetAllNamesAsync();
        Task<IEnumerable<string?>> GetSeasonsNames(string seasonName);
        Task<IEnumerable<string?>> GetAllFirmsAsync();
        Task<IEnumerable<string?>> GetSeasonsFirms(string seasonName);
        Task<IEnumerable<string?>> GetAccessibleSizesAsync();
        Task<IEnumerable<ShoeSizeInfo>> GetConditionSizesAsync(int shoeId, string name, string gender, string? size, string? firm);
        Task<IEnumerable<string>> GetStoresByShoeIdAsync(int shoeId);
    }
}
