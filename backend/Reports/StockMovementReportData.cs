namespace backend.Reports;

public sealed class StockMovementReportData
{
    public string Title { get; set; } = "Stock Movement Report";
    public DateTime GeneratedAt { get; set; } = DateTime.UtcNow;
    public string WarehouseName { get; set; } = "KusinaFlow Warehouse";
    public string Culture { get; set; } = "en-US";
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public IReadOnlyList<StockMovementReportItem> Items { get; set; } = Array.Empty<StockMovementReportItem>();
    public int TotalMovements => Items.Count;
}
