namespace InformationSystem.Forms;

partial class LoginForm
{
    private TextBox _txtUser = null!;
    private TextBox _txtPass = null!;
    private Button _btnLogin = null!;
    private Button _btnForgot = null!;
    private Button _btnAbout = null!;
    private Button _btnExit = null!;
    private Label _lblUser = null!;
    private Label _lblPass = null!;
    private Label _lblTitle = null!;

    private void InitializeComponent()
    {
        _lblTitle = new Label();
        _lblUser = new Label();
        _lblPass = new Label();
        _txtUser = new TextBox();
        _txtPass = new TextBox();
        _btnLogin = new Button();
        _btnForgot = new Button();
        _btnAbout = new Button();
        _btnExit = new Button();
        SuspendLayout();

        _lblTitle.AutoSize = false;
        _lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        _lblTitle.Location = new Point(24, 20);
        _lblTitle.Size = new Size(360, 36);
        _lblTitle.Text = "Information System";

        _lblUser.AutoSize = true;
        _lblUser.Location = new Point(28, 72);
        _lblUser.Text = "Username";

        _txtUser.Location = new Point(28, 92);
        _txtUser.Size = new Size(328, 27);

        _lblPass.AutoSize = true;
        _lblPass.Location = new Point(28, 132);
        _lblPass.Text = "Password";

        _txtPass.Location = new Point(28, 152);
        _txtPass.Size = new Size(328, 27);
        _txtPass.UseSystemPasswordChar = true;

        _btnLogin.Location = new Point(28, 200);
        _btnLogin.Size = new Size(160, 36);
        _btnLogin.Text = "Login";
        _btnLogin.Click += BtnLogin_Click;

        _btnForgot.Location = new Point(196, 200);
        _btnForgot.Size = new Size(160, 36);
        _btnForgot.Text = "Forgot password";
        _btnForgot.Click += BtnForgot_Click;

        _btnAbout.Location = new Point(28, 248);
        _btnAbout.Size = new Size(160, 32);
        _btnAbout.Text = "About";
        _btnAbout.Click += BtnAbout_Click;

        _btnExit.Location = new Point(196, 248);
        _btnExit.Size = new Size(160, 32);
        _btnExit.Text = "Exit";
        _btnExit.DialogResult = DialogResult.Cancel;

        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(384, 301);
        Controls.Add(_btnExit);
        Controls.Add(_btnAbout);
        Controls.Add(_btnForgot);
        Controls.Add(_btnLogin);
        Controls.Add(_txtPass);
        Controls.Add(_lblPass);
        Controls.Add(_txtUser);
        Controls.Add(_lblUser);
        Controls.Add(_lblTitle);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Login";
        ResumeLayout(false);
        PerformLayout();
    }
}
