global using System.ComponentModel;
global using System.Data;
global using HostelDesk.Business;
global using HostelDesk.Data;

using System.Text.Json;

namespace HostelDesk.WinForms;

internal class AppConfig
{
    public string ConnectionString { get; set; } = "";
    public bool LoadSampleData { get; set; } = true;
    public HostelSettings Hostel { get; set; } = new();
}

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.ThreadException += (_, e) => Ui.ShowError(e.Exception);

        AppConfig config;
        Database database;
        try
        {
            config = JsonSerializer.Deserialize<AppConfig>(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "appsettings.json")))!;
            database = new Database(config.ConnectionString);
            database.EnsureCreated(config.LoadSampleData);   // does nothing when the database is already there
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "HostelDesk could not open its database.\n\n" +
                "1. Check that SQL Server LocalDB is installed: Visual Studio Installer > Modify > Individual components > SQL Server Express LocalDB.\n" +
                "2. If you use another SQL Server, change ConnectionString in appsettings.json.\n\nDetails: " + ex.Message,
                "HostelDesk", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        // Log in, work, log out, and back to the login window
        var auth = new AuthService(database);
        while (true)
        {
            using var login = new LoginForm(auth);
            if (login.ShowDialog() != DialogResult.OK) return;
            using var main = new MainForm(new AppServices(database, login.Session!, config.Hostel));
            Application.Run(main);
            if (!main.LoggedOut) return;
        }
    }
}
