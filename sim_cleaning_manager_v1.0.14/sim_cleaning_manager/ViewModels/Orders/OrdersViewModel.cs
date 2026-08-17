using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using sim_cleaning_manager.Models;
using sim_cleaning_manager.Services.Api;
using sim_cleaning_manager.Services.Orders;

namespace sim_cleaning_manager.ViewModels.Orders;

public partial class OrdersViewModel : ObservableObject
{
	private readonly OrderService _orderService;

	public ObservableCollection<Order> Orders { get; } = [];

	[ObservableProperty]
	private string searchText = string.Empty;

	[ObservableProperty]
	private bool isBusy;

	[ObservableProperty]
	private string errorMessage = string.Empty;

	public bool HasError => !string.IsNullOrWhiteSpace(ErrorMessage);

	public IEnumerable<Order> FilteredOrders =>
		string.IsNullOrWhiteSpace(SearchText)
			? Orders
			: Orders.Where(o =>
				(o.OrderNumber?.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ?? false) ||
				(o.CustomerName?.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ?? false) ||
				o.Status.Contains(SearchText, StringComparison.OrdinalIgnoreCase));

	public OrdersViewModel(OrderService orderService)
	{
		_orderService = orderService;
	}

	partial void OnSearchTextChanged(string value) => OnPropertyChanged(nameof(FilteredOrders));
	partial void OnErrorMessageChanged(string value) => OnPropertyChanged(nameof(HasError));

	[RelayCommand]
	public async Task LoadAsync()
	{
		if (IsBusy)
			return;

		IsBusy = true;
		ErrorMessage = string.Empty;

		try
		{
			var orders = await _orderService.GetOrdersAsync();
			Orders.Clear();
			foreach (var order in orders)
				Orders.Add(order);
			OnPropertyChanged(nameof(FilteredOrders));
		}
		catch (ApiException ex)
		{
			ErrorMessage = ex.Message;
		}
		catch (HttpRequestException)
		{
			ErrorMessage = "Could not connect to the server.";
		}
		catch (Exception)
		{
			ErrorMessage = "Could not load orders.";
		}
		finally
		{
			IsBusy = false;
		}
	}

	[RelayCommand]
	private async Task AddOrderAsync()
	{
		if (Shell.Current is AppShell shell)
			await shell.OpenAddOrderAsync();
	}

	[RelayCommand]
	private async Task BackAsync()
	{
		if (Shell.Current is AppShell shell) await shell.GoBackAsync();
	}
}
