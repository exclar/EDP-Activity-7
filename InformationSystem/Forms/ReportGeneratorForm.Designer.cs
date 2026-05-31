namespace InformationSystem.Forms;

partial class ReportGeneratorForm
{
    private ComboBox _cmbReport = null!;
    private Button _btnRefresh = null!;
    private Button _btnExport = null!;
    private Button _btnClose = null!;
    private DataGridView _grid = null!;
    private Label _lblRows = null!;

    private void InitializeComponent()
    {
        var lblPick = new Label();
        _cmbReport = new ComboBox();
        _btnRefresh = new Button();
        _btnExport = new Button();
        _btnClose = new Button();
        _grid = new DataGridView();
        _lblRows = new Label();
        SuspendLayout();

        lblPick.AutoSize = true;
        lblPick.Location = new Point(16, 16);
        lblPick.Text = "Report";

        _cmbReport.DropDownStyle = ComboBoxStyle.DropDownList;
        _cmbReport.FormattingEnabled = true;
        _cmbReport.Location = new Point(16, 36);
        _cmbReport.Size = new Size(280, 28);
        _cmbReport.Items.AddRange(new object[] { "Sales (vw_sales_report)", "Inventory (vw_product_inventory)", "Customer orders (vw_customer_orders)" });
        _cmbReport.SelectedIndex = 0;

        _btnRefresh.Location = new Point(312, 32);
        _btnRefresh.Size = new Size(120, 32);
        _btnRefresh.Text = "Refresh";
        _btnRefresh.Click += BtnRefresh_Click;

        _btnExport.Location = new Point(448, 32);
        _btnExport.Size = new Size(120, 32);
        _btnExport.Text = "Export Excel";
        _btnExport.Click += BtnExport_Click;

        _btnClose.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _btnClose.Location = new Point(852, 32);
        _btnClose.Size = new Size(100, 32);
        _btnClose.Text = "Close";
        _btnClose.Click += BtnClose_Click;

        _lblRows.AutoSize = true;
        _lblRows.Location = new Point(584, 40);
        _lblRows.Text = "";

        _grid.AllowUserToAddRows = false;
        _grid.AllowUserToDeleteRows = false;
        _grid.ReadOnly = true;
        _grid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
        _grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        _grid.Location = new Point(16, 80);
        _grid.Size = new Size(936, 452);

        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(968, 552);
        Controls.Add(_grid);
        Controls.Add(_lblRows);
        Controls.Add(_btnClose);
        Controls.Add(_btnExport);
        Controls.Add(_btnRefresh);
        Controls.Add(_cmbReport);
        Controls.Add(lblPick);
        MinimumSize = new Size(640, 400);
        StartPosition = FormStartPosition.CenterParent;
        Text = "Report generator";
        Load += ReportGeneratorForm_Load;
        ResumeLayout(false);
        PerformLayout();
    }
}
