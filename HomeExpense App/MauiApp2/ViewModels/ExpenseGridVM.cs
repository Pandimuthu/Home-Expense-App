using MauiApp2.Common;
using MauiApp2.Helpers;
using MauiApp2.Interfaces;
using MauiApp2.Models;
using System.Collections.ObjectModel;
using System.IO;
using System.Text;

namespace MauiApp2.ViewModels
{
    public partial class ExpenseGridVM : ViewModelBase
    {
        private readonly IFireStoreService _fireStoreService;
        #region Constructor
        public ExpenseGridVM(IFireStoreService fireStoreService, IConnectivityService connectivityService) : base(connectivityService)
        {
            _fireStoreService = fireStoreService;
            ApplyFiltersCommand = new RelayCommand(async() => await ApplyFiltersAsync());
            ClearFiltersCommand = new RelayCommand(async() => await ClearFiltersAsync());
            ExportCommand = new RelayCommand(ExportPdfAsync);
            DeleteExpenseCommand = new RelayCommand(async (expense) => await DeleteExpenseAsync(expense));
            //ToggleDropdownCommand = new Command(() => IsDropdownVisible = !IsDropdownVisible);
        }

        #endregion Constructor

        #region Properties

        public ObservableCollection<Expense> AllExpenses { get; set; } = [];

        private ObservableCollection<Expense> _FilteredExpenses = [];

        public ObservableCollection<Expense> FilteredExpenses
        {
            get { return _FilteredExpenses; }
            set
            {
                _FilteredExpenses = value;
                OnPropertyChanged(nameof(FilteredExpenses));
            }
        }

        private ObservableCollection<Category> _CategoryList = [];

        public ObservableCollection<Category> CategoryList
        {
            get { return _CategoryList; }
            set
            {
                _CategoryList = value;
                OnPropertyChanged(nameof(CategoryList));
            }
        }

        private Category _selectedCategoryFilter;

        public Category SelectedCategoryFilter
        {
            get { return _selectedCategoryFilter; }
            set
            {
                _selectedCategoryFilter = value;
                CheckIsFilterEnabled();
                OnPropertyChanged(nameof(SelectedCategoryFilter));
            }
        }

        private List<string> _DateFilterOptions = new List<string> { "Last Day", "Today", "Current Week", "Current Month", "Previous Month", "Custom Range" };

        public List<string> DateFilterOptions
        {
            get { return _DateFilterOptions; }
            set
            {
                _DateFilterOptions = value;
                OnPropertyChanged(nameof(DateFilterOptions));
            }
        }

        private string selectedDateFilter;
        public string SelectedDateFilter
        {
            get => selectedDateFilter;
            set
            {
                if (selectedDateFilter != value)
                {
                    selectedDateFilter = value;
                    CheckIsFilterEnabled();
                    OnPropertyChanged(nameof(SelectedDateFilter));
                }
            }
        }

        private DateTime _startDate = DateTime.Today;

        public DateTime StartDate
        {
            get { return _startDate; }
            set
            {
                _startDate = value;
                OnPropertyChanged(nameof(StartDate));
            }
        }

        private DateTime _endDate = DateTime.Today;

        public DateTime EndDate
        {
            get { return _endDate; }
            set
            {
                _endDate = value;
                OnPropertyChanged(nameof(EndDate));
            }
        }

        private int _totalAmount;
        public int TotalAmount
        {
            get => _totalAmount;
            set
            {
                _totalAmount = value;
                OnPropertyChanged(nameof(TotalAmount));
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

        //private bool _isDropdownVisible;
        //public bool IsDropdownVisible
        //{
        //    get => _isDropdownVisible;
        //    set
        //    {
        //        _isDropdownVisible = value;
        //        OnPropertyChanged(nameof(IsDropdownVisible));
        //    }
        //}

    //    public string SelectedSummary =>
    //CategoryList.Any(c => c.IsSelected)
    //    ? string.Join(", ", CategoryList.Where(c => c.IsSelected).Select(c => c.Name))
    //    : "Select Categories";


        private string _searchText;

        public string SearchText
        {
            get { return _searchText; }
            set
            {
                _searchText = value;
                CheckIsFilterEnabled();
                OnPropertyChanged(nameof(SearchText));
            }
        }

        private bool _HasFilteredExpenses;

        public bool HasFilteredExpenses
        {
            get { return _HasFilteredExpenses; }
            set
            {
                _HasFilteredExpenses = value;
                OnPropertyChanged(nameof(HasFilteredExpenses));
            }
        }

        private bool _isFilterEnabled;

        public bool IsFilterEnabled
        {
            get { return _isFilterEnabled; }
            set
            {
                _isFilterEnabled = value;
                //if (!_isFilterEnabled)
                //{
                //    FilteredExpenses.Clear();
                //}
                OnPropertyChanged(nameof(IsFilterEnabled));
            }
        }

        #endregion Properties

        #region Commands

        public RelayCommand ApplyFiltersCommand { get; set; }
        public RelayCommand ClearFiltersCommand { get; set; }
        public RelayCommand ExportCommand { get; set; }
        public RelayCommand DeleteExpenseCommand { get; set; }
        //public Command ToggleDropdownCommand { get; }


        #endregion Commands

        #region Methods

        public async Task LoadExpensesAsync()
        {
            if (!await EnsureInternetAsync())
                return;

            var expenses = await _fireStoreService.GetExpensesAsync();            
            AllExpenses = new ObservableCollection<Expense>(expenses.OrderByDescending(i => i.CreatedDate));
        }

        public async Task LoadCategoryAsync()
        {
            if (!await EnsureInternetAsync())
                return;

            CategoryList = new ObservableCollection<Category>(await _fireStoreService.GetCategorysAsync());
        }

        private async Task DeleteExpenseAsync(object exp)
        {
            if (!await EnsureInternetAsync())
                return;

            if (exp is Expense expense && expense == null)
                return;

            var Expense = exp as Expense;
            var confirm = await Shell.Current.DisplayAlert("Delete", $"Delete '{Expense?.Title}'?", "Yes", "Cancel");
            if (!confirm) return;

            await _fireStoreService.DeleteDocumentAsync("expenses", Expense.Id);
            AllExpenses.Remove(Expense);
            await ApplyFiltersAsync();
        }

        private async Task ApplyFiltersAsync()
        {
            IsBusy = true;

            await Task.Delay(100);
            HasFilteredExpenses = true;
            var filtered = AllExpenses.ToList();

            //Filter by Category
            if (SelectedCategoryFilter != null && !string.IsNullOrEmpty(SelectedCategoryFilter.Name))
            {
                filtered = filtered.Where(e => SelectedCategoryFilter.Name.Contains(e.CategoryName)).ToList();
            }
            if (!string.IsNullOrEmpty(SelectedDateFilter))
            {
                SetDateRange();
                filtered = filtered.Where(x => x.PurchaseDate.Date >= StartDate.Date && x.PurchaseDate.Date <= EndDate.Date).ToList();
            }
            if (!string.IsNullOrEmpty(SearchText))
            {
                var query = SearchText?.ToLowerInvariant() ?? "";
                filtered = filtered.Where(e => e.Title.ToLower().Contains(query) || e.CategoryName.ToLower().Contains(query) || e.Comments.ToLower().Contains(query)).ToList();
            }

            SetFilterExpenseAndTotalAmount(filtered);
            IsBusy = false;
        }

        private void SetDateRange()
        {
            var today = DateTime.Today;

            switch (SelectedDateFilter)
            {
                case "Last Day":
                    StartDate = today.AddDays(-1);
                    EndDate = today.AddDays(-1);
                    break;

                case "Today":
                    StartDate = today;
                    EndDate = today;
                    break;

                case "Current Week":
                    int diff = (7 + (today.DayOfWeek - DayOfWeek.Monday)) % 7;
                    StartDate = today.AddDays(-1 * diff);
                    EndDate = today;
                    break;

                case "Current Month":
                    StartDate = new DateTime(today.Year, today.Month, 1);
                    EndDate = today;
                    break;

                case "Previous Month":
                    var previousMonth = today.AddMonths(-1);
                    StartDate = new DateTime(previousMonth.Year, previousMonth.Month, 1);
                    EndDate = StartDate.AddMonths(1).AddDays(-1);
                    break;

                case "Custom Range":
                default:
                    break;
            }
        }

        private async Task ClearFiltersAsync()
        {
            IsBusy = true;

            try
            {
                await Task.Delay(100);
                SelectedCategoryFilter = new();
                SelectedDateFilter = string.Empty;
                SearchText = string.Empty;

                SetFilterExpenseAndTotalAmount(new());
                HasFilteredExpenses = false;
            }
            catch(Exception ex)
            {

            }
            finally
            {
                IsBusy = false;
            }            
        }

        private void SetFilterExpenseAndTotalAmount(List<Expense> expenses)
        {
            FilteredExpenses = new ObservableCollection<Expense>(expenses);
            TotalAmount = FilteredExpenses.Sum(x => x.Amount);
        }

        private void CheckIsFilterEnabled()
        {
            if (string.IsNullOrEmpty(SelectedDateFilter) && string.IsNullOrEmpty(SelectedCategoryFilter?.Name) && string.IsNullOrEmpty(SearchText))
                IsFilterEnabled = false;
            else
                IsFilterEnabled = true;
        }

        private async void ExportPdfAsync()
        {
            // selectedCategoryFilters = CategoryList.Where(i => i.IsSelected).Select(x => x.Name).ToList();
            //var selectedFilter = string.Join(",", selectedCategoryFilters);

            var beginDate = !string.IsNullOrEmpty(SelectedDateFilter) ? StartDate : FilteredExpenses.First().PurchaseDate;
            var lastDate = !string.IsNullOrEmpty(SelectedDateFilter) ? EndDate : FilteredExpenses.Last().PurchaseDate;

            var pdfStream = PdfExportService.GenerateExpenseReport(FilteredExpenses.OrderBy(x=>x.PurchaseDate).ToList(), SelectedCategoryFilter?.Name, beginDate, lastDate);
            var fileName = $"Expenses_{DateTime.Now:yyyyMMddHHmmss}.pdf";
            var filePath = Path.Combine(FileSystem.CacheDirectory, fileName);

            using (var fileStream = File.Create(filePath))
            {
                pdfStream.Seek(0, SeekOrigin.Begin);
                await pdfStream.CopyToAsync(fileStream);
            }

            await Launcher.OpenAsync(new OpenFileRequest
            {
                File = new ReadOnlyFile(filePath)
            });

            // Optionally share
            //await Share.RequestAsync(new ShareFileRequest
            //{
            //    Title = "Share Report",
            //    File = new ShareFile(filePath)
            //});

        }

        #endregion Methods
    }
}
