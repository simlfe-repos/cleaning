using sim_cleaning_manager.ViewModels;

namespace sim_cleaning_manager.Pages.Dashboard;

public partial class DashboardPage : ContentPage
{
	private readonly DashboardViewModel _viewModel;

	public DashboardPage(DashboardViewModel viewModel)
	{
		InitializeComponent();
		_viewModel = viewModel;
		BindingContext = viewModel;
	}

	private void OnCarpetClicked(object? sender, EventArgs e)
	{
		_viewModel.WorkMode = "Carpet";
		UpdateModeButtons();
	}

	private void OnSeatClicked(object? sender, EventArgs e)
	{
		_viewModel.WorkMode = "Seat";
		UpdateModeButtons();
	}

	private void UpdateModeButtons()
	{
		var resources = Application.Current!.Resources;
		var primary = (Color)resources["PrimaryBlue"];
		var soft = (Color)resources["SoftGray"];
		var text = (Color)resources["DarkOnLightBackground"];
		CarpetButton.BackgroundColor = _viewModel.IsCarpetMode ? primary : soft;
		CarpetButton.TextColor = _viewModel.IsCarpetMode ? Colors.White : text;
		SeatButton.BackgroundColor = _viewModel.IsSeatMode ? primary : soft;
		SeatButton.TextColor = _viewModel.IsSeatMode ? Colors.White : text;
	}
}
