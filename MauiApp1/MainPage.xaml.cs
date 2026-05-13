using System.Collections.ObjectModel;

namespace MauiApp1;

public partial class MainPage : ContentPage
{
    private ObservableCollection<string> items = new();

    public MainPage()
    {
        InitializeComponent();

        ItemsCollectionView.ItemsSource = items;

        UpdateCount();
    }

    private void OnAddClicked(object sender, EventArgs e)
    {
        string name = ProductEntry.Text?.Trim();

        if (string.IsNullOrWhiteSpace(name))
        {
            ErrorLabel.Text = "Błąd: wpisz nazwę produktu";
            return;
        }

        string category = CategoryPicker.SelectedItem?.ToString() ?? "Spożywcze";

        items.Add($"{name} - {category}");

        ProductEntry.Text = string.Empty;
        ErrorLabel.Text = string.Empty;

        UpdateCount();
    }

    private void OnClearClicked(object sender, EventArgs e)
    {
        items.Clear();
        ErrorLabel.Text = string.Empty;

        UpdateCount();
    }

    private void UpdateCount()
    {
        CountLabel.Text = $"Liczba pozycji: {items.Count}";
    }
}