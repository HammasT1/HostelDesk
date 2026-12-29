namespace HostelDesk.WinForms;

partial class UserForm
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
        capTxtUsername = new Label();
        txtUsername = new TextBox();
        capTxtFullName = new Label();
        txtFullName = new TextBox();
        capCboRole = new Label();
        cboRole = new ComboBox();
        capTxtPassword = new Label();
        txtPassword = new TextBox();
        lblPasswordNote = new Label();
        capChkActive = new Label();
        chkActive = new CheckBox();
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
        lblTitle.Text = "User account";
        // 
        // capTxtUsername
        // 
        capTxtUsername.AutoSize = true;
        capTxtUsername.Location = new Point(26, 66);
        capTxtUsername.Name = "capTxtUsername";
        capTxtUsername.Text = "Username";
        // 
        // txtUsername
        // 
        txtUsername.Location = new Point(186, 62);
        txtUsername.MaxLength = 50;
        txtUsername.Name = "txtUsername";
        txtUsername.Size = new Size(290, 27);
        txtUsername.TabIndex = 0;
        // 
        // capTxtFullName
        // 
        capTxtFullName.AutoSize = true;
        capTxtFullName.Location = new Point(26, 108);
        capTxtFullName.Name = "capTxtFullName";
        capTxtFullName.Text = "Full name";
        // 
        // txtFullName
        // 
        txtFullName.Location = new Point(186, 104);
        txtFullName.MaxLength = 100;
        txtFullName.Name = "txtFullName";
        txtFullName.Size = new Size(290, 27);
        txtFullName.TabIndex = 1;
        // 
        // capCboRole
        // 
        capCboRole.AutoSize = true;
        capCboRole.Location = new Point(26, 150);
        capCboRole.Name = "capCboRole";
        capCboRole.Text = "Role";
        // 
        // cboRole
        // 
        cboRole.DropDownStyle = ComboBoxStyle.DropDownList;
        cboRole.Location = new Point(186, 146);
        cboRole.Name = "cboRole";
        cboRole.Size = new Size(290, 27);
        cboRole.TabIndex = 2;
        // 
        // capTxtPassword
        // 
        capTxtPassword.AutoSize = true;
        capTxtPassword.Location = new Point(26, 192);
        capTxtPassword.Name = "capTxtPassword";
        capTxtPassword.Text = "Password";
        // 
        // txtPassword
        // 
        txtPassword.Location = new Point(186, 188);
        txtPassword.MaxLength = 72;
        txtPassword.Name = "txtPassword";
        txtPassword.Size = new Size(290, 27);
        txtPassword.TabIndex = 3;
        txtPassword.UseSystemPasswordChar = true;
        // 
        // lblPasswordNote
        // 
        lblPasswordNote.ForeColor = Color.FromArgb(96, 110, 118);
        lblPasswordNote.Location = new Point(186, 230);
        lblPasswordNote.Name = "lblPasswordNote";
        lblPasswordNote.Size = new Size(290, 44);
        // 
        // capChkActive
        // 
        capChkActive.AutoSize = true;
        capChkActive.Location = new Point(26, 284);
        capChkActive.Name = "capChkActive";
        capChkActive.Text = "Active";
        // 
        // chkActive
        // 
        chkActive.AutoSize = true;
        chkActive.Checked = true;
        chkActive.Location = new Point(186, 280);
        chkActive.Name = "chkActive";
        chkActive.TabIndex = 4;
        chkActive.Text = "This user can log in";
        // 
        // btnSave
        // 
        btnSave.FlatAppearance.BorderColor = Color.FromArgb(0, 121, 107);
        btnSave.BackColor = Color.FromArgb(0, 121, 107);
        btnSave.FlatStyle = FlatStyle.Flat;
        btnSave.ForeColor = Color.White;
        btnSave.Location = new Point(266, 330);
        btnSave.Name = "btnSave";
        btnSave.Size = new Size(110, 32);
        btnSave.TabIndex = 5;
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
        btnCancel.Location = new Point(386, 330);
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
        // UserForm
        // 
        AcceptButton = btnSave;
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Controls.Add(lblTitle);
        Controls.Add(capTxtUsername);
        Controls.Add(txtUsername);
        Controls.Add(capTxtFullName);
        Controls.Add(txtFullName);
        Controls.Add(capCboRole);
        Controls.Add(cboRole);
        Controls.Add(capTxtPassword);
        Controls.Add(txtPassword);
        Controls.Add(lblPasswordNote);
        Controls.Add(capChkActive);
        Controls.Add(chkActive);
        Controls.Add(btnSave);
        Controls.Add(btnCancel);
        BackColor = Color.White;
        CancelButton = btnCancel;
        ClientSize = new Size(520, 380);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "UserForm";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "User account";
        ((System.ComponentModel.ISupportInitialize)errors).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label lblTitle;
    private Label capTxtUsername;
    private TextBox txtUsername;
    private Label capTxtFullName;
    private TextBox txtFullName;
    private Label capCboRole;
    private ComboBox cboRole;
    private Label capTxtPassword;
    private TextBox txtPassword;
    private Label lblPasswordNote;
    private Label capChkActive;
    private CheckBox chkActive;
    private Button btnSave;
    private Button btnCancel;
    private ErrorProvider errors;
}
