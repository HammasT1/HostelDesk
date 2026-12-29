namespace HostelDesk.WinForms;

public sealed class SignupForm : Form
{
    private readonly AuthService _auth;
    private readonly TextBox _txtUsername = new() { MaxLength = 50 };
    private readonly TextBox _txtFullName = new() { MaxLength = 100 };
    private readonly TextBox _txtPassword = new() { MaxLength = 72, UseSystemPasswordChar = true };
    private readonly TextBox _txtConfirm = new() { MaxLength = 72, UseSystemPasswordChar = true };
    private readonly CheckBox _chkShowPassword = new() { Text = "Show passwords", AutoSize = true };
    private readonly Label _lblError = new() { AutoSize = false, ForeColor = Color.FromArgb(198, 40, 40) };

    public string Username => _txtUsername.Text.Trim();

    public SignupForm(AuthService auth)
    {
        _auth = auth;
        Text = "Create account";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ClientSize = new Size(460, 320);
        BackColor = Color.White;

        var title = new Label { Text = "Create account", AutoSize = true, Font = new Font("Segoe UI Semibold", 15F, FontStyle.Bold), Location = new Point(24, 20) };
        AddField("Username", _txtUsername, 66);
        AddField("Full name", _txtFullName, 108);
        AddField("Password", _txtPassword, 150);
        AddField("Confirm password", _txtConfirm, 192);
        _lblError.Location = new Point(160, 244);
        _lblError.Size = new Size(270, 34);
        _chkShowPassword.Location = new Point(160, 226);
        _chkShowPassword.CheckedChanged += (_, _) =>
        {
            _txtPassword.UseSystemPasswordChar = !_chkShowPassword.Checked;
            _txtConfirm.UseSystemPasswordChar = !_chkShowPassword.Checked;
        };

        var save = new Button { Text = "Sign up", Location = new Point(250, 278), Size = new Size(90, 32), DialogResult = DialogResult.None };
        save.BackColor = Color.FromArgb(0, 121, 107);
        save.ForeColor = Color.White;
        save.FlatStyle = FlatStyle.Flat;
        save.Click += Save_Click;
        var cancel = new Button { Text = "Cancel", Location = new Point(350, 278), Size = new Size(80, 32), DialogResult = DialogResult.Cancel };

        Controls.AddRange([title, _chkShowPassword, _lblError, save, cancel]);
        AcceptButton = save;
        CancelButton = cancel;
    }

    private void AddField(string label, TextBox textBox, int top)
    {
        Controls.Add(new Label { Text = label, AutoSize = true, Location = new Point(24, top + 5) });
        textBox.Location = new Point(160, top);
        textBox.Size = new Size(270, 27);
        Controls.Add(textBox);
    }

    private void Save_Click(object? sender, EventArgs e)
    {
        _lblError.Text = "";
        if (_txtPassword.Text != _txtConfirm.Text)
        {
            _lblError.Text = "Passwords do not match.";
            return;
        }

        try
        {
            _auth.Register(Username, _txtFullName.Text, _txtPassword.Text);
            MessageBox.Show(this, "Account created. You can now log in.", "Sign up", MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
        }
        catch (BusinessException ex)
        {
            _lblError.Text = ex.Message;
        }
        catch (Exception ex)
        {
            Ui.ShowError(ex);
        }
    }
}
