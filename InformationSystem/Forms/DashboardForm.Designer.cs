namespace InformationSystem.Forms;

partial class DashboardForm
{
    private Label _lblWelcome = null!;
    private Button _btnReports = null!;
    private Button _btnUsers = null!;
    private Button _btnAbout = null!;
    private Button _btnLogout = null!;
    private Label _lblHint = null!;

    private void InitializeComponent()
    {
        _lblWelcome = new Label();
        _lblHint = new Label();
        _btnReports = new Button();
        _btnUsers = new Button();
        _btnAbout = new Button();
        _btnLogout = new Button();
        SuspendLayout();

        _lblWelcome.AutoSize = false;
        _lblWelcome.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        _lblWelcome.Location = new Point(24, 20);
        _lblWelcome.Size = new Size(520, 32);

        _lblHint.Location = new Point(24, 60);
        _lblHint.Size = new Size(520, 48);
        _lblHint.Text = "Choose a module below. Reports use views from your ecommerce database (sales, inventory, customer orders).";

        _btnReports.Location = new Point(24, 120);
        _btnReports.Size = new Size(240, 44);
        _btnReports.Text = "Report generator";
        _btnReports.Click += BtnReports_Click;

        _btnUsers.Location = new Point(288, 120);
        _btnUsers.Size = new Size(240, 44);
        _btnUsers.Text = "User management";
        _btnUsers.Click += BtnUsers_Click;

        _btnAbout.Location = new Point(24, 180);
        _btnAbout.Size = new Size(240, 40);
        _btnAbout.Text = "About the program";
        _btnAbout.Click += BtnAbout_Click;

        _btnLogout.Location = new Point(288, 180);
        _btnLogout.Size = new Size(240, 40);
        _btnLogout.Text = "Logout";
        _btnLogout.Click += BtnLogout_Click;

        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(552, 248);
        Controls.Add(_btnLogout);
        Controls.Add(_btnAbout);
        Controls.Add(_btnUsers);
        Controls.Add(_btnReports);
        Controls.Add(_lblHint);
        Controls.Add(_lblWelcome);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Dashboard";
        Load += DashboardForm_Load;
        ResumeLayout(false);
    }
}
