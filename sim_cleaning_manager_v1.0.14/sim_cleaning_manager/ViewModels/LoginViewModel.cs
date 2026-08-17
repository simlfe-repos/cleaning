using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using sim_cleaning_manager.Services.Auth;

namespace sim_cleaning_manager.ViewModels;

public partial class LoginViewModel : ObservableObject
{
	private readonly AuthService _authService;

	[ObservableProperty]
	private string loginCode = string.Empty;

	[ObservableProperty]
	private string errorMessage = string.Empty;

	[ObservableProperty]
	private bool isBusy;

	public bool HasError => !string.IsNullOrWhiteSpace(ErrorMessage);

#if DEBUG
	public bool IsDevelopmentMode => true;
#else
	public bool IsDevelopmentMode => false;
#endif

	public LoginViewModel(AuthService authService)
	{
		_authService = authService;
	}

	partial void OnErrorMessageChanged(string value) =>
		OnPropertyChanged(nameof(HasError));

	partial void OnLoginCodeChanged(string value)
	{
		if (!string.IsNullOrEmpty(ErrorMessage))
			ErrorMessage = string.Empty;
	}

	[RelayCommand]
	private async Task LoginAsync()
	{
		if (IsBusy)
			return;

		ErrorMessage = string.Empty;
		IsBusy = true;

		try
		{
			var result = await _authService.LoginAsync(LoginCode);

			if (!result.Succeeded)
			{
				ErrorMessage = result.ErrorMessage ?? "Login failed.";
				return;
			}

			LoginCode = string.Empty;
			if (Shell.Current is AppShell shell)
				shell.ShowMainArea();
		}
		catch (Exception)
		{
			ErrorMessage = "Something went wrong. Please try again.";
		}
		finally
		{
			IsBusy = false;
		}
	}
}
