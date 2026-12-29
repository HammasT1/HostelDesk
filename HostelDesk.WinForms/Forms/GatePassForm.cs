namespace HostelDesk.WinForms;

public partial class GatePassForm : Form
{
    private readonly AppServices _app;

    public GatePassForm(AppServices app)
    {
        InitializeComponent();
        _app = app;
        Ui.FillStudents(cboStudent, app);
        cboType.Items.AddRange(["Day pass", "Overnight pass"]);
        cboType.SelectedIndex = 0;
    }

    private bool Overnight => cboType.SelectedIndex == 1;

    private void cboType_SelectedIndexChanged(object? sender, EventArgs e)
    {
        dtpReturn.Value = Overnight ? DateTime.Today.AddDays(1).AddHours(20)
                                    : DateTime.Today.AddHours(Math.Min(DateTime.Now.Hour + 3, 23));
        lblNote.Text = Overnight ? "An overnight pass needs the Warden's approval." : "A day pass is valid at once and must end today.";
        btnSave.Text = Overnight ? "Send request" : "Issue pass";
    }

    private void btnSave_Click(object? sender, EventArgs e)
    {
        var ok = Ui.StudentChosen(errors, cboStudent) & Ui.Required(errors, txtDestination)
               & Ui.Check(errors, dtpReturn, dtpReturn.Value > DateTime.Now, "This time has already passed.");
        if (!ok) return;
        var id = ((Student)cboStudent.SelectedItem!).StudentId;
        var overnight = Overnight;
        if (!Ui.Try(() =>
        {
            if (overnight) _app.GatePasses.RequestOvernightPass(id, txtDestination.Text, dtpReturn.Value);
            else _app.GatePasses.IssueDayPass(id, txtDestination.Text, dtpReturn.Value);
        })) return;
        Ui.Info(overnight ? Ui.SentForApproval : "The day pass is ready. The guard can now log the exit.");
        DialogResult = DialogResult.OK;
    }
}
