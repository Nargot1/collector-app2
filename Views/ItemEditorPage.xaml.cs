using collector_app.Models;
using System.Globalization;
using System.Transactions;

namespace collector_app.Views;

public partial class ItemEditorPage : ContentPage
{
    private readonly Collection _collection;
    private Item? _item;
    private string _imagePath = string.Empty;

    public ItemEditorPage(Collection collection, Item? item)
    {
        InitializeComponent();
        _collection = collection;
        _item = item;

        StatusPicker.ItemsSource = new List<string> { "Nowy", "Uzyty", "Na sprzedaz", "Sprzedany", "Chce kupic" };

        CustomLabel.Text = _collection.CustomColumnName;

        if (_item is null)
        {
            TitleLabel.Text = "Nowy element";
            StatusPicker.SelectedItem = "Nowy";
            PriceEntry.Text = "0";
            RatingEntry.Text = "0";
            RefreshCustomInputState();
            UpdateImagePreview();
            return;
        }

        TitleLabel.Text = "Edycja elementu";
        NameEntry.Text = _item.Name;
        StatusPicker.SelectedItem = _item.Status;
        PriceEntry.Text = _item.Price.ToString();
        RatingEntry.Text = _item.Rating.ToString();
        CommentEditor.Text = _item.Comment;
        _imagePath = _item.ImagePath;

        if (_collection.CustomColumnType == "Liczba")
        {
            CustomNumberEntry.Text = _item.CustomValue;
        }
        else
        {
            CustomTextEntry.Text = _item.CustomValue;
        }

        RefreshCustomInputState();
        UpdateImagePreview();
    }

    private void RefreshCustomInputState()
    {
        var isNumber = _collection.CustomColumnType == "Liczba";
        CustomTextEntry.IsVisible = !isNumber;
        CustomNumberEntry.IsVisible = isNumber;
    }

    private async void OnPickImageClicked(object sender, EventArgs e)
    {
        try
        {
            var result = await FilePicker.PickAsync(new PickOptions
            {
                PickerTitle = "Wybierz grafike",
                FileTypes = FilePickerFileType.Images
            });

            if (result is null)
            {
                return;
            }

            _imagePath = result.FullPath ?? string.Empty;
            UpdateImagePreview();
        }
        catch
        {
            await DisplayAlert("Blad", "Nie udalo sie wybrac pliku.", "OK");
        }
    }

    private void UpdateImagePreview()
    {
        ImagePathLabel.Text = string.IsNullOrWhiteSpace(_imagePath) ? "Brak grafiki" : _imagePath;
        ItemImagePreview.Source = string.IsNullOrWhiteSpace(_imagePath) ? null : ImageSource.FromFile(_imagePath);
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        var name = NameEntry.Text?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(name))
        {
            await DisplayAlert("Blad", "Nazwa elementu jest wymagana.", "OK");
            return;
        }

        var priceText = (PriceEntry.Text ?? "0").Replace(',', '.');
        if (!decimal.TryParse(priceText, NumberStyles.Number, CultureInfo.InvariantCulture, out var price))
        {
            await DisplayAlert("Blad", "Cena ma niepoprawny format.", "OK");
            return;
        }

        if (!int.TryParse(RatingEntry.Text, out var rating) || rating < 0 || rating > 10)
        {
            await DisplayAlert("Blad", "Ocena musi byc liczba od 0 do 10.", "OK");
            return;
        }

        var customValue = string.Empty;
        if (_collection.CustomColumnType == "Liczba")
        {
            var customNumberText = (CustomNumberEntry.Text ?? string.Empty).Trim().Replace(',', '.');
            if (!string.IsNullOrWhiteSpace(customNumberText) && !decimal.TryParse(customNumberText, NumberStyles.Number, CultureInfo.InvariantCulture, out _))
            {
                await DisplayAlert("Blad", "Wlasna wartosc musi byc liczba.", "OK");
                return;
            }
            customValue = customNumberText;
        }
        else
        {
            customValue = (CustomTextEntry.Text ?? string.Empty).Trim();
        }

        var duplicate = _collection.Items.Any(i => !ReferenceEquals(i, _item) && i.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
        if (duplicate && _item is null)
        {
            var keep = await DisplayAlert("Duplikat", "Element o tej nazwie juz istnieje. Dodac mimo to?", "Tak", "Nie");
            if (!keep)
            {
                return;
            }
        }

        if (_item is null)
        {
            _item = new Item();
            _collection.Items.Add(_item);
        }

        _item.Name = name;
        _item.Status = StatusPicker.SelectedItem?.ToString() ?? "Nowy";
        _item.Price = price;
        _item.Rating = rating;
        _item.Comment = CommentEditor.Text?.Trim() ?? string.Empty;
        _item.CustomValue = customValue;
        _item.ImagePath = _imagePath.Trim();

        TextDataStore.Save(App.CollectionsData);
        await Navigation.PopAsync();
    }
}