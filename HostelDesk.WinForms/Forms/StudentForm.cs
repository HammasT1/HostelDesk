namespace HostelDesk.WinForms;

public partial class StudentForm : Form
{
    private readonly AppServices _app;
    private readonly Student _student;

    public StudentForm(AppServices app, Student? student = null)
    {
        InitializeComponent();
        _app = app;
        _student = student ?? new Student();
        if (student is null) return;
        txtRegNo.Text = student.RegNo;
        txtName.Text = student.Name;
        txtDepartment.Text = student.Department;
        txtPhone.Text = student.Phone;
        txtGuardian.Text = student.GuardianName;
        txtGuardianPhone.Text = student.GuardianPhone;
        txtSponsor.Text = student.SponsorName;
        numStudent.Value = student.StudentPct;
        numGuardian.Value = student.GuardianPct;
        numSponsor.Value = student.SponsorPct;
    }

    private void btnSave_Click(object? sender, EventArgs e)
    {
        var ok = Ui.Required(errors, txtRegNo) & Ui.Required(errors, txtName) & Ui.Required(errors, txtDepartment)
               & Ui.Required(errors, txtPhone) & Ui.Required(errors, txtGuardian) & Ui.Required(errors, txtGuardianPhone)
               & Ui.Check(errors, numSponsor, numStudent.Value + numGuardian.Value + numSponsor.Value == 100, "The three percentages must add up to 100.")
               & Ui.Check(errors, txtSponsor, numSponsor.Value == 0 || txtSponsor.Text.Trim() != "", "Enter the sponsor's name.");
        if (!ok) return;
        _student.RegNo = txtRegNo.Text;
        _student.Name = txtName.Text;
        _student.Department = txtDepartment.Text;
        _student.Phone = txtPhone.Text;
        _student.GuardianName = txtGuardian.Text;
        _student.GuardianPhone = txtGuardianPhone.Text;
        _student.SponsorName = txtSponsor.Text;
        _student.StudentPct = numStudent.Value;
        _student.GuardianPct = numGuardian.Value;
        _student.SponsorPct = numSponsor.Value;
        if (Ui.Try(() => _app.Allocations.SaveStudent(_student))) DialogResult = DialogResult.OK;
    }
}
