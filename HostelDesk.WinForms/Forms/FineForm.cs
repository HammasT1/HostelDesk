namespace HostelDesk.WinForms;

public partial class FineForm : Form
{
    private readonly AppServices _app;

    public FineForm(AppServices app)
    {
        InitializeComponent();
        _app = app;
        Ui.FillStudents(cboStudent, app);
    }

    private void btnSave_Click(object? sender, EventArgs e)
    {
        var ok = Ui.StudentChosen(errors, cboStudent) & Ui.Required(errors, txtReason)
               & Ui.Check(errors, numAmount, numAmount.Value > 0, "Enter the amount.");
        if (!ok || !Ui.Try(() => _app.GatePasses.RequestFine(((Student)cboStudent.SelectedItem!).StudentId, numAmount.Value, txtReason.Text))) return;
        Ui.Info(Ui.SentForApproval);
        DialogResult = DialogResult.OK;
    }
}
