using MauiApp2.Common;

namespace MauiApp2.Models
{
    public class Expense
    {
        public string DocumentName { get; set; }
        public string Id => DocumentName?.Split('/').LastOrDefault();
        public string Title { get; set; }
        public int Amount { get; set; }
        public string CategoryId { get; set; }       // Reference to Category document ID
        public string CategoryName { get; set; }     // For display and filter
        public DateTime PurchaseDate { get; set; } = DateTime.Now;
        public string Comments { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
    }
}
