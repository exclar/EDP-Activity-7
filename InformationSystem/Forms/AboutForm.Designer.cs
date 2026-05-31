namespace InformationSystem.Forms;

partial class AboutForm
{
    private Button _btnOk = null!;
    private Label _lblBody = null!;

    private void InitializeComponent()
    {
        _lblBody = new Label();
        _btnOk = new Button();
        SuspendLayout();

        _lblBody.Location = new Point(20, 20);
        _lblBody.Size = new Size(420, 200);
        _lblBody.Text = """
            Information System — Academic Project

            Modules: Login, password recovery, dashboard, report generator, and user management.

            Database: MySQL (ecommerce_db) using Dump20260312.sql plus Schema_AppUsers.sql for application users.

            Stack: C#, .NET 8, WinForms, MySqlConnector.

            Default admin (after running Schema_AppUsers.sql): username admin / password Admin123!
            """;

        _btnOk.Location = new Point(180, 232);
        _btnOk.Size = new Size(100, 32);
        _btnOk.Text = "OK";
        _btnOk.Click += BtnOk_Click;

        AcceptButton = _btnOk;
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(460, 284);
        Controls.Add(_btnOk);
        Controls.Add(_lblBody);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "About the program";
        ResumeLayout(false);
    }
}
