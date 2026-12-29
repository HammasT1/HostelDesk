namespace HostelDesk.WinForms;

public partial class RoomsScreen : UserControl, IScreen
{
    private readonly AppServices _app;

    public RoomsScreen(AppServices app)
    {
        InitializeComponent();
        _app = app;
        btnAdd.Visible = btnEdit.Visible = app.Session.Is(Role.Supervisor);
    }

    public void Reload() => Ui.Fill(grid, _app.Allocations.RoomList(), txtSearch.Text);

    private void txtSearch_TextChanged(object? sender, EventArgs e) => Ui.Search(grid, txtSearch.Text);

    private void btnAdd_Click(object? sender, EventArgs e) => Show(() => new RoomForm(_app));

    private void btnEdit_Click(object? sender, EventArgs e)
    {
        if (Ui.Selected<int>(grid, "RoomId") is { } id) Show(() => new RoomForm(_app, _app.Allocations.GetRoom(id)));
    }

    private void btnHistory_Click(object? sender, EventArgs e)
    {
        if (Ui.Selected<int>(grid, "RoomId") is { } id) Show(() => new ListForm("Residents and history", _app.Allocations.History(null, id)));
    }

    private void Show(Func<Form> create) => Ui.Try(() =>
    {
        using var form = create();
        if (form.ShowDialog(this) == DialogResult.OK) Reload();
    });
}
