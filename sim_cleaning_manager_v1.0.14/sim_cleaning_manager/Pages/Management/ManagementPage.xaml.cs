using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.Input;

namespace sim_cleaning_manager.Pages.Management;

public partial class ManagementPage : ContentPage
{
	public ObservableCollection<ManagementItem> Operations { get; } = [];
	public ObservableCollection<ManagementItem> Accounts { get; } = [];

	public ManagementPage()
	{
		InitializeComponent();
		BindingContext = this;
		Operations.Add(new("Orders", new AsyncRelayCommand(OpenOrdersAsync)));
		Operations.Add(new("Vehicles", new AsyncRelayCommand(OpenVehiclesAsync)));
		Operations.Add(new("Customers", new AsyncRelayCommand(OpenCustomersAsync)));
	}

	private async Task OpenOrdersAsync() => await ((AppShell)Shell.Current).OpenOrdersAsync();
	private async Task OpenVehiclesAsync() => await ((AppShell)Shell.Current).OpenVehiclesAsync();
	private Task OpenCustomersAsync() { ((AppShell)Shell.Current).ShowCustomers(); return Task.CompletedTask; }
	private async void OnDefinitionsClicked(object? sender, EventArgs e) => await ((AppShell)Shell.Current).OpenDefinitionsAsync();

	public sealed record ManagementItem(string Title, IAsyncRelayCommand Command);
}
