using System.Text.Json.Serialization;

namespace sim_cleaning_manager.Models.Management;

public sealed record Vehicle(
	[property: JsonPropertyName("id")] Guid Id,
	[property: JsonPropertyName("name")] string Name,
	[property: JsonPropertyName("plateNumber")] string? PlateNumber,
	[property: JsonPropertyName("driverName")] string? DriverName,
	[property: JsonPropertyName("isActive")] bool IsActive = true);

public sealed record CreateVehicleRequest(string Name, string? PlateNumber, string? DriverName);

public sealed record Area(
	[property: JsonPropertyName("id")] Guid Id,
	[property: JsonPropertyName("name")] string Name,
	[property: JsonPropertyName("description")] string? Description);

public sealed record CreateAreaRequest(string Name, string? Description);

public sealed record ProductDefinition(
	[property: JsonPropertyName("id")] Guid Id,
	[property: JsonPropertyName("name")] string Name,
	[property: JsonPropertyName("type")] string Type,
	[property: JsonPropertyName("unitPrice")] decimal? UnitPrice,
	[property: JsonPropertyName("isActive")] bool IsActive = true);

public sealed record CreateProductRequest(string Name, string Type, decimal? UnitPrice);
