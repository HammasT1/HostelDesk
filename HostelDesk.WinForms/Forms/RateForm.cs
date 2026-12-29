namespace HostelDesk.WinForms;

public partial class RateForm : Form
{
    private readonly AppServices _app;

    public RateForm(AppServices app)
    {
        InitializeComponent();
        _app = app;
        cboMeal.DataSource = Enum.GetValues<MealType>();
        dtpFrom.MinDate = DateTime.Today;
    }

    private void btnSave_Click(object? sender, EventArgs e)
    {
        if (!Ui.Check(errors, numRate, numRate.Value > 0, "Enter the new rate.")) return;
        if (!Ui.Try(() => _app.Mess.RequestRateChange((MealType)cboMeal.SelectedItem!, numRate.Value, dtpFrom.Value))) return;
        Ui.Info(Ui.SentForApproval);
        DialogResult = DialogResult.OK;
    }
}
