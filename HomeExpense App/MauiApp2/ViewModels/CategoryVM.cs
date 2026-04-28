using MauiApp2.Common;
using MauiApp2.Interfaces;
using MauiApp2.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MauiApp2.ViewModels
{
    public class CategoryVM: ViewModelBase
    {
        private readonly IFireStoreService _fireStoreService;
        public CategoryVM(IFireStoreService fireStoreService, IConnectivityService connectivityService) : base(connectivityService)
        {
            _fireStoreService = fireStoreService;
            CategoryList = new ObservableCollection<Category>();
            NewCategory = new Category();
            AddCategoryCommand = new RelayCommand(async () => await AddCategoryAsync());
            DeleteCategoryCommand = new RelayCommand(async (cat) => await DeleteCategoryAsync(cat));
        }

        #region Properties

        private ObservableCollection<Category> _CategoryList;

        public ObservableCollection<Category> CategoryList
        {
            get { return _CategoryList; }
            set
            {
                _CategoryList = value;
                OnPropertyChanged(nameof(CategoryList));
            }
        }

        private Category _NewCategory;

        public Category NewCategory
        {
            get { return _NewCategory; }
            set
            {
                _NewCategory = value;
                OnPropertyChanged(nameof(NewCategory));
            }
        }

        private bool _IsBusy;

        public bool IsBusy
        {
            get { return _IsBusy; }
            set
            {
                _IsBusy = value;
                OnPropertyChanged(nameof(IsBusy));
            }
        }


        #endregion Properties

        #region Commands

        public RelayCommand AddCategoryCommand { get; set; }
        public RelayCommand DeleteCategoryCommand { get; set; }

        #endregion Commands

        #region Methods

        public async Task LoadCategoryAsync()
        {
            IsBusy = true;
            try
            {
                if (!await EnsureInternetAsync())
                    return;

                var categories = await _fireStoreService.GetCategorysAsync();
                CategoryList = new ObservableCollection<Category>(categories);
                CategoryList.OrderBy(x => x.Name).ToList();
                if (CategoryList.Count == 0)
                {
                    await Shell.Current.DisplayAlert("Error", "Category List is empty and it was required.", "OK");
                }
            }
            finally
            {
                IsBusy = false;
            }
        }

        public async Task AddCategoryAsync()
        {
            if (!await EnsureInternetAsync())
                return;

            if (string.IsNullOrWhiteSpace(NewCategory.Name))
            {
                await Shell.Current.DisplayAlert("Validation", "Please enter a category name.", "OK");
                return;
            }
            await _fireStoreService.AddCategoryAsync(NewCategory);
            NewCategory = new Category();
            await LoadCategoryAsync();
        }

        private async Task DeleteCategoryAsync(object cat)
        {
            if (!await EnsureInternetAsync())
                return;

            if (cat is Category category && category == null)
                return;

            var Category = cat as Category;
            var confirm = await Shell.Current.DisplayAlert("Delete", $"Delete '{Category.Name}'?", "Yes", "Cancel");
            if (!confirm) return;

            await _fireStoreService.DeleteDocumentAsync("category", Category.Id);
            CategoryList.Remove(Category);
        }

        #endregion Methods
    }
}
