namespace HostelDesk.WinForms;

partial class LockForm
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
        capLblName = new Label();
        lblName = new Label();
        capTxtPassword = new Label();
        txtPassword = new TextBox();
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
        lblTitle.Text = "Screen locked";
        // 
        // lblHint
        // 
        lblHint.AutoSize = true;
        lblHint.ForeColor = Color.FromArgb(96, 110, 118);
        lblHint.Location = new Point(26, 48);
        lblHint.MaximumSize = new Size(470, 0);
        lblHint.Name = "lblHint";
        lblHint.Text = "There was no activity for a while. Enter your password to continue.";
        // 
        // capLblName
        // 
        capLblName.AutoSize = true;
        capLblName.Location = new Point(26, 92);
        capLblName.Name = "capLblName";
        capLblName.Text = "User";
        // 
        // lblName
        // 
        lblName.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
        lblName.Location = new Point(186, 88);
        lblName.Name = "lblName";
        lblName.Size = new Size(290, 27);
        lblName.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // capTxtPassword
        // 
        capTxtPassword.AutoSize = true;
        capTxtPassword.Location = new Point(26, 134);
        capTxtPassword.Name = "capTxtPassword";
        capTxtPassword.Text = "Password";
        // 
        // txtPassword
        // 
        txtPassword.Location = new Point(186, 130);
        txtPassword.MaxLength = 72;
        txtPassword.Name = "txtPassword";
        txtPassword.Size = new Size(290, 27);
        txtPassword.TabIndex = 0;
        txtPassword.UseSystemPasswordChar = true;
        // 
        // btnSave
        // 
        btnSave.FlatAppearance.BorderColor = Color.FromArgb(0, 121, 107);
        btnSave.BackColor = Color.FromArgb(0, 121, 107);
        btnSave.FlatStyle = FlatStyle.Flat;
        btnSave.ForeColor = Color.White;
        btnSave.Location = new Point(266, 180);
        btnSave.Name = "btnSave";
        btnSave.Size = new Size(110, 32);
        btnSave.TabIndex = 1;
        btnSave.Text = "Unlock";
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
        btnCancel.Location = new Point(386, 180);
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
        // LockForm
        // 
        AcceptButton = btnSave;
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Controls.Add(lblTitle);
        Controls.Add(lblHint);
        Controls.Add(capLblName);
        Controls.Add(lblName);
        Controls.Add(capTxtPassword);
        Controls.Add(txtPassword);
        Controls.Add(btnSave);
        Controls.Add(btnCancel);
        BackColor = Color.White;
        CancelButton = btnCancel;
        ClientSize = new Size(520, 230);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "LockForm";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Screen locked";
        ((System.ComponentModel.ISupportInitialize)errors).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label lblTitle;
    private Label lblHint;
    private Label capLblName;
    private Label lblName;
    private Label capTxtPassword;
    private TextBox txtPassword;
    private Button btnSave;
    private Button btnCancel;
    private ErrorProvider errors;
}
