namespace HostelDesk.WinForms;

/// <summary>The guard's only working screen: who may leave, and who is outside.</summary>
public partial class GateScreen : UserControl, IScreen
{
    private readonly AppServices _app;

    public GateScreen(AppServices app)
    {
        InitializeComponent();
        _app = app;
    }

    public void Reload()
    {
        Ui.Fill(grid, _app.GatePasses.ReadyToExit(), txtSearch.Text);
        Ui.Fill(gridOutside, _app.GatePasses.Outside(), txtSearch.Text);
    }

    private void txtSearch_TextChanged(object? sender, EventArgs e)
    {
        Ui.Search(grid, txtSearch.Text);
        Ui.Search(gridOutside, txtSearch.Text);
    }

    private void btnRefresh_Click(object? sender, EventArgs e) => Ui.Try(Reload);

    private void btnExit_Click(object? sender, EventArgs e)
    {
        if (Ui.Selected<int>(grid, "PassId", "Nobody is selected in the upper list. A student without a valid pass cannot leave.") is not { } id) return;
        var name = Ui.SelectedRow(grid)!["Name"];
        if (Ui.Confirm($"Log the exit of {name} now?\n\nThis cannot be changed later.") && Ui.Try(() => _app.GatePasses.LogExit(id))) Ui.Try(Reload);
    }

    private void btnReturn_Click(object? sender, EventArgs e)
    {
        if (Ui.Selected<int>(gridOutside, "PassId", "Select a student in the lower list first.") is not { } id) return;
        var name = Ui.SelectedRow(gridOutside)!["Name"];
        if (!Ui.Confirm($"Log the return of {name} now?\n\nThis cannot be changed later.")) return;
        ReturnResult? result = null;
        if (!Ui.Try(() => result = _app.GatePasses.LogReturn(id))) return;
        Ui.Try(Reload);
        if (result!.IsLate)
            Ui.Info($"{name} returned late." + (result.FineRequested > 0 ? $"\n\nA fine request of Rs {result.FineRequested:N0} was sent to the Warden." : ""));
    }
}
