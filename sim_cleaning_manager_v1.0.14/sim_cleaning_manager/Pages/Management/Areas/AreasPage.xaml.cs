using System.Collections.ObjectModel;
using sim_cleaning_manager.Models.Management;
using sim_cleaning_manager.Services.Api;
using sim_cleaning_manager.Services.Management;

namespace sim_cleaning_manager.Pages.Management.Areas;

public partial class AreasPage : ContentPage
{
	private readonly ManagementCatalogService _service;
	public ObservableCollection<Area> Areas { get; } = [];
	public bool IsLoading { get; private set; }
	public AreasPage(ManagementCatalogService service) { InitializeComponent(); _service = service; BindingContext = this; Appearing += async (_, _) => await LoadAsync(); }
	private async Task LoadAsync() { if (IsLoading) return; IsLoading = true; OnPropertyChanged(nameof(IsLoading)); try { var items = await _service.GetAreasAsync(); Areas.Clear(); foreach (var item in items) Areas.Add(item); } catch (ApiException ex) { ErrorLabel.Text = ex.Message; ErrorLabel.IsVisible = true; } catch { ErrorLabel.Text = "Could not load areas."; ErrorLabel.IsVisible = true; } finally { IsLoading = false; OnPropertyChanged(nameof(IsLoading)); } }
	private async void OnAddClicked(object? sender, EventArgs e) { ErrorLabel.IsVisible = false; if (string.IsNullOrWhiteSpace(NameEntry.Text)) { ErrorLabel.Text = "Enter an area name."; ErrorLabel.IsVisible = true; return; } try { var item = await _service.CreateAreaAsync(new CreateAreaRequest(NameEntry.Text.Trim(), DescriptionEntry.Text?.Trim())); if (item is not null) Areas.Insert(0, item); else await LoadAsync(); NameEntry.Text = DescriptionEntry.Text = string.Empty; } catch (ApiException ex) { ErrorLabel.Text = ex.Message; ErrorLabel.IsVisible = true; } catch { ErrorLabel.Text = "Could not add area."; ErrorLabel.IsVisible = true; } }
	private async void OnBackClicked(object? sender, EventArgs e) => await ((AppShell)Shell.Current).GoBackAsync();
}
