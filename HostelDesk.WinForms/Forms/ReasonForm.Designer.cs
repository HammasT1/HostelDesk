namespace HostelDesk.WinForms;

partial class ReasonForm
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
        lblSubject = new Label();
        capTxtReason = new Label();
        txtReason = new TextBox();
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
        lblTitle.Text = "Reason";
        // 
        // lblSubject
        // 
        lblSubject.ForeColor = Color.FromArgb(96, 110, 118);
        lblSubject.Location = new Point(186, 62);
        lblSubject.Name = "lblSubject";
        lblSubject.Size = new Size(290, 44);
        // 
        // capTxtReason
        // 
        capTxtReason.AutoSize = true;
        capTxtReason.Location = new Point(26, 116);
        capTxtReason.Name = "capTxtReason";
        capTxtReason.Text = "Remarks";
        // 
        // txtReason
        // 
        txtReason.Location = new Point(186, 112);
        txtReason.MaxLength = 500;
        txtReason.Multiline = true;
        txtReason.Name = "txtReason";
        txtReason.ScrollBars = ScrollBars.Vertical;
        txtReason.Size = new Size(290, 72);
        txtReason.TabIndex = 0;
        // 
        // btnSave
        // 
        btnSave.FlatAppearance.BorderColor = Color.FromArgb(0, 121, 107);
        btnSave.BackColor = Color.FromArgb(0, 121, 107);
        btnSave.FlatStyle = FlatStyle.Flat;
        btnSave.ForeColor = Color.White;
        btnSave.Location = new Point(266, 206);
        btnSave.Name = "btnSave";
        btnSave.Size = new Size(110, 32);
        btnSave.TabIndex = 1;
        btnSave.Text = "Send";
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
        btnCancel.Location = new Point(386, 206);
        btnCancel.Name = "btnCancel";
        btnCancel.Size = new Size(90, 32);
        btnCancel.TabIndex = 2;
        btnCancel.Text = "Cancel";
        btnCancel.UseVisualStyleBackColor = false;
        // 
        // errors
        // 
        errors.BlinkStyle = ErrorBlinkStyle.NeverBlink;
        errors.ContainerControl = this;
        // 
        // ReasonForm
        // 
        AcceptButton = btnSave;
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Controls.Add(lblTitle);
        Controls.Add(lblSubject);
        Controls.Add(capTxtReason);
        Controls.Add(txtReason);
        Controls.Add(btnSave);
        Controls.Add(btnCancel);
        BackColor = Color.White;
        CancelButton = btnCancel;
        ClientSize = new Size(520, 256);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "ReasonForm";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Reason";
        ((System.ComponentModel.ISupportInitialize)errors).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label lblTitle;
    private Label lblSubject;
    private Label capTxtReason;
    private TextBox txtReason;
    private Button btnSave;
    private Button btnCancel;
    private ErrorProvider errors;
}
