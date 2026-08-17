using CommunityToolkit.Maui;
using Microsoft.Extensions.Logging;
using Syncfusion.Maui.Toolkit.Hosting;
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
using sim_cleaning_manager.Services.Api;
using sim_cleaning_manager.Services.Auth;
using sim_cleaning_manager.Services.Customers;
using sim_cleaning_manager.Services.Orders;
using sim_cleaning_manager.Services.Management;
using sim_cleaning_manager.Services.Storage;
using sim_cleaning_manager.ViewModels;
using sim_cleaning_manager.ViewModels.Customers;
using sim_cleaning_manager.ViewModels.Orders;
using sim_cleaning_manager.ViewModels.Signup;

namespace sim_cleaning_manager;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
			.UseMauiCommunityToolkit()
			.ConfigureSyncfusionToolkit()
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
				fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
				fonts.AddFont("SegoeUI-Semibold.ttf", "SegoeSemibold");
				fonts.AddFont("FluentSystemIcons-Regular.ttf", "FluentUI");
			});

#if DEBUG
		builder.Logging.AddDebug();
#endif

		builder.Services.AddSingleton<ApiClient>();
		builder.Services.AddSingleton<AuthService>();
		builder.Services.AddSingleton<TokenStorage>();
		builder.Services.AddSingleton<CustomerService>();
		builder.Services.AddSingleton<OrderService>();
		builder.Services.AddSingleton<ManagementCatalogService>();

		builder.Services.AddTransient<LoginViewModel>();
		builder.Services.AddTransient<LoginPage>();
		builder.Services.AddTransient<MainLayoutPage>();
		builder.Services.AddTransient<SignupViewModel>();
		builder.Services.AddTransient<SignupPage>();
		builder.Services.AddTransient<DashboardViewModel>();
		builder.Services.AddTransient<DashboardPage>();
		builder.Services.AddTransient<CustomersViewModel>();
		builder.Services.AddTransient<CustomersPage>();
		builder.Services.AddTransient<AddCustomerPage>();
		builder.Services.AddTransient<OrdersViewModel>();
		builder.Services.AddTransient<OrdersPage>();
		builder.Services.AddTransient<AddOrderPage>();
		builder.Services.AddTransient<ManagementPage>();
		builder.Services.AddTransient<DefinitionsPage>();
		builder.Services.AddTransient<VehiclesPage>();
		builder.Services.AddTransient<AreasPage>();
		builder.Services.AddTransient<ProductsPage>();
		builder.Services.AddTransient<SmsTemplatesPage>();
		builder.Services.AddTransient<SettingsPage>();

		return builder.Build();
	}
}
