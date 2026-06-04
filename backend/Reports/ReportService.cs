using System.Linq;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace backend.Reports;

public sealed class ReportService : IReportService
{
    public Task<byte[]> GenerateReportAsync(ReportRequest request)
    {
        request.ReportType = request.ReportType?.ToLowerInvariant() ?? "inventory";

        byte[] pdf = request.ReportType switch
        {
            "stock-movements" => GenerateStockMovementPdf(request),
            "expenses" => GenerateExpensePdf(request),
            _ => GenerateInventoryPdf(request)
        };

        return Task.FromResult(pdf);
    }

    private static byte[] GenerateInventoryPdf(ReportRequest request)
    {
        var reportData = BuildInventoryReportData(request);
        var document = new InventoryReportDocument(reportData);
        return document.GeneratePdf();
    }

    private static byte[] GenerateStockMovementPdf(ReportRequest request)
    {
        var reportData = BuildStockMovementReportData(request);
        var document = new StockMovementReportDocument(reportData);
        return document.GeneratePdf();
    }

    private static byte[] GenerateExpensePdf(ReportRequest request)
    {
        var reportData = BuildExpenseReportData(request);
        var document = new ExpenseReportDocument(reportData);
        return document.GeneratePdf();
    }

    private static InventoryReportData BuildInventoryReportData(ReportRequest request)
    {
        return new InventoryReportData
        {
            Title = "Inventory Summary Report",
            GeneratedAt = DateTime.UtcNow,
            WarehouseName = "KusinaFlow Warehouse",
            Culture = request.Culture ?? "en-US",
            StartDate = request.StartDate,
            EndDate = request.EndDate,
            Items = new List<InventoryReportItem>
            {
                new() { ItemId = "A100", ItemName = "Rice", Category = "Grains", QuantityOnHand = 120, UnitCost = 35.50m, Status = "Safe" },
                new() { ItemId = "B210", ItemName = "Cooking Oil", Category = "Oils", QuantityOnHand = 22, UnitCost = 180.00m, Status = "Low Stock" },
                new() { ItemId = "C330", ItemName = "Fresh Tomatoes", Category = "Produce", QuantityOnHand = 8, UnitCost = 42.75m, Status = "Low Stock" },
                new() { ItemId = "D450", ItemName = "Seasoning Mix", Category = "Condiments", QuantityOnHand = 55, UnitCost = 15.00m, Status = "Safe" }
            }
        };
    }

    private static StockMovementReportData BuildStockMovementReportData(ReportRequest request)
    {
        var rangeStart = request.StartDate ?? DateTime.UtcNow.AddDays(-7);
        var rangeEnd = request.EndDate ?? DateTime.UtcNow;

        return new StockMovementReportData
        {
            Title = "Stock Movement Report",
            GeneratedAt = DateTime.UtcNow,
            WarehouseName = "KusinaFlow Warehouse",
            Culture = request.Culture ?? "en-US",
            StartDate = rangeStart,
            EndDate = rangeEnd,
            Items = new List<StockMovementReportItem>
            {
                new() { ItemId = "A100", ItemName = "Rice", Action = "stock-in", Quantity = 100, Timestamp = rangeStart.AddHours(2), Note = "Received from supplier" },
                new() { ItemId = "B210", ItemName = "Cooking Oil", Action = "stock-out", Quantity = 30, Timestamp = rangeStart.AddDays(1).AddHours(4), Note = "Used in kitchen" },
                new() { ItemId = "C330", ItemName = "Fresh Tomatoes", Action = "stock-in", Quantity = 50, Timestamp = rangeStart.AddDays(2).AddHours(9), Note = "Received fresh produce" },
                new() { ItemId = "D450", ItemName = "Seasoning Mix", Action = "stock-out", Quantity = 10, Timestamp = rangeStart.AddDays(3).AddHours(11), Note = "Ingredients used" }
            }
        };
    }

    private static ExpenseReportData BuildExpenseReportData(ReportRequest request)
    {
        var rangeStart = request.StartDate ?? DateTime.UtcNow.AddDays(-7);
        var rangeEnd = request.EndDate ?? DateTime.UtcNow;

        return new ExpenseReportData
        {
            Title = "Expense Report",
            GeneratedAt = DateTime.UtcNow,
            WarehouseName = "KusinaFlow Warehouse",
            Culture = request.Culture ?? "en-US",
            StartDate = rangeStart,
            EndDate = rangeEnd,
            Items = new List<ExpenseReportItem>
            {
                new() { ItemId = "A100", ItemName = "Rice", Amount = 1500.00m, Supplier = "Local Farm", Timestamp = rangeStart.AddHours(3), Description = "Purchase of rice bags" },
                new() { ItemId = "B210", ItemName = "Cooking Oil", Amount = 720.00m, Supplier = "Oil Supplier", Timestamp = rangeStart.AddDays(1).AddHours(5), Description = "Purchase of cooking oil" },
                new() { ItemId = "C330", ItemName = "Fresh Tomatoes", Amount = 380.00m, Supplier = "Veggie Market", Timestamp = rangeStart.AddDays(2).AddHours(8), Description = "Purchase of tomatoes" }
            }
        };
    }
}

internal sealed class InventoryReportDocument : IDocument
{
    private readonly InventoryReportData _data;

    public InventoryReportDocument(InventoryReportData data)
    {
        _data = data;
    }

    public DocumentMetadata GetMetadata() => DocumentMetadata.Default;

    public void Compose(IDocumentContainer container)
    {
        container.Page(page =>
        {
            page.Size(PageSizes.A4);
            page.Margin(25);
            page.PageColor(Colors.White);
            page.DefaultTextStyle(x => x.FontSize(10).FontColor(Colors.Black));

            page.Header().Element(ComposeHeader);
            page.Content().Element(ComposeContent);
            page.Footer().AlignCenter().Text(text =>
            {
                text.Span("Page ");
                text.CurrentPageNumber();
                text.Span(" of ");
                text.TotalPages();
            });
        });
    }

    private void ComposeHeader(IContainer container)
    {
        container.Row(row =>
        {
            row.RelativeItem().Column(stack =>
            {
                stack.Spacing(5);
                stack.Item().Text(_data.Title).FontSize(18).SemiBold();
                stack.Item().Text($"Warehouse: {_data.WarehouseName}").FontSize(10);
                stack.Item().Text($"Generated: {_data.GeneratedAt.ToString("yyyy-MM-dd HH:mm", System.Globalization.CultureInfo.GetCultureInfo(_data.Culture))}").FontSize(10);
            });

            row.ConstantItem(120).AlignRight().Column(stack =>
            {
                stack.Spacing(2);
                stack.Item().Text("Summary").SemiBold();
                stack.Item().Text($"Items: {_data.TotalItems}");
                stack.Item().Text($"Low Stock: {_data.LowStockCount}");
                stack.Item().Text($"Value: {_data.TotalInventoryValue.ToString("C", System.Globalization.CultureInfo.GetCultureInfo(_data.Culture))}");
            });
        });
    }

    private void ComposeContent(IContainer container)
    {
        container.Column(column =>
        {
            column.Spacing(15);
            column.Item().Element(ComposeFilters);
            column.Item().Element(ComposeTable);
        });
    }

    private void ComposeFilters(IContainer container)
    {
        container.Row(row =>
        {
            row.RelativeItem().Text("Report filters").SemiBold();
            row.ConstantItem(220).Text(GetDateRangeText());
        });
    }

    private string GetDateRangeText()
    {
        if (_data.StartDate.HasValue && _data.EndDate.HasValue)
        {
            return $"{_data.StartDate.Value:yyyy-MM-dd} → {_data.EndDate.Value:yyyy-MM-dd}";
        }

        if (_data.StartDate.HasValue)
        {
            return $"From {_data.StartDate.Value:yyyy-MM-dd}";
        }

        if (_data.EndDate.HasValue)
        {
            return $"Through {_data.EndDate.Value:yyyy-MM-dd}";
        }

        return "All dates";
    }

    private void ComposeTable(IContainer container)
    {
        container.Table(table =>
        {
            table.ColumnsDefinition(columns =>
            {
                columns.ConstantColumn(60);
                columns.RelativeColumn();
                columns.ConstantColumn(80);
                columns.ConstantColumn(80);
                columns.ConstantColumn(80);
                columns.ConstantColumn(70);
            });

            table.Header(header =>
            {
                header.Cell().Element(CellStyle).Text("Item ID").SemiBold();
                header.Cell().Element(CellStyle).Text("Name").SemiBold();
                header.Cell().Element(CellStyle).AlignRight().Text("Category").SemiBold();
                header.Cell().Element(CellStyle).AlignRight().Text("Quantity").SemiBold();
                header.Cell().Element(CellStyle).AlignRight().Text("Unit Cost").SemiBold();
                header.Cell().Element(CellStyle).AlignRight().Text("Total Value").SemiBold();
            });

            foreach (var item in _data.Items)
            {
                table.Cell().Element(CellStyle).Text(item.ItemId);
                table.Cell().Element(CellStyle).Text(item.ItemName);
                table.Cell().Element(CellStyle).AlignRight().Text(item.Category);
                table.Cell().Element(CellStyle).AlignRight().Text(item.QuantityOnHand.ToString());
                table.Cell().Element(CellStyle).AlignRight().Text(item.UnitCost.ToString("C", System.Globalization.CultureInfo.GetCultureInfo(_data.Culture)));
                table.Cell().Element(CellStyle).AlignRight().Text(item.TotalValue.ToString("C", System.Globalization.CultureInfo.GetCultureInfo(_data.Culture)));
            }

            table.Footer(footer =>
            {
                footer.Cell().ColumnSpan(4).Element(CellStyle).Text("Totals").SemiBold();
                footer.Cell().Element(CellStyle).AlignRight().Text(_data.Items.Sum(i => i.QuantityOnHand).ToString());
                footer.Cell().Element(CellStyle).AlignRight().Text(_data.TotalInventoryValue.ToString("C", System.Globalization.CultureInfo.GetCultureInfo(_data.Culture))).SemiBold();
            });
        });
    }

    private static IContainer CellStyle(IContainer container)
    {
        return container.Padding(5).Border(1).BorderColor(Colors.Grey.Lighten2);
    }
}

internal sealed class StockMovementReportDocument : IDocument
{
    private readonly StockMovementReportData _data;

    public StockMovementReportDocument(StockMovementReportData data)
    {
        _data = data;
    }

    public DocumentMetadata GetMetadata() => DocumentMetadata.Default;

    public void Compose(IDocumentContainer container)
    {
        container.Page(page =>
        {
            page.Size(PageSizes.A4);
            page.Margin(25);
            page.PageColor(Colors.White);
            page.DefaultTextStyle(x => x.FontSize(10).FontColor(Colors.Black));

            page.Header().Element(ComposeHeader);
            page.Content().Element(ComposeContent);
            page.Footer().AlignCenter().Text(text =>
            {
                text.Span("Page ");
                text.CurrentPageNumber();
                text.Span(" of ");
                text.TotalPages();
            });
        });
    }

    private void ComposeHeader(IContainer container)
    {
        container.Row(row =>
        {
            row.RelativeItem().Column(stack =>
            {
                stack.Spacing(5);
                stack.Item().Text(_data.Title).FontSize(18).SemiBold();
                stack.Item().Text($"Warehouse: {_data.WarehouseName}").FontSize(10);
                stack.Item().Text($"Generated: {_data.GeneratedAt.ToString("yyyy-MM-dd HH:mm", System.Globalization.CultureInfo.GetCultureInfo(_data.Culture))}").FontSize(10);
            });

            row.ConstantItem(120).AlignRight().Column(stack =>
            {
                stack.Spacing(2);
                stack.Item().Text("Summary").SemiBold();
                stack.Item().Text($"Movements: {_data.TotalMovements}");
            });
        });
    }

    private void ComposeContent(IContainer container)
    {
        container.Column(column =>
        {
            column.Spacing(15);
            column.Item().Element(ComposeFilters);
            column.Item().Element(ComposeTable);
        });
    }

    private void ComposeFilters(IContainer container)
    {
        container.Row(row =>
        {
            row.RelativeItem().Text("Report filters").SemiBold();
            row.ConstantItem(220).Text(GetDateRangeText());
        });
    }

    private string GetDateRangeText()
    {
        if (_data.StartDate.HasValue && _data.EndDate.HasValue)
        {
            return $"{_data.StartDate.Value:yyyy-MM-dd} → {_data.EndDate.Value:yyyy-MM-dd}";
        }

        if (_data.StartDate.HasValue)
        {
            return $"From {_data.StartDate.Value:yyyy-MM-dd}";
        }

        if (_data.EndDate.HasValue)
        {
            return $"Through {_data.EndDate.Value:yyyy-MM-dd}";
        }

        return "All dates";
    }

    private void ComposeTable(IContainer container)
    {
        container.Table(table =>
        {
            table.ColumnsDefinition(columns =>
            {
                columns.ConstantColumn(80);
                columns.ConstantColumn(90);
                columns.RelativeColumn();
                columns.ConstantColumn(70);
                columns.ConstantColumn(90);
            });

            table.Header(header =>
            {
                header.Cell().Element(CellStyle).Text("Timestamp").SemiBold();
                header.Cell().Element(CellStyle).Text("Action").SemiBold();
                header.Cell().Element(CellStyle).Text("Item").SemiBold();
                header.Cell().Element(CellStyle).AlignRight().Text("Quantity").SemiBold();
                header.Cell().Element(CellStyle).Text("Note").SemiBold();
            });

            foreach (var item in _data.Items)
            {
                table.Cell().Element(CellStyle).Text(item.Timestamp.ToString("yyyy-MM-dd HH:mm", System.Globalization.CultureInfo.GetCultureInfo(_data.Culture)));
                table.Cell().Element(CellStyle).Text(item.Action);
                table.Cell().Element(CellStyle).Text(item.ItemName);
                table.Cell().Element(CellStyle).AlignRight().Text(item.Quantity.ToString());
                table.Cell().Element(CellStyle).Text(item.Note);
            }
        });
    }

    private static IContainer CellStyle(IContainer container)
    {
        return container.Padding(5).Border(1).BorderColor(Colors.Grey.Lighten2);
    }
}

internal sealed class ExpenseReportDocument : IDocument
{
    private readonly ExpenseReportData _data;

    public ExpenseReportDocument(ExpenseReportData data)
    {
        _data = data;
    }

    public DocumentMetadata GetMetadata() => DocumentMetadata.Default;

    public void Compose(IDocumentContainer container)
    {
        container.Page(page =>
        {
            page.Size(PageSizes.A4);
            page.Margin(25);
            page.PageColor(Colors.White);
            page.DefaultTextStyle(x => x.FontSize(10).FontColor(Colors.Black));

            page.Header().Element(ComposeHeader);
            page.Content().Element(ComposeContent);
            page.Footer().AlignCenter().Text(text =>
            {
                text.Span("Page ");
                text.CurrentPageNumber();
                text.Span(" of ");
                text.TotalPages();
            });
        });
    }

    private void ComposeHeader(IContainer container)
    {
        container.Row(row =>
        {
            row.RelativeItem().Column(stack =>
            {
                stack.Spacing(5);
                stack.Item().Text(_data.Title).FontSize(18).SemiBold();
                stack.Item().Text($"Warehouse: {_data.WarehouseName}").FontSize(10);
                stack.Item().Text($"Generated: {_data.GeneratedAt.ToString("yyyy-MM-dd HH:mm", System.Globalization.CultureInfo.GetCultureInfo(_data.Culture))}").FontSize(10);
            });

            row.ConstantItem(120).AlignRight().Column(stack =>
            {
                stack.Spacing(2);
                stack.Item().Text("Summary").SemiBold();
                stack.Item().Text($"Total: {_data.TotalAmount.ToString("C", System.Globalization.CultureInfo.GetCultureInfo(_data.Culture))}");
            });
        });
    }

    private void ComposeContent(IContainer container)
    {
        container.Column(column =>
        {
            column.Spacing(15);
            column.Item().Element(ComposeFilters);
            column.Item().Element(ComposeTable);
        });
    }

    private void ComposeFilters(IContainer container)
    {
        container.Row(row =>
        {
            row.RelativeItem().Text("Report filters").SemiBold();
            row.ConstantItem(220).Text(GetDateRangeText());
        });
    }

    private string GetDateRangeText()
    {
        if (_data.StartDate.HasValue && _data.EndDate.HasValue)
        {
            return $"{_data.StartDate.Value:yyyy-MM-dd} → {_data.EndDate.Value:yyyy-MM-dd}";
        }

        if (_data.StartDate.HasValue)
        {
            return $"From {_data.StartDate.Value:yyyy-MM-dd}";
        }

        if (_data.EndDate.HasValue)
        {
            return $"Through {_data.EndDate.Value:yyyy-MM-dd}";
        }

        return "All dates";
    }

    private void ComposeTable(IContainer container)
    {
        container.Table(table =>
        {
            table.ColumnsDefinition(columns =>
            {
                columns.ConstantColumn(80);
                columns.RelativeColumn();
                columns.ConstantColumn(90);
                columns.ConstantColumn(90);
                columns.ConstantColumn(70);
            });

            table.Header(header =>
            {
                header.Cell().Element(CellStyle).Text("Timestamp").SemiBold();
                header.Cell().Element(CellStyle).Text("Item").SemiBold();
                header.Cell().Element(CellStyle).AlignRight().Text("Amount").SemiBold();
                header.Cell().Element(CellStyle).Text("Supplier").SemiBold();
                header.Cell().Element(CellStyle).Text("Description").SemiBold();
            });

            foreach (var item in _data.Items)
            {
                table.Cell().Element(CellStyle).Text(item.Timestamp.ToString("yyyy-MM-dd HH:mm", System.Globalization.CultureInfo.GetCultureInfo(_data.Culture)));
                table.Cell().Element(CellStyle).Text(item.ItemName);
                table.Cell().Element(CellStyle).AlignRight().Text(item.Amount.ToString("C", System.Globalization.CultureInfo.GetCultureInfo(_data.Culture)));
                table.Cell().Element(CellStyle).Text(item.Supplier);
                table.Cell().Element(CellStyle).Text(item.Description);
            }

            table.Footer(footer =>
            {
                footer.Cell().ColumnSpan(2).Element(CellStyle).Text("Total").SemiBold();
                footer.Cell().Element(CellStyle).AlignRight().Text(_data.TotalAmount.ToString("C", System.Globalization.CultureInfo.GetCultureInfo(_data.Culture))).SemiBold();
                footer.Cell().ColumnSpan(2).Element(CellStyle).Text(string.Empty);
            });
        });
    }

    private static IContainer CellStyle(IContainer container)
    {
        return container.Padding(5).Border(1).BorderColor(Colors.Grey.Lighten2);
    }
}
