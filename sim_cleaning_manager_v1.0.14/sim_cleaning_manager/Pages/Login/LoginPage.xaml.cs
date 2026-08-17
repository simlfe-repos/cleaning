using sim_cleaning_manager.ViewModels;

namespace sim_cleaning_manager.Pages.Login;

public partial class LoginPage : ContentPage
{
	public LoginPage(LoginViewModel viewModel)
	{
		InitializeComponent();
		BindingContext = viewModel;
	}

	private async void OnSignupClicked(object? sender, EventArgs e)
	{
		if (Shell.Current is AppShell shell)
			await shell.OpenSignupAsync();
	}
}
