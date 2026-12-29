namespace HostelDesk.WinForms;

partial class MessOffForm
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
        lblHint = new Label();
        capCboStudent = new Label();
        cboStudent = new ComboBox();
        capDtpFrom = new Label();
        dtpFrom = new DateTimePicker();
        capDtpTo = new Label();
        dtpTo = new DateTimePicker();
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
        lblTitle.Text = "Mess-off period";
        // 
        // lblHint
        // 
        lblHint.AutoSize = true;
        lblHint.ForeColor = Color.FromArgb(96, 110, 118);
        lblHint.Location = new Point(26, 48);
        lblHint.MaximumSize = new Size(470, 0);
        lblHint.Name = "lblHint";
        lblHint.Text = "The student is not charged for meals on these days.";
        // 
        // capCboStudent
        // 
        capCboStudent.AutoSize = true;
        capCboStudent.Location = new Point(26, 92);
        capCboStudent.Name = "capCboStudent";
        capCboStudent.Text = "Student";
        // 
        // cboStudent
        // 
        cboStudent.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
        cboStudent.AutoCompleteSource = AutoCompleteSource.ListItems;
        cboStudent.Location = new Point(186, 88);
        cboStudent.Name = "cboStudent";
        cboStudent.Size = new Size(290, 27);
        cboStudent.TabIndex = 0;
        // 
        // capDtpFrom
        // 
        capDtpFrom.AutoSize = true;
        capDtpFrom.Location = new Point(26, 134);
        capDtpFrom.Name = "capDtpFrom";
        capDtpFrom.Text = "From";
        // 
        // dtpFrom
        // 
        dtpFrom.CustomFormat = "dd MMM yyyy";
        dtpFrom.Format = DateTimePickerFormat.Custom;
        dtpFrom.Location = new Point(186, 130);
        dtpFrom.Name = "dtpFrom";
        dtpFrom.Size = new Size(290, 27);
        dtpFrom.TabIndex = 1;
        // 
        // capDtpTo
        // 
        capDtpTo.AutoSize = true;
        capDtpTo.Location = new Point(26, 176);
        capDtpTo.Name = "capDtpTo";
        capDtpTo.Text = "To";
        // 
        // dtpTo
        // 
        dtpTo.CustomFormat = "dd MMM yyyy";
        dtpTo.Format = DateTimePickerFormat.Custom;
        dtpTo.Location = new Point(186, 172);
        dtpTo.Name = "dtpTo";
        dtpTo.Size = new Size(290, 27);
        dtpTo.TabIndex = 2;
        // 
        // btnSave
        // 
        btnSave.FlatAppearance.BorderColor = Color.FromArgb(0, 121, 107);
        btnSave.BackColor = Color.FromArgb(0, 121, 107);
        btnSave.FlatStyle = FlatStyle.Flat;
        btnSave.ForeColor = Color.White;
        btnSave.Location = new Point(266, 222);
        btnSave.Name = "btnSave";
        btnSave.Size = new Size(110, 32);
        btnSave.TabIndex = 3;
        btnSave.Text = "Save";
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
        btnCancel.Location = new Point(386, 222);
        btnCancel.Name = "btnCancel";
        btnCancel.Size = new Size(90, 32);
        btnCancel.TabIndex = 4;
        btnCancel.Text = "Cancel";
        btnCancel.UseVisualStyleBackColor = false;
        // 
        // errors
        // 
        errors.BlinkStyle = ErrorBlinkStyle.NeverBlink;
        errors.ContainerControl = this;
        // 
        // MessOffForm
        // 
        AcceptButton = btnSave;
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Controls.Add(lblTitle);
        Controls.Add(lblHint);
        Controls.Add(capCboStudent);
        Controls.Add(cboStudent);
        Controls.Add(capDtpFrom);
        Controls.Add(dtpFrom);
        Controls.Add(capDtpTo);
        Controls.Add(dtpTo);
        Controls.Add(btnSave);
        Controls.Add(btnCancel);
        BackColor = Color.White;
        CancelButton = btnCancel;
        ClientSize = new Size(520, 272);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "MessOffForm";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Mess-off period";
        ((System.ComponentModel.ISupportInitialize)errors).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label lblTitle;
    private Label lblHint;
    private Label capCboStudent;
    private ComboBox cboStudent;
    private Label capDtpFrom;
    private DateTimePicker dtpFrom;
    private Label capDtpTo;
    private DateTimePicker dtpTo;
    private Button btnSave;
    private Button btnCancel;
    private ErrorProvider errors;
}
