namespace HostelDesk.WinForms;

public partial class RoomForm : Form
{
    private readonly AppServices _app;
    private readonly Room _room;

    public RoomForm(AppServices app, Room? room = null)
    {
        InitializeComponent();
        _app = app;
        _room = room ?? new Room();
        if (room is null) return;
        txtRoomNo.Text = room.RoomNo;
        txtBlock.Text = room.Block;
        numCapacity.Value = room.Capacity;
        numRent.Value = room.MonthlyRent;
    }

    private void btnSave_Click(object? sender, EventArgs e)
    {
        var ok = Ui.Required(errors, txtRoomNo) & Ui.Required(errors, txtBlock)
               & Ui.Check(errors, numRent, numRent.Value > 0, "Enter the rent.");
        if (!ok) return;
        _room.RoomNo = txtRoomNo.Text;
        _room.Block = txtBlock.Text;
        _room.Capacity = (int)numCapacity.Value;
        _room.MonthlyRent = numRent.Value;
        if (Ui.Try(() => _app.Allocations.SaveRoom(_room))) DialogResult = DialogResult.OK;
    }
}
