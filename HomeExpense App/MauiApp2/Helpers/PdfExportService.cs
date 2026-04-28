using MauiApp2.Models;
using Syncfusion.Pdf;
using Syncfusion.Pdf.Graphics;
using Syncfusion.Pdf.Grid;

namespace MauiApp2.Helpers
{
    public class PdfExportService
    {
        public static MemoryStream GenerateExpenseReport(List<Expense> expenses, string? categoryFilter, DateTime startDate, DateTime endDate)
        {
            using var document = new PdfDocument();
            PdfPage page = document.Pages.Add();

            var graphics = page.Graphics;

            // Title
            var titleFont = new PdfStandardFont(PdfFontFamily.Helvetica, 18, PdfFontStyle.Bold);
            var filterFont = new PdfStandardFont(PdfFontFamily.Helvetica, 12);
            var totalFont = new PdfStandardFont(PdfFontFamily.Helvetica, 14, PdfFontStyle.Bold);

            float yPosition = 0;

            graphics.DrawString("Home Expense Report", titleFont, PdfBrushes.DarkBlue, new Syncfusion.Drawing.PointF(0, yPosition));
            yPosition += 30;

            // Filters Summary
            if (!string.IsNullOrWhiteSpace(categoryFilter))
            {
                graphics.DrawString($"Category: {categoryFilter}", filterFont, PdfBrushes.Black, new Syncfusion.Drawing.PointF(0, yPosition));
                yPosition += 20;
            }

            graphics.DrawString($"Date Range: {startDate:dd MMM yyyy} - {endDate:dd MMM yyyy}", filterFont, PdfBrushes.Black, new Syncfusion.Drawing.PointF(0, yPosition));
            yPosition += 20;

            // Add some space
            yPosition += 10;

            // Table/Grid
            var pdfGrid = new PdfGrid();

            // Define columns
            pdfGrid.Columns.Add(5);
            pdfGrid.Headers.Add(1);

            var header = pdfGrid.Headers[0];
            header.Cells[0].Value = "Title";
            header.Cells[1].Value = "Amount";
            header.Cells[2].Value = "Category";
            header.Cells[3].Value = "Date";
            header.Cells[4].Value = "Comments";

            foreach (var exp in expenses)
            {
                PdfGridRow row = pdfGrid.Rows.Add();
                row.Cells[0].Value = exp.Title;
                row.Cells[1].Value = $"₹{exp.Amount:N0}";
                row.Cells[2].Value = exp.CategoryName;
                row.Cells[3].Value = exp.PurchaseDate.ToString("dd MMM yyyy");
                row.Cells[4].Value = exp.Comments;
            }            

            // Format table
            pdfGrid.ApplyBuiltinStyle(PdfGridBuiltinStyle.GridTable4Accent3);

            // Apply alignment
            pdfGrid.Columns[1].Format = new PdfStringFormat
            {
                Alignment = PdfTextAlignment.Right
            };

            pdfGrid.Columns[2].Format = new PdfStringFormat
            {
                Alignment = PdfTextAlignment.Center
            };

            // Draw table
            var layoutResult = pdfGrid.Draw(page, new Syncfusion.Drawing.PointF(0, yPosition));

            // Total calculation
            decimal totalAmount = expenses.Sum(e => e.Amount);

            // Draw total amount below the table
            float totalY = layoutResult.Bounds.Bottom + 20;
            layoutResult.Page.Graphics.DrawString($"Total Spent Amount: ₹{totalAmount:N0}", totalFont, PdfBrushes.DarkBlue, new Syncfusion.Drawing.PointF(0, totalY));

            // Save to stream
            var stream = new MemoryStream();
            document.Save(stream);
            stream.Position = 0;
            return stream;
        }
    }
}
