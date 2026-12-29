namespace HostelDesk.WinForms;

/// <summary>Splits one room's electricity bill between the students who lived there that month.</summary>
public partial class RoomBillForm : Form
{
    private readonly AppServices _app;

    public RoomBillForm(AppServices app)
    {
        InitializeComponent();
        _app = app;
        cboRoom.DisplayMember = nameof(Room.RoomNo);
        cboRoom.DataSource = app.Allocations.Rooms();
        cboSplit.Items.AddRange(["Pro-rata by days stayed", "Equal"]);
        cboSplit.SelectedIndex = 0;
        Ui.SetLastMonth(dtpMonth);
        Ui.Style(gridPreview);
        gridPreview.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
    }

    private bool ProRata => cboSplit.SelectedIndex == 0;
    private int RoomId => ((Room)cboRoom.SelectedItem!).RoomId;

    private bool IsValid() => Ui.Check(errors, cboRoom, cboRoom.SelectedItem is Room, "Choose a room.")
                            & Ui.Check(errors, numTotal, numTotal.Value > 0, "Enter the bill total.");

    private void btnPreview_Click(object? sender, EventArgs e)
    {
        if (!IsValid()) return;
        Ui.Try(() =>
        {
            gridPreview.DataSource = _app.Ledger.PreviewRoomBill(RoomId, Ui.Month(dtpMonth), numTotal.Value, ProRata);
            gridPreview.Columns["Amount"]!.HeaderText = "Share (Rs)";
            gridPreview.Columns["Amount"]!.DefaultCellStyle.Format = "#,##0.##";
        });
    }

    private void btnSave_Click(object? sender, EventArgs e)
    {
        if (IsValid() && Ui.Try(() => _app.Ledger.CreateRoomBill(RoomId, Ui.Month(dtpMonth), numTotal.Value, ProRata)))
            DialogResult = DialogResult.OK;
    }
}
