using MauiApp2.ViewModels;

namespace MauiApp2;

public partial class CategoryPage : ContentPage
{

    public CategoryVM ViewModel;
    public CategoryPage(CategoryVM viewModel)
	{
		InitializeComponent();
        BindingContext = ViewModel = viewModel;

        Loaded += CategoryPage_Loaded;
    }

    private async void CategoryPage_Loaded(object? sender, EventArgs e)
    {
        ViewModel.CategoryList.Clear();
        await ViewModel.LoadCategoryAsync();
    }
}