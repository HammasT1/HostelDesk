using System.Data.Common;
using System.Text.RegularExpressions;

namespace HostelDesk.WinForms;

/// <summary>A page shown inside the main window.</summary>
public interface IScreen
{
    void Reload();
}

/// <summary>Small helpers that keep messages, grids and validation the same on every form.</summary>
internal static class Ui
{
    /* ---------- running actions and messages ---------- */

    /// <summary>Runs an action and shows a clear message if it is refused or fails. Returns true on success.</summary>
    public static bool Try(Action action)
    {
        var old = Cursor.Current;
        Cursor.Current = Cursors.WaitCursor;
        try
        {
            action();
            return true;
        }
        catch (Exception ex)
        {
            Cursor.Current = old;
            ShowError(ex);
            return false;
        }
        finally
        {
            Cursor.Current = old;
        }
    }

    public static void ShowError(Exception ex)
    {
        var (text, icon) = ex switch
        {
            BusinessException or DataRuleException => (ex.Message, MessageBoxIcon.Warning),
            DbException => ("The database could not complete this. Nothing was changed.\n\nDetails: " + ex.Message, MessageBoxIcon.Error),
            _ => ("Something went wrong.\n\nDetails: " + ex.Message, MessageBoxIcon.Error)
        };
        MessageBox.Show(text, "HostelDesk", MessageBoxButtons.OK, icon);
    }

    public static void Info(string text) => MessageBox.Show(text, "HostelDesk", MessageBoxButtons.OK, MessageBoxIcon.Information);

    public static bool Confirm(string text) =>
        MessageBox.Show(text, "HostelDesk", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes;

    public const string SentForApproval = "The request was sent for approval. Nothing changes until it is approved.";

    /* ---------- grids ---------- */

    /// <summary>Shows a table in a grid: hides id columns, formats dates and money, keeps the selected row.</summary>
    public static void Fill(DataGridView grid, DataTable table, string search = "")
    {
        var selected = grid.SelectedRows.Count > 0 ? grid.SelectedRows[0].Index : 0;
        Style(grid);
        grid.DataSource = table.DefaultView;
        Search(grid, search);

        DataGridViewColumn? widest = null;
        foreach (DataGridViewColumn column in grid.Columns)
        {
            var data = table.Columns[column.DataPropertyName]!;
            column.Visible = !data.ColumnName.EndsWith("Id", StringComparison.Ordinal);
            column.AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
            if (data.DataType == typeof(decimal) || data.DataType == typeof(int))
            {
                column.DefaultCellStyle.Format = data.DataType == typeof(decimal) ? "#,##0.##" : "";
                column.DefaultCellStyle.Alignment = column.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
            else if (data.DataType == typeof(DateTime))
            {
                var hasTime = table.Rows.Cast<DataRow>().Any(r => r[data] is DateTime d && d.TimeOfDay != TimeSpan.Zero);
                column.DefaultCellStyle.Format = hasTime ? "dd MMM yyyy HH:mm" : "dd MMM yyyy";
            }
            if (data.ColumnName is "Description" or "Request" or "Destination" or "Reason" or "Name" or "Full Name") widest ??= column;
            if (data.ColumnName is "Description" or "Request" or "Destination" or "Reason") widest = column;
        }
        if (widest is not null)
        {
            widest.MinimumWidth = 150;
            widest.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        }
        if (grid.Rows.Count > 0)
            grid.CurrentCell = grid.Rows[Math.Min(selected, grid.Rows.Count - 1)].Cells.Cast<DataGridViewCell>().First(c => c.Visible);
    }

    /// <summary>Shows only rows where any text column contains the search text.</summary>
    public static void Search(DataGridView grid, string text)
    {
        if (grid.DataSource is not DataView view) return;
        var pattern = Regex.Replace(text.Trim(), @"[\[\]*%]", m => $"[{m.Value}]").Replace("'", "''");
        view.RowFilter = pattern == "" ? "" : string.Join(" OR ", view.Table!.Columns.Cast<DataColumn>()
            .Where(c => c.DataType == typeof(string)).Select(c => $"[{c.ColumnName}] LIKE '%{pattern}%'"));
    }

    public static void Style(DataGridView grid)
    {
        if (grid.Tag is "styled") return;
        grid.Tag = "styled";
        grid.EnableHeadersVisualStyles = false;
        grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(236, 240, 242);
        grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(236, 240, 242);
        grid.ColumnHeadersDefaultCellStyle.Font = new Font(grid.Font, FontStyle.Bold);
        grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(4, 6, 4, 6);
        grid.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;
        grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        grid.GridColor = Color.FromArgb(228, 233, 236);
        grid.RowTemplate.Height = 32;
        grid.DefaultCellStyle.Padding = new Padding(4, 0, 4, 0);
        grid.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
        grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 252, 253);
        grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(207, 232, 229);
        grid.DefaultCellStyle.SelectionForeColor = Color.Black;
        grid.RowHeadersDefaultCellStyle.BackColor = Color.FromArgb(247, 249, 250);
        grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(38, 50, 56);
        grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(38, 50, 56);
        grid.CellFormatting += FormatCell;
    }

    private static void FormatCell(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.Value is not string text || e.CellStyle is null) return;
        var column = ((DataGridView)sender!).Columns[e.ColumnIndex].DataPropertyName;
        if (column is "Type" or "Role" or "Split")
        {
            e.Value = Words(text);
            e.FormattingApplied = true;
        }
        else if (column is "Status" or "Decision" or "Account" or "Bill Status" or "Note" or "Late")
        {
            Color? color = text switch
            {
                "Unpaid" or "Rejected" or "Overdue" or "Returned late" or "Deactivated" or "Reversed" or "Yes" => Color.FromArgb(198, 40, 40),
                "Partially Paid" or "Pending" or "Outside" or "Imposed" => Color.FromArgb(176, 96, 0),
                "Settled" or "Approved" or "Ready" or "Returned" or "Active" or "On time" => Color.FromArgb(0, 121, 80),
                _ => null
            };
            if (color is { } c) e.CellStyle.ForeColor = e.CellStyle.SelectionForeColor = c;
        }
    }

    /// <summary>"MealRateChange" becomes "Meal rate change".</summary>
    public static string Words(string name)
    {
        var spaced = Regex.Replace(name, "(?<=[a-z])(?=[A-Z])", " ");
        return spaced.Length < 2 ? spaced : spaced[0] + spaced[1..].ToLowerInvariant();
    }

    /// <summary>
    /// The highlighted row. CurrentRow is not used here because it can still be the previous row
    /// while SelectionChanged runs, and the user must always act on the row they see highlighted.
    /// </summary>
    public static DataRowView? SelectedRow(DataGridView grid) =>
        grid.SelectedRows.Count > 0 ? grid.SelectedRows[0].DataBoundItem as DataRowView : null;

    /// <summary>Value of a column in the selected row, or null (with a hint to the user) if no row is selected.</summary>
    public static T? Selected<T>(DataGridView grid, string column, string hint = "Select a row first.") where T : struct
    {
        if (SelectedRow(grid) is { } row) return (T)Convert.ChangeType(row[column], typeof(T));
        Info(hint);
        return null;
    }

    /* ---------- validation ---------- */

    /// <summary>Marks a field when the condition is false. Returns the condition.</summary>
    public static bool Check(ErrorProvider errors, Control field, bool ok, string message)
    {
        errors.SetIconAlignment(field, ErrorIconAlignment.MiddleRight);
        errors.SetIconPadding(field, 4);
        errors.SetError(field, ok ? "" : message);
        return ok;
    }

    public static bool Required(ErrorProvider errors, Control field) =>
        Check(errors, field, field.Text.Trim().Length > 0, "This field is required.");

    /* ---------- lists ---------- */

    public static void FillStudents(ComboBox box, AppServices app, int? selectId = null)
    {
        box.DisplayMember = nameof(Student.Display);
        box.ValueMember = nameof(Student.StudentId);
        box.DataSource = app.Allocations.Students();
        box.SelectedIndex = -1;
        if (selectId is { } id) box.SelectedValue = id;
    }

    public static bool StudentChosen(ErrorProvider errors, ComboBox box) =>
        Check(errors, box, box.SelectedItem is Student, "Choose a student from the list.");

    public static BillingMonth Month(DateTimePicker picker) => BillingMonth.Of(picker.Value);

    /// <summary>Sets a month picker to the first of the previous month. Day 1 avoids errors when stepping through months.</summary>
    public static void SetLastMonth(DateTimePicker picker) =>
        picker.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1).AddMonths(-1);

    public static bool Save(IWin32Window owner, string name, string filter, out string path)
    {
        using var dialog = new SaveFileDialog { FileName = string.Join("_", name.Split(Path.GetInvalidFileNameChars())), Filter = filter };
        var ok = dialog.ShowDialog(owner) == DialogResult.OK;
        path = dialog.FileName;
        return ok;
    }

    public static void Open(string path)
    {
        try { System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(path) { UseShellExecute = true }); }
        catch (Win32Exception) { Info("The file was saved, but no program is set to open it:\n" + path); }
    }
}
