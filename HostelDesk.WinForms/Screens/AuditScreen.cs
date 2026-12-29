namespace HostelDesk.WinForms;

public sealed class AuditScreen : UserControl, IScreen
{
    private readonly AppServices _app;
    private readonly TextBox _search = new() { PlaceholderText = "Search audit log", Width = 220 };
    private readonly DataGridView _grid = new() { Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false, AllowUserToDeleteRows = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, SelectionMode = DataGridViewSelectionMode.FullRowSelect };

    public AuditScreen(AppServices app)
    {
        _app = app;
        var title = new Label { Text = "Security audit log", AutoSize = true, Font = new Font("Segoe UI Semibold", 15F, FontStyle.Bold), Location = new Point(20, 14) };
        var top = new Panel { Dock = DockStyle.Top, Height = 56, BackColor = Color.White };
        _search.Location = new Point(250, 12);
        _search.TextChanged += (_, _) => Ui.Search(_grid, _search.Text);
        top.Controls.Add(title);
        top.Controls.Add(_search);
        Controls.Add(_grid);
        Controls.Add(top);
        BackColor = Color.FromArgb(244, 246, 248);
    }

    public void Reload() => Ui.Fill(_grid, _app.Audit.List(), _search.Text);
}
