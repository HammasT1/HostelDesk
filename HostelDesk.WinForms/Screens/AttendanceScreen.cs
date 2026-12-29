namespace HostelDesk.WinForms;

public partial class AttendanceScreen : UserControl, IScreen
{
    private static readonly MealType[] Meals = Enum.GetValues<MealType>();

    private readonly AppServices _app;
    private DataTable _sheet = new();
    private DateTime _loadedDate;

    public AttendanceScreen(AppServices app)
    {
        InitializeComponent();
        _app = app;
        dtpDate.MaxDate = DateTime.Today.AddDays(1).AddSeconds(-1);
        grid.DataError += (_, e) =>
        {
            e.ThrowException = false;
            Ui.Info("Guest meals must be a whole number.");
        };
    }

    public bool HasUnsavedChanges
    {
        get
        {
            grid.EndEdit();
            (grid.DataSource as DataView)?.Table?.Rows.Cast<DataRow>().ToList().ForEach(r => r.EndEdit());
            return _sheet.GetChanges() is not null;
        }
    }

    public void Reload()
    {
        _loadedDate = dtpDate.Value.Date;
        var source = _app.Mess.AttendanceSheet(_loadedDate);
        var billed = _app.Mess.StudentsBilledFor(_loadedDate);

        _sheet = new DataTable();
        _sheet.Columns.Add("StudentId", typeof(int));
        foreach (var name in new[] { "Reg No", "Name", "Room" }) _sheet.Columns.Add(name, typeof(string));
        foreach (var meal in Meals) _sheet.Columns.Add(meal.ToString(), typeof(bool));
        foreach (var meal in Meals) _sheet.Columns.Add($"{meal} Guests", typeof(int));
        _sheet.Columns.Add("Note", typeof(string));

        foreach (DataRow row in source.Rows)
        {
            var target = _sheet.NewRow();
            foreach (var name in new[] { "StudentId", "Reg No", "Name", "Room" }) target[name] = row[name];
            foreach (var meal in Meals)
            {
                target[meal.ToString()] = Convert.ToInt32(row[meal.ToString()]) == 1;
                target[$"{meal} Guests"] = Convert.ToInt32(row[$"{meal}Guests"]);
            }
            target["Note"] = Convert.ToInt32(row["IsMessOff"]) > 0 ? "Mess-off"
                : billed.Contains(Convert.ToInt32(row["StudentId"])) ? "Already billed" : "";
            _sheet.Rows.Add(target);
        }
        _sheet.AcceptChanges();
        Ui.Fill(grid, _sheet);

        foreach (DataGridViewColumn column in grid.Columns)
        {
            column.ReadOnly = column.DataPropertyName is "Reg No" or "Name" or "Room" or "Note";
            if (column.ValueType == typeof(bool)) column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        }
        LockRows();
    }

    /// <summary>Mess-off and billed rows can be seen but not changed.</summary>
    private void LockRows()
    {
        foreach (DataGridViewRow row in grid.Rows)
        {
            row.ReadOnly = IsLocked(((DataRowView)row.DataBoundItem!).Row);
            row.DefaultCellStyle.ForeColor = row.ReadOnly ? Color.Gray : Color.Empty;
        }
    }

    private static bool IsLocked(DataRow row) => (string)row["Note"] != "";

    private void dtpDate_ValueChanged(object? sender, EventArgs e)
    {
        if (_app is null || dtpDate.Value.Date == _loadedDate) return;
        if (HasUnsavedChanges && !Ui.Confirm("The attendance has not been saved. Change the date without saving?"))
        {
            dtpDate.Value = _loadedDate;
            return;
        }
        Ui.Try(Reload);
    }

    private void btnAll_Click(object? sender, EventArgs e)
    {
        grid.EndEdit();
        foreach (DataRow row in _sheet.Rows)
            if (!IsLocked(row))
                foreach (var meal in Meals) row[meal.ToString()] = true;
    }

    private void btnSave_Click(object? sender, EventArgs e)
    {
        _ = HasUnsavedChanges;   // finishes the cell that is being edited
        var marks = _sheet.Rows.Cast<DataRow>().Where(r => !IsLocked(r)).SelectMany(r => Meals.Select(meal => new MealMark(
            (int)r["StudentId"], meal, r[meal.ToString()] is true, r[$"{meal} Guests"] is int guests ? guests : 0))).ToList();
        if (!Ui.Try(() => _app.Mess.SaveAttendance(_loadedDate, marks))) return;
        Ui.Try(Reload);
        Ui.Info($"Attendance for {_loadedDate:dd MMM yyyy} was saved.");
    }
}
