namespace HostelDesk.WinForms;

public partial class BackupScreen : UserControl, IScreen
{
    private readonly AppServices _app;

    public BackupScreen(AppServices app)
    {
        InitializeComponent();
        _app = app;
    }

    public void Reload()
    {
    }

    private void btnBackup_Click(object? sender, EventArgs e)
    {
        if (!Ui.Save(this, $"HostelDesk {DateTime.Now:yyyy-MM-dd HHmm}.bak", "Database backup|*.bak", out var path)) return;
        if (Ui.Try(() => _app.Backups.Backup(path))) Ui.Info("The backup was saved to\n" + path);
    }

    private void btnRestore_Click(object? sender, EventArgs e)
    {
        using var dialog = new OpenFileDialog { Filter = "Database backup|*.bak" };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        if (!Ui.Confirm("Everything recorded since this backup will be lost, and all other users must be logged out.\n\nRestore it now?")) return;
        if (!Ui.Try(() => _app.Backups.Restore(dialog.FileName))) return;
        Ui.Info("The database was restored. HostelDesk will now restart.");
        Application.Restart();
    }
}
