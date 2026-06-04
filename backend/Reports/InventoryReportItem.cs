namespace backend.Reports;

public sealed class InventoryReportItem
{
    public string ItemId { get; set; } = string.Empty;
    public string ItemName { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public int QuantityOnHand { get; set; }
    public decimal UnitCost { get; set; }
    public string Status { get; set; } = string.Empty;

    public decimal TotalValue => QuantityOnHand * UnitCost;
}
