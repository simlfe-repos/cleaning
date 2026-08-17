using sim_cleaning_manager.Constants;
using sim_cleaning_manager.Models.Management;
using sim_cleaning_manager.Services.Api;

namespace sim_cleaning_manager.Services.Management;

public sealed class ManagementCatalogService
{
	private readonly ApiClient _apiClient;

	public ManagementCatalogService(ApiClient apiClient) => _apiClient = apiClient;

	public Task<IReadOnlyList<Vehicle>> GetVehiclesAsync(CancellationToken ct = default) =>
		GetAsync<Vehicle>(ApiConfig.VehiclesEndpoints, "Vehicles", ct);

	public Task<IReadOnlyList<Area>> GetAreasAsync(CancellationToken ct = default) =>
		GetAsync<Area>(ApiConfig.AreasEndpoints, "Areas", ct);

	public Task<IReadOnlyList<ProductDefinition>> GetProductsAsync(CancellationToken ct = default) =>
		GetAsync<ProductDefinition>(ApiConfig.ProductsEndpoints, "Products", ct);

	public Task<Vehicle?> CreateVehicleAsync(CreateVehicleRequest request, CancellationToken ct = default) =>
		PostAsync<CreateVehicleRequest, Vehicle>(ApiConfig.VehiclesEndpoints, request, "Vehicles", ct);

	public Task<Area?> CreateAreaAsync(CreateAreaRequest request, CancellationToken ct = default) =>
		PostAsync<CreateAreaRequest, Area>(ApiConfig.AreasEndpoints, request, "Areas", ct);

	public Task<ProductDefinition?> CreateProductAsync(CreateProductRequest request, CancellationToken ct = default) =>
		PostAsync<CreateProductRequest, ProductDefinition>(ApiConfig.ProductsEndpoints, request, "Products", ct);

	private async Task<IReadOnlyList<T>> GetAsync<T>(IReadOnlyList<string> endpoints, string name, CancellationToken ct)
	{
		ApiException? notFound = null;
		foreach (var endpoint in endpoints)
		{
			try
			{
				var result = await _apiClient.GetAsync<List<T>>(endpoint, ct);
				return result ?? [];
			}
			catch (ApiException ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound) { notFound = ex; }
		}
		throw notFound ?? new ApiException(System.Net.HttpStatusCode.NotFound, $"{name} endpoint was not found.");
	}

	private async Task<TResponse?> PostAsync<TRequest, TResponse>(IReadOnlyList<string> endpoints, TRequest request, string name, CancellationToken ct)
	{
		ApiException? notFound = null;
		foreach (var endpoint in endpoints)
		{
			try { return await _apiClient.PostAsync<TRequest, TResponse>(endpoint, request, ct); }
			catch (ApiException ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound) { notFound = ex; }
		}
		throw notFound ?? new ApiException(System.Net.HttpStatusCode.NotFound, $"{name} endpoint was not found.");
	}
}
