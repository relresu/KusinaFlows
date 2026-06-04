namespace backend.Reports;

public sealed class ExpenseReportData
{
    public string Title { get; set; } = "Expense Report";
    public DateTime GeneratedAt { get; set; } = DateTime.UtcNow;
    public string WarehouseName { get; set; } = "KusinaFlow Warehouse";
    public string Culture { get; set; } = "en-US";
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public IReadOnlyList<ExpenseReportItem> Items { get; set; } = Array.Empty<ExpenseReportItem>();
    public decimal TotalAmount => Items.Sum(item => item.Amount);
}
