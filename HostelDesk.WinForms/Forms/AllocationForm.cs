namespace HostelDesk.WinForms;

public enum RoomAction { Allocate, Transfer, Vacate }

/// <summary>One form for the three room requests. All of them wait for the Warden.</summary>
public partial class AllocationForm : Form
{
    private readonly AppServices _app;
    private readonly int _studentId;
    private readonly RoomAction _action;

    public AllocationForm(AppServices app, int studentId, RoomAction action)
    {
        InitializeComponent();
        _app = app;
        _studentId = studentId;
        _action = action;

        var current = app.Allocations.ActiveAllocation(studentId);
        var due = app.Allocations.UnpaidBalance(studentId);
        lblTitle.Text = Text = action switch
        {
            RoomAction.Allocate => "Allocate a room",
            RoomAction.Transfer => "Transfer to another room",
            _ => "Vacate the room"
        };
        lblStudentName.Text = app.Allocations.GetStudent(studentId).Display;
        lblRoomNow.Text = current is null ? "None" : $"{current.RoomNo}, since {current.FromDate:dd MMM yyyy}";
        lblBalanceNow.Text = due > 0 ? $"Rs {due:N0}" : "None";
        if (due > 0) lblBalanceNow.ForeColor = Color.FromArgb(198, 40, 40);

        capDtpDate.Text = action == RoomAction.Allocate ? "First day" : "Last day in room";
        lblNote.Text = action == RoomAction.Transfer ? "The new room starts on the next day." : "";
        dtpDate.MaxDate = DateTime.Today.AddDays(1).AddSeconds(-1);
        cboRoom.DisplayMember = nameof(Room.Display);
        cboRoom.DataSource = action == RoomAction.Vacate ? null
            : app.Allocations.Rooms().Where(r => r.Occupied < r.Capacity && r.RoomId != current?.RoomId).ToList();
        cboRoom.Visible = capCboRoom.Visible = action != RoomAction.Vacate;
    }

    private void btnSave_Click(object? sender, EventArgs e)
    {
        var room = cboRoom.SelectedItem as Room;
        if (!Ui.Check(errors, cboRoom, _action == RoomAction.Vacate || room is not null, "Choose a room.")) return;
        var ok = Ui.Try(() => _ = _action switch
        {
            RoomAction.Allocate => _app.Allocations.RequestAllocation(_studentId, room!.RoomId, dtpDate.Value),
            RoomAction.Transfer => _app.Allocations.RequestTransfer(_studentId, room!.RoomId, dtpDate.Value),
            _ => _app.Allocations.RequestVacate(_studentId, dtpDate.Value)
        });
        if (!ok) return;
        Ui.Info(Ui.SentForApproval);
        DialogResult = DialogResult.OK;
    }
}
