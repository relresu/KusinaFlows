namespace backend.Reports;

public sealed class ReportRequest
{
    public string ReportType { get; set; } = "inventory";
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public string Culture { get; set; } = "en-US";
}
