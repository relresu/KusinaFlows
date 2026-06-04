namespace backend.Reports;

public interface IReportService
{
    Task<byte[]> GenerateReportAsync(ReportRequest request);
}
