namespace HostelDesk.WinForms;

public partial class MessOffScreen : UserControl, IScreen
{
    private readonly AppServices _app;

    public MessOffScreen(AppServices app)
    {
        InitializeComponent();
        _app = app;
    }

    public void Reload() => Ui.Fill(grid, _app.Mess.MessOffList(), txtSearch.Text);

    private void txtSearch_TextChanged(object? sender, EventArgs e) => Ui.Search(grid, txtSearch.Text);

    private void btnAdd_Click(object? sender, EventArgs e) => Show(() => new MessOffForm(_app));

    private void Show(Func<Form> create) => Ui.Try(() =>
    {
        using var form = create();
        if (form.ShowDialog(this) == DialogResult.OK) Reload();
    });
}
