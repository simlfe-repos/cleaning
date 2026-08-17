namespace sim_cleaning_manager.Pages.Settings;

public partial class SettingsPage : ContentPage
{
	public SettingsPage()
	{
		InitializeComponent();
	}

	private async void OnSignOutClicked(object? sender, EventArgs e)
	{
		if (Shell.Current is AppShell shell)
			await shell.SignOutAsync();
	}
}
