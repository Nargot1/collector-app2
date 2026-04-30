namespace collector_app.Models;

public class Item
{
    public string Name { get; set; } = string.Empty;
    public string Status { get; set; } = "Nowy";
    public decimal Price { get; set; }
    public int Rating { get; set; }
    public string Comment { get; set; } = string.Empty;
    public string CustomValue { get; set; } = string.Empty;
    public string ImagePath { get; set; } = string.Empty;

    public bool IsSold => Status.Equals("Sprzedany", StringComparison.OrdinalIgnoreCase);
}