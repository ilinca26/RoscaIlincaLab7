using RoscaIlincaLab7.Data;
using RoscaIlincaLab7.Models;

namespace RoscaIlincaLab7;

public partial class ListEntryPage : ContentPage
{
    readonly ShoppingListDatabase database;

    public ListEntryPage(ShoppingListDatabase database)
    {
        this.database = database;
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadListsAsync(searchBar.Text ?? string.Empty);
    }

    async Task LoadListsAsync(string text)
    {
        collectionView.ItemsSource =
            string.IsNullOrWhiteSpace(text)
            ? await database.GetShopListsAsync()
            : await database.SearchShopListsAsync(text);
    }

    async void OnSearchTextChanged(object? sender, TextChangedEventArgs e)
    {
        await LoadListsAsync(e.NewTextValue ?? string.Empty);
    }

    async void OnShopListAddedClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(ListPage),
            new Dictionary<string, object>
            {
                ["ShopList"] = new ShopList()
            });
    }

    async void OnSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not ShopList slist)
            return;

        collectionView.SelectedItem = null;

        await Shell.Current.GoToAsync(nameof(ListPage),
            new Dictionary<string, object>
            {
                ["ShopList"] = slist
            });
    }
}