using Shoes_Telegram_bot_WpfApp.Connect;
using Shoes_Telegram_bot_WpfApp.ShoesStorage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shoes_Telegram_bot_WpfApp.Structure
{
    public class ProductService<TEntity> : IProductService<TEntity> where TEntity : class
    {
        private readonly IRepository<TEntity> _repository;

        public ProductService(IRepository<TEntity> repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<TEntity>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task AddAsync(TEntity entity)
        {
            await _repository.AddAsync(entity);
        }

        public async Task<IEnumerable<TEntity>> FindAsync(string? selectedSeason = null,
      string? selectedGender = null,
      string? selectedSize = null,
      List<string>? selectedNames = null,
      List<string>? selectedFirms = null)
        {
            return await _repository.FindAsync(
                                                selectedSeason,
                                                 selectedGender,
                                                 selectedSize,
                                                 selectedNames,
                                                 selectedFirms
                                                 );
        }
        public async Task<IEnumerable<string?>> GetAllNamesAsync()
        {
            // Реализация получения всех доступных названий обуви
            return await _repository.GetAllNamesAsync();
        }

        public async Task<IEnumerable<string?>> GetAllFirmsAsync()
        {
            return await _repository.GetAllFirmsAsync();
        }

        public async Task<IEnumerable<string?>> GetAllSizesAsync()
        {
            return await _repository.GetAccessibleSizesAsync();
        }

        public async Task<IEnumerable<ShoeSizeInfo>> GetConditionSizesAsync(int shoeId, string? name, string? gender, string? size, string? firm)
        {
            return await _repository.GetConditionSizesAsync(shoeId, name!, gender!, size, firm);
        }

        public async Task<IEnumerable<string>> GetStoresByShoeIdAsync(int shoeId)
        {
            return await _repository.GetStoresByShoeIdAsync(shoeId);
        }

        public async Task<IEnumerable<string?>> GetSeasonsNames(string seasonName)
        {
            return await _repository.GetSeasonsNames(seasonName);
        }
        public async Task<IEnumerable<string?>> GetSeasonsFirms(string seasonName)
        {
            return await _repository.GetSeasonsFirms(seasonName);
        }
    }
}
