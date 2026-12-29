namespace HostelDesk.WinForms;

partial class FineForm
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
        capNumAmount = new Label();
        numAmount = new NumericUpDown();
        capTxtReason = new Label();
        txtReason = new TextBox();
        btnSave = new Button();
        btnCancel = new Button();
        errors = new ErrorProvider(components);
        ((System.ComponentModel.ISupportInitialize)numAmount).BeginInit();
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
        lblTitle.Text = "Impose a fine";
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
        // capNumAmount
        // 
        capNumAmount.AutoSize = true;
        capNumAmount.Location = new Point(26, 108);
        capNumAmount.Name = "capNumAmount";
        capNumAmount.Text = "Amount (Rs)";
        // 
        // numAmount
        // 
        numAmount.Location = new Point(186, 104);
        numAmount.Maximum = new decimal(new int[] { 9999999, 0, 0, 0 });
        numAmount.Name = "numAmount";
        numAmount.Size = new Size(290, 27);
        numAmount.TabIndex = 1;
        numAmount.TextAlign = HorizontalAlignment.Right;
        numAmount.ThousandsSeparator = true;
        // 
        // capTxtReason
        // 
        capTxtReason.AutoSize = true;
        capTxtReason.Location = new Point(26, 150);
        capTxtReason.Name = "capTxtReason";
        capTxtReason.Text = "Reason";
        // 
        // txtReason
        // 
        txtReason.Location = new Point(186, 146);
        txtReason.MaxLength = 180;
        txtReason.Multiline = true;
        txtReason.Name = "txtReason";
        txtReason.ScrollBars = ScrollBars.Vertical;
        txtReason.Size = new Size(290, 72);
        txtReason.TabIndex = 2;
        // 
        // btnSave
        // 
        btnSave.FlatAppearance.BorderColor = Color.FromArgb(0, 121, 107);
        btnSave.BackColor = Color.FromArgb(0, 121, 107);
        btnSave.FlatStyle = FlatStyle.Flat;
        btnSave.ForeColor = Color.White;
        btnSave.Location = new Point(210, 240);
        btnSave.Name = "btnSave";
        btnSave.Size = new Size(166, 32);
        btnSave.TabIndex = 3;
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
        btnCancel.Location = new Point(386, 240);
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
        // FineForm
        // 
        AcceptButton = btnSave;
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Controls.Add(lblTitle);
        Controls.Add(capCboStudent);
        Controls.Add(cboStudent);
        Controls.Add(capNumAmount);
        Controls.Add(numAmount);
        Controls.Add(capTxtReason);
        Controls.Add(txtReason);
        Controls.Add(btnSave);
        Controls.Add(btnCancel);
        BackColor = Color.White;
        CancelButton = btnCancel;
        ClientSize = new Size(520, 290);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "FineForm";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Impose a fine";
        ((System.ComponentModel.ISupportInitialize)numAmount).EndInit();
        ((System.ComponentModel.ISupportInitialize)errors).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label lblTitle;
    private Label capCboStudent;
    private ComboBox cboStudent;
    private Label capNumAmount;
    private NumericUpDown numAmount;
    private Label capTxtReason;
    private TextBox txtReason;
    private Button btnSave;
    private Button btnCancel;
    private ErrorProvider errors;
}
