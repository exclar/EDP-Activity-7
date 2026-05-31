using InformationSystem.Services;

namespace InformationSystem.Forms;

internal sealed partial class PasswordRecoveryForm : Form
{
    private readonly UserService _users = new();

    public PasswordRecoveryForm()
    {
        InitializeComponent();
        AcceptButton = _btnReset;
    }

    private void BtnReset_Click(object? sender, EventArgs e)
    {
        var u = _txtUser.Text.Trim();
        var mail = _txtEmail.Text.Trim();
        var p1 = _txtNew.Text;
        var p2 = _txtConfirm.Text;

        if (u.Length == 0 || mail.Length == 0 || p1.Length == 0 || p2.Length == 0)
        {
            MessageBox.Show(this, "Fill in all fields.", "Recovery", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (!string.Equals(p1, p2, StringComparison.Ordinal))
        {
            MessageBox.Show(this, "Passwords do not match.", "Recovery", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            var ok = _users.ResetPasswordIfUsernameAndEmailMatch(u, mail, p1);
            if (!ok)
            {
                MessageBox.Show(this, "No active account matches that username and email.", "Recovery",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            MessageBox.Show(this, "Password updated. You can log in with your new password.", "Recovery",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnCancel_Click(object? sender, EventArgs e)
    {
        Close();
    }
}
