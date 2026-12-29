namespace HostelDesk.WinForms;

public partial class DiscountForm : Form
{
    private readonly AppServices _app;
    private readonly int _shareId;
    private readonly decimal _balance;

    public DiscountForm(AppServices app, DataRowView share)
    {
        InitializeComponent();
        _app = app;
        _shareId = Convert.ToInt32(share["ShareId"]);
        _balance = Convert.ToDecimal(share["Balance"]);
        lblBill.Text = (string)share["Description"];
        lblPayer.Text = $"{share["Student"]} ({share["Payer"]})";
        lblUnpaid.Text = $"Rs {_balance:#,##0.##}";
    }

    private void btnSave_Click(object? sender, EventArgs e)
    {
        var ok = Ui.Required(errors, txtReason)
               & Ui.Check(errors, numAmount, numAmount.Value > 0 && numAmount.Value <= _balance, "Enter an amount up to the unpaid balance.");
        if (!ok || !Ui.Try(() => _app.Ledger.RequestDiscount(_shareId, numAmount.Value, txtReason.Text))) return;
        Ui.Info(Ui.SentForApproval);
        DialogResult = DialogResult.OK;
    }
}
