namespace HostelDesk.WinForms;

partial class RoomBillForm
{
    /// <summary>Required designer variable.</summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>Clean up any resources being used.</summary>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    /// Required method for Designer support - do not modify
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        lblTitle = new Label();
        capCboRoom = new Label();
        cboRoom = new ComboBox();
        capDtpMonth = new Label();
        dtpMonth = new DateTimePicker();
        capNumTotal = new Label();
        numTotal = new NumericUpDown();
        capCboSplit = new Label();
        cboSplit = new ComboBox();
        btnPreview = new Button();
        gridPreview = new DataGridView();
        btnSave = new Button();
        btnCancel = new Button();
        errors = new ErrorProvider(components);
        ((System.ComponentModel.ISupportInitialize)numTotal).BeginInit();
        ((System.ComponentModel.ISupportInitialize)gridPreview).BeginInit();
        ((System.ComponentModel.ISupportInitialize)errors).BeginInit();
        SuspendLayout();
        // 
        // lblTitle
        // 
        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI Semibold", 15F, FontStyle.Bold);
        lblTitle.ForeColor = Color.FromArgb(38, 50, 56);
        lblTitle.Location = new Point(24, 16);
        lblTitle.Name = "lblTitle";
        lblTitle.Text = "Split a room electricity bill";
        // 
        // capCboRoom
        // 
        capCboRoom.AutoSize = true;
        capCboRoom.Location = new Point(26, 66);
        capCboRoom.Name = "capCboRoom";
        capCboRoom.Text = "Room";
        // 
        // cboRoom
        // 
        cboRoom.DropDownStyle = ComboBoxStyle.DropDownList;
        cboRoom.Location = new Point(186, 62);
        cboRoom.Name = "cboRoom";
        cboRoom.Size = new Size(290, 27);
        cboRoom.TabIndex = 0;
        // 
        // capDtpMonth
        // 
        capDtpMonth.AutoSize = true;
        capDtpMonth.Location = new Point(26, 108);
        capDtpMonth.Name = "capDtpMonth";
        capDtpMonth.Text = "Month";
        // 
        // dtpMonth
        // 
        dtpMonth.CustomFormat = "MMMM yyyy";
        dtpMonth.Format = DateTimePickerFormat.Custom;
        dtpMonth.Location = new Point(186, 104);
        dtpMonth.Name = "dtpMonth";
        dtpMonth.ShowUpDown = true;
        dtpMonth.Size = new Size(290, 27);
        dtpMonth.TabIndex = 1;
        // 
        // capNumTotal
        // 
        capNumTotal.AutoSize = true;
        capNumTotal.Location = new Point(26, 150);
        capNumTotal.Name = "capNumTotal";
        capNumTotal.Text = "Bill total (Rs)";
        // 
        // numTotal
        // 
        numTotal.Location = new Point(186, 146);
        numTotal.Maximum = new decimal(new int[] { 9999999, 0, 0, 0 });
        numTotal.Name = "numTotal";
        numTotal.Size = new Size(290, 27);
        numTotal.TabIndex = 2;
        numTotal.TextAlign = HorizontalAlignment.Right;
        numTotal.ThousandsSeparator = true;
        // 
        // capCboSplit
        // 
        capCboSplit.AutoSize = true;
        capCboSplit.Location = new Point(26, 192);
        capCboSplit.Name = "capCboSplit";
        capCboSplit.Text = "Split";
        // 
        // cboSplit
        // 
        cboSplit.DropDownStyle = ComboBoxStyle.DropDownList;
        cboSplit.Location = new Point(186, 188);
        cboSplit.Name = "cboSplit";
        cboSplit.Size = new Size(290, 27);
        cboSplit.TabIndex = 3;
        // 
        // btnPreview
        // 
        btnPreview.FlatAppearance.BorderColor = Color.FromArgb(200, 208, 212);
        btnPreview.BackColor = Color.White;
        btnPreview.FlatStyle = FlatStyle.Flat;
        btnPreview.ForeColor = Color.FromArgb(38, 50, 56);
        btnPreview.Location = new Point(186, 230);
        btnPreview.Name = "btnPreview";
        btnPreview.Size = new Size(130, 32);
        btnPreview.TabIndex = 4;
        btnPreview.Text = "Preview split";
        btnPreview.UseVisualStyleBackColor = false;
        btnPreview.Click += btnPreview_Click;
        // 
        // gridPreview
        // 
        gridPreview.AllowUserToAddRows = false;
        gridPreview.AllowUserToDeleteRows = false;
        gridPreview.AllowUserToResizeRows = false;
        gridPreview.BackgroundColor = Color.White;
        gridPreview.BorderStyle = BorderStyle.FixedSingle;
        gridPreview.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        gridPreview.Location = new Point(26, 272);
        gridPreview.MultiSelect = false;
        gridPreview.Name = "gridPreview";
        gridPreview.ReadOnly = true;
        gridPreview.RowHeadersVisible = false;
        gridPreview.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        gridPreview.Size = new Size(450, 170);
        gridPreview.TabIndex = 5;
        // 
        // btnSave
        // 
        btnSave.FlatAppearance.BorderColor = Color.FromArgb(0, 121, 107);
        btnSave.BackColor = Color.FromArgb(0, 121, 107);
        btnSave.FlatStyle = FlatStyle.Flat;
        btnSave.ForeColor = Color.White;
        btnSave.Location = new Point(258, 464);
        btnSave.Name = "btnSave";
        btnSave.Size = new Size(118, 32);
        btnSave.TabIndex = 6;
        btnSave.Text = "Create bill";
        btnSave.UseVisualStyleBackColor = false;
        btnSave.Click += btnSave_Click;
        // 
        // btnCancel
        // 
        btnCancel.FlatAppearance.BorderColor = Color.FromArgb(200, 208, 212);
        btnCancel.BackColor = Color.White;
        btnCancel.DialogResult = DialogResult.Cancel;
        btnCancel.FlatStyle = FlatStyle.Flat;
        btnCancel.ForeColor = Color.FromArgb(38, 50, 56);
        btnCancel.Location = new Point(386, 464);
        btnCancel.Name = "btnCancel";
        btnCancel.Size = new Size(90, 32);
        btnCancel.TabIndex = 7;
        btnCancel.Text = "Cancel";
        btnCancel.UseVisualStyleBackColor = false;
        // 
        // errors
        // 
        errors.BlinkStyle = ErrorBlinkStyle.NeverBlink;
        errors.ContainerControl = this;
        // 
        // RoomBillForm
        // 
        AcceptButton = btnSave;
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Controls.Add(lblTitle);
        Controls.Add(capCboRoom);
        Controls.Add(cboRoom);
        Controls.Add(capDtpMonth);
        Controls.Add(dtpMonth);
        Controls.Add(capNumTotal);
        Controls.Add(numTotal);
        Controls.Add(capCboSplit);
        Controls.Add(cboSplit);
        Controls.Add(btnPreview);
        Controls.Add(gridPreview);
        Controls.Add(btnSave);
        Controls.Add(btnCancel);
        BackColor = Color.White;
        CancelButton = btnCancel;
        ClientSize = new Size(520, 514);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "RoomBillForm";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Split a room electricity bill";
        ((System.ComponentModel.ISupportInitialize)numTotal).EndInit();
        ((System.ComponentModel.ISupportInitialize)gridPreview).EndInit();
        ((System.ComponentModel.ISupportInitialize)errors).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label lblTitle;
    private Label capCboRoom;
    private ComboBox cboRoom;
    private Label capDtpMonth;
    private DateTimePicker dtpMonth;
    private Label capNumTotal;
    private NumericUpDown numTotal;
    private Label capCboSplit;
    private ComboBox cboSplit;
    private Button btnPreview;
    private DataGridView gridPreview;
    private Button btnSave;
    private Button btnCancel;
    private ErrorProvider errors;
}
