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
    public class DashboardVM : ViewModelBase
    {
        private readonly IFireStoreService _fireStoreService;
        private readonly IConnectivityService _connectivityService;

        #region Constructor
        public DashboardVM(IFireStoreService fireStoreService, IConnectivityService connectivityService) : base(connectivityService)
        {
            _fireStoreService = fireStoreService;
            _connectivityService = connectivityService;
            AddExpenseCommand = new RelayCommand(OnAddExpense);
            RefreshDashboardCommand = new RelayCommand(OnRefreshDashboard);
            CurrentMonthLabel = DateTime.Now.ToString("MMMM yyyy");
        }        

        #endregion Constructor

        #region Commands
        public RelayCommand AddExpenseCommand { get; set; }
        public RelayCommand RefreshDashboardCommand { get; set; }

        #endregion Commands

        #region Properties

        private ObservableCollection<Expense> _recentExpenses;

        public ObservableCollection<Expense> RecentExpenses
        {
            get { return _recentExpenses; }
            set
            {
                _recentExpenses = value;
                OnPropertyChanged(nameof(RecentExpenses));
            }
        }

        private string _animatedTotalSpent;

        public string AnimatedTotalSpent
        {
            get { return _animatedTotalSpent; }
            set
            {
                _animatedTotalSpent = value;
                OnPropertyChanged(nameof(AnimatedTotalSpent));
            }
        }

        private string _topCategory;
        public string TopCategory
        {
            get => _topCategory;
            set
            {
                _topCategory = value;
                OnPropertyChanged(nameof(TopCategory));
            }
        }

        private double _budgetProgress;
        public double BudgetProgress
        {
            get => _budgetProgress;
            set
            {
                _budgetProgress = value;
                OnPropertyChanged(nameof(BudgetProgress));
            }
        }

        private string _currentMonthLabel;
        public string CurrentMonthLabel
        {
            get => _currentMonthLabel;
            set
            {
                _currentMonthLabel = value;
                OnPropertyChanged(nameof(CurrentMonthLabel));
            }
        }

        private bool _hasNoExpenses;
        public bool HasNoExpenses
        {
            get => _hasNoExpenses;
            set
            {
                _hasNoExpenses = value;
                OnPropertyChanged(nameof(HasNoExpenses));
            }
        }

        private ObservableCollection<CategoryData> categoryChartData;

        public ObservableCollection<CategoryData> CategoryChartData
        {
            get { return categoryChartData; }
            set
            {
                categoryChartData = value;
                OnPropertyChanged(nameof(CategoryChartData));
            }
        }

        private bool _hasChartData;

        public bool HasChartData
        {
            get { return _hasChartData; }
            set
            {
                _hasChartData = value;
                OnPropertyChanged(nameof(HasChartData));
            }
        }

        private bool _isLoading;

        public bool IsLoading
        {
            get { return _isLoading; }
            set
            {
                _isLoading = value;
                OnPropertyChanged(nameof(IsLoading));
            }
        }

        #endregion

        #region Methods

        private async void OnAddExpense()
        {
            await Shell.Current.GoToAsync(nameof(EntryPage));
        }

        private async void OnRefreshDashboard()
        {
           await LoadExpensesAsync();
        }

        public async Task LoadExpensesAsync()
        {
            AnimatedTotalSpent = $"₹{0:N0}";
            if (!await EnsureInternetAsync())
                return;

            var expenses = await _fireStoreService.GetExpensesAsync();
            var currentMonthExpenses = expenses.Where(e => e.PurchaseDate.Month == DateTime.Now.Month && e.PurchaseDate.Year == DateTime.Now.Year)
                                       .OrderByDescending(e => e.PurchaseDate)
                                       .ToList();
            RecentExpenses = new ObservableCollection<Expense>(currentMonthExpenses.Take(5));
            var total = currentMonthExpenses.Sum(e => e.Amount);
            await AnimateTotalAsync(total);

            TopCategory = currentMonthExpenses
            .GroupBy(e => e.CategoryName)
            .OrderByDescending(g => g.Sum(x => x.Amount))
            .Select(g => $"{g.Key} ({g.Sum(x => x.Amount):F0})")
            .FirstOrDefault() ?? "N/A";

            BudgetProgress = total / 15000.0; // Assuming ₹10,000 is monthly budget
            if (BudgetProgress > 1) BudgetProgress = 1;

            HasNoExpenses = currentMonthExpenses.Count == 0;

            CategoryChartData = new ObservableCollection<CategoryData>(
                                     currentMonthExpenses
                                    .GroupBy(e => e.CategoryName)
                                    .Select(g => new CategoryData
                                    {
                                        Category = g.Key,
                                        Amount = g.Sum(e => e.Amount)
                                    })
                                    .Where(g => g.Amount > 0)
                                    .OrderByDescending(g => g.Amount)
                                    .Take(5));
            HasChartData = CategoryChartData.Any();
        }

        public async Task AnimateTotalAsync(double finalValue)
        {
            double current = 0;
            int steps = 20;
            double increment = finalValue / steps;

            for (int i = 0; i <= steps; i++)
            {
                AnimatedTotalSpent = $"₹{current:N0}";
                current += increment;
                await Task.Delay(100); // controls speed
            }

            // Snap to final value at end
            AnimatedTotalSpent = $"₹{finalValue:N0}";
        }

        #endregion Methods
    }
}
