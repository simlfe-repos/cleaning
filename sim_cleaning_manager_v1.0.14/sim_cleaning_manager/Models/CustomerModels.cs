using System.Text.Json.Serialization;

namespace sim_cleaning_manager.Models;

public sealed record Customer(
	[property: JsonPropertyName("id")] Guid Id,
	[property: JsonPropertyName("name")] string Name,
	[property: JsonPropertyName("phone")] string Phone,
	[property: JsonPropertyName("address")] string? Address);

public sealed record CreateCustomerRequest(
	string Name,
	string Phone,
	string? Address);
