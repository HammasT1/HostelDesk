namespace HostelDesk.WinForms;

partial class StudentBillForm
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
        capDtpMonth = new Label();
        dtpMonth = new DateTimePicker();
        capTxtDescription = new Label();
        txtDescription = new TextBox();
        capNumTotal = new Label();
        numTotal = new NumericUpDown();
        capNumStudent = new Label();
        numStudent = new NumericUpDown();
        capNumGuardian = new Label();
        numGuardian = new NumericUpDown();
        capNumSponsor = new Label();
        numSponsor = new NumericUpDown();
        btnSave = new Button();
        btnCancel = new Button();
        errors = new ErrorProvider(components);
        ((System.ComponentModel.ISupportInitialize)numTotal).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numStudent).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numGuardian).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numSponsor).BeginInit();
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
        lblTitle.Text = "Bill for one student";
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
        cboStudent.SelectedIndexChanged += cboStudent_SelectedIndexChanged;
        // 
        // capCboType
        // 
        capCboType.AutoSize = true;
        capCboType.Location = new Point(26, 108);
        capCboType.Name = "capCboType";
        capCboType.Text = "Bill type";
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
        // capDtpMonth
        // 
        capDtpMonth.AutoSize = true;
        capDtpMonth.Location = new Point(26, 150);
        capDtpMonth.Name = "capDtpMonth";
        capDtpMonth.Text = "Month";
        // 
        // dtpMonth
        // 
        dtpMonth.CustomFormat = "MMMM yyyy";
        dtpMonth.Format = DateTimePickerFormat.Custom;
        dtpMonth.Location = new Point(186, 146);
        dtpMonth.Name = "dtpMonth";
        dtpMonth.ShowUpDown = true;
        dtpMonth.Size = new Size(290, 27);
        dtpMonth.TabIndex = 2;
        dtpMonth.ValueChanged += dtpMonth_ValueChanged;
        // 
        // capTxtDescription
        // 
        capTxtDescription.AutoSize = true;
        capTxtDescription.Location = new Point(26, 192);
        capTxtDescription.Name = "capTxtDescription";
        capTxtDescription.Text = "Description";
        // 
        // txtDescription
        // 
        txtDescription.Location = new Point(186, 188);
        txtDescription.MaxLength = 200;
        txtDescription.Name = "txtDescription";
        txtDescription.Size = new Size(290, 27);
        txtDescription.TabIndex = 3;
        // 
        // capNumTotal
        // 
        capNumTotal.AutoSize = true;
        capNumTotal.Location = new Point(26, 234);
        capNumTotal.Name = "capNumTotal";
        capNumTotal.Text = "Total (Rs)";
        // 
        // numTotal
        // 
        numTotal.Location = new Point(186, 230);
        numTotal.Maximum = new decimal(new int[] { 9999999, 0, 0, 0 });
        numTotal.Name = "numTotal";
        numTotal.Size = new Size(290, 27);
        numTotal.TabIndex = 4;
        numTotal.TextAlign = HorizontalAlignment.Right;
        numTotal.ThousandsSeparator = true;
        // 
        // capNumStudent
        // 
        capNumStudent.AutoSize = true;
        capNumStudent.Location = new Point(26, 276);
        capNumStudent.Name = "capNumStudent";
        capNumStudent.Text = "Student pays %";
        // 
        // numStudent
        // 
        numStudent.Location = new Point(186, 272);
        numStudent.Maximum = new decimal(new int[] { 100, 0, 0, 0 });
        numStudent.Name = "numStudent";
        numStudent.Size = new Size(290, 27);
        numStudent.TabIndex = 5;
        numStudent.TextAlign = HorizontalAlignment.Right;
        numStudent.Value = new decimal(new int[] { 100, 0, 0, 0 });
        // 
        // capNumGuardian
        // 
        capNumGuardian.AutoSize = true;
        capNumGuardian.Location = new Point(26, 318);
        capNumGuardian.Name = "capNumGuardian";
        capNumGuardian.Text = "Guardian pays %";
        // 
        // numGuardian
        // 
        numGuardian.Location = new Point(186, 314);
        numGuardian.Maximum = new decimal(new int[] { 100, 0, 0, 0 });
        numGuardian.Name = "numGuardian";
        numGuardian.Size = new Size(290, 27);
        numGuardian.TabIndex = 6;
        numGuardian.TextAlign = HorizontalAlignment.Right;
        // 
        // capNumSponsor
        // 
        capNumSponsor.AutoSize = true;
        capNumSponsor.Location = new Point(26, 360);
        capNumSponsor.Name = "capNumSponsor";
        capNumSponsor.Text = "Sponsor pays %";
        // 
        // numSponsor
        // 
        numSponsor.Location = new Point(186, 356);
        numSponsor.Maximum = new decimal(new int[] { 100, 0, 0, 0 });
        numSponsor.Name = "numSponsor";
        numSponsor.Size = new Size(290, 27);
        numSponsor.TabIndex = 7;
        numSponsor.TextAlign = HorizontalAlignment.Right;
        // 
        // btnSave
        // 
        btnSave.FlatAppearance.BorderColor = Color.FromArgb(0, 121, 107);
        btnSave.BackColor = Color.FromArgb(0, 121, 107);
        btnSave.FlatStyle = FlatStyle.Flat;
        btnSave.ForeColor = Color.White;
        btnSave.Location = new Point(258, 406);
        btnSave.Name = "btnSave";
        btnSave.Size = new Size(118, 32);
        btnSave.TabIndex = 8;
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
        btnCancel.Location = new Point(386, 406);
        btnCancel.Name = "btnCancel";
        btnCancel.Size = new Size(90, 32);
        btnCancel.TabIndex = 9;
        btnCancel.Text = "Cancel";
        btnCancel.UseVisualStyleBackColor = false;
        // 
        // errors
        // 
        errors.BlinkStyle = ErrorBlinkStyle.NeverBlink;
        errors.ContainerControl = this;
        // 
        // StudentBillForm
        // 
        AcceptButton = btnSave;
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Controls.Add(lblTitle);
        Controls.Add(capCboStudent);
        Controls.Add(cboStudent);
        Controls.Add(capCboType);
        Controls.Add(cboType);
        Controls.Add(capDtpMonth);
        Controls.Add(dtpMonth);
        Controls.Add(capTxtDescription);
        Controls.Add(txtDescription);
        Controls.Add(capNumTotal);
        Controls.Add(numTotal);
        Controls.Add(capNumStudent);
        Controls.Add(numStudent);
        Controls.Add(capNumGuardian);
        Controls.Add(numGuardian);
        Controls.Add(capNumSponsor);
        Controls.Add(numSponsor);
        Controls.Add(btnSave);
        Controls.Add(btnCancel);
        BackColor = Color.White;
        CancelButton = btnCancel;
        ClientSize = new Size(520, 456);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "StudentBillForm";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Bill for one student";
        ((System.ComponentModel.ISupportInitialize)numTotal).EndInit();
        ((System.ComponentModel.ISupportInitialize)numStudent).EndInit();
        ((System.ComponentModel.ISupportInitialize)numGuardian).EndInit();
        ((System.ComponentModel.ISupportInitialize)numSponsor).EndInit();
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
    private Label capDtpMonth;
    private DateTimePicker dtpMonth;
    private Label capTxtDescription;
    private TextBox txtDescription;
    private Label capNumTotal;
    private NumericUpDown numTotal;
    private Label capNumStudent;
    private NumericUpDown numStudent;
    private Label capNumGuardian;
    private NumericUpDown numGuardian;
    private Label capNumSponsor;
    private NumericUpDown numSponsor;
    private Button btnSave;
    private Button btnCancel;
    private ErrorProvider errors;
}
