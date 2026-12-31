namespace HostelDesk.WinForms;

public partial class DashboardScreen : UserControl, IScreen
{
    private readonly AppServices _app;

    public DashboardScreen(AppServices app)
    {
        InitializeComponent();
        _app = app;
        pnlOccupancyBar.Paint += PaintOccupancyBar;
        lblSubtitle.Text = $"Welcome back, {app.Session.FullName}. Here is today's hostel overview.";
        crdOccupancy.Paint += (_, e) => DrawAccent(e, Color.FromArgb(0, 150, 136));
        crdDues.Paint += (_, e) => DrawAccent(e, Color.FromArgb(255, 143, 0));
        crdApprovals.Paint += (_, e) => DrawAccent(e, Color.FromArgb(63, 81, 181));
        crdOutside.Paint += (_, e) => DrawAccent(e, Color.FromArgb(198, 40, 40));
        var checker = app.Session.Is(Role.Warden, Role.Admin);
        lblApprovalsCaption.Text = checker ? "Waiting for my decision" : "My pending requests";
        crdDues.Visible = app.Session.Is(Role.Admin, Role.Warden, Role.Accountant);
        crdOutside.Visible = !app.Session.Is(Role.Accountant);
        if (!crdDues.Visible) pnlCards.ColumnStyles[1] = new ColumnStyle(SizeType.Absolute, 0);
    }

    public void Reload()
    {
        var f = _app.Reports.Dashboard();
        lblOccupancy.Text = $"{f.Occupied} of {f.Beds}";
        var occupancyRate = f.Beds == 0 ? 0 : (decimal)f.Occupied / f.Beds;
        lblOccupancyNote.Text = $"{f.Beds - f.Occupied} beds free ({occupancyRate:P0} occupied)";
        lblOccupancyNote.ForeColor = occupancyRate >= .9m
            ? Color.FromArgb(198, 40, 40)
            : Color.FromArgb(96, 110, 118);
        pnlOccupancyBar.Tag = occupancyRate;
        pnlOccupancyBar.Invalidate();
        lblDues.Text = $"Rs {f.TotalDues ?? 0:N0}";
        lblDuesNote.Text = "Unpaid by all payers";
        lblApprovals.Text = $"{f.PendingApprovals ?? f.MyPending}";
        lblOutside.Text = $"{f.Outside ?? 0}";
        lblOutsideNote.Text = f.Overdue > 0 ? $"{f.Overdue} overdue" : "Nobody is overdue";
        lblOutsideNote.ForeColor = f.Overdue > 0 ? Color.FromArgb(198, 40, 40) : lblDuesNote.ForeColor;
        Ui.Fill(grid, _app.Approvals.MyRequests());
    }

    private void btnRefresh_Click(object? sender, EventArgs e) => Ui.Try(Reload);

    private void btnCancelRequest_Click(object? sender, EventArgs e)
    {
        if (Ui.Selected<int>(grid, "ActionId") is not { } id) return;
        if (Ui.Confirm("Cancel this request? You can submit a new one afterwards.") && Ui.Try(() => _app.Approvals.Cancel(id))) Ui.Try(Reload);
    }

    private static void DrawAccent(PaintEventArgs e, Color color)
    {
        using var brush = new SolidBrush(color);
        e.Graphics.FillRectangle(brush, 0, 0, e.ClipRectangle.Width, 4);
    }

    private static void PaintOccupancyBar(object? sender, PaintEventArgs e)
    {
        var bar = (Panel)sender!;
        var rate = bar.Tag is decimal value ? Math.Clamp(value, 0, 1) : 0;
        using var background = new SolidBrush(Color.FromArgb(229, 236, 238));
        using var fill = new SolidBrush(rate >= .9m ? Color.FromArgb(198, 40, 40) : Color.FromArgb(0, 150, 136));
        e.Graphics.FillRectangle(background, 0, 0, bar.Width, bar.Height);
        e.Graphics.FillRectangle(fill, 0, 0, (int)(bar.Width * rate), bar.Height);
    }
}
