using sim_cleaning_manager.Models;
using sim_cleaning_manager.Services.Api;
using sim_cleaning_manager.Services.Customers;

namespace sim_cleaning_manager.Pages.Customers;

public partial class AddCustomerPage : ContentPage
{
	private readonly CustomerService _customerService;
	private bool _isBusy;

	public AddCustomerPage(CustomerService customerService)
	{
		InitializeComponent();
		_customerService = customerService;
	}

	private async void OnSaveClicked(object? sender, EventArgs e)
	{
		if (_isBusy)
			return;

		ErrorLabel.IsVisible = false;
		var name = NameEntry.Text?.Trim() ?? string.Empty;
		var phone = PhoneEntry.Text?.Trim() ?? string.Empty;
		var address = AddressEditor.Text?.Trim();

		if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(phone))
		{
			ErrorLabel.Text = "Name and phone are required.";
			ErrorLabel.IsVisible = true;
			return;
		}

		_isBusy = true;
		BusyIndicator.IsVisible = true;
		BusyIndicator.IsRunning = true;

		try
		{
			await _customerService.CreateCustomerAsync(new CreateCustomerRequest(name, phone, address));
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
			ErrorLabel.Text = "Could not save the customer.";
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
