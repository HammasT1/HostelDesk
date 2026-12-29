namespace HostelDesk.WinForms;

public partial class ReceiptForm : Form
{
    private readonly AppServices _app;
    private readonly Receipt _receipt;

    public ReceiptForm(AppServices app, int paymentId)
    {
        InitializeComponent();
        _app = app;
        _receipt = app.Ledger.GetReceipt(paymentId);
        lblTitle.Text = $"{_receipt.Kind} {_receipt.ReceiptNo}";
        lblDetails.Text = $"Date: {_receipt.PaidOn:dd MMM yyyy}\nStudent: {_receipt.Student}\nPayer: {_receipt.Payer}\nMethod: {_receipt.Method}\n"
                        + $"Amount: Rs {_receipt.Amount:#,##0.##}"
                        + (_receipt.HeldAsCredit > 0 ? $"\nHeld as advance credit: Rs {_receipt.HeldAsCredit:#,##0.##}" : "");
        Load += (_, _) => Ui.Fill(gridLines, _receipt.Lines);
    }

    private void btnPdf_Click(object? sender, EventArgs e)
    {
        if (!Ui.Save(this, _receipt.ReceiptNo + ".pdf", "PDF file|*.pdf", out var path)) return;
        if (Ui.Try(() => ReportOutput.SavePdf(ReportOutput.AsReport(_receipt), _app.Settings.HostelName, path))) Ui.Open(path);
    }

    private void btnPrint_Click(object? sender, EventArgs e) =>
        Ui.Try(() => ReportOutput.Print(this, ReportOutput.AsReport(_receipt), _app.Settings.HostelName));
}
