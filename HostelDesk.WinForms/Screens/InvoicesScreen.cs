namespace HostelDesk.WinForms;

public partial class InvoicesScreen : UserControl, IScreen
{
    private readonly AppServices _app;

    public InvoicesScreen(AppServices app)
    {
        InitializeComponent();
        _app = app;
        dtpMonth.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
    }

    public void Reload() => Ui.Fill(grid, _app.Ledger.InvoiceList(), txtSearch.Text);

    private void txtSearch_TextChanged(object? sender, EventArgs e) => Ui.Search(grid, txtSearch.Text);

    private void grid_SelectionChanged(object? sender, EventArgs e)
    {
        if (Ui.SelectedRow(grid) is not { } row)
        {
            gridShares.DataSource = null;
            return;
        }
        Ui.Try(() =>
        {
            var shares = _app.Ledger.ShareList(Convert.ToInt32(row["Invoice"]));
            foreach (var column in new[] { "Invoice", "Issued" }) shares.Columns.Remove(column);
            Ui.Fill(gridShares, shares);
            gridShares.Columns["Description"]!.Visible = false;
            gridShares.Columns["Student"]!.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        });
    }

    private void btnRoomBill_Click(object? sender, EventArgs e) => Show(() => new RoomBillForm(_app));
    private void btnStudentBill_Click(object? sender, EventArgs e) => Show(() => new StudentBillForm(_app));

    private void btnRent_Click(object? sender, EventArgs e)
    {
        var month = Ui.Month(dtpMonth);
        if (!Ui.Confirm($"Generate room rent for every resident for {month.Label}?")) return;
        BillingResult? result = null;
        if (!Ui.Try(() => result = _app.Ledger.GenerateRent(month))) return;
        Ui.Try(Reload);
        Ui.Info($"{result!.Created} rent bills created, Rs {result.Total:N0} in total."
            + (result.AlreadyBilled > 0 ? $"\n{result.AlreadyBilled} students already had a rent bill for this month." : ""));
    }

    private void btnDiscount_Click(object? sender, EventArgs e)
    {
        if (Ui.SelectedRow(gridShares) is not { } share)
        {
            Ui.Info("Select a share in the lower list first.");
            return;
        }
        if (Convert.ToDecimal(share["Balance"]) == 0)
        {
            Ui.Info("This share has nothing left to pay.");
            return;
        }
        Show(() => new DiscountForm(_app, share));
    }

    private void Show(Func<Form> create) => Ui.Try(() =>
    {
        using var form = create();
        if (form.ShowDialog(this) == DialogResult.OK) Reload();
    });
}
