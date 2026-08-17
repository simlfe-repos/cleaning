namespace sim_cleaning_manager.Pages.Management.Templates;
public partial class SmsTemplatesPage : ContentPage { public SmsTemplatesPage() { InitializeComponent(); } private async void OnBackClicked(object? sender, EventArgs e) => await ((AppShell)Shell.Current).GoBackAsync(); }
