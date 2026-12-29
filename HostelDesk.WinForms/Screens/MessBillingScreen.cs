namespace HostelDesk.WinForms;

public partial class MessBillingScreen : UserControl, IScreen
{
    private readonly AppServices _app;

    public MessBillingScreen(AppServices app)
    {
        InitializeComponent();
        _app = app;
        Ui.SetLastMonth(dtpMonth);
    }

    public void Reload() => Ui.Fill(grid, _app.Mess.RateList());

    private void btnGenerate_Click(object? sender, EventArgs e)
    {
        var month = Ui.Month(dtpMonth);
        if (!Ui.Confirm($"Generate the mess bills for {month.Label}?\n\nAttendance for that month can no longer be changed afterwards.")) return;
        BillingResult? result = null;
        if (!Ui.Try(() => result = _app.Mess.GenerateInvoices(month))) return;
        Ui.Info($"{result!.Created} bills created, Rs {result.Total:N0} in total."
            + (result.AlreadyBilled > 0 ? $"\n{result.AlreadyBilled} students already had a bill for this month." : "")
            + "\n\nYou can see them under Bills.");
    }

    private void btnRate_Click(object? sender, EventArgs e) => Ui.Try(() =>
    {
        using var form = new RateForm(_app);
        form.ShowDialog(this);
    });
}
