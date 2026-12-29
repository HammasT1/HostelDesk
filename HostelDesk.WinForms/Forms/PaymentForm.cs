namespace HostelDesk.WinForms;

/// <summary>UC-09: shows what the payer owes, oldest first, and records a full or partial payment.</summary>
public partial class PaymentForm : Form
{
    private readonly AppServices _app;

    /// <summary>The saved payment, so that its receipt can be shown.</summary>
    public int PaymentId { get; private set; }

    public PaymentForm(AppServices app)
    {
        InitializeComponent();
        _app = app;
        dtpDate.MaxDate = DateTime.Today.AddDays(1).AddSeconds(-1);
        cboMethod.DataSource = LedgerService.PaymentMethods.ToArray();
        cboPayer.DataSource = Enum.GetValues<PayerType>();
        Ui.FillStudents(cboStudent, app);
        ShowAccount();
    }

    private Payer? Payer => cboStudent.SelectedItem is Student s && cboPayer.SelectedItem is PayerType t ? new Payer(t, s.StudentId) : null;

    private void cboStudent_SelectedIndexChanged(object? sender, EventArgs e) => ShowAccount();

    private void cboPayer_SelectedIndexChanged(object? sender, EventArgs e) => ShowAccount();

    private void ShowAccount()
    {
        if (_app is null) return;   // events that fire while the form is still being built
        if (Payer is not { } payer)
        {
            gridShares.DataSource = null;
            lblDue.Text = "Choose a student to see the unpaid shares.";
            return;
        }
        Ui.Try(() =>
        {
            var account = _app.Ledger.Account(payer);
            foreach (var column in new[] { "Student", "Payer", "Days", "Discount" }) account.OpenShares.Columns.Remove(column);
            Ui.Fill(gridShares, account.OpenShares);
            lblDue.Text = $"Total due: Rs {account.TotalDue:#,##0.##}" + (account.Credit > 0 ? $"     Advance credit: Rs {account.Credit:#,##0.##}" : "");
        });
    }

    private void btnSave_Click(object? sender, EventArgs e)
    {
        var ok = Ui.StudentChosen(errors, cboStudent) & Ui.Check(errors, numAmount, numAmount.Value > 0, "The amount must be more than zero.");
        if (!ok) return;
        var name = ((Student)cboStudent.SelectedItem!).Name;
        if (!Ui.Confirm($"Record Rs {numAmount.Value:N0} from {name} ({cboPayer.Text})?\n\nA saved payment cannot be edited.")) return;
        if (Ui.Try(() => PaymentId = _app.Ledger.RecordPayment(Payer!.Value, numAmount.Value, cboMethod.Text, dtpDate.Value)))
            DialogResult = DialogResult.OK;
    }
}
