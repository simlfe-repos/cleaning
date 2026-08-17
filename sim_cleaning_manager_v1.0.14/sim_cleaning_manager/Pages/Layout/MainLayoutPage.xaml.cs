using Microsoft.Extensions.DependencyInjection;
using sim_cleaning_manager.Pages.Customers;
using sim_cleaning_manager.Pages.Dashboard;
using sim_cleaning_manager.Pages.Login;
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

namespace sim_cleaning_manager.Pages.Layout;

public partial class MainLayoutPage : ContentPage
{
	private readonly IServiceProvider _services;
	private readonly AuthService _authService;
	private readonly Stack<Page> _history = new();
	private bool _mobile;

	public MainLayoutPage(IServiceProvider services, AuthService authService)
	{
		InitializeComponent();
		_services = services;
		_authService = authService;
		_mobile = DeviceInfo.Idiom == DeviceIdiom.Phone;
		SizeChanged += OnSizeChanged;
	}

	private void OnSizeChanged(object? sender, EventArgs e)
	{
		var mobile = Width > 0 && Width < 700;
		if (mobile == _mobile) return;
		_mobile = mobile;
		SetNavigationVisible(GetCurrentPage() is not LoginPage and GetCurrentPage() is not SignupPage);
	}

	private void SetPage(Page page, bool pushHistory = true)
	{
		if (pushHistory && GetCurrentPage() is Page current && current != page)
			_history.Push(current);

		if (_mobile)
		{
			PageHost.IsVisible = false;
			MobilePageHost.IsVisible = true;
			MobilePageHost.Content = page;
		}
		else
		{
			MobilePageHost.IsVisible = false;
			PageHost.IsVisible = true;
			PageHost.Content = page;
		}
	}

	private Page? GetCurrentPage() => (_mobile ? MobilePageHost.Content : PageHost.Content) as Page;

	public Task ShowLoginAsync()
	{
		_history.Clear();
		var page = _services.GetRequiredService<LoginPage>();
		SetPage(page, false);
		SetNavigationVisible(false);
		return Task.CompletedTask;
	}

	public Task ShowSignupAsync()
	{
		var page = _services.GetRequiredService<SignupPage>();
		SetPage(page);
		SetNavigationVisible(false);
		return Task.CompletedTask;
	}

	public Task ShowMainAreaAsync()
	{
		_history.Clear();
		var page = _services.GetRequiredService<DashboardPage>();
		SetPage(page, false);
		SetNavigationVisible(true);
		return Task.CompletedTask;
	}

	public Task ShowCustomersAsync() => ShowMainPageAsync<CustomersPage>();
	public Task ShowOrdersAsync() => ShowMainPageAsync<OrdersPage>();
	public Task ShowManagementAsync() => ShowMainPageAsync<ManagementPage>();
	public Task ShowSettingsAsync() => ShowMainPageAsync<SettingsPage>();
	public Task ShowAddCustomerAsync() => ShowSubPageAsync<AddCustomerPage>();
	public Task ShowAddOrderAsync() => ShowSubPageAsync<AddOrderPage>();
	public Task ShowDefinitionsAsync() => ShowSubPageAsync<DefinitionsPage>();
	public Task ShowVehiclesAsync() => ShowSubPageAsync<VehiclesPage>();
	public Task ShowAreasAsync() => ShowSubPageAsync<AreasPage>();
	public Task ShowProductsAsync() => ShowSubPageAsync<ProductsPage>();
	public Task ShowSmsTemplatesAsync() => ShowSubPageAsync<SmsTemplatesPage>();

	private Task ShowMainPageAsync<T>() where T : Page
	{
		var page = _services.GetRequiredService<T>();
		SetPage(page, false);
		SetNavigationVisible(true);
		return Task.CompletedTask;
	}

	private Task ShowSubPageAsync<T>() where T : Page
	{
		var page = _services.GetRequiredService<T>();
		SetPage(page);
		SetNavigationVisible(false);
		return Task.CompletedTask;
	}

	public Task GoBackAsync()
	{
		if (_history.Count == 0)
		{
			return ShowMainAreaAsync();
		}
		var page = _history.Pop();
		SetPage(page, false);
		SetNavigationVisible(page is DashboardPage or CustomersPage or OrdersPage or ManagementPage or SettingsPage);
		return Task.CompletedTask;
	}

	private void SetNavigationVisible(bool visible)
	{
		DesktopSidebar.IsVisible = visible && !_mobile;
		MobileHeader.IsVisible = visible && _mobile;
		MobileBottomNavigation.IsVisible = visible && _mobile;
		DesktopHomeButton.IsVisible = visible;
		DesktopCustomersButton.IsVisible = visible;
		DesktopOrdersButton.IsVisible = visible;
		DesktopManagementButton.IsVisible = visible;
		DesktopSettingsButton.IsVisible = visible;
	}

	private async void OnHomeClicked(object? sender, EventArgs e) => await ShowMainAreaAsync();
	private async void OnCustomersClicked(object? sender, EventArgs e) => await ShowCustomersAsync();
	private async void OnOrdersClicked(object? sender, EventArgs e) => await ShowOrdersAsync();
	private async void OnManagementClicked(object? sender, EventArgs e) => await ShowManagementAsync();
	private async void OnSettingsClicked(object? sender, EventArgs e) => await ShowSettingsAsync();
	private async void OnSignOutClicked(object? sender, EventArgs e) => await ((AppShell)Shell.Current).SignOutAsync();
}
