namespace HostelDesk.WinForms;

public partial class StudentsScreen : UserControl, IScreen
{
    private readonly AppServices _app;

    public StudentsScreen(AppServices app)
    {
        InitializeComponent();
        _app = app;
        btnAdd.Visible = btnEdit.Visible = btnAllocate.Visible = btnTransfer.Visible = btnVacate.Visible = app.Session.Is(Role.Supervisor);
    }

    private void btnProfile_Click(object? sender, EventArgs e)
    {
        if (Ui.Selected<int>(grid, "StudentId") is { } id)
            using (var profile = new StudentProfileForm(_app, id)) profile.ShowDialog(this);
    }

    public void Reload() => Ui.Fill(grid, _app.Allocations.StudentList(), txtSearch.Text);

    private void txtSearch_TextChanged(object? sender, EventArgs e) => Ui.Search(grid, txtSearch.Text);

    private void btnAdd_Click(object? sender, EventArgs e) => Show(() => new StudentForm(_app));

    private void btnEdit_Click(object? sender, EventArgs e)
    {
        if (Ui.Selected<int>(grid, "StudentId") is { } id) Show(() => new StudentForm(_app, _app.Allocations.GetStudent(id)));
    }

    private void btnAllocate_Click(object? sender, EventArgs e) => RoomRequest(RoomAction.Allocate);
    private void btnTransfer_Click(object? sender, EventArgs e) => RoomRequest(RoomAction.Transfer);
    private void btnVacate_Click(object? sender, EventArgs e) => RoomRequest(RoomAction.Vacate);

    private void RoomRequest(RoomAction action)
    {
        if (Ui.Selected<int>(grid, "StudentId") is not { } id) return;
        var hasRoom = Ui.SelectedRow(grid)!["Room"] is string;
        if (hasRoom == (action == RoomAction.Allocate))
        {
            Ui.Info(hasRoom ? "This student already has a room. Use Transfer instead." : "This student has no room yet. Use Allocate room instead.");
            return;
        }
        Show(() => new AllocationForm(_app, id, action));
    }

    private void btnHistory_Click(object? sender, EventArgs e)
    {
        if (Ui.Selected<int>(grid, "StudentId") is { } id) Show(() => new ListForm("Room history", _app.Allocations.History(id, null)));
    }

    private void Show(Func<Form> create) => Ui.Try(() =>
    {
        using var form = create();
        if (form.ShowDialog(this) == DialogResult.OK) Reload();
    });
}
