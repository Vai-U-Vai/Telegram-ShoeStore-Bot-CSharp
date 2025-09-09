using Microsoft.IdentityModel.Tokens;
using Shoes_Telegram_bot_WpfApp.ShoesStorage;
using System.Net.Http.Headers;
using System.Text;

public class UserState
{
    public enum SearchStage
    {
        None,
        ReadyToChoose,
        ChoosingName,
        ChoosingSize,
        ChoosingGender,
        ChoosingSeason,
        ChoosingFirm,
        ReadyToSearch
    }
    public ShoeResult ShoeResult { get; set; } = new ShoeResult();
    public List<string> SelectedNames { get; set; } = new List<string>();    
    public List<string> AvailableNames { get; set; } = new List<string>();    
    public List<string> SelectedFirms { get; set; } = new List<string>();
    public List<string> AvailableFirms { get; set; } = new List<string>();
    public List<string> AvailableSizes { get; set; } = new List<string>();

    //public int MessageId { get; set; }
    //public bool isSended {  get; set; }
    //public bool isDeleted {  get; set; }
    public SearchStage Stage { get; set; } = SearchStage.None;
  
    public string? SelectedSize { get; set; }
    public string? SelectedGender { get; set; }
    public string? SelectedSeason { get; set; }

    //public bool KeepShoe { get; set; } = false;
    //public bool saveToCartShoe { get; set; } = false;
    //public bool DelShoe { get; set; } = false;
    public override string ToString()
    {
        StringBuilder builder = new StringBuilder();
        builder.Append("Выбрано: ");
        bool isSelected = false;
        if (!SelectedSeason.IsNullOrEmpty())
        {
            builder.Append($"Сезон: {SelectedSeason}\n"); 
            isSelected = true;
        }
        if (!SelectedSize.IsNullOrEmpty())
        {
            builder.Append($"Размер: {SelectedSize}\n");
            isSelected = true;
        }
        if (!SelectedGender.IsNullOrEmpty())
        {
            builder.Append($"Пол: {SelectedGender} \n");
            isSelected = true;
        }
        if (!SelectedNames.IsNullOrEmpty())
        {
            builder.Append("Выбранные названия: ");
            foreach(string name in SelectedNames)
            {
                builder.Append(name+", ");
            }
            if (builder.Length > 2)
            {
                builder.Length -= 2;
            }
            builder.Append("\n");
            isSelected = true;
        }
        if (!SelectedFirms.IsNullOrEmpty())
        {
            builder.Append("Выбранные фирмы: ");
            foreach(string name in SelectedFirms)
            {
                builder.Append(name+", ");
            }
            if (builder.Length > 2)
            {
                builder.Length -= 2;
            }
            builder.Append("\n");
            isSelected = true;
        }
        if (!isSelected)
        {
            builder.Clear();
            builder.Append("Ничего ещё не добавлено");
        }
        return builder.ToString();
    }
    public void Reset()
    {
        SelectedSize = null;
        SelectedGender = null;
        SelectedSeason = null;
        SelectedFirms.Clear();
        SelectedNames.Clear();
    }
}
