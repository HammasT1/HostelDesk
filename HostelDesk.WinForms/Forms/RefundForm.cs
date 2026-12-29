namespace HostelDesk.WinForms;

public partial class RefundForm : Form
{
    private readonly AppServices _app;
    private decimal _credit;

    public RefundForm(AppServices app)
    {
        InitializeComponent();
        _app = app;
        cboPayer.DataSource = Enum.GetValues<PayerType>();
        cboMethod.DataSource = LedgerService.PaymentMethods.ToArray();
        Ui.FillStudents(cboStudent, app);
        ShowCredit();
    }

    private Payer? Payer => cboStudent.SelectedItem is Student s && cboPayer.SelectedItem is PayerType t ? new Payer(t, s.StudentId) : null;

    private void cboStudent_SelectedIndexChanged(object? sender, EventArgs e) => ShowCredit();

    private void cboPayer_SelectedIndexChanged(object? sender, EventArgs e) => ShowCredit();

    private void ShowCredit()
    {
        if (_app is null) return;   // events that fire while the form is still being built
        _credit = 0;
        if (Payer is { } payer) Ui.Try(() => _credit = _app.Ledger.Account(payer).Credit);
        lblCredit.Text = $"Rs {_credit:#,##0.##}";
    }

    private void btnSave_Click(object? sender, EventArgs e)
    {
        var ok = Ui.StudentChosen(errors, cboStudent) & Ui.Required(errors, txtReason)
               & Ui.Check(errors, numAmount, numAmount.Value > 0 && numAmount.Value <= _credit, "Enter an amount up to the advance credit.");
        if (!ok || !Ui.Try(() => _app.Ledger.RequestRefund(Payer!.Value, numAmount.Value, cboMethod.Text, txtReason.Text))) return;
        Ui.Info(Ui.SentForApproval);
        DialogResult = DialogResult.OK;
    }
}
