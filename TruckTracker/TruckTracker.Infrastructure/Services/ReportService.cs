using ClosedXML.Excel;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using TruckTracker.Core.DTOs.Reports;
using TruckTracker.Core.Interfaces;

namespace TruckTracker.Infrastructure.Services;

public class ReportService : IReportService
{
    // Excel and PDF share the same headers and values, so both files always match.
    private static readonly string[] Headers =
    [
        "Reference", "Customer", "Truck", "Driver", "Planned start", "Expected arrival",
        "Started", "Delivered", "Distance (km)", "Alerts", "Status"
    ];

    public byte[] BuildTripsExcel(IReadOnlyList<TripReportRow> rows)
    {
        using var workbook = new XLWorkbook();
        var sheet = workbook.Worksheets.Add("Trips");

        for (var c = 0; c < Headers.Length; c++)
            sheet.Cell(1, c + 1).Value = Headers[c];
        sheet.Row(1).Style.Font.Bold = true;

        for (var r = 0; r < rows.Count; r++)
        {
            var cells = ToCells(rows[r]);
            for (var c = 0; c < cells.Length; c++)
                sheet.Cell(r + 2, c + 1).Value = cells[c];
        }

        sheet.Columns().AdjustToContents();
        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return stream.ToArray();
    }

    public byte[] BuildTripsPdf(IReadOnlyList<TripReportRow> rows, DateTime from, DateTime to)
    {
        return Document.Create(document =>
        {
            document.Page(page =>
            {
                page.Size(PageSizes.A4.Landscape());
                page.Margin(25);
                page.DefaultTextStyle(text => text.FontSize(8));

                page.Header().Text($"Trip report {from:yyyy-MM-dd} to {to:yyyy-MM-dd}")
                    .FontSize(16).Bold();

                page.Content().PaddingTop(10).Table(table =>
                {
                    table.ColumnsDefinition(columns =>
                    {
                        foreach (var _ in Headers) columns.RelativeColumn();
                    });
                    table.Header(header =>
                    {
                        foreach (var h in Headers)
                            header.Cell().Background(Colors.Grey.Lighten2).Padding(3).Text(h).Bold();
                    });
                    foreach (var row in rows)
                        foreach (var value in ToCells(row))
                            table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten1)
                                .Padding(3).Text(value);
                });

                page.Footer().AlignCenter().Text(text =>
                {
                    text.Span("Page ");
                    text.CurrentPageNumber();
                    text.Span(" of ");
                    text.TotalPages();
                });
            });
        }).GeneratePdf();
    }

    private static string[] ToCells(TripReportRow r) =>
    [
        r.Reference, r.CustomerName, r.TruckPlate, r.DriverName,
        Format(r.PlannedStart), Format(r.ExpectedArrival), Format(r.StartedAt), Format(r.DeliveredAt),
        r.DistanceKm.ToString("0.0"), r.AlertCount.ToString(), r.Status
    ];

    private static string Format(DateTime? date) => date?.ToString("yyyy-MM-dd HH:mm") ?? "-";
}
