using System.Drawing.Printing;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace HostelDesk.WinForms;

/// <summary>Turns any report into a PDF file or printed pages.</summary>
internal static class ReportOutput
{
    public static string Text(object? value, string column) => value switch
    {
        null or DBNull => "",
        DateTime d => d.ToString(d.TimeOfDay == TimeSpan.Zero ? "dd MMM yyyy" : "dd MMM yyyy HH:mm"),
        decimal m => m.ToString("#,##0.##"),
        string s when column is "Type" or "Split" => Ui.Words(s),
        _ => value.ToString() ?? ""
    };

    public static bool IsNumber(DataColumn column) => column.DataType == typeof(decimal) || column.DataType == typeof(int);

    /// <summary>Relative width of each column, from the longest text in it.</summary>
    public static float[] Widths(DataTable table) => table.Columns.Cast<DataColumn>()
        .Select(c => (float)Math.Clamp(table.Rows.Cast<DataRow>().Take(200).Select(r => Text(r[c], c.ColumnName).Length)
            .Append(c.ColumnName.Length).Max(), 6, 34)).ToArray();

    /* ---------- PDF (QuestPDF) ---------- */

    public static void SavePdf(Report report, string hostelName, string path)
    {
        QuestPDF.Settings.License = LicenseType.Community;
        var table = report.Rows;
        var widths = Widths(table);
        var landscape = table.Columns.Count > 7;

        Document.Create(document => document.Page(page =>
        {
            page.Size(landscape ? PageSizes.A4.Landscape() : PageSizes.A4);
            page.Margin(32);
            page.DefaultTextStyle(style => style.FontSize(9));

            page.Header().PaddingBottom(10).Column(column =>
            {
                column.Item().Text(hostelName).FontSize(10).FontColor(Colors.Grey.Darken1);
                column.Item().Text(report.Title).FontSize(17).Bold();
                column.Item().Text(report.Subtitle);
            });

            page.Content().Column(column =>
            {
                if (table.Columns.Count > 0)
                {
                    column.Item().Table(grid =>
                    {
                        grid.ColumnsDefinition(columns =>
                        {
                            foreach (var width in widths) columns.RelativeColumn(width);
                        });
                        grid.Header(header =>
                        {
                            foreach (DataColumn c in table.Columns)
                            {
                                var cell = header.Cell().Background(Colors.Grey.Lighten3).Padding(4);
                                (IsNumber(c) ? cell.AlignRight() : cell).Text(c.ColumnName).Bold();
                            }
                        });
                        foreach (DataRow row in table.Rows)
                            foreach (DataColumn c in table.Columns)
                            {
                                var cell = grid.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4);
                                (IsNumber(c) ? cell.AlignRight() : cell).Text(Text(row[c], c.ColumnName));
                            }
                    });
                }
                foreach (var (label, value) in report.Totals)
                    column.Item().PaddingTop(6).AlignRight().Text($"{label}: {value}").FontSize(10).Bold();
            });

            page.Footer().Row(row =>
            {
                row.RelativeItem().Text($"Printed {DateTime.Now:dd MMM yyyy HH:mm}");
                row.RelativeItem().AlignRight().Text(text =>
                {
                    text.Span("Page ");
                    text.CurrentPageNumber();
                    text.Span(" of ");
                    text.TotalPages();
                });
            });
        })).GeneratePdf(path);
    }

    /* ---------- printer ---------- */

    public static void Print(IWin32Window owner, Report report, string hostelName)
    {
        using var document = new PrintDocument { DocumentName = report.Title };
        document.DefaultPageSettings.Landscape = report.Rows.Columns.Count > 7;
        document.DefaultPageSettings.Margins = new Margins(50, 50, 50, 50);
        var nextRow = 0;
        var pageNumber = 0;
        document.BeginPrint += (_, _) => (nextRow, pageNumber) = (0, 0);
        document.PrintPage += (_, e) => DrawPage(e, report, hostelName, ref nextRow, ++pageNumber);
        using var preview = new PrintPreviewDialog { Document = document, Width = 900, Height = 700, StartPosition = FormStartPosition.CenterParent };
        preview.ShowDialog(owner);
    }

    private static void DrawPage(PrintPageEventArgs e, Report report, string hostelName, ref int nextRow, int pageNumber)
    {
        var g = e.Graphics!;
        var area = e.MarginBounds;
        using var normal = new Font("Segoe UI", 8.5f);
        using var bold = new Font("Segoe UI", 8.5f, FontStyle.Bold);
        using var big = new Font("Segoe UI", 15f, FontStyle.Bold);
        var lineHeight = normal.GetHeight(g) + 7;
        float y = area.Top;

        if (pageNumber == 1)
        {
            g.DrawString(hostelName, normal, Brushes.DimGray, area.Left, y);
            y += lineHeight;
            g.DrawString(report.Title, big, Brushes.Black, area.Left, y);
            y += big.GetHeight(g) + 4;
            g.DrawString(report.Subtitle, normal, Brushes.Black, area.Left, y);
            y += lineHeight * 1.5f;
        }

        var table = report.Rows;
        var relative = Widths(table);
        var widths = relative.Select(w => w / relative.Sum() * area.Width).ToArray();

        void Line(Func<DataColumn, string> text, Font font)
        {
            float x = area.Left;
            foreach (DataColumn c in table.Columns)
            {
                using var format = new StringFormat(StringFormatFlags.NoWrap)
                {
                    Trimming = StringTrimming.EllipsisCharacter,
                    Alignment = IsNumber(c) ? StringAlignment.Far : StringAlignment.Near
                };
                g.DrawString(text(c), font, Brushes.Black, new RectangleF(x + 2, y + 3, widths[c.Ordinal] - 4, lineHeight), format);
                x += widths[c.Ordinal];
            }
            y += lineHeight;
            g.DrawLine(Pens.LightGray, area.Left, y, area.Right, y);
        }

        var totalsHeight = lineHeight * (report.Totals.Count + 1);
        if (table.Columns.Count > 0 && nextRow < table.Rows.Count) Line(c => c.ColumnName, bold);
        while (nextRow < table.Rows.Count && y + lineHeight < area.Bottom - lineHeight)
        {
            var row = table.Rows[nextRow++];
            Line(c => Text(row[c], c.ColumnName), normal);
        }
        g.DrawString($"Page {pageNumber}", normal, Brushes.DimGray, area.Left, area.Bottom - lineHeight / 2);

        e.HasMorePages = nextRow < table.Rows.Count || y + totalsHeight > area.Bottom && pageNumber < 1000 && y > area.Top + totalsHeight;
        if (e.HasMorePages) return;

        using var right = new StringFormat { Alignment = StringAlignment.Far };
        foreach (var (label, value) in report.Totals)
        {
            y += lineHeight;
            g.DrawString($"{label}: {value}", bold, Brushes.Black, area.Right, y - lineHeight / 2, right);
        }
    }

    /// <summary>A receipt is a small report, so it can use the same PDF and print code.</summary>
    public static Report AsReport(Receipt r) => new(
        r.Kind == "Payment" ? $"Payment receipt {r.ReceiptNo}" : $"{r.Kind} {r.ReceiptNo}",
        $"{r.PaidOn:dd MMM yyyy}. Student: {r.Student}. {(r.Kind == "Refund" ? "Paid to" : "Received from")}: {r.Payer}. Method: {r.Method}.",
        r.Lines,
        r.HeldAsCredit > 0
            ? [("Amount", $"Rs {r.Amount:#,##0.##}"), ("Held as advance credit", $"Rs {r.HeldAsCredit:#,##0.##}")]
            : [("Amount", $"Rs {r.Amount:#,##0.##}")]);
}
