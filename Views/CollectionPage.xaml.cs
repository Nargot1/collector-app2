using System.Collections.ObjectModel;
using collector_app.Models;

namespace collector_app.Views;

public partial class CollectionPage : ContentPage
{
    private readonly Collection _collection;
    private readonly ObservableCollection<Item> _sortedItems = new();

    public CollectionPage(Collection collection)
    {
        InitializeComponent();
        _collection = collection;
        Title = collection.Name;

        CustomTypePicker.ItemsSource = new List<string> { "Tekst", "Liczba" };

        ItemsTable.ItemsSource = _sortedItems;
        CollectionTitleLabel.Text = _collection.Name;

        RefreshMetadata();
        RefreshItems();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        RefreshItems();
    }

    private void RefreshMetadata()
    {
        SummaryLabel.Text = $"Liczba przedmiotow: {_collection.ItemsCount} | Sprzedane: {_collection.SoldCount} | Do sprzedazy: {_collection.ForSaleCount}";
        CustomColumnNameEntry.Text = _collection.CustomColumnName;
        CustomTypePicker.SelectedItem = _collection.CustomColumnType;
        HeaderCustomLabel.Text = _collection.CustomColumnName;
    }

    private void RefreshItems()
    {
        _sortedItems.Clear();
        foreach (var item in _collection.GetSortedItems())
        {
            _sortedItems.Add(item);
        }

        SummaryLabel.Text = $"Liczba przedmiotow: {_collection.ItemsCount} | Sprzedane: {_collection.SoldCount} | Do sprzedazy: {_collection.ForSaleCount}";
    }

    private async void OnAddItemClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ItemEditorPage(_collection, null));
    }

    private async void OnShowSummaryClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new CollectionSummaryPage(_collection));
    }

    private async void OnEditItemClicked(object? sender, EventArgs e)
    {
        if (sender is not Button button || button.CommandParameter is not Item item)
        {
            return;
        }

        await Navigation.PushAsync(new ItemEditorPage(_collection, item));
    }

    private async void OnRemoveItemClicked(object? sender, EventArgs e)
    {
        if (sender is not Button button || button.CommandParameter is not Item item)
        {
            return;
        }

        var remove = await DisplayAlert("Potwierdzenie", $"Usunac element '{item.Name}'?", "Tak", "Nie");
        if (!remove)
        {
            return;
        }

        _collection.Items.Remove(item);
        TextDataStore.Save(App.CollectionsData);
        RefreshItems();
    }

    private void OnSaveColumnsClicked(object sender, EventArgs e)
    {
        _collection.CustomColumnName = SanitizeValue(CustomColumnNameEntry.Text, "Wlasna kolumna");

        var selectedType = CustomTypePicker.SelectedItem?.ToString();
        _collection.CustomColumnType = selectedType == "Liczba" ? "Liczba" : "Tekst";

        TextDataStore.Save(App.CollectionsData);
        RefreshMetadata();
        RefreshItems();
    }

    private static string SanitizeValue(string? text, string fallback)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return fallback;
        }

        return text.Trim();
    }
}