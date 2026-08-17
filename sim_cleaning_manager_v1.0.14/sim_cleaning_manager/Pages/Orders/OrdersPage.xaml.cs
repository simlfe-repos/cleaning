using sim_cleaning_manager.ViewModels.Orders;

namespace sim_cleaning_manager.Pages.Orders;

public partial class OrdersPage : ContentPage
{
	private readonly OrdersViewModel _viewModel;

	public OrdersPage(OrdersViewModel viewModel)
	{
		InitializeComponent();
		_viewModel = viewModel;
		BindingContext = viewModel;
	}

	protected override async void OnAppearing()
	{
		base.OnAppearing();
		await _viewModel.LoadAsync();
	}
}
