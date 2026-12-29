namespace HostelDesk.WinForms;

public partial class MessOffForm : Form
{
    private readonly AppServices _app;

    public MessOffForm(AppServices app)
    {
        InitializeComponent();
        _app = app;
        Ui.FillStudents(cboStudent, app);
    }

    private void btnSave_Click(object? sender, EventArgs e)
    {
        var ok = Ui.StudentChosen(errors, cboStudent)
               & Ui.Check(errors, dtpTo, dtpTo.Value.Date >= dtpFrom.Value.Date, "The end is before the start.");
        if (ok && Ui.Try(() => _app.Mess.AddMessOff(((Student)cboStudent.SelectedItem!).StudentId, dtpFrom.Value, dtpTo.Value)))
            DialogResult = DialogResult.OK;
    }
}
