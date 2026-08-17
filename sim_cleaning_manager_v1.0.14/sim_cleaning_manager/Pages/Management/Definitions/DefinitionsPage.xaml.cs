using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.Input;

namespace sim_cleaning_manager.Pages.Management.Definitions;

public partial class DefinitionsPage : ContentPage
{
	public ObservableCollection<DefinitionItem> Items { get; } = [];

	public DefinitionsPage()
	{
		InitializeComponent();
		BindingContext = this;
		Items.Add(new("Products", new AsyncRelayCommand(OpenProductsAsync)));
		Items.Add(new("Areas", new AsyncRelayCommand(OpenAreasAsync)));
		Items.Add(new("Vehicles", new AsyncRelayCommand(OpenVehiclesAsync)));
		Items.Add(new("SMS Templates", new AsyncRelayCommand(OpenTemplatesAsync)));
	}

	private Task OpenProductsAsync() => ((AppShell)Shell.Current).OpenProductsAsync();
	private Task OpenAreasAsync() => ((AppShell)Shell.Current).OpenAreasAsync();
	private Task OpenVehiclesAsync() => ((AppShell)Shell.Current).OpenVehiclesAsync();
	private Task OpenTemplatesAsync() => ((AppShell)Shell.Current).OpenSmsTemplatesAsync();
	private async void OnBackClicked(object? sender, EventArgs e) => await ((AppShell)Shell.Current).GoBackAsync();

	public sealed record DefinitionItem(string Title, IAsyncRelayCommand Command);
}
