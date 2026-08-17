using sim_cleaning_manager.ViewModels.Signup;

namespace sim_cleaning_manager.Pages.Signup;

public partial class SignupPage : ContentPage
{
	public SignupPage(SignupViewModel viewModel)
	{
		InitializeComponent();
		BindingContext = viewModel;
	}
}
