namespace HostelDesk.WinForms;

public partial class ReportsScreen : UserControl, IScreen
{
    private const string Statement = "Student statement", Defaulters = "Defaulters list", Collection = "Collection report",
                         Gate = "Gate report", Occupancy = "Room occupancy";

    private readonly AppServices _app;
    private Report? _report;

    public ReportsScreen(AppServices app)
    {
        InitializeComponent();
        _app = app;
        dtpFrom.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1).AddMonths(-1);
        cboMethod.Items.AddRange(["All methods", .. LedgerService.PaymentMethods]);
        cboMethod.SelectedIndex = 0;

        var money = app.Session.Is(Role.Admin, Role.Warden, Role.Accountant);
        if (money)
        {
            cboReport.Items.AddRange([Statement, Defaulters, Collection]);
            Ui.FillStudents(cboStudent, app);
        }
        if (!app.Session.Is(Role.Accountant)) cboReport.Items.Add(Gate);
        if (app.Session.Is(Role.Admin, Role.Warden, Role.Supervisor)) cboReport.Items.Add(Occupancy);
        cboReport.SelectedIndex = 0;
    }

    public void Reload()
    {
    }

    /// <summary>Shows only the filters that the chosen report uses.</summary>
    private void cboReport_SelectedIndexChanged(object? sender, EventArgs e)
    {
        var name = cboReport.Text;
        lblStudent.Visible = cboStudent.Visible = name == Statement;
        lblFrom.Visible = dtpFrom.Visible = lblTo.Visible = dtpTo.Visible = name is Statement or Collection or Gate;
        lblDays.Visible = numDays.Visible = name == Defaulters;
        lblMethod.Visible = cboMethod.Visible = name == Collection;
        Clear();
    }

    private void Clear()
    {
        _report = null;
        grid.DataSource = null;
        lblSummary.Text = "Choose a report and press Show.";
        btnPdf.Enabled = btnPrint.Enabled = false;
    }

    private void btnShow_Click(object? sender, EventArgs e)
    {
        Clear();
        if (cboReport.Text == Statement && cboStudent.SelectedItem is not Student)
        {
            Ui.Info("Choose a student from the list.");
            return;
        }
        Ui.Try(() =>
        {
            _report = cboReport.Text switch
            {
                Statement => _app.Reports.StudentStatement(((Student)cboStudent.SelectedItem!).StudentId, dtpFrom.Value, dtpTo.Value),
                Defaulters => _app.Reports.Defaulters((int)numDays.Value),
                Collection => _app.Reports.Collection(dtpFrom.Value, dtpTo.Value, cboMethod.SelectedIndex == 0 ? null : cboMethod.Text),
                Gate => _app.Reports.GateActivity(dtpFrom.Value, dtpTo.Value),
                _ => _app.Reports.Occupancy()
            };
            Ui.Fill(grid, _report.Rows);
            foreach (DataGridViewColumn column in grid.Columns) column.SortMode = DataGridViewColumnSortMode.NotSortable;   // same order as the PDF
            lblSummary.Text = string.Join("      ", _report.Totals.Select(t => $"{t.Label}: {t.Value}"));
            btnPdf.Enabled = btnPrint.Enabled = true;
        });
    }

    private void btnPdf_Click(object? sender, EventArgs e)
    {
        if (_report is null || !Ui.Save(this, $"{_report.Title} {DateTime.Today:yyyy-MM-dd}.pdf", "PDF file|*.pdf", out var path)) return;
        if (Ui.Try(() => ReportOutput.SavePdf(_report, _app.Settings.HostelName, path))) Ui.Open(path);
    }

    private void btnPrint_Click(object? sender, EventArgs e)
    {
        if (_report is not null) Ui.Try(() => ReportOutput.Print(this, _report, _app.Settings.HostelName));
    }
}
