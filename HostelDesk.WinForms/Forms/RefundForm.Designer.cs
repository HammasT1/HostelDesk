namespace HostelDesk.WinForms;

partial class RefundForm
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
        capCboPayer = new Label();
        cboPayer = new ComboBox();
        capLblCredit = new Label();
        lblCredit = new Label();
        capNumAmount = new Label();
        numAmount = new NumericUpDown();
        capCboMethod = new Label();
        cboMethod = new ComboBox();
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
        lblTitle.Text = "Refund advance credit";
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
        // capCboPayer
        // 
        capCboPayer.AutoSize = true;
        capCboPayer.Location = new Point(26, 108);
        capCboPayer.Name = "capCboPayer";
        capCboPayer.Text = "Payer";
        // 
        // cboPayer
        // 
        cboPayer.DropDownStyle = ComboBoxStyle.DropDownList;
        cboPayer.Location = new Point(186, 104);
        cboPayer.Name = "cboPayer";
        cboPayer.Size = new Size(290, 27);
        cboPayer.TabIndex = 1;
        cboPayer.SelectedIndexChanged += cboPayer_SelectedIndexChanged;
        // 
        // capLblCredit
        // 
        capLblCredit.AutoSize = true;
        capLblCredit.Location = new Point(26, 150);
        capLblCredit.Name = "capLblCredit";
        capLblCredit.Text = "Advance credit";
        // 
        // lblCredit
        // 
        lblCredit.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
        lblCredit.Location = new Point(186, 146);
        lblCredit.Name = "lblCredit";
        lblCredit.Size = new Size(290, 27);
        lblCredit.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // capNumAmount
        // 
        capNumAmount.AutoSize = true;
        capNumAmount.Location = new Point(26, 192);
        capNumAmount.Name = "capNumAmount";
        capNumAmount.Text = "Refund (Rs)";
        // 
        // numAmount
        // 
        numAmount.Location = new Point(186, 188);
        numAmount.Maximum = new decimal(new int[] { 9999999, 0, 0, 0 });
        numAmount.Name = "numAmount";
        numAmount.Size = new Size(290, 27);
        numAmount.TabIndex = 2;
        numAmount.TextAlign = HorizontalAlignment.Right;
        numAmount.ThousandsSeparator = true;
        // 
        // capCboMethod
        // 
        capCboMethod.AutoSize = true;
        capCboMethod.Location = new Point(26, 234);
        capCboMethod.Name = "capCboMethod";
        capCboMethod.Text = "Pay back by";
        // 
        // cboMethod
        // 
        cboMethod.DropDownStyle = ComboBoxStyle.DropDownList;
        cboMethod.Location = new Point(186, 230);
        cboMethod.Name = "cboMethod";
        cboMethod.Size = new Size(290, 27);
        cboMethod.TabIndex = 3;
        // 
        // capTxtReason
        // 
        capTxtReason.AutoSize = true;
        capTxtReason.Location = new Point(26, 276);
        capTxtReason.Name = "capTxtReason";
        capTxtReason.Text = "Reason";
        // 
        // txtReason
        // 
        txtReason.Location = new Point(186, 272);
        txtReason.MaxLength = 200;
        txtReason.Multiline = true;
        txtReason.Name = "txtReason";
        txtReason.ScrollBars = ScrollBars.Vertical;
        txtReason.Size = new Size(290, 72);
        txtReason.TabIndex = 4;
        // 
        // btnSave
        // 
        btnSave.FlatAppearance.BorderColor = Color.FromArgb(0, 121, 107);
        btnSave.BackColor = Color.FromArgb(0, 121, 107);
        btnSave.FlatStyle = FlatStyle.Flat;
        btnSave.ForeColor = Color.White;
        btnSave.Location = new Point(210, 366);
        btnSave.Name = "btnSave";
        btnSave.Size = new Size(166, 32);
        btnSave.TabIndex = 5;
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
        btnCancel.Location = new Point(386, 366);
        btnCancel.Name = "btnCancel";
        btnCancel.Size = new Size(90, 32);
        btnCancel.TabIndex = 6;
        btnCancel.Text = "Cancel";
        btnCancel.UseVisualStyleBackColor = false;
        // 
        // errors
        // 
        errors.BlinkStyle = ErrorBlinkStyle.NeverBlink;
        errors.ContainerControl = this;
        // 
        // RefundForm
        // 
        AcceptButton = btnSave;
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Controls.Add(lblTitle);
        Controls.Add(capCboStudent);
        Controls.Add(cboStudent);
        Controls.Add(capCboPayer);
        Controls.Add(cboPayer);
        Controls.Add(capLblCredit);
        Controls.Add(lblCredit);
        Controls.Add(capNumAmount);
        Controls.Add(numAmount);
        Controls.Add(capCboMethod);
        Controls.Add(cboMethod);
        Controls.Add(capTxtReason);
        Controls.Add(txtReason);
        Controls.Add(btnSave);
        Controls.Add(btnCancel);
        BackColor = Color.White;
        CancelButton = btnCancel;
        ClientSize = new Size(520, 416);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "RefundForm";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Refund advance credit";
        ((System.ComponentModel.ISupportInitialize)numAmount).EndInit();
        ((System.ComponentModel.ISupportInitialize)errors).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label lblTitle;
    private Label capCboStudent;
    private ComboBox cboStudent;
    private Label capCboPayer;
    private ComboBox cboPayer;
    private Label capLblCredit;
    private Label lblCredit;
    private Label capNumAmount;
    private NumericUpDown numAmount;
    private Label capCboMethod;
    private ComboBox cboMethod;
    private Label capTxtReason;
    private TextBox txtReason;
    private Button btnSave;
    private Button btnCancel;
    private ErrorProvider errors;
}
