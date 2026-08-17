using System.Collections.ObjectModel;
using System.Globalization;
using sim_cleaning_manager.Models;
using sim_cleaning_manager.Services.Api;
using sim_cleaning_manager.Services.Orders;
using sim_cleaning_manager.Services.Customers;

namespace sim_cleaning_manager.Pages.Orders;

public partial class AddOrderPage : ContentPage
{
	private readonly OrderService _orderService;
	private readonly CustomerService _customerService;
	private bool _isBusy;

	public AddOrderPage(OrderService orderService, CustomerService customerService)
	{
		InitializeComponent();
		_orderService = orderService;
		_customerService = customerService;
		Appearing += OnAppearingAsync;
	}

	private async void OnAppearingAsync(object? sender, EventArgs e)
	{
		if (CustomerPicker.ItemsSource is not null)
			return;

		try
		{
			var customers = await _customerService.GetCustomersAsync();
			CustomerPicker.ItemsSource = new ObservableCollection<Customer>(customers);
		}
		catch (Exception)
		{
			ErrorLabel.Text = "Could not load customers. Return and try again.";
			ErrorLabel.IsVisible = true;
		}
	}

	private async void OnSaveClicked(object? sender, EventArgs e)
	{
		if (_isBusy)
			return;

		ErrorLabel.IsVisible = false;

		if (CustomerPicker.SelectedItem is not Customer customer || customer.Id == Guid.Empty)
		{
			ErrorLabel.Text = "Select a customer.";
			ErrorLabel.IsVisible = true;
			return;
		}

		var customerId = customer.Id;

		if (!decimal.TryParse(SquareMetersEntry.Text?.Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out var squareMeters) || squareMeters <= 0)
		{
			ErrorLabel.Text = "Enter a valid square-meter value.";
			ErrorLabel.IsVisible = true;
			return;
		}

		if (!decimal.TryParse(PriceEntry.Text?.Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out var price) || price < 0)
		{
			ErrorLabel.Text = "Enter a valid price.";
			ErrorLabel.IsVisible = true;
			return;
		}

		_isBusy = true;
		BusyIndicator.IsVisible = true;
		BusyIndicator.IsRunning = true;

		try
		{
			await _orderService.CreateOrderAsync(new CreateOrderRequest(customerId, squareMeters, price, NotesEditor.Text?.Trim()));
			await ((AppShell)Shell.Current).GoBackAsync();
		}
		catch (ApiException ex)
		{
			ErrorLabel.Text = ex.Message;
			ErrorLabel.IsVisible = true;
		}
		catch (HttpRequestException)
		{
			ErrorLabel.Text = "Could not connect to the server.";
			ErrorLabel.IsVisible = true;
		}
		catch (Exception)
		{
			ErrorLabel.Text = "Could not save the order.";
			ErrorLabel.IsVisible = true;
		}
		finally
		{
			_isBusy = false;
			BusyIndicator.IsRunning = false;
			BusyIndicator.IsVisible = false;
		}
	}

	private async void OnBackClicked(object? sender, EventArgs e)
	{
		await ((AppShell)Shell.Current).GoBackAsync();
	}
}
