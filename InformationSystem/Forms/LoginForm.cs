using InformationSystem.Services;

namespace InformationSystem.Forms;

internal sealed partial class LoginForm : Form
{
    private readonly UserService _users = new();

    public LoginForm()
    {
        InitializeComponent();
        AcceptButton = _btnLogin;
        CancelButton = _btnExit;
    }

    private void BtnLogin_Click(object? sender, EventArgs e)
    {
        var u = _txtUser.Text.Trim();
        var p = _txtPass.Text;
        if (u.Length == 0 || p.Length == 0)
        {
            MessageBox.Show(this, "Enter username and password.", "Login", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            var user = _users.Authenticate(u, p);
            if (user is null)
            {
                MessageBox.Show(this, "Invalid credentials or inactive account.", "Login", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Session.CurrentUser = user;
            Hide();
            using var dash = new DashboardForm();
            dash.ShowDialog(this);
            Session.Clear();
            _txtPass.Clear();
            Show();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnForgot_Click(object? sender, EventArgs e)
    {
        using var f = new PasswordRecoveryForm();
        f.ShowDialog(this);
    }

    private void BtnAbout_Click(object? sender, EventArgs e)
    {
        using var f = new AboutForm();
        f.ShowDialog(this);
    }
}
