namespace HostelDesk.WinForms;

public partial class LoginForm : Form
{
    private readonly AuthService _auth;

    /// <summary>The logged-in user, after the form closes with OK.</summary>
    public Session? Session { get; private set; }

    public LoginForm(AuthService auth)
    {
        InitializeComponent();
        _auth = auth;
    }

    private void btnLogin_Click(object? sender, EventArgs e)
    {
        lblError.Text = "";
        if (txtUsername.Text.Trim() == "" || txtPassword.Text == "")
        {
            lblError.Text = "Enter your username and password.";
            return;
        }
        try
        {
            Session = _auth.Login(txtUsername.Text, txtPassword.Text);
            DialogResult = DialogResult.OK;
        }
        catch (BusinessException ex)
        {
            lblError.Text = ex.Message;
            txtPassword.Clear();
            txtPassword.Focus();
        }
        catch (Exception ex)
        {
            Ui.ShowError(ex);
        }
    }

    private void btnSignup_Click(object? sender, EventArgs e)
    {
        using var signup = new SignupForm(_auth);
        if (signup.ShowDialog(this) == DialogResult.OK)
            txtUsername.Text = signup.Username;
    }

    private void chkShowPassword_CheckedChanged(object? sender, EventArgs e) =>
        txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
}
