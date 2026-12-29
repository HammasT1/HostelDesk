namespace HostelDesk.WinForms;

partial class RateForm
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
        capCboMeal = new Label();
        cboMeal = new ComboBox();
        capNumRate = new Label();
        numRate = new NumericUpDown();
        capDtpFrom = new Label();
        dtpFrom = new DateTimePicker();
        btnSave = new Button();
        btnCancel = new Button();
        errors = new ErrorProvider(components);
        ((System.ComponentModel.ISupportInitialize)numRate).BeginInit();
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
        lblTitle.Text = "Change a meal rate";
        // 
        // lblHint
        // 
        lblHint.AutoSize = true;
        lblHint.ForeColor = Color.FromArgb(96, 110, 118);
        lblHint.Location = new Point(26, 48);
        lblHint.MaximumSize = new Size(470, 0);
        lblHint.Name = "lblHint";
        lblHint.Text = "The Admin has to approve the new rate.";
        // 
        // capCboMeal
        // 
        capCboMeal.AutoSize = true;
        capCboMeal.Location = new Point(26, 92);
        capCboMeal.Name = "capCboMeal";
        capCboMeal.Text = "Meal";
        // 
        // cboMeal
        // 
        cboMeal.DropDownStyle = ComboBoxStyle.DropDownList;
        cboMeal.Location = new Point(186, 88);
        cboMeal.Name = "cboMeal";
        cboMeal.Size = new Size(290, 27);
        cboMeal.TabIndex = 0;
        // 
        // capNumRate
        // 
        capNumRate.AutoSize = true;
        capNumRate.Location = new Point(26, 134);
        capNumRate.Name = "capNumRate";
        capNumRate.Text = "New rate (Rs)";
        // 
        // numRate
        // 
        numRate.Location = new Point(186, 130);
        numRate.Maximum = new decimal(new int[] { 9999999, 0, 0, 0 });
        numRate.Name = "numRate";
        numRate.Size = new Size(290, 27);
        numRate.TabIndex = 1;
        numRate.TextAlign = HorizontalAlignment.Right;
        numRate.ThousandsSeparator = true;
        // 
        // capDtpFrom
        // 
        capDtpFrom.AutoSize = true;
        capDtpFrom.Location = new Point(26, 176);
        capDtpFrom.Name = "capDtpFrom";
        capDtpFrom.Text = "Starts on";
        // 
        // dtpFrom
        // 
        dtpFrom.CustomFormat = "dd MMM yyyy";
        dtpFrom.Format = DateTimePickerFormat.Custom;
        dtpFrom.Location = new Point(186, 172);
        dtpFrom.Name = "dtpFrom";
        dtpFrom.Size = new Size(290, 27);
        dtpFrom.TabIndex = 2;
        // 
        // btnSave
        // 
        btnSave.FlatAppearance.BorderColor = Color.FromArgb(0, 121, 107);
        btnSave.BackColor = Color.FromArgb(0, 121, 107);
        btnSave.FlatStyle = FlatStyle.Flat;
        btnSave.ForeColor = Color.White;
        btnSave.Location = new Point(210, 222);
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
        // RateForm
        // 
        AcceptButton = btnSave;
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Controls.Add(lblTitle);
        Controls.Add(lblHint);
        Controls.Add(capCboMeal);
        Controls.Add(cboMeal);
        Controls.Add(capNumRate);
        Controls.Add(numRate);
        Controls.Add(capDtpFrom);
        Controls.Add(dtpFrom);
        Controls.Add(btnSave);
        Controls.Add(btnCancel);
        BackColor = Color.White;
        CancelButton = btnCancel;
        ClientSize = new Size(520, 272);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "RateForm";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Change a meal rate";
        ((System.ComponentModel.ISupportInitialize)numRate).EndInit();
        ((System.ComponentModel.ISupportInitialize)errors).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label lblTitle;
    private Label lblHint;
    private Label capCboMeal;
    private ComboBox cboMeal;
    private Label capNumRate;
    private NumericUpDown numRate;
    private Label capDtpFrom;
    private DateTimePicker dtpFrom;
    private Button btnSave;
    private Button btnCancel;
    private ErrorProvider errors;
}
