using System.Collections.ObjectModel;
using System.Globalization;
using sim_cleaning_manager.Models.Management;
using sim_cleaning_manager.Services.Api;
using sim_cleaning_manager.Services.Management;

namespace sim_cleaning_manager.Pages.Management.Products;

public partial class ProductsPage : ContentPage
{
	private readonly ManagementCatalogService _service;
	private string _type = "Carpet";
	public ObservableCollection<ProductDefinition> Products { get; } = [];
	public ProductsPage(ManagementCatalogService service) { InitializeComponent(); _service = service; BindingContext = this; Appearing += async (_, _) => await LoadAsync(); }
	private async Task LoadAsync() { try { var items = await _service.GetProductsAsync(); Products.Clear(); foreach (var item in items) if (string.Equals(item.Type, _type, StringComparison.OrdinalIgnoreCase)) Products.Add(item); } catch { } }
	private async void OnModeClicked(object? sender, EventArgs e) { _type = ReferenceEquals(sender, CarpetButton) ? "Carpet" : "Seat"; CarpetButton.BackgroundColor = _type == "Carpet" ? (Color)Application.Current!.Resources["PrimaryBlue"] : (Color)Application.Current!.Resources["SoftGray"]; CarpetButton.TextColor = _type == "Carpet" ? Colors.White : (Color)Application.Current!.Resources["DarkOnLightBackground"]; SeatButton.BackgroundColor = _type == "Seat" ? (Color)Application.Current!.Resources["PrimaryBlue"] : (Color)Application.Current!.Resources["SoftGray"]; SeatButton.TextColor = _type == "Seat" ? Colors.White : (Color)Application.Current!.Resources["DarkOnLightBackground"]; await LoadAsync(); }
	private async void OnAddClicked(object? sender, EventArgs e) { if (string.IsNullOrWhiteSpace(NameEntry.Text)) { await DisplayAlertAsync("Product", "Enter a product name.", "OK"); return; } decimal? price = null; if (!string.IsNullOrWhiteSpace(PriceEntry.Text) && decimal.TryParse(PriceEntry.Text, NumberStyles.Number, CultureInfo.InvariantCulture, out var p)) price = p; try { var item = await _service.CreateProductAsync(new CreateProductRequest(NameEntry.Text.Trim(), _type, price)); if (item is not null) Products.Insert(0, item); else await LoadAsync(); NameEntry.Text = PriceEntry.Text = string.Empty; } catch (ApiException ex) { await DisplayAlertAsync("Product", ex.Message, "OK"); } catch { await DisplayAlertAsync("Product", "Could not add product.", "OK"); } }
	private async void OnBackClicked(object? sender, EventArgs e) => await ((AppShell)Shell.Current).GoBackAsync();
}
