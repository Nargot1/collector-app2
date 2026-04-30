using System.Collections.ObjectModel;

namespace collector_app.Models;

public class Collection
{
    public string Name { get; set; } = string.Empty;
    public string CustomColumnName { get; set; } = "Wlasna kolumna";
    public string CustomColumnType { get; set; } = "Tekst";
    public ObservableCollection<Item> Items { get; set; } = new();

    public int ItemsCount => Items.Count;
    public int SoldCount => Items.Count(x => x.IsSold);
    public int ForSaleCount => Items.Count(x => x.Status.Equals("Na sprzedaz", StringComparison.OrdinalIgnoreCase));

    public List<Item> GetSortedItems()
    {
        return Items
            .OrderBy(x => x.IsSold)
            .ThenBy(x => x.Name, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }
}