namespace HostelDesk.WinForms;

/// <summary>Shows a student's identity, contact details and complete room history.</summary>
public sealed class StudentProfileForm : Form
{
    private readonly AppServices _app;
    private readonly int _studentId;
    private readonly DataGridView _history = new();

    public StudentProfileForm(AppServices app, int studentId)
    {
        _app = app;
        _studentId = studentId;

        var student = app.Allocations.GetStudent(studentId);
        Text = $"Student profile — {student.Name}";
        StartPosition = FormStartPosition.CenterParent;
        MinimumSize = new Size(760, 520);
        Size = new Size(900, 620);
        BackColor = Color.FromArgb(244, 246, 248);
        KeyPreview = true;
        KeyDown += (_, e) => { if (e.KeyCode == Keys.Escape) Close(); };

        var header = new Panel { Dock = DockStyle.Top, Height = 92, BackColor = Color.FromArgb(27, 40, 54), Padding = new Padding(24, 14, 24, 10) };
        var title = new Label { Dock = DockStyle.Top, Height = 34, Text = student.Name, ForeColor = Color.White, Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold) };
        var subtitle = new Label { Dock = DockStyle.Fill, Text = $"{student.RegNo}  •  {student.Department}", ForeColor = Color.FromArgb(190, 220, 220), Font = new Font("Segoe UI", 10F) };
        header.Controls.Add(subtitle);
        header.Controls.Add(title);

        var details = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 132,
            Padding = new Padding(24, 16, 24, 8),
            ColumnCount = 3,
            RowCount = 2,
            BackColor = Color.White
        };
        details.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
        details.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
        details.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34F));
        details.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        details.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        AddDetail(details, "Contact", student.Phone, 0, 0);
        AddDetail(details, "Guardian", $"{student.GuardianName}  •  {student.GuardianPhone}", 1, 0);
        AddDetail(details, "Sponsor", string.IsNullOrWhiteSpace(student.SponsorName) ? "Self-funded" : student.SponsorName!, 2, 0);
        AddDetail(details, "Bill split", $"Student {student.StudentPct:N0}%  •  Guardian {student.GuardianPct:N0}%  •  Sponsor {student.SponsorPct:N0}%", 0, 1);
        AddDetail(details, "Room history", "Allocation and vacate records", 1, 1);
        AddDetail(details, "Record", "Student profile", 2, 1);

        var historyPanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(24, 14, 24, 16), BackColor = Color.FromArgb(244, 246, 248) };
        var historyTitle = new Label { Dock = DockStyle.Top, Height = 30, Text = "Room history", ForeColor = Color.FromArgb(38, 50, 56), Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold) };
        _history.Dock = DockStyle.Fill;
        _history.AllowUserToAddRows = false;
        _history.AllowUserToDeleteRows = false;
        _history.ReadOnly = true;
        _history.MultiSelect = false;
        _history.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _history.RowHeadersVisible = false;
        historyPanel.Controls.Add(_history);
        historyPanel.Controls.Add(historyTitle);

        var close = new Button { Text = "Close", DialogResult = DialogResult.Cancel, Width = 90, Height = 32, Anchor = AnchorStyles.Right | AnchorStyles.Bottom, FlatStyle = FlatStyle.Flat, BackColor = Color.White, ForeColor = Color.FromArgb(38, 50, 56) };
        close.Location = new Point(Width - close.Width - 42, Height - close.Height - 42);
        close.Click += (_, _) => Close();
        Controls.Add(historyPanel);
        Controls.Add(details);
        Controls.Add(header);
        Controls.Add(close);
        AcceptButton = close;
        CancelButton = close;
        Load += (_, _) => LoadHistory();
        Resize += (_, _) => close.Location = new Point(ClientSize.Width - close.Width - 24, ClientSize.Height - close.Height - 16);
    }

    private void LoadHistory()
    {
        Ui.Fill(_history, _app.Allocations.History(_studentId, null));
    }

    private static void AddDetail(TableLayoutPanel panel, string label, string value, int column, int row)
    {
        var text = new Label { Dock = DockStyle.Fill, Text = $"{label}\n{value}", ForeColor = Color.FromArgb(38, 50, 56), Font = new Font("Segoe UI", 9.5F), Padding = new Padding(0, 2, 12, 2), AutoEllipsis = true };
        panel.Controls.Add(text, column, row);
    }
}
