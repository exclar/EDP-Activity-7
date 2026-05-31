namespace InformationSystem.Forms;

partial class PasswordRecoveryForm
{
    private TextBox _txtUser = null!;
    private TextBox _txtEmail = null!;
    private TextBox _txtNew = null!;
    private TextBox _txtConfirm = null!;
    private Button _btnReset = null!;
    private Button _btnCancel = null!;
    private Label _lblInfo = null!;

    private void InitializeComponent()
    {
        _lblInfo = new Label();
        _txtUser = new TextBox();
        _txtEmail = new TextBox();
        _txtNew = new TextBox();
        _txtConfirm = new TextBox();
        _btnReset = new Button();
        _btnCancel = new Button();
        var lblUser = new Label();
        var lblEmail = new Label();
        var lblNew = new Label();
        var lblConfirm = new Label();
        SuspendLayout();

        _lblInfo.Location = new Point(20, 16);
        _lblInfo.Size = new Size(420, 60);
        _lblInfo.Text = "Enter your username and registered email. If they match an active account, you may set a new password.";

        lblUser.AutoSize = true;
        lblUser.Location = new Point(20, 88);
        lblUser.Text = "Username";

        _txtUser.Location = new Point(20, 108);
        _txtUser.Size = new Size(420, 27);

        lblEmail.AutoSize = true;
        lblEmail.Location = new Point(20, 144);
        lblEmail.Text = "Email";

        _txtEmail.Location = new Point(20, 164);
        _txtEmail.Size = new Size(420, 27);

        lblNew.AutoSize = true;
        lblNew.Location = new Point(20, 200);
        lblNew.Text = "New password";

        _txtNew.Location = new Point(20, 220);
        _txtNew.Size = new Size(420, 27);
        _txtNew.UseSystemPasswordChar = true;

        lblConfirm.AutoSize = true;
        lblConfirm.Location = new Point(20, 256);
        lblConfirm.Text = "Confirm password";

        _txtConfirm.Location = new Point(20, 276);
        _txtConfirm.Size = new Size(420, 27);
        _txtConfirm.UseSystemPasswordChar = true;

        _btnReset.Location = new Point(20, 320);
        _btnReset.Size = new Size(200, 36);
        _btnReset.Text = "Reset password";
        _btnReset.Click += BtnReset_Click;

        _btnCancel.Location = new Point(240, 320);
        _btnCancel.Size = new Size(200, 36);
        _btnCancel.Text = "Cancel";
        _btnCancel.Click += BtnCancel_Click;

        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(460, 380);
        Controls.Add(_btnCancel);
        Controls.Add(_btnReset);
        Controls.Add(_txtConfirm);
        Controls.Add(lblConfirm);
        Controls.Add(_txtNew);
        Controls.Add(lblNew);
        Controls.Add(_txtEmail);
        Controls.Add(lblEmail);
        Controls.Add(_txtUser);
        Controls.Add(lblUser);
        Controls.Add(_lblInfo);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Password recovery";
        ResumeLayout(false);
        PerformLayout();
    }
}
