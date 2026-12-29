namespace HostelDesk.WinForms;

public partial class UsersScreen : UserControl, IScreen
{
    private readonly AppServices _app;

    public UsersScreen(AppServices app)
    {
        InitializeComponent();
        _app = app;
    }

    public void Reload() => Ui.Fill(grid, _app.Users.List(), txtSearch.Text);

    private void txtSearch_TextChanged(object? sender, EventArgs e) => Ui.Search(grid, txtSearch.Text);

    private void btnAdd_Click(object? sender, EventArgs e) => Show(() => new UserForm(_app));

    private void btnEdit_Click(object? sender, EventArgs e)
    {
        if (Ui.Selected<int>(grid, "UserId") is { } id) Show(() => new UserForm(_app, _app.Users.Get(id)));
    }

    private void btnUnlock_Click(object? sender, EventArgs e)
    {
        if (Ui.Selected<int>(grid, "UserId") is not { } id || !Ui.Try(() => _app.Users.Unlock(id))) return;
        Ui.Try(Reload);
        Ui.Info("The account is unlocked.");
    }

    private void btnResetPassword_Click(object? sender, EventArgs e)
    {
        if (Ui.Selected<int>(grid, "UserId") is not { } id) return;
        using var form = new PasswordResetForm(_app, id);
        if (form.ShowDialog(this) == DialogResult.OK) Ui.Info("The password was reset and the account was unlocked.");
    }

    private void Show(Func<Form> create) => Ui.Try(() =>
    {
        using var form = create();
        if (form.ShowDialog(this) == DialogResult.OK) Reload();
    });
}
