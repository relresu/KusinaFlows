namespace backend.Reports;

public sealed class StockMovementReportItem
{
    public string ItemId { get; set; } = string.Empty;
    public string ItemName { get; set; } = string.Empty;
    public string Action { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public DateTime Timestamp { get; set; }
    public string Note { get; set; } = string.Empty;
}
