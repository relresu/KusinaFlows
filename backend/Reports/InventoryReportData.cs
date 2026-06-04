namespace backend.Reports;

public sealed class InventoryReportData
{
    public string Title { get; set; } = "Inventory Report";
    public DateTime GeneratedAt { get; set; } = DateTime.UtcNow;
    public string WarehouseName { get; set; } = "Main Warehouse";
    public string Culture { get; set; } = "en-US";
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public IReadOnlyList<InventoryReportItem> Items { get; set; } = Array.Empty<InventoryReportItem>();
    public int TotalItems => Items.Count;
    public int LowStockCount => Items.Count(item => item.QuantityOnHand <= 5);
    public decimal TotalInventoryValue => Items.Sum(item => item.TotalValue);
}
