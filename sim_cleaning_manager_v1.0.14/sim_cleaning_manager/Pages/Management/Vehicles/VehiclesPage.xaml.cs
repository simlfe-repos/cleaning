using System.Collections.ObjectModel;
using sim_cleaning_manager.Models.Management;
using sim_cleaning_manager.Services.Api;
using sim_cleaning_manager.Services.Management;

namespace sim_cleaning_manager.Pages.Management.Vehicles;

public partial class VehiclesPage : ContentPage
{
	private readonly ManagementCatalogService _service;
	public ObservableCollection<Vehicle> Vehicles { get; } = [];
	public bool IsLoading { get; private set; }

	public VehiclesPage(ManagementCatalogService service) { InitializeComponent(); _service = service; BindingContext = this; Appearing += async (_, _) => await LoadAsync(); }
	private async Task LoadAsync()
	{
		if (IsLoading) return; IsLoading = true; OnPropertyChanged(nameof(IsLoading)); ErrorLabel.IsVisible = false;
		try { var items = await _service.GetVehiclesAsync(); Vehicles.Clear(); foreach (var item in items) Vehicles.Add(item); }
		catch (ApiException ex) { ErrorLabel.Text = ex.Message; ErrorLabel.IsVisible = true; }
		catch { ErrorLabel.Text = "Could not load vehicles."; ErrorLabel.IsVisible = true; }
		finally { IsLoading = false; OnPropertyChanged(nameof(IsLoading)); }
	}
	private async void OnAddClicked(object? sender, EventArgs e)
	{
		ErrorLabel.IsVisible = false;
		if (string.IsNullOrWhiteSpace(NameEntry.Text)) { ErrorLabel.Text = "Enter a vehicle name."; ErrorLabel.IsVisible = true; return; }
		try { var item = await _service.CreateVehicleAsync(new CreateVehicleRequest(NameEntry.Text.Trim(), PlateEntry.Text?.Trim(), DriverEntry.Text?.Trim())); if (item is not null) Vehicles.Insert(0, item); else await LoadAsync(); NameEntry.Text = PlateEntry.Text = DriverEntry.Text = string.Empty; }
		catch (ApiException ex) { ErrorLabel.Text = ex.Message; ErrorLabel.IsVisible = true; }
		catch { ErrorLabel.Text = "Could not add vehicle."; ErrorLabel.IsVisible = true; }
	}
	private async void OnBackClicked(object? sender, EventArgs e) => await ((AppShell)Shell.Current).GoBackAsync();
}
