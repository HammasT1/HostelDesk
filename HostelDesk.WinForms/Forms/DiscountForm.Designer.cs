namespace HostelDesk.WinForms;

partial class DiscountForm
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
        capLblBill = new Label();
        lblBill = new Label();
        capLblPayer = new Label();
        lblPayer = new Label();
        capLblUnpaid = new Label();
        lblUnpaid = new Label();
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
        lblTitle.Text = "Discount or waiver";
        // 
        // capLblBill
        // 
        capLblBill.AutoSize = true;
        capLblBill.Location = new Point(26, 66);
        capLblBill.Name = "capLblBill";
        capLblBill.Text = "Bill";
        // 
        // lblBill
        // 
        lblBill.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
        lblBill.Location = new Point(186, 62);
        lblBill.Name = "lblBill";
        lblBill.Size = new Size(290, 27);
        lblBill.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // capLblPayer
        // 
        capLblPayer.AutoSize = true;
        capLblPayer.Location = new Point(26, 108);
        capLblPayer.Name = "capLblPayer";
        capLblPayer.Text = "Payer";
        // 
        // lblPayer
        // 
        lblPayer.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
        lblPayer.Location = new Point(186, 104);
        lblPayer.Name = "lblPayer";
        lblPayer.Size = new Size(290, 27);
        lblPayer.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // capLblUnpaid
        // 
        capLblUnpaid.AutoSize = true;
        capLblUnpaid.Location = new Point(26, 150);
        capLblUnpaid.Name = "capLblUnpaid";
        capLblUnpaid.Text = "Unpaid balance";
        // 
        // lblUnpaid
        // 
        lblUnpaid.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
        lblUnpaid.Location = new Point(186, 146);
        lblUnpaid.Name = "lblUnpaid";
        lblUnpaid.Size = new Size(290, 27);
        lblUnpaid.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // capNumAmount
        // 
        capNumAmount.AutoSize = true;
        capNumAmount.Location = new Point(26, 192);
        capNumAmount.Name = "capNumAmount";
        capNumAmount.Text = "Discount (Rs)";
        // 
        // numAmount
        // 
        numAmount.Location = new Point(186, 188);
        numAmount.Maximum = new decimal(new int[] { 9999999, 0, 0, 0 });
        numAmount.Name = "numAmount";
        numAmount.Size = new Size(290, 27);
        numAmount.TabIndex = 0;
        numAmount.TextAlign = HorizontalAlignment.Right;
        numAmount.ThousandsSeparator = true;
        // 
        // capTxtReason
        // 
        capTxtReason.AutoSize = true;
        capTxtReason.Location = new Point(26, 234);
        capTxtReason.Name = "capTxtReason";
        capTxtReason.Text = "Reason";
        // 
        // txtReason
        // 
        txtReason.Location = new Point(186, 230);
        txtReason.MaxLength = 200;
        txtReason.Multiline = true;
        txtReason.Name = "txtReason";
        txtReason.ScrollBars = ScrollBars.Vertical;
        txtReason.Size = new Size(290, 72);
        txtReason.TabIndex = 1;
        // 
        // btnSave
        // 
        btnSave.FlatAppearance.BorderColor = Color.FromArgb(0, 121, 107);
        btnSave.BackColor = Color.FromArgb(0, 121, 107);
        btnSave.FlatStyle = FlatStyle.Flat;
        btnSave.ForeColor = Color.White;
        btnSave.Location = new Point(210, 324);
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
        btnCancel.Location = new Point(386, 324);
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
        // DiscountForm
        // 
        AcceptButton = btnSave;
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Controls.Add(lblTitle);
        Controls.Add(capLblBill);
        Controls.Add(lblBill);
        Controls.Add(capLblPayer);
        Controls.Add(lblPayer);
        Controls.Add(capLblUnpaid);
        Controls.Add(lblUnpaid);
        Controls.Add(capNumAmount);
        Controls.Add(numAmount);
        Controls.Add(capTxtReason);
        Controls.Add(txtReason);
        Controls.Add(btnSave);
        Controls.Add(btnCancel);
        BackColor = Color.White;
        CancelButton = btnCancel;
        ClientSize = new Size(520, 374);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "DiscountForm";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Discount or waiver";
        ((System.ComponentModel.ISupportInitialize)numAmount).EndInit();
        ((System.ComponentModel.ISupportInitialize)errors).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label lblTitle;
    private Label capLblBill;
    private Label lblBill;
    private Label capLblPayer;
    private Label lblPayer;
    private Label capLblUnpaid;
    private Label lblUnpaid;
    private Label capNumAmount;
    private NumericUpDown numAmount;
    private Label capTxtReason;
    private TextBox txtReason;
    private Button btnSave;
    private Button btnCancel;
    private ErrorProvider errors;
}
