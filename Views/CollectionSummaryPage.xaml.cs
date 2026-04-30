using collector_app.Models;

namespace collector_app.Views;

public partial class CollectionSummaryPage : ContentPage
{
    private readonly Collection _collection;

    public CollectionSummaryPage(Collection collection)
    {
        InitializeComponent();
        _collection = collection;
        RefreshSummary();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        RefreshSummary();
    }

    private void RefreshSummary()
    {
        SummaryTitleLabel.Text = _collection.Name;
        OwnedCountLabel.Text = $"Posiadane przedmioty: {_collection.ItemsCount}";
        SoldCountLabel.Text = $"Przedmioty sprzedane: {_collection.SoldCount}";
        WantToSellCountLabel.Text = $"Przedmioty do sprzedazy: {_collection.ForSaleCount}";
    }
}