using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using sim_cleaning_manager.Constants;
using sim_cleaning_manager.Models;
using sim_cleaning_manager.Services.Api;
using sim_cleaning_manager.Services.Auth;

using sim_cleaning_manager;

namespace sim_cleaning_manager.ViewModels.Signup;

public partial class SignupViewModel : ObservableObject
{
	private readonly ApiClient _apiClient;
	private readonly AuthService _authService;

	[ObservableProperty] private string companyName = string.Empty;
	[ObservableProperty] private string employeeName = string.Empty;
	[ObservableProperty] private string email = string.Empty;
	[ObservableProperty] private string phone = string.Empty;
	[ObservableProperty] private string errorMessage = string.Empty;
	[ObservableProperty] private string successMessage = string.Empty;
	[ObservableProperty] private bool isBusy;

	public bool HasError => !string.IsNullOrWhiteSpace(ErrorMessage);
	public bool HasSuccess => !string.IsNullOrWhiteSpace(SuccessMessage);

	public SignupViewModel(ApiClient apiClient, AuthService authService)
	{
		_apiClient = apiClient;
		_authService = authService;
	}

	partial void OnErrorMessageChanged(string value) => OnPropertyChanged(nameof(HasError));
	partial void OnSuccessMessageChanged(string value) => OnPropertyChanged(nameof(HasSuccess));

	[RelayCommand]
	private async Task SignupAsync()
	{
		if (IsBusy)
			return;

		ErrorMessage = string.Empty;
		SuccessMessage = string.Empty;

		if (string.IsNullOrWhiteSpace(CompanyName) || string.IsNullOrWhiteSpace(EmployeeName) ||
			string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Phone))
		{
			ErrorMessage = "Complete all fields to create the account.";
			return;
		}

		IsBusy = true;
		try
		{
			SignupResponse? response = null;
			ApiException? notFound = null;
			foreach (var endpoint in ApiConfig.SignupEndpoints)
			{
				try
				{
					response = await _apiClient.PostAsync<SignupRequest, SignupResponse>(
						endpoint,
						new SignupRequest(CompanyName.Trim(), EmployeeName.Trim(), Email.Trim(), Phone.Trim()));
					break;
				}
				catch (ApiException ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
				{
					notFound = ex;
				}
			}
			if (response is null && notFound is not null)
				throw new ApiException(notFound.StatusCode, "The account registration endpoint was not found on the backend.");

			if (response is null)
			{
				ErrorMessage = "The server returned an invalid signup response.";
				return;
			}

			if (!string.IsNullOrWhiteSpace(response.Token) && response.EmployeeId.HasValue && response.CompanyId.HasValue)
			{
				await _authService.LoginWithResponseAsync(response.Token, response.EmployeeId.Value, response.CompanyId.Value,
					response.EmployeeName ?? EmployeeName.Trim(), response.Role ?? "Administrator", response.DefaultVehicleId);
				if (Shell.Current is AppShell shell)
					shell.ShowMainArea();
				return;
			}

			SuccessMessage = string.IsNullOrWhiteSpace(response.LoginCode)
				? (response.Message ?? "Account created successfully. Please sign in.")
				: $"Account created. Your employee login code is {response.LoginCode}.";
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
			ErrorMessage = "Signup failed. Please try again.";
		}
		finally
		{
			IsBusy = false;
		}
	}

	[RelayCommand]
	private async Task BackToLoginAsync()
	{
		if (Shell.Current is AppShell shell) await shell.ShowLogin();
	}
}
