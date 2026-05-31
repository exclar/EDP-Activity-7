namespace InformationSystem.Forms;

partial class UserManagementForm
{
    private TextBox _txtSearch = null!;
    private Button _btnSearch = null!;
    private DataGridView _grid = null!;
    private Label _lblRows = null!;
    private TextBox _txtNewUser = null!;
    private TextBox _txtNewEmail = null!;
    private TextBox _txtNewName = null!;
    private TextBox _txtNewPass = null!;
    private ComboBox _cmbNewRole = null!;
    private Button _btnAdd = null!;
    private TextBox _txtEditUser = null!;
    private TextBox _txtEditName = null!;
    private TextBox _txtEditEmail = null!;
    private TextBox _txtEditPass = null!;
    private ComboBox _cmbEditRole = null!;
    private CheckBox _chkEditActive = null!;
    private Button _btnUpdate = null!;
    private Button _btnActivate = null!;
    private Button _btnDeactivate = null!;
    private Button _btnClose = null!;

    private void InitializeComponent()
    {
        var lblSearch = new Label();
        _txtSearch = new TextBox();
        _btnSearch = new Button();
        _grid = new DataGridView();
        _lblRows = new Label();
        var grpNew = new GroupBox();
        var lblNu = new Label();
        var lblNe = new Label();
        var lblNn = new Label();
        var lblNp = new Label();
        _txtNewUser = new TextBox();
        _txtNewEmail = new TextBox();
        _txtNewName = new TextBox();
        _txtNewPass = new TextBox();
        var lblNr = new Label();
        _cmbNewRole = new ComboBox();
        _btnAdd = new Button();
        var grpEdit = new GroupBox();
        var lblEu = new Label();
        var lblEn = new Label();
        var lblEe = new Label();
        var lblEp = new Label();
        _txtEditUser = new TextBox();
        _txtEditName = new TextBox();
        _txtEditEmail = new TextBox();
        _txtEditPass = new TextBox();
        var lblEr = new Label();
        _cmbEditRole = new ComboBox();
        _chkEditActive = new CheckBox();
        _btnUpdate = new Button();
        _btnActivate = new Button();
        _btnDeactivate = new Button();
        _btnClose = new Button();
        SuspendLayout();

        lblSearch.AutoSize = true;
        lblSearch.Location = new Point(16, 16);
        lblSearch.Text = "Search (username, name, email)";

        _txtSearch.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        _txtSearch.Location = new Point(16, 36);
        _txtSearch.Size = new Size(640, 27);

        _btnSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _btnSearch.Location = new Point(668, 32);
        _btnSearch.Size = new Size(100, 32);
        _btnSearch.Text = "Search";
        _btnSearch.Click += BtnSearch_Click;

        _lblRows.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _lblRows.AutoSize = true;
        _lblRows.Location = new Point(784, 40);
        _lblRows.Text = "";

        _grid.AllowUserToAddRows = false;
        _grid.AllowUserToDeleteRows = false;
        _grid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        _grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        _grid.Location = new Point(16, 72);
        _grid.MultiSelect = false;
        _grid.ReadOnly = true;
        _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _grid.Size = new Size(952, 200);
        _grid.Columns.Add("colId", "ID");
        _grid.Columns.Add("colUser", "Username");
        _grid.Columns.Add("colName", "Full name");
        _grid.Columns.Add("colEmail", "Email");
        _grid.Columns.Add("colRole", "Role");
        _grid.Columns.Add("colActive", "Status");
        _grid.Columns.Add("colCreated", "Created");
        _grid.Columns[0].Width = 50;
        _grid.SelectionChanged += Grid_SelectionChanged;

        grpNew.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        grpNew.Location = new Point(16, 284);
        grpNew.Size = new Size(468, 248);
        grpNew.Text = "Add account";

        lblNu.AutoSize = true;
        lblNu.Location = new Point(16, 32);
        lblNu.Text = "Username";

        _txtNewUser.Location = new Point(16, 52);
        _txtNewUser.Size = new Size(432, 27);

        lblNe.AutoSize = true;
        lblNe.Location = new Point(16, 84);
        lblNe.Text = "Email";

        _txtNewEmail.Location = new Point(16, 104);
        _txtNewEmail.Size = new Size(432, 27);

        lblNn.AutoSize = true;
        lblNn.Location = new Point(16, 136);
        lblNn.Text = "Full name";

        _txtNewName.Location = new Point(16, 156);
        _txtNewName.Size = new Size(432, 27);

        lblNp.AutoSize = true;
        lblNp.Location = new Point(16, 188);
        lblNp.Text = "Password";

        _txtNewPass.Location = new Point(16, 208);
        _txtNewPass.Size = new Size(200, 27);
        _txtNewPass.UseSystemPasswordChar = true;

        lblNr.AutoSize = true;
        lblNr.Location = new Point(232, 188);
        lblNr.Text = "Role";

        _cmbNewRole.DropDownStyle = ComboBoxStyle.DropDownList;
        _cmbNewRole.FormattingEnabled = true;
        _cmbNewRole.Location = new Point(232, 208);
        _cmbNewRole.Size = new Size(216, 28);
        _cmbNewRole.Items.AddRange(new object[] { "Admin", "User" });
        _cmbNewRole.SelectedIndex = 1;

        _btnAdd.Location = new Point(16, 244);
        _btnAdd.Size = new Size(432, 32);
        _btnAdd.Text = "Create account";
        _btnAdd.Click += BtnAdd_Click;

        grpNew.Controls.Add(_btnAdd);
        grpNew.Controls.Add(_cmbNewRole);
        grpNew.Controls.Add(lblNr);
        grpNew.Controls.Add(_txtNewPass);
        grpNew.Controls.Add(lblNp);
        grpNew.Controls.Add(_txtNewName);
        grpNew.Controls.Add(lblNn);
        grpNew.Controls.Add(_txtNewEmail);
        grpNew.Controls.Add(lblNe);
        grpNew.Controls.Add(_txtNewUser);
        grpNew.Controls.Add(lblNu);

        grpEdit.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        grpEdit.Location = new Point(500, 284);
        grpEdit.Size = new Size(468, 304);
        grpEdit.Text = "Selected account";

        lblEu.AutoSize = true;
        lblEu.Location = new Point(16, 32);
        lblEu.Text = "Username";

        _txtEditUser.Location = new Point(16, 52);
        _txtEditUser.Size = new Size(432, 27);

        lblEn.AutoSize = true;
        lblEn.Location = new Point(16, 84);
        lblEn.Text = "Full name";

        _txtEditName.Location = new Point(16, 104);
        _txtEditName.Size = new Size(432, 27);

        lblEe.AutoSize = true;
        lblEe.Location = new Point(16, 136);
        lblEe.Text = "Email";

        _txtEditEmail.Location = new Point(16, 156);
        _txtEditEmail.Size = new Size(432, 27);

        lblEp.AutoSize = true;
        lblEp.Location = new Point(16, 188);
        lblEp.Text = "New password (optional)";

        _txtEditPass.Location = new Point(16, 208);
        _txtEditPass.Size = new Size(200, 27);
        _txtEditPass.UseSystemPasswordChar = true;

        lblEr.AutoSize = true;
        lblEr.Location = new Point(232, 188);
        lblEr.Text = "Role";

        _cmbEditRole.DropDownStyle = ComboBoxStyle.DropDownList;
        _cmbEditRole.FormattingEnabled = true;
        _cmbEditRole.Location = new Point(232, 208);
        _cmbEditRole.Size = new Size(216, 28);
        _cmbEditRole.Items.AddRange(new object[] { "Admin", "User" });
        _cmbEditRole.SelectedIndex = 1;

        _chkEditActive.AutoSize = true;
        _chkEditActive.Location = new Point(16, 228);
        _chkEditActive.Text = "Active";

        _btnUpdate.Location = new Point(16, 256);
        _btnUpdate.Size = new Size(130, 32);
        _btnUpdate.Text = "Save changes";
        _btnUpdate.Click += BtnUpdate_Click;

        _btnActivate.Location = new Point(158, 256);
        _btnActivate.Size = new Size(120, 32);
        _btnActivate.Text = "Set active";
        _btnActivate.Click += BtnActivate_Click;

        _btnDeactivate.Location = new Point(288, 256);
        _btnDeactivate.Size = new Size(120, 32);
        _btnDeactivate.Text = "Set inactive";
        _btnDeactivate.Click += BtnDeactivate_Click;

        grpEdit.Controls.Add(_btnDeactivate);
        grpEdit.Controls.Add(_btnActivate);
        grpEdit.Controls.Add(_btnUpdate);
        grpEdit.Controls.Add(_chkEditActive);
        grpEdit.Controls.Add(_cmbEditRole);
        grpEdit.Controls.Add(lblEr);
        grpEdit.Controls.Add(_txtEditPass);
        grpEdit.Controls.Add(lblEp);
        grpEdit.Controls.Add(_txtEditEmail);
        grpEdit.Controls.Add(lblEe);
        grpEdit.Controls.Add(_txtEditName);
        grpEdit.Controls.Add(lblEn);
        grpEdit.Controls.Add(_txtEditUser);
        grpEdit.Controls.Add(lblEu);

        _btnClose.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        _btnClose.Location = new Point(868, 600);
        _btnClose.Size = new Size(100, 32);
        _btnClose.Text = "Close";
        _btnClose.Click += BtnClose_Click;

        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(984, 645);
        Controls.Add(_btnClose);
        Controls.Add(grpEdit);
        Controls.Add(grpNew);
        Controls.Add(_grid);
        Controls.Add(_lblRows);
        Controls.Add(_btnSearch);
        Controls.Add(_txtSearch);
        Controls.Add(lblSearch);
        MinimumSize = new Size(900, 620);
        StartPosition = FormStartPosition.CenterParent;
        Text = "User management";
        Load += UserManagementForm_Load;
        ResumeLayout(false);
        PerformLayout();
    }
}
