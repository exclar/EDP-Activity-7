using System.Drawing;
using OfficeOpenXml;
using OfficeOpenXml.Style;

namespace InformationSystem.Services;

/// <summary>
/// Creates the three Excel report templates (header, logo, signature area) if missing.
/// </summary>
internal static class ExcelTemplateBuilder
{
    public const string CompanyName = "Exuvia Inc.";
    public const string LogoFileName = "The_fragmenrt_remastered.png";

    private const int MaxLogoWidthPx = 160;
    private const int MaxLogoHeightPx = 72;

    private static readonly (string FileName, string Title)[] Templates =
    {
        ("SalesReportTemplate.xlsx", "Sales Transaction Report"),
        ("InventoryReportTemplate.xlsx", "Inventory Count Report"),
        ("CustomerOrdersReportTemplate.xlsx", "Customer Orders Report")
    };

    public static string TemplatesDirectory =>
        Path.Combine(AppContext.BaseDirectory, "Templates");

    public static string LogoPath =>
        Path.Combine(AppContext.BaseDirectory, "Assets", LogoFileName);

    public static void EnsureTemplatesExist()
    {
        ConfigureLicense();
        Directory.CreateDirectory(TemplatesDirectory);
        Directory.CreateDirectory(Path.GetDirectoryName(LogoPath)!);

        foreach (var (fileName, title) in Templates)
        {
            var path = Path.Combine(TemplatesDirectory, fileName);
            if (!File.Exists(path))
                CreateTemplate(path, title);
        }
    }

    public static void ConfigureLicense()
    {
        ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
    }

    public static string GetTemplatePath(ExcelReportKind kind)
    {
        var fileName = kind switch
        {
            ExcelReportKind.Inventory => "InventoryReportTemplate.xlsx",
            ExcelReportKind.CustomerOrders => "CustomerOrdersReportTemplate.xlsx",
            _ => "SalesReportTemplate.xlsx"
        };
        return Path.Combine(TemplatesDirectory, fileName);
    }

    public static string? ResolveLogoPath()
    {
        if (File.Exists(LogoPath))
            return LogoPath;

        var devPath = Path.GetFullPath(Path.Combine(
            AppContext.BaseDirectory, "..", "..", "..", "Assets", LogoFileName));
        return File.Exists(devPath) ? devPath : null;
    }

    public static (int Width, int Height) GetLogoDisplaySize()
    {
        var path = ResolveLogoPath();
        if (path is null)
            return (120, 60);

        using var img = Image.FromFile(path);
        var ratio = Math.Min((double)MaxLogoWidthPx / img.Width, (double)MaxLogoHeightPx / img.Height);
        if (ratio >= 1)
            return (img.Width, img.Height);

        return ((int)(img.Width * ratio), (int)(img.Height * ratio));
    }

    public static void ApplyLogoToWorksheet(ExcelWorksheet ws)
    {
        var path = ResolveLogoPath();
        if (path is null)
            return;

        foreach (var drawing in ws.Drawings.ToList())
        {
            if (drawing.Name.Equals("CompanyLogo", StringComparison.OrdinalIgnoreCase))
                ws.Drawings.Remove(drawing.Name);
        }

        var (width, height) = GetLogoDisplaySize();
        var picture = ws.Drawings.AddPicture("CompanyLogo", new FileInfo(path));
        picture.SetPosition(1, 0, 0, 0);
        picture.SetSize(width, height);
    }

    private static void CreateTemplate(string path, string reportTitle)
    {
        using var package = new ExcelPackage();
        var report = package.Workbook.Worksheets.Add("Report");
        var chart = package.Workbook.Worksheets.Add("Chart");

        BuildReportSheetLayout(report, reportTitle);
        BuildChartSheetPlaceholder(chart, reportTitle);

        package.SaveAs(new FileInfo(path));
    }

    private static void BuildReportSheetLayout(ExcelWorksheet ws, string reportTitle)
    {
        ws.Cells[1, 1, 1, 7].Merge = true;
        ws.Cells[1, 1].Value = CompanyName;
        ws.Cells[1, 1].Style.Font.Bold = true;
        ws.Cells[1, 1].Style.Font.Size = 18;
        ws.Cells[1, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

        ApplyLogoToWorksheet(ws);

        ws.Cells[4, 1].Value = "Report:";
        ws.Cells[4, 1].Style.Font.Bold = true;
        ws.Cells[4, 2].Value = reportTitle;

        ws.Cells[5, 1].Value = "Generated:";
        ws.Cells[5, 1].Style.Font.Bold = true;
        ws.Cells[5, 2].Value = "(date/time on export)";

        ws.Cells[7, 1].Value = "Report data:";
        ws.Cells[7, 1].Style.Font.Bold = true;

        ws.Cells[12, 1].Value = "Prepared by:";
        ws.Cells[12, 1].Style.Font.Bold = true;
        ws.Cells[12, 2].Value = "(signer name on export)";

        ws.Cells[13, 1].Value = "Signature:";
        ws.Cells[13, 1].Style.Font.Bold = true;
        ws.Cells[13, 2].Value = "_________________________";

        ws.View.FreezePanes(9, 1);
        ws.Column(1).Width = 18;
        ws.Column(2).Width = 22;
    }

    private static void BuildChartSheetPlaceholder(ExcelWorksheet ws, string reportTitle)
    {
        ws.Cells[1, 1].Value = $"{reportTitle} — Visualization";
        ws.Cells[1, 1].Style.Font.Bold = true;
        ws.Cells[1, 1].Style.Font.Size = 14;
        ws.Cells[2, 1].Value = "(chart generated on export)";
    }
}
