namespace HostelDesk.WinForms;

public partial class ChangePasswordForm : Form
{
    private readonly AppServices _app;

    public ChangePasswordForm(AppServices app)
    {
        InitializeComponent();
        _app = app;
    }

    private void btnSave_Click(object? sender, EventArgs e)
    {
        var ok = Ui.Required(errors, txtCurrent) & Ui.Required(errors, txtNew)
               & Ui.Check(errors, txtRepeat, txtRepeat.Text == txtNew.Text, "The two new passwords are different.");
        if (!ok || !Ui.Try(() => _app.Auth.ChangePassword(_app.Session, txtCurrent.Text, txtNew.Text))) return;
        Ui.Info("Your password was changed.");
        DialogResult = DialogResult.OK;
    }
}
