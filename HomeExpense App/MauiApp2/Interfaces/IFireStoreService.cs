using MauiApp2.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MauiApp2.Interfaces
{
    public interface IFireStoreService
    {
        Task AddExpenseAsync(Expense expense);
        Task<List<Expense>> GetExpensesAsync();
        Task AddCategoryAsync(Category category);
        Task<List<Category>> GetCategorysAsync();
        Task<bool> DeleteDocumentAsync(string docName, string docId);
    }
}
