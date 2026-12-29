namespace HostelDesk.WinForms;

/// <summary>Shows any table in a window, for example a student's room history.</summary>
public partial class ListForm : Form
{
    public ListForm(string title, DataTable table)
    {
        InitializeComponent();
        Text = lblTitle.Text = title;
        Load += (_, _) => Ui.Fill(grid, table);
    }

    private void ListForm_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Escape) Close();
    }
}
