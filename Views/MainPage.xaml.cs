using collector_app.Models;

namespace collector_app;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
        CollectionsView.ItemsSource = App.CollectionsData.Items;
    }

    private async void OnAddCollectionClicked(object sender, EventArgs e)
    {
        var name = await DisplayPromptAsync("Nowa kolekcja", "Podaj nazwe kolekcji:");
        if (string.IsNullOrWhiteSpace(name))
        {
            return;
        }

        var normalized = name.Trim();
        var exists = App.CollectionsData.Items.Any(c => c.Name.Equals(normalized, StringComparison.OrdinalIgnoreCase));
        if (exists)
        {
            await DisplayAlert("Uwaga", "Kolekcja o tej nazwie juz istnieje.", "OK");
            return;
        }

        App.CollectionsData.Items.Add(new Collection { Name = normalized });
        TextDataStore.Save(App.CollectionsData);
    }

    private async void OnCollectionTapped(object? sender, TappedEventArgs e)
    {
        Collection? collection = null;
        if (sender is Frame frame)
        {
            collection = frame.BindingContext as Collection;
        }

        if (sender is TapGestureRecognizer tap)
        {
            collection = tap.BindingContext as Collection;
        }

        if (collection is null)
        {
            return;
        }

        await Navigation.PushAsync(new Views.CollectionPage(collection));
    }
}