namespace HostelDesk.WinForms;

public partial class UserForm : Form
{
    private readonly AppServices _app;
    private readonly User _user;

    public UserForm(AppServices app, User? user = null)
    {
        InitializeComponent();
        _app = app;
        _user = user ?? new User { Role = Role.Supervisor };
        cboRole.DataSource = Enum.GetValues<Role>();
        cboRole.Format += (_, e) => e.Value = Ui.Words(e.ListItem!.ToString()!);
        lblPasswordNote.Text = user is null ? "At least 8 characters, with letters and digits."
                                            : "Leave the password empty to keep the current one.";
        txtUsername.Text = _user.Username;
        txtFullName.Text = _user.FullName;
        chkActive.Checked = _user.IsActive;
        Load += (_, _) => cboRole.SelectedItem = _user.Role;
    }

    private void btnSave_Click(object? sender, EventArgs e)
    {
        var ok = Ui.Required(errors, txtUsername) & Ui.Required(errors, txtFullName)
               & (_user.UserId != 0 || Ui.Required(errors, txtPassword));
        if (!ok) return;
        _user.Username = txtUsername.Text;
        _user.FullName = txtFullName.Text;
        _user.Role = (Role)cboRole.SelectedItem!;
        _user.IsActive = chkActive.Checked;
        if (Ui.Try(() => _app.Users.Save(_user, txtPassword.Text))) DialogResult = DialogResult.OK;
    }
}
