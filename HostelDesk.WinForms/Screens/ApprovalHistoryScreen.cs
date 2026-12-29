namespace HostelDesk.WinForms;

public partial class ApprovalHistoryScreen : UserControl, IScreen
{
    private readonly AppServices _app;

    public ApprovalHistoryScreen(AppServices app)
    {
        InitializeComponent();
        _app = app;
    }

    public void Reload() => Ui.Fill(grid, _app.Approvals.History(), txtSearch.Text);

    private void txtSearch_TextChanged(object? sender, EventArgs e) => Ui.Search(grid, txtSearch.Text);
}
