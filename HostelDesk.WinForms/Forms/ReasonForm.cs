namespace HostelDesk.WinForms;

/// <summary>Asks for a written reason, for example when rejecting a request.</summary>
public partial class ReasonForm : Form
{
    public string Reason => txtReason.Text.Trim();

    public ReasonForm(string title, string subject, string button, int maxLength = 200)
    {
        InitializeComponent();
        Text = lblTitle.Text = title;
        lblSubject.Text = subject;
        btnSave.Text = button;
        txtReason.MaxLength = maxLength;
        ActiveControl = txtReason;
    }

    private void btnSave_Click(object? sender, EventArgs e)
    {
        if (Ui.Required(errors, txtReason)) DialogResult = DialogResult.OK;
    }
}
