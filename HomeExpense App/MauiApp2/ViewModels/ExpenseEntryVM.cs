using MauiApp2.Common;
using MauiApp2.Interfaces;
using MauiApp2.Models;

namespace MauiApp2.ViewModels
{
    public class ExpenseEntryVM : ViewModelBase
    {
        private readonly IFireStoreService _fireStoreService;

        #region Constructor
        public ExpenseEntryVM(IFireStoreService fireStoreService, IConnectivityService connectivityService) : base(connectivityService)
        {
			_fireStoreService = fireStoreService;
			ExpenseModel = new Expense();
        }

        #endregion Constructor

        #region Properties

        private Expense _ExpenseModel;

		public Expense ExpenseModel
		{
			get { return _ExpenseModel; }
			set
			{
				_ExpenseModel = value;
				OnPropertyChanged(nameof(ExpenseModel));
			}
		}

		private List<Category> _CategoryList;

		public List<Category> CategoryList
		{
			get { return _CategoryList; }
			set
			{
				_CategoryList = value;
				OnPropertyChanged(nameof(CategoryList));
			}
		}

		private Category _SelectedCategory;

		public Category SelectedCategory
		{
			get { return _SelectedCategory; }
			set
			{
				_SelectedCategory = value;
				if (_SelectedCategory != null)
				{
					ExpenseModel.CategoryName = _SelectedCategory.Name;
					ExpenseModel.CategoryId = _SelectedCategory.Id;
				}
				OnPropertyChanged(nameof(SelectedCategory));
			}
		}

		private bool isEditMode;

		public bool IsEditMode
		{
			get { return isEditMode; }
			set
			{
				isEditMode = value;
				OnPropertyChanged(nameof(IsEditMode));
			}
		}

		#endregion Properties

		#region Methods

		public async void GetCategoryList()
		{
            if (!await EnsureInternetAsync())
                return;

            List<Category> categories = await _fireStoreService.GetCategorysAsync();
			CategoryList = categories.OrderBy(x => x.Name).ToList();
			if (CategoryList.Count == 0)
			{
				await Shell.Current.DisplayAlert("Error", "Category List is empty and it was required.", "OK");
			}
		}

        public async Task AddExpenseAsync()
        {
            if (!await EnsureInternetAsync())
                return;

            await _fireStoreService.AddExpenseAsync(ExpenseModel);
			ExpenseModel = new Expense();
			SelectedCategory = null;
		}

        #endregion Methods


    }
}
