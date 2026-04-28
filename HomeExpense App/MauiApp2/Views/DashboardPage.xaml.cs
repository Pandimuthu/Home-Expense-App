using MauiApp2.ViewModels;

namespace MauiApp2;

public partial class DashboardPage : ContentPage
{
	private DashboardVM ViewModel;
	public DashboardPage(DashboardVM viewModel)
	{
		InitializeComponent();

		BindingContext = ViewModel = viewModel;
        Loaded += DashboardPage_Loaded;
	}

	private async void DashboardPage_Loaded(object? sender, EventArgs e)
	{
        ViewModel.IsLoading = true;
		try
		{
			await ViewModel.LoadExpensesAsync();
		}
		finally
		{
			ViewModel.IsLoading = false;
		}
	}
}