namespace HostelDesk.WinForms;

partial class PaymentForm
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
        gridShares = new DataGridView();
        lblDue = new Label();
        lblAmount = new Label();
        numAmount = new NumericUpDown();
        lblMethod = new Label();
        cboMethod = new ComboBox();
        lblDate = new Label();
        dtpDate = new DateTimePicker();
        btnSave = new Button();
        btnCancel = new Button();
        errors = new ErrorProvider(components);
        ((System.ComponentModel.ISupportInitialize)gridShares).BeginInit();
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
        lblTitle.Text = "Record a payment";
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
        cboStudent.Size = new Size(570, 27);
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
        cboPayer.Size = new Size(570, 27);
        cboPayer.TabIndex = 1;
        cboPayer.SelectedIndexChanged += cboPayer_SelectedIndexChanged;
        // 
        // gridShares
        // 
        gridShares.AllowUserToAddRows = false;
        gridShares.AllowUserToDeleteRows = false;
        gridShares.AllowUserToResizeRows = false;
        gridShares.BackgroundColor = Color.White;
        gridShares.BorderStyle = BorderStyle.FixedSingle;
        gridShares.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        gridShares.Location = new Point(26, 150);
        gridShares.MultiSelect = false;
        gridShares.Name = "gridShares";
        gridShares.ReadOnly = true;
        gridShares.RowHeadersVisible = false;
        gridShares.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        gridShares.Size = new Size(730, 170);
        gridShares.TabIndex = 2;
        // 
        // lblDue
        // 
        lblDue.AutoSize = true;
        lblDue.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
        lblDue.Location = new Point(26, 328);
        lblDue.Name = "lblDue";
        lblDue.Text = "";
        // 
        // lblAmount
        // 
        lblAmount.AutoSize = true;
        lblAmount.Location = new Point(26, 366);
        lblAmount.Name = "lblAmount";
        lblAmount.Text = "Amount (Rs)";
        // 
        // numAmount
        // 
        numAmount.Location = new Point(186, 362);
        numAmount.Maximum = new decimal(new int[] { 9999999, 0, 0, 0 });
        numAmount.Name = "numAmount";
        numAmount.Size = new Size(290, 27);
        numAmount.TabIndex = 3;
        numAmount.TextAlign = HorizontalAlignment.Right;
        numAmount.ThousandsSeparator = true;
        // 
        // lblMethod
        // 
        lblMethod.AutoSize = true;
        lblMethod.Location = new Point(26, 408);
        lblMethod.Name = "lblMethod";
        lblMethod.Text = "Method";
        // 
        // cboMethod
        // 
        cboMethod.DropDownStyle = ComboBoxStyle.DropDownList;
        cboMethod.Location = new Point(186, 404);
        cboMethod.Name = "cboMethod";
        cboMethod.Size = new Size(290, 27);
        cboMethod.TabIndex = 4;
        // 
        // lblDate
        // 
        lblDate.AutoSize = true;
        lblDate.Location = new Point(26, 450);
        lblDate.Name = "lblDate";
        lblDate.Text = "Date";
        // 
        // dtpDate
        // 
        dtpDate.CustomFormat = "dd MMM yyyy";
        dtpDate.Format = DateTimePickerFormat.Custom;
        dtpDate.Location = new Point(186, 446);
        dtpDate.Name = "dtpDate";
        dtpDate.Size = new Size(290, 27);
        dtpDate.TabIndex = 5;
        // 
        // btnSave
        // 
        btnSave.FlatAppearance.BorderColor = Color.FromArgb(0, 121, 107);
        btnSave.BackColor = Color.FromArgb(0, 121, 107);
        btnSave.FlatStyle = FlatStyle.Flat;
        btnSave.ForeColor = Color.White;
        btnSave.Location = new Point(530, 496);
        btnSave.Name = "btnSave";
        btnSave.Size = new Size(126, 32);
        btnSave.TabIndex = 6;
        btnSave.Text = "Save payment";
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
        btnCancel.Location = new Point(666, 496);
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
        // PaymentForm
        // 
        AcceptButton = btnSave;
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Controls.Add(lblTitle);
        Controls.Add(capCboStudent);
        Controls.Add(cboStudent);
        Controls.Add(capCboPayer);
        Controls.Add(cboPayer);
        Controls.Add(gridShares);
        Controls.Add(lblDue);
        Controls.Add(lblAmount);
        Controls.Add(numAmount);
        Controls.Add(lblMethod);
        Controls.Add(cboMethod);
        Controls.Add(lblDate);
        Controls.Add(dtpDate);
        Controls.Add(btnSave);
        Controls.Add(btnCancel);
        BackColor = Color.White;
        CancelButton = btnCancel;
        ClientSize = new Size(800, 546);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "PaymentForm";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Record a payment";
        ((System.ComponentModel.ISupportInitialize)gridShares).EndInit();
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
    private DataGridView gridShares;
    private Label lblDue;
    private Label lblAmount;
    private NumericUpDown numAmount;
    private Label lblMethod;
    private ComboBox cboMethod;
    private Label lblDate;
    private DateTimePicker dtpDate;
    private Button btnSave;
    private Button btnCancel;
    private ErrorProvider errors;
}
