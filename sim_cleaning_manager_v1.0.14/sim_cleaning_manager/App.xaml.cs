using Microsoft.Extensions.DependencyInjection;
using sim_cleaning_manager.Services.Auth;

namespace sim_cleaning_manager;

public partial class App : Application
{
	private readonly AuthService _authService;
	private readonly IServiceProvider _services;

	public App(AuthService authService, IServiceProvider services)
	{
		InitializeComponent();
		UserAppTheme = AppTheme.Light;
		_authService = authService;
		_services = services;
	}

	protected override Window CreateWindow(IActivationState? activationState)
	{
		return new Window(new AppShell(_authService, _services));
	}
}
