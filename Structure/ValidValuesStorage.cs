using Shoes_Telegram_bot_WpfApp.ShoesStorage;
using Shoes_Telegram_bot_WpfApp.Structure;

public class ValidValuesStorage
{
    //private static ValidValuesStorage _instance;
    private static readonly object _lock = new object();
    public IEnumerable<string?> AllNames { get; private set; } = new List<string>();
    public IEnumerable<string?> AllFirms { get; private set; } = new List<string>();
    public IEnumerable<string?> AllSizes { get; private set; } = new List<string>();

    public ValidValuesStorage() { }
   

    // Метод для установки списка названий обуви
    public async Task SetAllNames(IProductService<Shoes> _shoesService)
    {
        AllNames = await _shoesService.GetAllNamesAsync();
    }
    public async Task SetSeasonNames(IProductService<Shoes> _shoesService, string seasonName)
    {
        AllNames = await _shoesService.GetSeasonsNames(seasonName);
    }

    // Метод для установки списка фирм
    public async Task SetAllFirms(IProductService<Shoes> _shoesService)
    {
        AllFirms = await _shoesService.GetAllFirmsAsync();
    }
    public async Task SetSeasonFirms(IProductService<Shoes> _shoesService, string seasonName)
    {
        AllFirms = await _shoesService.GetSeasonsFirms(seasonName);
    }
    public async Task SetAllSizes(IProductService<Shoes> _shoesService)
    {
        AllSizes = await _shoesService.GetAllSizesAsync();
    }

    // Метод для добавления нового имени
    //public void AddName(string name)
    //{
    //    if (!AllNames.Contains(name))
    //    {
    //        AllNames.Add(name);
    //    }
    //}

    //// Метод для удаления имени
    //public void RemoveName(string name)
    //{
    //    if (AllNames.Contains(name))
    //    {
    //        AllNames.Remove(name);
    //    }
    //}

    //// Метод для добавления новой фирмы
    //public void AddFirm(string firm)
    //{
    //    if (!AllFirms.Contains(firm))
    //    {
    //        AllFirms.Add(firm);
    //    }
    //}

    //// Метод для удаления фирмы
    //public void RemoveFirm(string firm)
    //{
    //    if (AllFirms.Contains(firm))
    //    {
    //        AllFirms.Remove(firm);
    //    }
    //}
}
