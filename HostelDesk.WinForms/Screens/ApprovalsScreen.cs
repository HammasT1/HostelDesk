namespace HostelDesk.WinForms;

/// <summary>UC-10: the checker's inbox.</summary>
public partial class ApprovalsScreen : UserControl, IScreen
{
    private readonly AppServices _app;
    private int? _selectedId;
    private string _summary = "";

    public ApprovalsScreen(AppServices app)
    {
        InitializeComponent();
        _app = app;
        foreach (var button in new[] { btnApprove, btnReject })
        {
            var color = button.BackColor;
            void Paint() => button.BackColor = button.FlatAppearance.BorderColor = button.Enabled ? color : Color.Gainsboro;
            button.EnabledChanged += (_, _) => Paint();
            Paint();
        }
    }

    public void Reload()
    {
        Ui.Fill(grid, _app.Approvals.Inbox(), txtSearch.Text);
        ShowDetails();
    }

    private void txtSearch_TextChanged(object? sender, EventArgs e) => Ui.Search(grid, txtSearch.Text);

    private void btnRefresh_Click(object? sender, EventArgs e) => Ui.Try(Reload);

    private void grid_SelectionChanged(object? sender, EventArgs e) => ShowDetails();

    private void ShowDetails()
    {
        _selectedId = Ui.SelectedRow(grid) is { } row ? Convert.ToInt32(row["ActionId"]) : null;
        btnApprove.Enabled = btnReject.Enabled = lblOwn.Visible = false;
        lblDetails.Text = grid.Rows.Count == 0 ? "No request is waiting for you." : "Select a request to see its details.";
        if (_selectedId is not { } id) return;
        Ui.Try(() =>
        {
            var details = _app.Approvals.Details(id);
            _summary = details.Action.Summary;
            lblDetails.Text = string.Join("\n", details.Lines) + $"\nRequested by {details.Action.MakerName}, {details.Action.CreatedAt:dd MMM yyyy HH:mm}";
            lblOwn.Visible = details.IsOwnRequest;                               // FR-AP-04
            btnApprove.Enabled = btnReject.Enabled = !details.IsOwnRequest;
        });
    }

    private void btnApprove_Click(object? sender, EventArgs e)
    {
        if (_selectedId is not { } id || !Ui.Confirm($"Approve this request?\n\n{_summary}\n\nThe change takes effect at once.")) return;
        if (Ui.Try(() => _app.Approvals.Approve(id))) Ui.Info("The request was approved and the change is saved.");
        Ui.Try(Reload);
    }

    private void btnReject_Click(object? sender, EventArgs e)
    {
        if (_selectedId is not { } id) return;
        using var form = new ReasonForm("Reject the request", _summary, "Reject", 500);
        if (form.ShowDialog(this) != DialogResult.OK) return;
        Ui.Try(() => _app.Approvals.Reject(id, form.Reason));
        Ui.Try(Reload);
    }
}
