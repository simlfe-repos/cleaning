using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using sim_cleaning_manager.Services.Auth;

namespace sim_cleaning_manager.ViewModels;

public partial class DashboardViewModel : ObservableObject
{
	private readonly AuthService _authService;

	[ObservableProperty] private string employeeName = "Employee";
	[ObservableProperty] private string role = string.Empty;
	[ObservableProperty] private string workMode = "Carpet";

	public bool IsCarpetMode => WorkMode == "Carpet";
	public bool IsSeatMode => WorkMode == "Seat";

	public DashboardViewModel(AuthService authService) { _authService = authService; RefreshUser(); }
	private void RefreshUser() { var user = _authService.CurrentUser; if (user is null) return; EmployeeName = string.IsNullOrWhiteSpace(user.EmployeeName) ? "Employee" : user.EmployeeName; Role = string.IsNullOrWhiteSpace(user.Role) ? "Employee" : user.Role; }
	partial void OnWorkModeChanged(string value) { OnPropertyChanged(nameof(IsCarpetMode)); OnPropertyChanged(nameof(IsSeatMode)); }

	[RelayCommand] private void SelectCarpet() => WorkMode = "Carpet";
	[RelayCommand] private void SelectSeat() => WorkMode = "Seat";
	[RelayCommand] private async Task OpenOrdersAsync() { if (Shell.Current is AppShell shell) await shell.OpenOrdersAsync(); }
	[RelayCommand] private void OpenCustomers() { if (Shell.Current is AppShell shell) shell.ShowCustomers(); }
	[RelayCommand] private void OpenManagement() { if (Shell.Current is AppShell shell) shell.ShowManagement(); }
	[RelayCommand] private void OpenSettings() { if (Shell.Current is AppShell shell) shell.ShowSettings(); }
	[RelayCommand] private async Task SignOutAsync() { if (Shell.Current is AppShell shell) await shell.SignOutAsync(); }
}
