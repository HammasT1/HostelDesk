namespace HostelDesk.WinForms;

/// <summary>Covers the program after a time without activity (NFR-SE-03). Cancel logs the user out.</summary>
public partial class LockForm : Form
{
    private readonly AuthService _auth;
    private readonly Session _session;

    public LockForm(AuthService auth, Session session)
    {
        InitializeComponent();
        _auth = auth;
        _session = session;
        lblName.Text = session.FullName;
        btnCancel.Text = "Log out";
        ActiveControl = txtPassword;
    }

    private void btnSave_Click(object? sender, EventArgs e)
    {
        try
        {
            _auth.Login(_session.Username, txtPassword.Text);
            DialogResult = DialogResult.OK;
        }
        catch (BusinessException ex)
        {
            Ui.Check(errors, txtPassword, false, ex.Message);
            txtPassword.SelectAll();
        }
        catch (Exception ex)
        {
            Ui.ShowError(ex);
        }
    }
}
