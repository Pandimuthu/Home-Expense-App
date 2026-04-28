using MauiApp2.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace MauiApp2.Common
{
    public static class FireStoreConverter
    {
        public static object ConvertExpenseToFireStore(Expense expense)
        {
            return new
            {
                fields = new Dictionary<string, object>
                {
                    { "title", new { stringValue = expense.Title } },
                    { "amount", new { integerValue = expense.Amount } },
                    { "categoryId", new { stringValue = expense.CategoryId } },
                    { "categoryName", new { stringValue = expense.CategoryName } },
                    { "purchaseDate", new { timestampValue = expense.PurchaseDate.ToUniversalTime().ToString("o") } },
                    { "comments", new { stringValue = string.IsNullOrEmpty(expense.Comments) ? string.Empty : expense.Comments } },
                    { "createdDate", new { timestampValue = expense.CreatedDate.ToUniversalTime().ToString("o") } }
                }
            };
        }

        public static object ConvertCategoryToFireStore(Category category)
        {
            return new
            {
                fields = new Dictionary<string, object>
                {
                    { "name", new { stringValue = category.Name } },
                    { "createdDate", new { timestampValue = category.CreatedDate.ToUniversalTime().ToString("o") } }
                }
            };
        }

        public static List<Expense> ParseExpenses(string jsonResponse)
        {
            var expenses = new List<Expense>();
            try
            {
                var parsedResponse = JsonDocument.Parse(jsonResponse);

                foreach (var doc in parsedResponse.RootElement.GetProperty("documents").EnumerateArray())
                {
                    expenses.Add(new Expense
                    {
                        DocumentName = doc.GetProperty("name").GetString() ?? string.Empty,
                        Title = doc.GetProperty("fields").GetProperty("title").GetProperty("stringValue").GetString() ?? string.Empty,
                        Amount = int.Parse(doc.GetProperty("fields").GetProperty("amount").GetProperty("integerValue").GetString()),
                        CategoryId = doc.GetProperty("fields").GetProperty("categoryId").GetProperty("stringValue").GetString() ?? string.Empty,
                        CategoryName = doc.GetProperty("fields").GetProperty("categoryName").GetProperty("stringValue").GetString() ?? string.Empty,
                        PurchaseDate = DateTime.Parse(doc.GetProperty("fields").GetProperty("purchaseDate").GetProperty("timestampValue").GetString()),
                        Comments = doc.GetProperty("fields").GetProperty("comments").GetProperty("stringValue").GetString() ?? string.Empty,
                        CreatedDate = DateTime.Parse(doc.GetProperty("fields").GetProperty("createdDate").GetProperty("timestampValue").GetString()),
                    });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error parsing Firestore JSON: {ex.Message}");
            }

            return expenses;
        }

        public static List<Category> ParseCategories(string jsonResponse)
        {
            var categories = new List<Category>();
            try
            {
                var parsedResponse = JsonDocument.Parse(jsonResponse);

                foreach (var doc in parsedResponse.RootElement.GetProperty("documents").EnumerateArray())
                {
                    categories.Add(new Category
                    {
                        Name = doc.GetProperty("fields").GetProperty("name").GetProperty("stringValue").GetString() ?? string.Empty,
                        CreatedDate = DateTime.Parse(doc.GetProperty("fields").GetProperty("createdDate").GetProperty("timestampValue").GetString()),
                        DocumentName = doc.GetProperty("name").GetString() ?? string.Empty,
                    });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error parsing Firestore JSON: {ex.Message}");
            }

            return categories;
        }
    }
}
