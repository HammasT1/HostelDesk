namespace HostelDesk.WinForms;

partial class AllocationForm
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
        capLblStudentName = new Label();
        lblStudentName = new Label();
        capLblRoomNow = new Label();
        lblRoomNow = new Label();
        capLblBalanceNow = new Label();
        lblBalanceNow = new Label();
        capCboRoom = new Label();
        cboRoom = new ComboBox();
        capDtpDate = new Label();
        dtpDate = new DateTimePicker();
        lblNote = new Label();
        btnSave = new Button();
        btnCancel = new Button();
        errors = new ErrorProvider(components);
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
        lblTitle.Text = "Room request";
        // 
        // capLblStudentName
        // 
        capLblStudentName.AutoSize = true;
        capLblStudentName.Location = new Point(26, 66);
        capLblStudentName.Name = "capLblStudentName";
        capLblStudentName.Text = "Student";
        // 
        // lblStudentName
        // 
        lblStudentName.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
        lblStudentName.Location = new Point(186, 62);
        lblStudentName.Name = "lblStudentName";
        lblStudentName.Size = new Size(290, 27);
        lblStudentName.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // capLblRoomNow
        // 
        capLblRoomNow.AutoSize = true;
        capLblRoomNow.Location = new Point(26, 108);
        capLblRoomNow.Name = "capLblRoomNow";
        capLblRoomNow.Text = "Current room";
        // 
        // lblRoomNow
        // 
        lblRoomNow.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
        lblRoomNow.Location = new Point(186, 104);
        lblRoomNow.Name = "lblRoomNow";
        lblRoomNow.Size = new Size(290, 27);
        lblRoomNow.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // capLblBalanceNow
        // 
        capLblBalanceNow.AutoSize = true;
        capLblBalanceNow.Location = new Point(26, 150);
        capLblBalanceNow.Name = "capLblBalanceNow";
        capLblBalanceNow.Text = "Unpaid balance";
        // 
        // lblBalanceNow
        // 
        lblBalanceNow.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
        lblBalanceNow.Location = new Point(186, 146);
        lblBalanceNow.Name = "lblBalanceNow";
        lblBalanceNow.Size = new Size(290, 27);
        lblBalanceNow.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // capCboRoom
        // 
        capCboRoom.AutoSize = true;
        capCboRoom.Location = new Point(26, 192);
        capCboRoom.Name = "capCboRoom";
        capCboRoom.Text = "New room";
        // 
        // cboRoom
        // 
        cboRoom.DropDownStyle = ComboBoxStyle.DropDownList;
        cboRoom.Location = new Point(186, 188);
        cboRoom.Name = "cboRoom";
        cboRoom.Size = new Size(290, 27);
        cboRoom.TabIndex = 0;
        // 
        // capDtpDate
        // 
        capDtpDate.AutoSize = true;
        capDtpDate.Location = new Point(26, 234);
        capDtpDate.Name = "capDtpDate";
        capDtpDate.Text = "Date";
        // 
        // dtpDate
        // 
        dtpDate.CustomFormat = "dd MMM yyyy";
        dtpDate.Format = DateTimePickerFormat.Custom;
        dtpDate.Location = new Point(186, 230);
        dtpDate.Name = "dtpDate";
        dtpDate.Size = new Size(290, 27);
        dtpDate.TabIndex = 1;
        // 
        // lblNote
        // 
        lblNote.ForeColor = Color.FromArgb(96, 110, 118);
        lblNote.Location = new Point(186, 272);
        lblNote.Name = "lblNote";
        lblNote.Size = new Size(290, 44);
        // 
        // btnSave
        // 
        btnSave.FlatAppearance.BorderColor = Color.FromArgb(0, 121, 107);
        btnSave.BackColor = Color.FromArgb(0, 121, 107);
        btnSave.FlatStyle = FlatStyle.Flat;
        btnSave.ForeColor = Color.White;
        btnSave.Location = new Point(210, 330);
        btnSave.Name = "btnSave";
        btnSave.Size = new Size(166, 32);
        btnSave.TabIndex = 2;
        btnSave.Text = "Send for approval";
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
        btnCancel.Location = new Point(386, 330);
        btnCancel.Name = "btnCancel";
        btnCancel.Size = new Size(90, 32);
        btnCancel.TabIndex = 3;
        btnCancel.Text = "Cancel";
        btnCancel.UseVisualStyleBackColor = false;
        // 
        // errors
        // 
        errors.BlinkStyle = ErrorBlinkStyle.NeverBlink;
        errors.ContainerControl = this;
        // 
        // AllocationForm
        // 
        AcceptButton = btnSave;
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Controls.Add(lblTitle);
        Controls.Add(capLblStudentName);
        Controls.Add(lblStudentName);
        Controls.Add(capLblRoomNow);
        Controls.Add(lblRoomNow);
        Controls.Add(capLblBalanceNow);
        Controls.Add(lblBalanceNow);
        Controls.Add(capCboRoom);
        Controls.Add(cboRoom);
        Controls.Add(capDtpDate);
        Controls.Add(dtpDate);
        Controls.Add(lblNote);
        Controls.Add(btnSave);
        Controls.Add(btnCancel);
        BackColor = Color.White;
        CancelButton = btnCancel;
        ClientSize = new Size(520, 380);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "AllocationForm";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Room request";
        ((System.ComponentModel.ISupportInitialize)errors).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label lblTitle;
    private Label capLblStudentName;
    private Label lblStudentName;
    private Label capLblRoomNow;
    private Label lblRoomNow;
    private Label capLblBalanceNow;
    private Label lblBalanceNow;
    private Label capCboRoom;
    private ComboBox cboRoom;
    private Label capDtpDate;
    private DateTimePicker dtpDate;
    private Label lblNote;
    private Button btnSave;
    private Button btnCancel;
    private ErrorProvider errors;
}
