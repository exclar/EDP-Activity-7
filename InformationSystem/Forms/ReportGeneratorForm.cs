using System.Data;
using InformationSystem;
using InformationSystem.Services;

namespace InformationSystem.Forms;

internal sealed partial class ReportGeneratorForm : Form
{
    private readonly ReportService _reports = new();
    private readonly ExcelExportService _excel = new();
    private DataTable? _currentTable;
    private ExcelReportKind _currentKind = ExcelReportKind.Sales;

    public ReportGeneratorForm()
    {
        InitializeComponent();
    }

    private void ReportGeneratorForm_Load(object? sender, EventArgs e)
    {
        try
        {
            ExcelTemplateBuilder.EnsureTemplatesExist();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this,
                $"Could not create Excel templates: {ex.Message}",
                "Templates",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }
    }

    private void BtnRefresh_Click(object? sender, EventArgs e)
    {
        try
        {
            _currentKind = (ExcelReportKind)_cmbReport.SelectedIndex;
            DataTable dt = _currentKind switch
            {
                ExcelReportKind.Inventory => _reports.LoadInventoryReport(),
                ExcelReportKind.CustomerOrders => _reports.LoadCustomerOrdersReport(),
                _ => _reports.LoadSalesReport()
            };
            _currentTable = dt;
            _grid.DataSource = dt;
            _lblRows.Text = $"{dt.Rows.Count} rows";
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Report error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnExport_Click(object? sender, EventArgs e)
    {
        if (_currentTable is null || _currentTable.Rows.Count == 0)
        {
            MessageBox.Show(this, "Load a report first.", "Export", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var defaultName = _currentKind switch
        {
            ExcelReportKind.Inventory => "InventoryReport",
            ExcelReportKind.CustomerOrders => "CustomerOrdersReport",
            _ => "SalesReport"
        };

        using var sfd = new SaveFileDialog
        {
            Filter = "Excel workbook (*.xlsx)|*.xlsx|All files (*.*)|*.*",
            FileName = $"{defaultName}_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx",
            Title = "Save Excel report"
        };
        if (sfd.ShowDialog(this) != DialogResult.OK)
            return;

        try
        {
            var signer = Session.CurrentUser?.FullName ?? Session.CurrentUser?.Username ?? "System User";
            _excel.Export(_currentTable, _currentKind, sfd.FileName, signer);

            var open = MessageBox.Show(this,
                "Excel report saved.\n\nOpen the file now?",
                "Export",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Information);

            if (open == DialogResult.Yes)
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = sfd.FileName,
                    UseShellExecute = true
                });
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Export error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnClose_Click(object? sender, EventArgs e) => Close();
}
