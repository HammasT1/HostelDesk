namespace HostelDesk.WinForms;

partial class StudentForm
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
        capTxtRegNo = new Label();
        txtRegNo = new TextBox();
        capTxtName = new Label();
        txtName = new TextBox();
        capTxtDepartment = new Label();
        txtDepartment = new TextBox();
        capTxtPhone = new Label();
        txtPhone = new TextBox();
        capTxtGuardian = new Label();
        txtGuardian = new TextBox();
        capTxtGuardianPhone = new Label();
        txtGuardianPhone = new TextBox();
        capTxtSponsor = new Label();
        txtSponsor = new TextBox();
        capNumStudent = new Label();
        numStudent = new NumericUpDown();
        capNumGuardian = new Label();
        numGuardian = new NumericUpDown();
        capNumSponsor = new Label();
        numSponsor = new NumericUpDown();
        btnSave = new Button();
        btnCancel = new Button();
        errors = new ErrorProvider(components);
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
        lblTitle.Text = "Student";
        // 
        // capTxtRegNo
        // 
        capTxtRegNo.AutoSize = true;
        capTxtRegNo.Location = new Point(26, 66);
        capTxtRegNo.Name = "capTxtRegNo";
        capTxtRegNo.Text = "Registration number";
        // 
        // txtRegNo
        // 
        txtRegNo.Location = new Point(186, 62);
        txtRegNo.MaxLength = 20;
        txtRegNo.Name = "txtRegNo";
        txtRegNo.Size = new Size(290, 27);
        txtRegNo.TabIndex = 0;
        // 
        // capTxtName
        // 
        capTxtName.AutoSize = true;
        capTxtName.Location = new Point(26, 108);
        capTxtName.Name = "capTxtName";
        capTxtName.Text = "Name";
        // 
        // txtName
        // 
        txtName.Location = new Point(186, 104);
        txtName.MaxLength = 100;
        txtName.Name = "txtName";
        txtName.Size = new Size(290, 27);
        txtName.TabIndex = 1;
        // 
        // capTxtDepartment
        // 
        capTxtDepartment.AutoSize = true;
        capTxtDepartment.Location = new Point(26, 150);
        capTxtDepartment.Name = "capTxtDepartment";
        capTxtDepartment.Text = "Department";
        // 
        // txtDepartment
        // 
        txtDepartment.Location = new Point(186, 146);
        txtDepartment.MaxLength = 100;
        txtDepartment.Name = "txtDepartment";
        txtDepartment.Size = new Size(290, 27);
        txtDepartment.TabIndex = 2;
        // 
        // capTxtPhone
        // 
        capTxtPhone.AutoSize = true;
        capTxtPhone.Location = new Point(26, 192);
        capTxtPhone.Name = "capTxtPhone";
        capTxtPhone.Text = "Contact number";
        // 
        // txtPhone
        // 
        txtPhone.Location = new Point(186, 188);
        txtPhone.MaxLength = 20;
        txtPhone.Name = "txtPhone";
        txtPhone.Size = new Size(290, 27);
        txtPhone.TabIndex = 3;
        // 
        // capTxtGuardian
        // 
        capTxtGuardian.AutoSize = true;
        capTxtGuardian.Location = new Point(26, 234);
        capTxtGuardian.Name = "capTxtGuardian";
        capTxtGuardian.Text = "Guardian name";
        // 
        // txtGuardian
        // 
        txtGuardian.Location = new Point(186, 230);
        txtGuardian.MaxLength = 100;
        txtGuardian.Name = "txtGuardian";
        txtGuardian.Size = new Size(290, 27);
        txtGuardian.TabIndex = 4;
        // 
        // capTxtGuardianPhone
        // 
        capTxtGuardianPhone.AutoSize = true;
        capTxtGuardianPhone.Location = new Point(26, 276);
        capTxtGuardianPhone.Name = "capTxtGuardianPhone";
        capTxtGuardianPhone.Text = "Guardian phone";
        // 
        // txtGuardianPhone
        // 
        txtGuardianPhone.Location = new Point(186, 272);
        txtGuardianPhone.MaxLength = 20;
        txtGuardianPhone.Name = "txtGuardianPhone";
        txtGuardianPhone.Size = new Size(290, 27);
        txtGuardianPhone.TabIndex = 5;
        // 
        // capTxtSponsor
        // 
        capTxtSponsor.AutoSize = true;
        capTxtSponsor.Location = new Point(26, 318);
        capTxtSponsor.Name = "capTxtSponsor";
        capTxtSponsor.Text = "Sponsor (optional)";
        // 
        // txtSponsor
        // 
        txtSponsor.Location = new Point(186, 314);
        txtSponsor.MaxLength = 100;
        txtSponsor.Name = "txtSponsor";
        txtSponsor.Size = new Size(290, 27);
        txtSponsor.TabIndex = 6;
        // 
        // capNumStudent
        // 
        capNumStudent.AutoSize = true;
        capNumStudent.Location = new Point(26, 360);
        capNumStudent.Name = "capNumStudent";
        capNumStudent.Text = "Student pays %";
        // 
        // numStudent
        // 
        numStudent.Location = new Point(186, 356);
        numStudent.Maximum = new decimal(new int[] { 100, 0, 0, 0 });
        numStudent.Name = "numStudent";
        numStudent.Size = new Size(290, 27);
        numStudent.TabIndex = 7;
        numStudent.TextAlign = HorizontalAlignment.Right;
        numStudent.Value = new decimal(new int[] { 100, 0, 0, 0 });
        // 
        // capNumGuardian
        // 
        capNumGuardian.AutoSize = true;
        capNumGuardian.Location = new Point(26, 402);
        capNumGuardian.Name = "capNumGuardian";
        capNumGuardian.Text = "Guardian pays %";
        // 
        // numGuardian
        // 
        numGuardian.Location = new Point(186, 398);
        numGuardian.Maximum = new decimal(new int[] { 100, 0, 0, 0 });
        numGuardian.Name = "numGuardian";
        numGuardian.Size = new Size(290, 27);
        numGuardian.TabIndex = 8;
        numGuardian.TextAlign = HorizontalAlignment.Right;
        // 
        // capNumSponsor
        // 
        capNumSponsor.AutoSize = true;
        capNumSponsor.Location = new Point(26, 444);
        capNumSponsor.Name = "capNumSponsor";
        capNumSponsor.Text = "Sponsor pays %";
        // 
        // numSponsor
        // 
        numSponsor.Location = new Point(186, 440);
        numSponsor.Maximum = new decimal(new int[] { 100, 0, 0, 0 });
        numSponsor.Name = "numSponsor";
        numSponsor.Size = new Size(290, 27);
        numSponsor.TabIndex = 9;
        numSponsor.TextAlign = HorizontalAlignment.Right;
        // 
        // btnSave
        // 
        btnSave.FlatAppearance.BorderColor = Color.FromArgb(0, 121, 107);
        btnSave.BackColor = Color.FromArgb(0, 121, 107);
        btnSave.FlatStyle = FlatStyle.Flat;
        btnSave.ForeColor = Color.White;
        btnSave.Location = new Point(266, 490);
        btnSave.Name = "btnSave";
        btnSave.Size = new Size(110, 32);
        btnSave.TabIndex = 10;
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
        btnCancel.Location = new Point(386, 490);
        btnCancel.Name = "btnCancel";
        btnCancel.Size = new Size(90, 32);
        btnCancel.TabIndex = 11;
        btnCancel.Text = "Cancel";
        btnCancel.UseVisualStyleBackColor = false;
        // 
        // errors
        // 
        errors.BlinkStyle = ErrorBlinkStyle.NeverBlink;
        errors.ContainerControl = this;
        // 
        // StudentForm
        // 
        AcceptButton = btnSave;
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Controls.Add(lblTitle);
        Controls.Add(capTxtRegNo);
        Controls.Add(txtRegNo);
        Controls.Add(capTxtName);
        Controls.Add(txtName);
        Controls.Add(capTxtDepartment);
        Controls.Add(txtDepartment);
        Controls.Add(capTxtPhone);
        Controls.Add(txtPhone);
        Controls.Add(capTxtGuardian);
        Controls.Add(txtGuardian);
        Controls.Add(capTxtGuardianPhone);
        Controls.Add(txtGuardianPhone);
        Controls.Add(capTxtSponsor);
        Controls.Add(txtSponsor);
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
        ClientSize = new Size(520, 540);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "StudentForm";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Student";
        ((System.ComponentModel.ISupportInitialize)numStudent).EndInit();
        ((System.ComponentModel.ISupportInitialize)numGuardian).EndInit();
        ((System.ComponentModel.ISupportInitialize)numSponsor).EndInit();
        ((System.ComponentModel.ISupportInitialize)errors).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label lblTitle;
    private Label capTxtRegNo;
    private TextBox txtRegNo;
    private Label capTxtName;
    private TextBox txtName;
    private Label capTxtDepartment;
    private TextBox txtDepartment;
    private Label capTxtPhone;
    private TextBox txtPhone;
    private Label capTxtGuardian;
    private TextBox txtGuardian;
    private Label capTxtGuardianPhone;
    private TextBox txtGuardianPhone;
    private Label capTxtSponsor;
    private TextBox txtSponsor;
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
