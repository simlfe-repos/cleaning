using Microsoft.Extensions.DependencyInjection;
using sim_cleaning_manager.Pages.Customers;
using sim_cleaning_manager.Pages.Dashboard;
using sim_cleaning_manager.Pages.Login;
using sim_cleaning_manager.Pages.Layout;
using sim_cleaning_manager.Pages.Management;
using sim_cleaning_manager.Pages.Management.Areas;
using sim_cleaning_manager.Pages.Management.Definitions;
using sim_cleaning_manager.Pages.Management.Products;
using sim_cleaning_manager.Pages.Management.Templates;
using sim_cleaning_manager.Pages.Management.Vehicles;
using sim_cleaning_manager.Pages.Orders;
using sim_cleaning_manager.Pages.Settings;
using sim_cleaning_manager.Pages.Signup;
using sim_cleaning_manager.Services.Auth;

namespace sim_cleaning_manager;

public partial class AppShell : Shell
{
	private readonly AuthService _authService;
	private readonly MainLayoutPage _layout;
	private bool _sessionInitialized;

	public AppShell(AuthService authService, IServiceProvider services)
	{
		InitializeComponent();
		_authService = authService;
		_layout = services.GetRequiredService<MainLayoutPage>();
		Items.Add(new ShellContent
		{
			Title = "SIM Cleaning Manager",
			Route = "MainLayout",
			Content = _layout,
			FlyoutItemIsVisible = false
		});
		Loaded += OnShellLoaded;
	}

	private async void OnShellLoaded(object? sender, EventArgs e)
	{
		if (_sessionInitialized) return;
		_sessionInitialized = true;
		var result = await _authService.RestoreSessionAsync();
		if (result == SessionRestoreResult.Authenticated || result == SessionRestoreResult.NetworkError)
			await _layout.ShowMainAreaAsync();
		else
			await _layout.ShowLoginAsync();
	}

	public Task ShowLogin() => _layout.ShowLoginAsync();
	public Task ShowMainArea() => _layout.ShowMainAreaAsync();
	public Task ShowCustomers() => _layout.ShowCustomersAsync();
	public Task ShowManagement() => _layout.ShowManagementAsync();
	public Task ShowSettings() => _layout.ShowSettingsAsync();
	public Task OpenSignupAsync() => _layout.ShowSignupAsync();
	public Task OpenOrdersAsync() => _authService.IsLoggedIn ? _layout.ShowOrdersAsync() : Task.CompletedTask;
	public Task OpenAddCustomerAsync() => _authService.IsLoggedIn ? _layout.ShowAddCustomerAsync() : Task.CompletedTask;
	public Task OpenAddOrderAsync() => _authService.IsLoggedIn ? _layout.ShowAddOrderAsync() : Task.CompletedTask;
	public Task OpenDefinitionsAsync() => _authService.IsLoggedIn ? _layout.ShowDefinitionsAsync() : Task.CompletedTask;
	public Task OpenVehiclesAsync() => _authService.IsLoggedIn ? _layout.ShowVehiclesAsync() : Task.CompletedTask;
	public Task OpenAreasAsync() => _authService.IsLoggedIn ? _layout.ShowAreasAsync() : Task.CompletedTask;
	public Task OpenProductsAsync() => _authService.IsLoggedIn ? _layout.ShowProductsAsync() : Task.CompletedTask;
	public Task OpenSmsTemplatesAsync() => _authService.IsLoggedIn ? _layout.ShowSmsTemplatesAsync() : Task.CompletedTask;
	public Task GoBackAsync() => _layout.GoBackAsync();
	public async Task SignOutAsync()
	{
		await _authService.LogoutAsync();
		await _layout.ShowLoginAsync();
	}
}
