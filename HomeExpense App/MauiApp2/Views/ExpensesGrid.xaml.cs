using MauiApp2.ViewModels;
using System.Diagnostics;

namespace MauiApp2;

public partial class ExpensesGrid : ContentPage
{
	ExpenseGridVM ViewModel;
	public ExpensesGrid(ExpenseGridVM viewModel)
	{
		InitializeComponent();
        
        BindingContext = ViewModel = viewModel;
        this.Loaded += ExpensesGrid_Loaded;
    }

    private async void ExpensesGrid_Loaded(object? sender, EventArgs e)
    {
        ViewModel.AllExpenses.Clear();
        await ViewModel.LoadExpensesAsync();
        await ViewModel.LoadCategoryAsync();
    }
}