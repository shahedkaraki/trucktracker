using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using ClosedXML.Excel;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using TruckTracker.Core.DTOs.Reports;
using TruckTracker.Core.Interfaces;

namespace TruckTracker.Infrastructure.Services
{
    public class ReportService : IReportService
    {
        public byte[] GenerateTripReportExcel(IEnumerable<TripReportRow> rows, string title = "Trip Report")
        {
            var rowList = rows?.ToList() ?? new List<TripReportRow>();

            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Trip Report");

            string[] headers =
            [
                "Trip ID",
                "Trip Code",
                "Truck Plate",
                "Driver",
                "Origin",
                "Destination",
                "Status",
                "Started At",
                "Completed At"
            ];

            for (int col = 0; col < headers.Length; col++)
            {
                var cell = worksheet.Cell(1, col + 1);
                cell.Value = headers[col];
                cell.Style.Font.Bold = true;
                cell.Style.Fill.BackgroundColor = XLColor.LightGray;
            }

            for (int i = 0; i < rowList.Count; i++)
            {
                var item = rowList[i];
                int r = i + 2;

                worksheet.Cell(r, 1).Value = item.TripId;
                worksheet.Cell(r, 2).Value = item.TripCode;
                worksheet.Cell(r, 3).Value = item.TruckPlate;
                worksheet.Cell(r, 4).Value = item.DriverName;
                worksheet.Cell(r, 5).Value = item.Origin;
                worksheet.Cell(r, 6).Value = item.Destination;
                worksheet.Cell(r, 7).Value = item.Status;
                worksheet.Cell(r, 8).Value = item.StartedAt?.ToString("yyyy-MM-dd HH:mm") ?? "-";
                worksheet.Cell(r, 9).Value = item.CompletedAt?.ToString("yyyy-MM-dd HH:mm") ?? "-";
            }

            worksheet.Columns().AdjustToContents();

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return stream.ToArray();
        }

        public byte[] GenerateTripReportPdf(IEnumerable<TripReportRow> rows, string title = "Trip Report")
        {
            var rowList = rows?.ToList() ?? new List<TripReportRow>();

            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4.Landscape());
                    page.Margin(20);
                    page.DefaultTextStyle(x => x.FontSize(9));

                    page.Header()
                        .Text(title)
                        .SemiBold()
                        .FontSize(16)
                        .FontColor(Colors.Blue.Darken2);

                    page.Content()
                        .PaddingVertical(10)
                        .Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.ConstantColumn(55);
                                columns.RelativeColumn(1.2f);
                                columns.RelativeColumn(1.2f);
                                columns.RelativeColumn(1.4f);
                                columns.RelativeColumn(1.4f);
                                columns.RelativeColumn(1.4f);
                                columns.RelativeColumn(1f);
                                columns.RelativeColumn(1.3f);
                                columns.RelativeColumn(1.3f);
                            });

                            table.Header(header =>
                            {
                                string[] headers =
                                [
                                    "ID",
                                    "Code",
                                    "Truck",
                                    "Driver",
                                    "Origin",
                                    "Destination",
                                    "Status",
                                    "Started",
                                    "Completed"
                                ];

                                foreach (var h in headers)
                                {
                                    header.Cell()
                                        .Background(Colors.Grey.Lighten3)
                                        .Padding(4)
                                        .Text(h)
                                        .SemiBold();
                                }
                            });

                            foreach (var item in rowList)
                            {
                                table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(item.TripId.ToString());
                                table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(item.TripCode);
                                table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(item.TruckPlate);
                                table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(item.DriverName);
                                table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(item.Origin);
                                table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(item.Destination);
                                table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(item.Status);
                                table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(item.StartedAt?.ToString("yyyy-MM-dd HH:mm") ?? "-");
                                table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(item.CompletedAt?.ToString("yyyy-MM-dd HH:mm") ?? "-");
                            }
                        });

                    page.Footer()
                        .AlignCenter()
                        .Text(x =>
                        {
                            x.Span("Generated on ");
                            x.Span(DateTime.Now.ToString("yyyy-MM-dd HH:mm")).SemiBold();
                        });
                });
            });

            return document.GeneratePdf();
        }
    }
}