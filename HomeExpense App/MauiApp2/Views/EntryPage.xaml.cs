using MauiApp2.Common;
using MauiApp2.ViewModels;

namespace MauiApp2;

public partial class EntryPage : ContentPage
{
    public ExpenseEntryVM ViewModel;
	public EntryPage(ExpenseEntryVM viewModel)
	{
		InitializeComponent();
        BindingContext = ViewModel = viewModel;
        Loaded += EntryPage_Loaded;
    }

    private void EntryPage_Loaded(object? sender, EventArgs e)
    {
        ViewModel.GetCategoryList();
    }

    private async void OnCancelClickedAsync(object sender, EventArgs e)
    {
        if (!string.IsNullOrEmpty(xTitleEntry.Text) || !string.IsNullOrEmpty(AmountEntry.Text) || CategoryPicker.SelectedIndex != -1 || !string.IsNullOrEmpty(Comments.Text))
        {
            bool confirm = await DisplayAlert("Cancel Entry", "Are you sure you want to cancel and clear the details?", "Yes", "No");

            if (confirm)
            {
                // Option 1: Just clear the form
                xTitleEntry.Text = string.Empty;
                AmountEntry.Text = string.Empty;
                CategoryPicker.SelectedIndex = -1;
                ExpenseDatePicker.Date = DateTime.Today;
                Comments.Text = string.Empty;
            }
        }
    }

    private async void OnSavedClickedAsync(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(xTitleEntry.Text))
        {
            await DisplayAlert("Error", "Title is required.", "OK");
            return;
        }
        else if (string.IsNullOrWhiteSpace(AmountEntry.Text))
        {
            await DisplayAlert("Error", "Amount is required.", "OK");
            return;
        }
        else if (CategoryPicker.SelectedIndex == -1)
        {
            await DisplayAlert("Error", "Category is required.", "OK");
            return;
        }

        await ViewModel.AddExpenseAsync();

        await DisplayAlert("Success", "Expense saved successfully!", "OK");
    }
}