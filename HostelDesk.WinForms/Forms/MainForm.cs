namespace HostelDesk.WinForms;

public partial class MainForm : Form, IMessageFilter
{
    private readonly AppServices _app;
    private DateTime _lastActivity = DateTime.Now;
    private bool _locked;

    /// <summary>True when the user logged out, so the program goes back to the login window.</summary>
    public bool LoggedOut { get; private set; }

    public MainForm(AppServices app)
    {
        InitializeComponent();
        _app = app;
        lblUser.Text = $"{app.Session.FullName}\n{Ui.Words(app.Session.Role.ToString())}";
        Text = $"HostelDesk - {app.Settings.HostelName}";
        btnPassword.FlatAppearance.BorderColor = btnLogout.FlatAppearance.BorderColor = Color.FromArgb(76, 96, 110);
        btnPassword.FlatAppearance.MouseOverBackColor = btnLogout.FlatAppearance.MouseOverBackColor = Color.FromArgb(45, 64, 77);
        BuildMenu();

        Application.AddMessageFilter(this);
        tmrIdle.Interval = 5000;
        tmrIdle.Tick += (_, _) => LockIfIdle();
        tmrIdle.Start();
    }

    /* ---------- menu ---------- */

    /// <summary>Every screen and the roles that may see it (FR-AU-03). The services check the role again.</summary>
    private void BuildMenu()
    {
        AddMenu("Dashboard", () => new DashboardScreen(_app));
        AddMenu("Students", () => new StudentsScreen(_app), Role.Supervisor, Role.Warden);
        AddMenu("Rooms", () => new RoomsScreen(_app), Role.Supervisor, Role.Warden);
        AddMenu("Meal attendance", () => new AttendanceScreen(_app), Role.Supervisor);
        AddMenu("Mess-off", () => new MessOffScreen(_app), Role.Supervisor);
        AddMenu("Gate-passes", () => new GatePassesScreen(_app), Role.Supervisor, Role.Warden);
        AddMenu("Fines", () => new FinesScreen(_app), Role.Supervisor, Role.Warden);
        AddMenu("Gate", () => new GateScreen(_app), Role.GateGuard);
        AddMenu("Bills", () => new InvoicesScreen(_app), Role.Accountant);
        AddMenu("Payments", () => new PaymentsScreen(_app), Role.Accountant);
        AddMenu("Mess billing", () => new MessBillingScreen(_app), Role.Accountant);
        AddMenu("Approval centre", () => new ApprovalsScreen(_app), Role.Warden, Role.Admin);
        AddMenu("Approval history", () => new ApprovalHistoryScreen(_app), Role.Warden, Role.Admin);
        AddMenu("Security audit log", () => new AuditScreen(_app), Role.Admin);
        AddMenu("Reports", () => new ReportsScreen(_app));
        AddMenu("User accounts", () => new UsersScreen(_app), Role.Admin);
        AddMenu("Backup and restore", () => new BackupScreen(_app), Role.Admin);
        ((Button)pnlMenu.Controls[0]).PerformClick();
    }

    private void AddMenu(string text, Func<UserControl> create, params Role[] roles)
    {
        if (roles.Length > 0 && !_app.Session.Is(roles)) return;
        var button = new Button
        {
            Text = text, Size = new Size(LogicalToDeviceUnits(238), LogicalToDeviceUnits(42)), Margin = new Padding(8, 2, 8, 2),
            Padding = new Padding(16, 0, 8, 0), TextAlign = ContentAlignment.MiddleLeft, FlatStyle = FlatStyle.Flat,
            ForeColor = Color.FromArgb(226, 232, 236), Font = new Font("Segoe UI", 10F), Cursor = Cursors.Hand
        };
        button.FlatAppearance.BorderSize = 0;
        button.FlatAppearance.MouseOverBackColor = Color.FromArgb(45, 64, 77);
        button.Click += (_, _) => Ui.Try(() => Open(button, create));
        pnlMenu.Controls.Add(button);
    }

    private void Open(Button button, Func<UserControl> create)
    {
        if (pnlContent.Controls.Count > 0 && pnlContent.Controls[0] is AttendanceScreen { HasUnsavedChanges: true }
            && !Ui.Confirm("The attendance has not been saved. Leave without saving?")) return;

        var screen = create();
        screen.Dock = DockStyle.Fill;
        var old = pnlContent.Controls.Cast<Control>().ToList();
        pnlContent.Controls.Clear();
        old.ForEach(c => c.Dispose());
        pnlContent.Controls.Add(screen);
        foreach (Control item in pnlMenu.Controls)
            item.BackColor = item == button ? Color.FromArgb(0, 150, 136) : pnlMenu.BackColor;
        ((IScreen)screen).Reload();
        screen.SelectNextControl(null, true, true, true, false);
    }

    private void btnPassword_Click(object? sender, EventArgs e)
    {
        using var form = new ChangePasswordForm(_app);
        form.ShowDialog(this);
    }

    private void btnLogout_Click(object? sender, EventArgs e)
    {
        LoggedOut = true;
        Close();
    }

    private void MainForm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        if (pnlContent.Controls.Count > 0 && pnlContent.Controls[0] is AttendanceScreen { HasUnsavedChanges: true }
            && !Ui.Confirm("The attendance has not been saved. Close without saving?"))
        {
            e.Cancel = true;
            LoggedOut = false;
            return;
        }
        tmrIdle.Stop();
        Application.RemoveMessageFilter(this);
    }

    /* ---------- lock when idle ---------- */

    /// <summary>Sees every message of the program and notes the time of the last key press or mouse action.</summary>
    public bool PreFilterMessage(ref Message m)
    {
        const int keyDown = 0x0100, sysKeyDown = 0x0104, mouseMove = 0x0200, mouseWheel = 0x020A;
        if (m.Msg is keyDown or sysKeyDown or (>= mouseMove and <= mouseWheel)) _lastActivity = DateTime.Now;
        return false;
    }

    private void LockIfIdle()
    {
        if (_locked || DateTime.Now - _lastActivity < TimeSpan.FromMinutes(_app.Settings.IdleLockMinutes)) return;
        _locked = true;
        var windows = Application.OpenForms.Cast<Form>().Where(f => f.Visible).ToList();
        windows.ForEach(f => f.Opacity = 0);   // nothing stays readable behind the lock
        using var form = new LockForm(_app.Auth, _app.Session) { StartPosition = FormStartPosition.CenterScreen, ShowInTaskbar = true };
        var unlocked = form.ShowDialog() == DialogResult.OK;
        _lastActivity = DateTime.Now;
        _locked = false;
        if (unlocked)
        {
            windows.ForEach(f => f.Opacity = 1);
            return;
        }
        foreach (var window in windows.Where(f => f != this)) window.Close();
        LoggedOut = true;
        Close();
        if (!IsDisposed) Opacity = 1;          // the user chose to stay because of unsaved attendance
    }
}
