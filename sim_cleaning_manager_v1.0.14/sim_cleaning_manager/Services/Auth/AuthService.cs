using System.Net;
using sim_cleaning_manager.Models;
using sim_cleaning_manager.Constants;
using sim_cleaning_manager.Services.Api;
using sim_cleaning_manager.Services.Storage;

namespace sim_cleaning_manager.Services.Auth;

public sealed class AuthService
{
	private readonly ApiClient _apiClient;
	private readonly TokenStorage _tokenStorage;
	private CurrentUser? _currentUser;

	public CurrentUser? CurrentUser => _currentUser;
	public bool IsLoggedIn => _currentUser is not null;

	public AuthService(
		ApiClient apiClient,
		TokenStorage tokenStorage)
	{
		_apiClient = apiClient;
		_tokenStorage = tokenStorage;
	}

	public async Task<LoginResult> LoginAsync(
		string code,
		CancellationToken cancellationToken = default)
	{
		code = code?.Trim() ?? string.Empty;

		if (code.Length != 6 || code.Any(static c => !char.IsDigit(c)))
			return LoginResult.Failed("Enter your 6-digit login code.");

#if DEBUG
		// Development-only test account. This code is compiled out of Release builds.
		// It intentionally does not create or store a production JWT.
		if (code == "123456")
		{
			var developmentUser = new CurrentUser(
				Guid.Parse("00000000-0000-0000-0000-000000000001"),
				Guid.Parse("00000000-0000-0000-0000-000000000001"),
				"Development Employee",
				"Administrator",
				null);

			SetCurrentUser(
				developmentUser.EmployeeId,
				developmentUser.CompanyId,
				developmentUser.EmployeeName,
				developmentUser.Role,
				developmentUser.DefaultVehicleId);

			return LoginResult.Success(developmentUser);
		}
#endif

		try
		{
			var response = await _apiClient.PostAsync<LoginRequest, LoginResponse>(
				ApiConfig.LoginEndpoint,
				new LoginRequest(code),
				cancellationToken);

			if (response is null || string.IsNullOrWhiteSpace(response.Token))
				return LoginResult.Failed("The server returned an invalid login response.");

			await _tokenStorage.SaveTokenAsync(response.Token);
			SetCurrentUser(response.EmployeeId, response.CompanyId, response.EmployeeName, response.Role, response.DefaultVehicleId);

			return LoginResult.Success(_currentUser!);
		}
		catch (ApiException ex) when (ex.StatusCode == HttpStatusCode.Unauthorized)
		{
			return LoginResult.Failed("Invalid login code.");
		}
		catch (ApiException ex)
		{
			return LoginResult.Failed(ex.Message);
		}
		catch (HttpRequestException)
		{
			return LoginResult.Failed("Could not connect to the server.");
		}
		catch (TaskCanceledException) when (!cancellationToken.IsCancellationRequested)
		{
			return LoginResult.Failed("The request timed out. Please try again.");
		}
		catch (Exception)
		{
			return LoginResult.Failed("Login failed. Please try again.");
		}
	}

	public async Task LoginWithResponseAsync(
		string token,
		Guid employeeId,
		Guid companyId,
		string employeeName,
		string role,
		Guid? defaultVehicleId)
	{
		await _tokenStorage.SaveTokenAsync(token);
		SetCurrentUser(employeeId, companyId, employeeName, role, defaultVehicleId);
	}

	public async Task<SessionRestoreResult> RestoreSessionAsync(
		CancellationToken cancellationToken = default)
	{
		if (!await _tokenStorage.HasTokenAsync())
			return SessionRestoreResult.NotAuthenticated;

		try
		{
			var response = await _apiClient.GetAsync<CurrentUserResponse>(
				ApiConfig.MeEndpoint,
				cancellationToken);

			if (response is null)
			{
				await LogoutAsync();
				return SessionRestoreResult.InvalidSession;
			}

			SetCurrentUser(response.EmployeeId, response.CompanyId, response.EmployeeName, response.Role, response.DefaultVehicleId);
			return SessionRestoreResult.Authenticated;
		}
		catch (ApiException ex) when (ex.StatusCode == HttpStatusCode.Unauthorized)
		{
			await LogoutAsync();
			return SessionRestoreResult.InvalidSession;
		}
		catch (TaskCanceledException) when (!cancellationToken.IsCancellationRequested)
		{
			return SessionRestoreResult.NetworkError;
		}
		catch (HttpRequestException)
		{
			return SessionRestoreResult.NetworkError;
		}
		catch (ApiException)
		{
			return SessionRestoreResult.NetworkError;
		}
	}

	public async Task LogoutAsync()
	{
		_currentUser = null;
		_tokenStorage.RemoveToken();
		await Task.CompletedTask;
	}

	private void SetCurrentUser(
		Guid employeeId,
		Guid companyId,
		string employeeName,
		string role,
		Guid? defaultVehicleId)
	{
		_currentUser = new CurrentUser(
			employeeId,
			companyId,
			employeeName,
			role,
			defaultVehicleId);
	}
}

public sealed record CurrentUser(
	Guid EmployeeId,
	Guid CompanyId,
	string EmployeeName,
	string Role,
	Guid? DefaultVehicleId);

public sealed class LoginResult
{
	public bool Succeeded { get; }
	public string? ErrorMessage { get; }
	public CurrentUser? User { get; }

	private LoginResult(bool succeeded, string? errorMessage, CurrentUser? user)
	{
		Succeeded = succeeded;
		ErrorMessage = errorMessage;
		User = user;
	}

	public static LoginResult Success(CurrentUser user) => new(true, null, user);
	public static LoginResult Failed(string message) => new(false, message, null);
}

public enum SessionRestoreResult
{
	NotAuthenticated,
	Authenticated,
	InvalidSession,
	NetworkError
}
