using InformationSystem.Models;
using InformationSystem.Services;
using MySqlConnector;

namespace InformationSystem.Forms;

internal sealed partial class UserManagementForm : Form
{
    private readonly UserService _users = new();
    private AppUser? _selected;

    public UserManagementForm()
    {
        InitializeComponent();
    }

    private void UserManagementForm_Load(object? sender, EventArgs e)
    {
        RefreshGrid();
    }

    private void BtnSearch_Click(object? sender, EventArgs e)
    {
        RefreshGrid();
    }

    private void RefreshGrid()
    {
        try
        {
            var list = _users.SearchUsers(_txtSearch.Text);
            _grid.Rows.Clear();
            foreach (var u in list)
            {
                _grid.Rows.Add(u.UserId, u.Username, u.FullName, u.Email, u.Role, u.IsActive ? "Active" : "Inactive", u.CreatedAt.ToString("yyyy-MM-dd"));
            }

            _lblRows.Text = $"{list.Count} account(s)";
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void Grid_SelectionChanged(object? sender, EventArgs e)
    {
        if (_grid.CurrentRow is null || _grid.CurrentRow.IsNewRow)
        {
            _selected = null;
            ClearEditor();
            return;
        }

        var row = _grid.CurrentRow;
        var idObj = row.Cells[0].Value;
        if (idObj is null)
            return;

        _selected = new AppUser
        {
            UserId = Convert.ToInt32(idObj),
            Username = row.Cells[1].Value?.ToString() ?? "",
            FullName = row.Cells[2].Value?.ToString() ?? "",
            Email = row.Cells[3].Value?.ToString() ?? "",
            Role = row.Cells[4].Value?.ToString() ?? "User",
            IsActive = string.Equals(row.Cells[5].Value?.ToString(), "Active", StringComparison.OrdinalIgnoreCase),
            CreatedAt = DateTime.TryParse(row.Cells[6].Value?.ToString(), out var d) ? d : DateTime.MinValue
        };

        _txtEditUser.Text = _selected.Username;
        _txtEditUser.ReadOnly = true;
        _txtEditName.Text = _selected.FullName;
        _txtEditEmail.Text = _selected.Email;
        _cmbEditRole.SelectedItem = _selected.Role;
        if (_cmbEditRole.SelectedIndex < 0)
            _cmbEditRole.SelectedIndex = 0;
        _chkEditActive.Checked = _selected.IsActive;
        _txtEditPass.Clear();
    }

    private void ClearEditor()
    {
        _txtEditUser.ReadOnly = false;
        _txtEditUser.Clear();
        _txtEditName.Clear();
        _txtEditEmail.Clear();
        _cmbEditRole.SelectedIndex = 1;
        _chkEditActive.Checked = true;
        _txtEditPass.Clear();
    }

    private void BtnAdd_Click(object? sender, EventArgs e)
    {
        var u = _txtNewUser.Text.Trim();
        var mail = _txtNewEmail.Text.Trim();
        var name = _txtNewName.Text.Trim();
        var pass = _txtNewPass.Text;
        var role = (_cmbNewRole.SelectedItem?.ToString()) ?? "User";

        if (u.Length == 0 || mail.Length == 0 || name.Length == 0 || pass.Length == 0)
        {
            MessageBox.Show(this, "Fill all new account fields.", "User management", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            _users.AddUser(u, mail, name, pass, role);
            MessageBox.Show(this, "Account created.", "User management", MessageBoxButtons.OK, MessageBoxIcon.Information);
            _txtNewUser.Clear();
            _txtNewEmail.Clear();
            _txtNewName.Clear();
            _txtNewPass.Clear();
            RefreshGrid();
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            MessageBox.Show(this, "Username or email already exists.", "User management", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnUpdate_Click(object? sender, EventArgs e)
    {
        if (_selected is null)
        {
            MessageBox.Show(this, "Select an account in the list.", "User management", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var name = _txtEditName.Text.Trim();
        var mail = _txtEditEmail.Text.Trim();
        var pass = _txtEditPass.Text;
        var role = (_cmbEditRole.SelectedItem?.ToString()) ?? "User";

        if (name.Length == 0 || mail.Length == 0)
        {
            MessageBox.Show(this, "Full name and email are required.", "User management", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            _users.UpdateAccount(_selected.UserId, name, mail, string.IsNullOrWhiteSpace(pass) ? null : pass,
                role, _chkEditActive.Checked);

            if (_selected.UserId == Session.CurrentUser?.UserId)
                Session.CurrentUser = _users.GetUserById(_selected.UserId);

            MessageBox.Show(this, "Account updated.", "User management", MessageBoxButtons.OK, MessageBoxIcon.Information);
            RefreshGrid();
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            MessageBox.Show(this, "Email already used by another account.", "User management", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnActivate_Click(object? sender, EventArgs e) => SetSelectedActive(true);

    private void BtnDeactivate_Click(object? sender, EventArgs e) => SetSelectedActive(false);

    private void SetSelectedActive(bool active)
    {
        if (_selected is null)
        {
            MessageBox.Show(this, "Select an account.", "User management", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        if (!active && _selected.UserId == Session.CurrentUser?.UserId)
        {
            MessageBox.Show(this, "You cannot deactivate your own session account here.", "User management",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            _users.SetActive(_selected.UserId, active);
            MessageBox.Show(this, active ? "Account activated." : "Account set inactive.", "User management",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            RefreshGrid();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnClose_Click(object? sender, EventArgs e) => Close();
}
