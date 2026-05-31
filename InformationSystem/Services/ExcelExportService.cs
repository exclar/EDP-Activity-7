using System.Data;
using OfficeOpenXml;
using OfficeOpenXml.Drawing.Chart;
using OfficeOpenXml.Style;

namespace InformationSystem.Services;

internal sealed class ExcelExportService
{
    private const int HeaderRow = 9;
    private const int DataStartRow = 10;

    public void Export(DataTable data, ExcelReportKind kind, string outputPath, string signerFullName)
    {
        ExcelTemplateBuilder.ConfigureLicense();
        ExcelTemplateBuilder.EnsureTemplatesExist();

        var templatePath = ExcelTemplateBuilder.GetTemplatePath(kind);
        if (!File.Exists(templatePath))
            throw new FileNotFoundException($"Report template not found: {templatePath}");

        using var package = new ExcelPackage(new FileInfo(templatePath));
        var report = package.Workbook.Worksheets["Report"]
                     ?? throw new InvalidOperationException("Template sheet 'Report' not found.");

        var title = kind switch
        {
            ExcelReportKind.Inventory => "Inventory Count Report",
            ExcelReportKind.CustomerOrders => "Customer Orders Report",
            _ => "Sales Transaction Report"
        };

        report.Cells[1, 1].Value = ExcelTemplateBuilder.CompanyName;
        ExcelTemplateBuilder.ApplyLogoToWorksheet(report);
        report.Cells[4, 2].Value = title;
        report.Cells[5, 2].Value = DateTime.Now.ToString("yyyy-MM-dd HH:mm");

        var clearToRow = Math.Max(DataStartRow + data.Rows.Count + 20, 30);
        report.Cells[HeaderRow, 1, clearToRow, 26].Clear();

        for (var c = 0; c < data.Columns.Count; c++)
        {
            var cell = report.Cells[HeaderRow, c + 1];
            cell.Value = data.Columns[c].ColumnName;
            cell.Style.Font.Bold = true;
            cell.Style.Fill.PatternType = ExcelFillStyle.Solid;
            cell.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
            cell.Style.Border.BorderAround(ExcelBorderStyle.Thin);
        }

        for (var r = 0; r < data.Rows.Count; r++)
        {
            for (var c = 0; c < data.Columns.Count; c++)
            {
                var value = data.Rows[r][c];
                var cell = report.Cells[DataStartRow + r, c + 1];
                if (value is null or DBNull)
                    cell.Value = "";
                else if (value is DateTime dt)
                    cell.Value = dt;
                else if (value is decimal or double or float or int or long)
                    cell.Value = Convert.ToDouble(value);
                else
                    cell.Value = value.ToString();

                cell.Style.Border.BorderAround(ExcelBorderStyle.Thin);
            }
        }

        var sigRow = data.Rows.Count == 0 ? DataStartRow + 2 : DataStartRow + data.Rows.Count + 2;
        report.Cells[sigRow, 1].Value = "Prepared by:";
        report.Cells[sigRow, 1].Style.Font.Bold = true;
        report.Cells[sigRow, 2].Value = string.IsNullOrWhiteSpace(signerFullName) ? "(unsigned)" : signerFullName.Trim();

        report.Cells[sigRow + 1, 1].Value = "Signature:";
        report.Cells[sigRow + 1, 1].Style.Font.Bold = true;
        report.Cells[sigRow + 1, 2].Value = "_________________________";

        PopulateChartSheet(package, data, kind, title);

        package.SaveAs(new FileInfo(outputPath));
    }

    private static void PopulateChartSheet(ExcelPackage package, DataTable data, ExcelReportKind kind, string title)
    {
        var chartWs = package.Workbook.Worksheets["Chart"]
                      ?? package.Workbook.Worksheets.Add("Chart");

        chartWs.Cells.Clear();
        foreach (var drawing in chartWs.Drawings.ToList())
            chartWs.Drawings.Remove(drawing.Name);

        chartWs.Cells[1, 1].Value = $"{title} — Chart";
        chartWs.Cells[1, 1].Style.Font.Bold = true;
        chartWs.Cells[1, 1].Style.Font.Size = 14;

        var (labels, values, chartTitle, yAxis) = BuildChartSeries(data, kind);

        chartWs.Cells[3, 1].Value = "Category";
        chartWs.Cells[3, 2].Value = yAxis;
        chartWs.Cells[3, 1, 3, 2].Style.Font.Bold = true;

        for (var i = 0; i < labels.Count; i++)
        {
            chartWs.Cells[4 + i, 1].Value = labels[i];
            chartWs.Cells[4 + i, 2].Value = values[i];
        }

        if (labels.Count == 0)
        {
            chartWs.Cells[4, 1].Value = "(no data)";
            chartWs.Cells[4, 2].Value = 0;
            labels.Add("(no data)");
            values.Add(0);
        }

        var lastRow = 3 + labels.Count;
        var seriesRange = chartWs.Cells[4, 2, lastRow, 2];
        var categoryRange = chartWs.Cells[4, 1, lastRow, 1];

        var chart = chartWs.Drawings.AddChart("ReportChart", eChartType.ColumnClustered);
        chart.Title.Text = chartTitle;
        chart.Series.Add(seriesRange, categoryRange);
        chart.XAxis.Title.Text = "Category";
        chart.YAxis.Title.Text = yAxis;
        chart.Legend.Remove();
        chart.SetPosition(5, 0, 4, 0);
        chart.SetSize(720, 380);
    }

    private static (List<string> Labels, List<double> Values, string ChartTitle, string YAxis) BuildChartSeries(
        DataTable data, ExcelReportKind kind)
    {
        var labels = new List<string>();
        var values = new List<double>();

        switch (kind)
        {
            case ExcelReportKind.Sales:
                Aggregate(data, "product_name", "line_total", labels, values, sumNumeric: true);
                return (labels, values, "Sales by Product (Line Total)", "Total Sales");

            case ExcelReportKind.Inventory:
                if (data.Columns.Contains("category_name") && data.Columns.Contains("stock_quantity"))
                {
                    Aggregate(data, "category_name", "stock_quantity", labels, values, sumNumeric: true);
                    return (labels, values, "Stock Quantity by Category", "Units in Stock");
                }

                Aggregate(data, "stock_status", "product_id", labels, values, sumNumeric: false);
                return (labels, values, "Products by Stock Status", "Product Count");

            case ExcelReportKind.CustomerOrders:
                Aggregate(data, "status", "order_id", labels, values, sumNumeric: false);
                return (labels, values, "Orders by Status", "Order Count");

            default:
                return (labels, values, "Report Summary", "Value");
        }
    }

    private static void Aggregate(
        DataTable data,
        string groupColumn,
        string valueColumn,
        List<string> labels,
        List<double> values,
        bool sumNumeric)
    {
        if (!data.Columns.Contains(groupColumn))
            return;

        var hasValue = data.Columns.Contains(valueColumn);
        var map = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);

        foreach (DataRow row in data.Rows)
        {
            var key = row[groupColumn]?.ToString()?.Trim();
            if (string.IsNullOrEmpty(key))
                key = "(blank)";

            double add = 1;
            if (sumNumeric && hasValue)
            {
                var raw = row[valueColumn];
                add = raw is null or DBNull ? 0 : Convert.ToDouble(raw);
            }

            map.TryGetValue(key, out var current);
            map[key] = current + add;
        }

        foreach (var kv in map.OrderByDescending(k => k.Value).ThenBy(k => k.Key))
        {
            labels.Add(kv.Key);
            values.Add(kv.Value);
        }
    }
}
