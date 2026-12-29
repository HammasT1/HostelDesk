namespace HostelDesk.WinForms;

public partial class FinesScreen : UserControl, IScreen
{
    private readonly AppServices _app;

    public FinesScreen(AppServices app)
    {
        InitializeComponent();
        _app = app;
        btnAdd.Visible = btnWaive.Visible = app.Session.Is(Role.Supervisor);
    }

    public void Reload() => Ui.Fill(grid, _app.GatePasses.FineList(), txtSearch.Text);

    private void txtSearch_TextChanged(object? sender, EventArgs e) => Ui.Search(grid, txtSearch.Text);

    private void btnAdd_Click(object? sender, EventArgs e) => Show(() => new FineForm(_app));

    private void btnWaive_Click(object? sender, EventArgs e)
    {
        if (Ui.Selected<int>(grid, "FineId", "Select a fine first.") is not { } id) return;
        var row = Ui.SelectedRow(grid)!;
        using var form = new ReasonForm("Request a waiver", $"Fine of Rs {row["Amount"]:#,##0.##} for {row["Name"]}: {row["Reason"]}", "Send for approval");
        if (form.ShowDialog(this) == DialogResult.OK && Ui.Try(() => _app.GatePasses.RequestWaiver(id, form.Reason))) Ui.Info(Ui.SentForApproval);
    }

    private void Show(Func<Form> create) => Ui.Try(() =>
    {
        using var form = create();
        if (form.ShowDialog(this) == DialogResult.OK) Reload();
    });
}
