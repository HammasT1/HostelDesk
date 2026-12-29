namespace HostelDesk.WinForms;

public partial class PaymentsScreen : UserControl, IScreen
{
    private readonly AppServices _app;

    public PaymentsScreen(AppServices app)
    {
        InitializeComponent();
        _app = app;
    }

    public void Reload() => Ui.Fill(grid, _app.Ledger.PaymentList(), txtSearch.Text);

    private void txtSearch_TextChanged(object? sender, EventArgs e) => Ui.Search(grid, txtSearch.Text);

    private void btnAdd_Click(object? sender, EventArgs e) => Ui.Try(() =>
    {
        using var form = new PaymentForm(_app);
        if (form.ShowDialog(this) != DialogResult.OK) return;
        Reload();
        ShowReceipt(form.PaymentId);
    });

    private void btnReceipt_Click(object? sender, EventArgs e)
    {
        if (Ui.Selected<int>(grid, "PaymentId") is { } id) Ui.Try(() => ShowReceipt(id));
    }

    private void ShowReceipt(int paymentId)
    {
        using var form = new ReceiptForm(_app, paymentId);
        form.ShowDialog(this);
    }

    private void btnReverse_Click(object? sender, EventArgs e)
    {
        if (Ui.Selected<int>(grid, "PaymentId", "Select a payment first.") is not { } id) return;
        var row = Ui.SelectedRow(grid)!;
        using var form = new ReasonForm("Request a reversal",
            $"{row["Receipt"]}, Rs {row["Amount"]:#,##0.##} from {row["Student"]}. The Admin has to approve this.", "Send for approval");
        if (form.ShowDialog(this) == DialogResult.OK && Ui.Try(() => _app.Ledger.RequestReversal(id, form.Reason))) Ui.Info(Ui.SentForApproval);
    }

    private void btnRefund_Click(object? sender, EventArgs e) => Ui.Try(() =>
    {
        using var form = new RefundForm(_app);
        form.ShowDialog(this);
    });
}
