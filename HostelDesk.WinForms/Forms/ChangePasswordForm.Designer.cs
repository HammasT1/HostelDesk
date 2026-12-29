namespace HostelDesk.WinForms;

partial class ChangePasswordForm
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
        capTxtCurrent = new Label();
        txtCurrent = new TextBox();
        capTxtNew = new Label();
        txtNew = new TextBox();
        capTxtRepeat = new Label();
        txtRepeat = new TextBox();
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
        lblTitle.Text = "Change password";
        // 
        // lblHint
        // 
        lblHint.AutoSize = true;
        lblHint.ForeColor = Color.FromArgb(96, 110, 118);
        lblHint.Location = new Point(26, 48);
        lblHint.MaximumSize = new Size(470, 0);
        lblHint.Name = "lblHint";
        lblHint.Text = "At least 8 characters, with letters and digits.";
        // 
        // capTxtCurrent
        // 
        capTxtCurrent.AutoSize = true;
        capTxtCurrent.Location = new Point(26, 92);
        capTxtCurrent.Name = "capTxtCurrent";
        capTxtCurrent.Text = "Current password";
        // 
        // txtCurrent
        // 
        txtCurrent.Location = new Point(186, 88);
        txtCurrent.MaxLength = 72;
        txtCurrent.Name = "txtCurrent";
        txtCurrent.Size = new Size(290, 27);
        txtCurrent.TabIndex = 0;
        txtCurrent.UseSystemPasswordChar = true;
        // 
        // capTxtNew
        // 
        capTxtNew.AutoSize = true;
        capTxtNew.Location = new Point(26, 134);
        capTxtNew.Name = "capTxtNew";
        capTxtNew.Text = "New password";
        // 
        // txtNew
        // 
        txtNew.Location = new Point(186, 130);
        txtNew.MaxLength = 72;
        txtNew.Name = "txtNew";
        txtNew.Size = new Size(290, 27);
        txtNew.TabIndex = 1;
        txtNew.UseSystemPasswordChar = true;
        // 
        // capTxtRepeat
        // 
        capTxtRepeat.AutoSize = true;
        capTxtRepeat.Location = new Point(26, 176);
        capTxtRepeat.Name = "capTxtRepeat";
        capTxtRepeat.Text = "Repeat new password";
        // 
        // txtRepeat
        // 
        txtRepeat.Location = new Point(186, 172);
        txtRepeat.MaxLength = 72;
        txtRepeat.Name = "txtRepeat";
        txtRepeat.Size = new Size(290, 27);
        txtRepeat.TabIndex = 2;
        txtRepeat.UseSystemPasswordChar = true;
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
        // ChangePasswordForm
        // 
        AcceptButton = btnSave;
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Controls.Add(lblTitle);
        Controls.Add(lblHint);
        Controls.Add(capTxtCurrent);
        Controls.Add(txtCurrent);
        Controls.Add(capTxtNew);
        Controls.Add(txtNew);
        Controls.Add(capTxtRepeat);
        Controls.Add(txtRepeat);
        Controls.Add(btnSave);
        Controls.Add(btnCancel);
        BackColor = Color.White;
        CancelButton = btnCancel;
        ClientSize = new Size(520, 272);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "ChangePasswordForm";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Change password";
        ((System.ComponentModel.ISupportInitialize)errors).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label lblTitle;
    private Label lblHint;
    private Label capTxtCurrent;
    private TextBox txtCurrent;
    private Label capTxtNew;
    private TextBox txtNew;
    private Label capTxtRepeat;
    private TextBox txtRepeat;
    private Button btnSave;
    private Button btnCancel;
    private ErrorProvider errors;
}
