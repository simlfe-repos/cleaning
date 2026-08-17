using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using sim_cleaning_manager.Models;
using sim_cleaning_manager.Services.Api;
using sim_cleaning_manager.Services.Customers;

namespace sim_cleaning_manager.ViewModels.Customers;

public partial class CustomersViewModel : ObservableObject
{
	private readonly CustomerService _customerService;

	public ObservableCollection<Customer> Customers { get; } = [];

	[ObservableProperty]
	private string searchText = string.Empty;

	[ObservableProperty]
	private bool isBusy;

	[ObservableProperty]
	private string errorMessage = string.Empty;

	public bool HasError => !string.IsNullOrWhiteSpace(ErrorMessage);

	public IEnumerable<Customer> FilteredCustomers =>
		string.IsNullOrWhiteSpace(SearchText)
			? Customers
			: Customers.Where(c =>
				c.Name.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
				c.Phone.Contains(SearchText, StringComparison.OrdinalIgnoreCase));

	public CustomersViewModel(CustomerService customerService)
	{
		_customerService = customerService;
	}

	partial void OnSearchTextChanged(string value) => OnPropertyChanged(nameof(FilteredCustomers));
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
			var customers = await _customerService.GetCustomersAsync();
			Customers.Clear();
			foreach (var customer in customers)
				Customers.Add(customer);
			OnPropertyChanged(nameof(FilteredCustomers));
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
			ErrorMessage = "Could not load customers.";
		}
		finally
		{
			IsBusy = false;
		}
	}

	[RelayCommand]
	private async Task AddCustomerAsync()
	{
		if (Shell.Current is AppShell shell)
			await shell.OpenAddCustomerAsync();
	}
}
