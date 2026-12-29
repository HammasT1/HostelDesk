namespace HostelDesk.WinForms;

/// <summary>A rent or electricity bill for one student, divided between student, guardian and sponsor.</summary>
public partial class StudentBillForm : Form
{
    private readonly AppServices _app;

    public StudentBillForm(AppServices app)
    {
        InitializeComponent();
        _app = app;
        dtpMonth.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
        cboType.Items.AddRange(["Rent", "Electricity"]);
        cboType.SelectedIndex = 0;
        Ui.FillStudents(cboStudent, app);
    }

    private void cboStudent_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (cboStudent.SelectedItem is not Student s) return;
        numStudent.Value = s.StudentPct;      // the student's usual split, which can still be changed here
        numGuardian.Value = s.GuardianPct;
        numSponsor.Value = s.SponsorPct;
    }

    private void cboType_SelectedIndexChanged(object? sender, EventArgs e) => SuggestDescription();

    private void dtpMonth_ValueChanged(object? sender, EventArgs e) => SuggestDescription();

    private void SuggestDescription() =>
        txtDescription.Text = $"{(cboType.SelectedIndex == 1 ? "Electricity" : "Room rent")}, {Ui.Month(dtpMonth).Label}";

    private void btnSave_Click(object? sender, EventArgs e)
    {
        var ok = Ui.StudentChosen(errors, cboStudent) & Ui.Required(errors, txtDescription)
               & Ui.Check(errors, numTotal, numTotal.Value > 0, "Enter the bill total.")
               & Ui.Check(errors, numSponsor, numStudent.Value + numGuardian.Value + numSponsor.Value == 100, "The three percentages must add up to 100.");
        if (ok && Ui.Try(() => _app.Ledger.CreateStudentBill(((Student)cboStudent.SelectedItem!).StudentId, cboType.Text, Ui.Month(dtpMonth),
                txtDescription.Text, numTotal.Value, numStudent.Value, numGuardian.Value, numSponsor.Value)))
            DialogResult = DialogResult.OK;
    }
}
