using Microsoft.AspNetCore.Mvc;

namespace backend.Reports;

[ApiController]
[Route("api/[controller]")]
public sealed class ReportController : ControllerBase
{
    private readonly IReportService _reportService;

    public ReportController(IReportService reportService)
    {
        _reportService = reportService;
    }

    [HttpGet("inventory")]
    [Produces("application/pdf")]
    public async Task<IActionResult> GetInventoryReport([FromQuery] ReportRequest request)
    {
        request.ReportType = "inventory";
        var pdf = await _reportService.GenerateReportAsync(request);
        var fileName = $"inventory-report-{DateTime.UtcNow:yyyyMMddHHmmss}.pdf";
        return File(pdf, "application/pdf", fileName);
    }

    [HttpGet("stock-movements")]
    [Produces("application/pdf")]
    public async Task<IActionResult> GetStockMovementsReport([FromQuery] ReportRequest request)
    {
        request.ReportType = "stock-movements";
        var pdf = await _reportService.GenerateReportAsync(request);
        var fileName = $"stock-movements-report-{DateTime.UtcNow:yyyyMMddHHmmss}.pdf";
        return File(pdf, "application/pdf", fileName);
    }

    [HttpGet("expenses")]
    [Produces("application/pdf")]
    public async Task<IActionResult> GetExpenseReport([FromQuery] ReportRequest request)
    {
        request.ReportType = "expenses";
        var pdf = await _reportService.GenerateReportAsync(request);
        var fileName = $"expense-report-{DateTime.UtcNow:yyyyMMddHHmmss}.pdf";
        return File(pdf, "application/pdf", fileName);
    }
}
