using MauiApp2.Interfaces;
using MauiApp2.Models;
using System;
using System.Buffers.Text;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace MauiApp2.Common
{
    public class FireStoreService : IFireStoreService
    {
        private readonly HttpClient _httpClient;

        private const string ProjectId = "homeexpenseapp-c14d5";
        private const string ApiKey = "AIzaSyCESdSE2zFne7tEHv5KGE6LJzN3-pO_znY";

        public FireStoreService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        private string GetBaseUrl(string collectionName, string? documentId = null, int? pageSize = 0)
        {
            string baseUrl = $"https://firestore.googleapis.com/v1/projects/{ProjectId}/databases/(default)/documents/{collectionName}";
            if (!string.IsNullOrEmpty(documentId))
                baseUrl += $"/{documentId}";
            baseUrl += $"?";
            if (pageSize != 0)
                baseUrl += $"pageSize={pageSize}&";

            baseUrl += $"key={ApiKey}";

            return baseUrl;
        }

        public async Task AddExpenseAsync(Expense expense)
        {
            var fireStoreObj = FireStoreConverter.ConvertExpenseToFireStore(expense);

            var jsonString = JsonSerializer.Serialize(fireStoreObj);
            var content = new StringContent(jsonString, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync(GetBaseUrl("expenses"), content);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception($"Failed to add document: {error}");
            }
        }

        public async Task<List<Expense>> GetExpensesAsync()
        {
            var expenses = new List<Expense>();
            string? nextPageToken = null;
            const int pageSize = 100;

            do
            {
                var baseUrl = GetBaseUrl("expenses", pageSize: pageSize);
                if (!string.IsNullOrEmpty(nextPageToken))
                {
                    baseUrl += $"&pageToken={nextPageToken}";
                }
                try
                {
                    
                    var response = await _httpClient.GetAsync(baseUrl);
                    if (!response.IsSuccessStatusCode)
                    {
                        Console.WriteLine($"Error retrieving expenses: {response.ReasonPhrase}");
                        break;
                    }

                    var jsonResponse = await response.Content.ReadAsStringAsync();
                    var parsed = JsonDocument.Parse(jsonResponse);
                    expenses.AddRange(FireStoreConverter.ParseExpenses(jsonResponse));

                    // Check for pagination token
                    if (parsed.RootElement.TryGetProperty("nextPageToken", out var tokenProp))
                        nextPageToken = tokenProp.GetString();
                    else
                        nextPageToken = null;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error retrieving expenses: {ex.Message}");
                    break;
                }
            } while (!string.IsNullOrEmpty(nextPageToken));

            return expenses;
        }

        public async Task AddCategoryAsync(Category category)
        {
            var fireStoreObj = FireStoreConverter.ConvertCategoryToFireStore(category);

            var jsonString = JsonSerializer.Serialize(fireStoreObj);
            var content = new StringContent(jsonString, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync(GetBaseUrl("category"), content);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception($"Failed to add document: {error}");
            }
        }

        public async Task<List<Category>> GetCategorysAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync(GetBaseUrl("category"));
                if (!response.IsSuccessStatusCode)
                {
                    Console.WriteLine($"Error retrieving Categories: {response.ReasonPhrase}");
                    return new List<Category>();
                }

                var jsonResponse = await response.Content.ReadAsStringAsync();
                return FireStoreConverter.ParseCategories(jsonResponse);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error retrieving Categories: {ex.Message}");
                return new List<Category>();
            }
        }

        public async Task<bool> DeleteDocumentAsync(string collectionName, string documentId)
        {
            if (string.IsNullOrWhiteSpace(collectionName) || string.IsNullOrWhiteSpace(documentId))
                return false;

            var deleteUrl = GetBaseUrl(collectionName,documentId);

            try
            {
                var response = await _httpClient.DeleteAsync(deleteUrl);

                if (response.IsSuccessStatusCode)
                    return true;

                var error = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"Firestore delete failed: {error}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception while deleting document: {ex.Message}");
            }

            return false;
        }
    }
}
