using System.Text.Json.Serialization;

namespace sim_cleaning_manager.Models;

public sealed record Order(
	[property: JsonPropertyName("id")] Guid Id,
	[property: JsonPropertyName("orderNumber")] string? OrderNumber,
	[property: JsonPropertyName("customerId")] Guid CustomerId,
	[property: JsonPropertyName("customerName")] string? CustomerName,
	[property: JsonPropertyName("status")] string Status,
	[property: JsonPropertyName("squareMeters")] decimal SquareMeters,
	[property: JsonPropertyName("price")] decimal Price,
	[property: JsonPropertyName("createdAt")] DateTimeOffset? CreatedAt);

public sealed record CreateOrderRequest(
	Guid CustomerId,
	decimal SquareMeters,
	decimal Price,
	string? Notes);
