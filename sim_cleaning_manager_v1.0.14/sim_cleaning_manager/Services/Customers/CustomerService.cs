using sim_cleaning_manager.Constants;
using sim_cleaning_manager.Models;
using sim_cleaning_manager.Services.Api;

namespace sim_cleaning_manager.Services.Customers;

public sealed class CustomerService
{
	private readonly ApiClient _apiClient;

	public CustomerService(ApiClient apiClient) => _apiClient = apiClient;

	public async Task<IReadOnlyList<Customer>> GetCustomersAsync(CancellationToken cancellationToken = default)
	{
		ApiException? notFound = null;
		foreach (var endpoint in ApiConfig.CustomersEndpoints)
		{
			try
			{
				var result = await _apiClient.GetAsync<List<Customer>>(endpoint, cancellationToken);
				return result ?? [];
			}
			catch (ApiException ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound) { notFound = ex; }
		}
		throw notFound ?? new ApiException(System.Net.HttpStatusCode.NotFound, "Customers endpoint was not found.");
	}

	public async Task<Customer?> CreateCustomerAsync(CreateCustomerRequest request, CancellationToken cancellationToken = default)
	{
		ApiException? notFound = null;
		foreach (var endpoint in ApiConfig.CustomersEndpoints)
		{
			try { return await _apiClient.PostAsync<CreateCustomerRequest, Customer>(endpoint, request, cancellationToken); }
			catch (ApiException ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound) { notFound = ex; }
		}
		throw notFound ?? new ApiException(System.Net.HttpStatusCode.NotFound, "Customers endpoint was not found.");
	}
}
