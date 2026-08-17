namespace sim_cleaning_manager.Models;

public record LoginRequest(string Code);

public record LoginResponse(
    string Token,
    Guid EmployeeId,
    Guid CompanyId,
    string EmployeeName,
    string Role,
    Guid? DefaultVehicleId);

public record CurrentUserResponse(
    Guid EmployeeId,
    Guid CompanyId,
    string EmployeeName,
    string Role,
    Guid? DefaultVehicleId);