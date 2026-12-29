namespace HostelDesk.WinForms;

public sealed class PasswordResetForm : Form
{
    private readonly AppServices _app;
    private readonly int _userId;
    private readonly TextBox _password = new() { MaxLength = 72, UseSystemPasswordChar = true };
    private readonly TextBox _confirm = new() { MaxLength = 72, UseSystemPasswordChar = true };
    private readonly Label _error = new() { AutoSize = false, ForeColor = Color.FromArgb(198, 40, 40) };

    public PasswordResetForm(AppServices app, int userId)
    {
        _app = app;
        _userId = userId;
        Text = "Reset password";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ClientSize = new Size(430, 220);
        BackColor = Color.White;

        Controls.Add(new Label { Text = "Reset password", AutoSize = true, Font = new Font("Segoe UI Semibold", 15F, FontStyle.Bold), Location = new Point(24, 20) });
        AddField("New password", _password, 66);
        AddField("Confirm password", _confirm, 108);
        _error.Location = new Point(150, 146);
        _error.Size = new Size(250, 32);
        Controls.Add(_error);

        var save = new Button { Text = "Reset", Location = new Point(240, 180), Size = new Size(75, 32) };
        save.BackColor = Color.FromArgb(0, 121, 107);
        save.ForeColor = Color.White;
        save.FlatStyle = FlatStyle.Flat;
        save.Click += Save_Click;
        var cancel = new Button { Text = "Cancel", Location = new Point(325, 180), Size = new Size(75, 32), DialogResult = DialogResult.Cancel };
        Controls.AddRange([save, cancel]);
        AcceptButton = save;
        CancelButton = cancel;
    }

    private void AddField(string label, TextBox box, int top)
    {
        Controls.Add(new Label { Text = label, AutoSize = true, Location = new Point(24, top + 5) });
        box.Location = new Point(150, top);
        box.Size = new Size(250, 27);
        Controls.Add(box);
    }

    private void Save_Click(object? sender, EventArgs e)
    {
        _error.Text = "";
        if (_password.Text != _confirm.Text)
        {
            _error.Text = "Passwords do not match.";
            return;
        }
        if (Ui.Try(() => _app.Users.ResetPassword(_userId, _password.Text)))
            DialogResult = DialogResult.OK;
    }
}
