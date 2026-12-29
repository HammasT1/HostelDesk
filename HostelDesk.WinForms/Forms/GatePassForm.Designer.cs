namespace HostelDesk.WinForms;

partial class GatePassForm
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
        capCboStudent = new Label();
        cboStudent = new ComboBox();
        capCboType = new Label();
        cboType = new ComboBox();
        capTxtDestination = new Label();
        txtDestination = new TextBox();
        capDtpReturn = new Label();
        dtpReturn = new DateTimePicker();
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
        lblTitle.Text = "New gate-pass";
        // 
        // capCboStudent
        // 
        capCboStudent.AutoSize = true;
        capCboStudent.Location = new Point(26, 66);
        capCboStudent.Name = "capCboStudent";
        capCboStudent.Text = "Student";
        // 
        // cboStudent
        // 
        cboStudent.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
        cboStudent.AutoCompleteSource = AutoCompleteSource.ListItems;
        cboStudent.Location = new Point(186, 62);
        cboStudent.Name = "cboStudent";
        cboStudent.Size = new Size(290, 27);
        cboStudent.TabIndex = 0;
        // 
        // capCboType
        // 
        capCboType.AutoSize = true;
        capCboType.Location = new Point(26, 108);
        capCboType.Name = "capCboType";
        capCboType.Text = "Pass type";
        // 
        // cboType
        // 
        cboType.DropDownStyle = ComboBoxStyle.DropDownList;
        cboType.Location = new Point(186, 104);
        cboType.Name = "cboType";
        cboType.Size = new Size(290, 27);
        cboType.TabIndex = 1;
        cboType.SelectedIndexChanged += cboType_SelectedIndexChanged;
        // 
        // capTxtDestination
        // 
        capTxtDestination.AutoSize = true;
        capTxtDestination.Location = new Point(26, 150);
        capTxtDestination.Name = "capTxtDestination";
        capTxtDestination.Text = "Destination";
        // 
        // txtDestination
        // 
        txtDestination.Location = new Point(186, 146);
        txtDestination.MaxLength = 200;
        txtDestination.Name = "txtDestination";
        txtDestination.Size = new Size(290, 27);
        txtDestination.TabIndex = 2;
        // 
        // capDtpReturn
        // 
        capDtpReturn.AutoSize = true;
        capDtpReturn.Location = new Point(26, 192);
        capDtpReturn.Name = "capDtpReturn";
        capDtpReturn.Text = "Expected return";
        // 
        // dtpReturn
        // 
        dtpReturn.CustomFormat = "dd MMM yyyy  HH:mm";
        dtpReturn.Format = DateTimePickerFormat.Custom;
        dtpReturn.Location = new Point(186, 188);
        dtpReturn.Name = "dtpReturn";
        dtpReturn.Size = new Size(290, 27);
        dtpReturn.TabIndex = 3;
        // 
        // lblNote
        // 
        lblNote.ForeColor = Color.FromArgb(96, 110, 118);
        lblNote.Location = new Point(186, 230);
        lblNote.Name = "lblNote";
        lblNote.Size = new Size(290, 44);
        // 
        // btnSave
        // 
        btnSave.FlatAppearance.BorderColor = Color.FromArgb(0, 121, 107);
        btnSave.BackColor = Color.FromArgb(0, 121, 107);
        btnSave.FlatStyle = FlatStyle.Flat;
        btnSave.ForeColor = Color.White;
        btnSave.Location = new Point(266, 288);
        btnSave.Name = "btnSave";
        btnSave.Size = new Size(110, 32);
        btnSave.TabIndex = 4;
        btnSave.Text = "Issue pass";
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
        btnCancel.Location = new Point(386, 288);
        btnCancel.Name = "btnCancel";
        btnCancel.Size = new Size(90, 32);
        btnCancel.TabIndex = 5;
        btnCancel.Text = "Cancel";
        btnCancel.UseVisualStyleBackColor = false;
        // 
        // errors
        // 
        errors.BlinkStyle = ErrorBlinkStyle.NeverBlink;
        errors.ContainerControl = this;
        // 
        // GatePassForm
        // 
        AcceptButton = btnSave;
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Controls.Add(lblTitle);
        Controls.Add(capCboStudent);
        Controls.Add(cboStudent);
        Controls.Add(capCboType);
        Controls.Add(cboType);
        Controls.Add(capTxtDestination);
        Controls.Add(txtDestination);
        Controls.Add(capDtpReturn);
        Controls.Add(dtpReturn);
        Controls.Add(lblNote);
        Controls.Add(btnSave);
        Controls.Add(btnCancel);
        BackColor = Color.White;
        CancelButton = btnCancel;
        ClientSize = new Size(520, 338);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "GatePassForm";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "New gate-pass";
        ((System.ComponentModel.ISupportInitialize)errors).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label lblTitle;
    private Label capCboStudent;
    private ComboBox cboStudent;
    private Label capCboType;
    private ComboBox cboType;
    private Label capTxtDestination;
    private TextBox txtDestination;
    private Label capDtpReturn;
    private DateTimePicker dtpReturn;
    private Label lblNote;
    private Button btnSave;
    private Button btnCancel;
    private ErrorProvider errors;
}
