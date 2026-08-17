using sim_cleaning_manager.Constants;
using sim_cleaning_manager.Models;
using sim_cleaning_manager.Services.Api;

namespace sim_cleaning_manager.Services.Orders;

public sealed class OrderService
{
	private readonly ApiClient _apiClient;

	public OrderService(ApiClient apiClient) => _apiClient = apiClient;

	public async Task<IReadOnlyList<Order>> GetOrdersAsync(CancellationToken cancellationToken = default)
	{
		ApiException? notFound = null;
		foreach (var endpoint in ApiConfig.OrdersEndpoints)
		{
			try
			{
				var result = await _apiClient.GetAsync<List<Order>>(endpoint, cancellationToken);
				return result ?? [];
			}
			catch (ApiException ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound) { notFound = ex; }
		}
		throw notFound ?? new ApiException(System.Net.HttpStatusCode.NotFound, "Orders endpoint was not found.");
	}

	public async Task<Order?> CreateOrderAsync(CreateOrderRequest request, CancellationToken cancellationToken = default)
	{
		ApiException? notFound = null;
		foreach (var endpoint in ApiConfig.OrdersEndpoints)
		{
			try { return await _apiClient.PostAsync<CreateOrderRequest, Order>(endpoint, request, cancellationToken); }
			catch (ApiException ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound) { notFound = ex; }
		}
		throw notFound ?? new ApiException(System.Net.HttpStatusCode.NotFound, "Orders endpoint was not found.");
	}
}
