using RoscaIlincaLab7.Data;
using RoscaIlincaLab7.Models;

namespace RoscaIlincaLab7;

public partial class ListEntryPage : ContentPage
{
    readonly IShopListService service;
    int loadVersion;

    public ListEntryPage(IShopListService service)
    {
        InitializeComponent();
        this.service = service;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await LoadShopListsAsync();
    }

    async Task LoadShopListsAsync()
    {
        int version = ++loadVersion;

        if (Connectivity.Current.NetworkAccess != NetworkAccess.Internet)
        {
            await DisplayAlertAsync("Fără conexiune",
                "Verificați conexiunea la internet.", "OK");
            return;
        }

        try
        {
            string text = searchBar.Text?.Trim() ?? "";

            List<ShopList> lists;

            if (string.IsNullOrWhiteSpace(text))
            {
                lists = await service.GetShopListsAsync();
            }
            else
            {
                lists = await service.SearchShopListsAsync(text);
            }

            if (version == loadVersion)
            {
                collectionView.ItemsSource = lists;
            }
        }
        catch (HttpRequestException ex)
        {
            if (version == loadVersion)
            {
                await DisplayAlertAsync("Eroare",
                    $"Listele nu au putut fi încărcate: {ex.Message}",
                    "OK");
            }
        }
    }

    async void OnSearchTextChanged(
        object? sender, TextChangedEventArgs e)
    {
        await LoadShopListsAsync();
    }

    async void OnRefreshing(object? sender, EventArgs e)
    {
        try
        {
            await LoadShopListsAsync();
        }
        finally
        {
            refreshView.IsRefreshing = false;
        }
    }

    async void OnShopListAddedClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(ListPage),
            new Dictionary<string, object>
            {
                ["ShopList"] = new ShopList()
            });
    }

    async void OnSelectionChanged(
        object? sender, SelectionChangedEventArgs e)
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