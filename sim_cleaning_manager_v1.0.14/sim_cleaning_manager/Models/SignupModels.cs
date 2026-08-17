namespace sim_cleaning_manager.Models;

public sealed record SignupRequest(
	string CompanyName,
	string EmployeeName,
	string Email,
	string Phone);

public sealed record SignupResponse(
	string? Message,
	string? Token,
	Guid? EmployeeId,
	Guid? CompanyId,
	string? EmployeeName,
	string? Role,
	Guid? DefaultVehicleId,
	string? LoginCode);
