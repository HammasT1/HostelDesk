namespace HostelDesk.WinForms;

public partial class GatePassesScreen : UserControl, IScreen
{
    private readonly AppServices _app;

    public GatePassesScreen(AppServices app)
    {
        InitializeComponent();
        _app = app;
        btnAdd.Visible = app.Session.Is(Role.Supervisor);
    }

    public void Reload() => Ui.Fill(grid, _app.GatePasses.List(), txtSearch.Text);

    private void txtSearch_TextChanged(object? sender, EventArgs e) => Ui.Search(grid, txtSearch.Text);

    private void btnAdd_Click(object? sender, EventArgs e) => Show(() => new GatePassForm(_app));

    private void Show(Func<Form> create) => Ui.Try(() =>
    {
        using var form = create();
        if (form.ShowDialog(this) == DialogResult.OK) Reload();
    });
}
