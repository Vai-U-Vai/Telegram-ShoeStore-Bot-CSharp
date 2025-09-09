using Shoes_Telegram_bot_WpfApp.ShoesStorage;
namespace Shoes_Telegram_bot_WpfApp.Structure
{
    public interface IProductService<TEntity> where TEntity : class
    {
        Task<IEnumerable<TEntity>> GetAllAsync();
        Task AddAsync(TEntity entity);
        Task<IEnumerable<TEntity>> FindAsync(string? selectedSeason = null,
      string? selectedGender = null,
      string? selectedSize = null,
      List<string>? selectedNames = null,
      List<string>? selectedFirms = null);
        Task<IEnumerable<string?>> GetAllNamesAsync();
        Task<IEnumerable<string?>> GetSeasonsNames(string seasonName);
        Task<IEnumerable<string?>> GetSeasonsFirms(string seasonName);
        Task<IEnumerable<string?>> GetAllFirmsAsync();
        Task<IEnumerable<string?>> GetAllSizesAsync();
        Task<IEnumerable<ShoeSizeInfo>> GetConditionSizesAsync(int shoeId, string? name, string?gender, string? size, string? firm);
        Task<IEnumerable<string>> GetStoresByShoeIdAsync(int shoeId);
    }
}
