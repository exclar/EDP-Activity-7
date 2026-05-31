namespace InformationSystem.Forms;

internal sealed partial class DashboardForm : Form
{
    public DashboardForm()
    {
        InitializeComponent();
    }

    private void DashboardForm_Load(object? sender, EventArgs e)
    {
        var u = Session.CurrentUser;
        _lblWelcome.Text = u is null ? "" : $"Signed in as {u.FullName} ({u.Username}) — {u.Role}";
        _btnUsers.Enabled = Session.IsAdmin;
    }

    private void BtnReports_Click(object? sender, EventArgs e)
    {
        using var f = new ReportGeneratorForm();
        f.ShowDialog(this);
    }

    private void BtnUsers_Click(object? sender, EventArgs e)
    {
        if (!Session.IsAdmin)
        {
            MessageBox.Show(this, "Only administrators can open user management.", "Dashboard",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var f = new UserManagementForm();
        f.ShowDialog(this);
    }

    private void BtnAbout_Click(object? sender, EventArgs e)
    {
        using var f = new AboutForm();
        f.ShowDialog(this);
    }

    private void BtnLogout_Click(object? sender, EventArgs e)
    {
        Close();
    }
}
