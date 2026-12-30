namespace HostelDesk.WinForms;

partial class LoginForm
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
        pnlBrand = new Panel();
        lblBrand = new Label();
        lblTagline = new Label();
        lblTitle = new Label();
        lblSubtitle = new Label();
        lblUsername = new Label();
        txtUsername = new TextBox();
        lblPassword = new Label();
        txtPassword = new TextBox();
        lblError = new Label();
        btnLogin = new Button();
        btnSignup = new Button();
        btnExit = new Button();
        pnlBrand.SuspendLayout();
        SuspendLayout();
        // 
        // pnlBrand
        // 
        pnlBrand.Controls.Add(lblBrand);
        pnlBrand.Controls.Add(lblTagline);
        pnlBrand.BackColor = Color.FromArgb(27, 40, 54);
        pnlBrand.Dock = DockStyle.Left;
        pnlBrand.Name = "pnlBrand";
        pnlBrand.Size = new Size(230, 330);
        pnlBrand.TabIndex = 0;
        // 
        // lblBrand
        // 
        lblBrand.AutoSize = true;
        lblBrand.Font = new Font("Segoe UI Semibold", 22F, FontStyle.Bold);
        lblBrand.ForeColor = Color.White;
        lblBrand.Location = new Point(22, 120);
        lblBrand.Name = "lblBrand";
        lblBrand.Text = "HostelDesk";
        // 
        // lblTagline
        // 
        lblTagline.AutoSize = true;
        lblTagline.ForeColor = Color.FromArgb(176, 190, 197);
        lblTagline.Location = new Point(25, 166);
        lblTagline.Name = "lblTagline";
        lblTagline.Text = "Rooms, mess and gate-passes\r\nin one place";
        // 
        // lblTitle
        // 
        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI Semibold", 15F, FontStyle.Bold);
        lblTitle.ForeColor = Color.FromArgb(38, 50, 56);
        lblTitle.Location = new Point(262, 28);
        lblTitle.Name = "lblTitle";
        lblTitle.Text = "Log in";
        // 
        // lblSubtitle
        // 
        lblSubtitle.AutoSize = true;
        lblSubtitle.ForeColor = Color.FromArgb(96, 110, 118);
        lblSubtitle.Location = new Point(264, 58);
        lblSubtitle.Name = "lblSubtitle";
        lblSubtitle.Text = "Welcome back. Sign in to continue.";
        // 
        // lblUsername
        // 
        lblUsername.AutoSize = true;
        lblUsername.Location = new Point(264, 86);
        lblUsername.Name = "lblUsername";
        lblUsername.Text = "Username";
        // 
        // txtUsername
        // 
        txtUsername.Location = new Point(266, 108);
        txtUsername.MaxLength = 200;
        txtUsername.Name = "txtUsername";
        txtUsername.PlaceholderText = "Enter your username";
        txtUsername.Size = new Size(270, 27);
        txtUsername.TabIndex = 1;
        // 
        // lblPassword
        // 
        lblPassword.AutoSize = true;
        lblPassword.Location = new Point(264, 146);
        lblPassword.Name = "lblPassword";
        lblPassword.Text = "Password";
        // 
        // txtPassword
        // 
        txtPassword.Location = new Point(266, 168);
        txtPassword.MaxLength = 72;
        txtPassword.Name = "txtPassword";
        txtPassword.PlaceholderText = "Enter your password";
        txtPassword.Size = new Size(270, 27);
        txtPassword.TabIndex = 2;
        txtPassword.UseSystemPasswordChar = true;
        // 
        // lblError
        // 
        lblError.AutoSize = false;
        lblError.ForeColor = Color.FromArgb(198, 40, 40);
        lblError.Location = new Point(264, 204);
        lblError.Name = "lblError";
        lblError.Size = new Size(274, 42);
        lblError.Text = "";
        // 
        // btnLogin
        // 
        btnLogin.FlatAppearance.BorderColor = Color.FromArgb(0, 121, 107);
        btnLogin.BackColor = Color.FromArgb(0, 121, 107);
        btnLogin.FlatStyle = FlatStyle.Flat;
        btnLogin.ForeColor = Color.White;
        btnLogin.Location = new Point(266, 254);
        btnLogin.Name = "btnLogin";
        btnLogin.Size = new Size(120, 32);
        btnLogin.TabIndex = 3;
        btnLogin.Text = "Log in";
        btnLogin.UseVisualStyleBackColor = false;
        btnLogin.FlatAppearance.MouseOverBackColor = Color.FromArgb(0, 150, 136);
        btnLogin.Cursor = Cursors.Hand;
        btnLogin.Click += btnLogin_Click;
        // 
        // btnSignup
        // 
        btnSignup.FlatAppearance.BorderColor = Color.FromArgb(0, 121, 107);
        btnSignup.BackColor = Color.White;
        btnSignup.FlatStyle = FlatStyle.Flat;
        btnSignup.ForeColor = Color.FromArgb(0, 121, 107);
        btnSignup.Location = new Point(266, 294);
        btnSignup.Name = "btnSignup";
        btnSignup.Size = new Size(120, 32);
        btnSignup.TabIndex = 4;
        btnSignup.Text = "Sign up";
        btnSignup.UseVisualStyleBackColor = false;
        btnSignup.FlatAppearance.MouseOverBackColor = Color.FromArgb(232, 247, 245);
        btnSignup.Cursor = Cursors.Hand;
        btnSignup.Click += btnSignup_Click;
        // 
        // btnExit
        // 
        btnExit.FlatAppearance.BorderColor = Color.FromArgb(200, 208, 212);
        btnExit.BackColor = Color.White;
        btnExit.DialogResult = DialogResult.Cancel;
        btnExit.FlatStyle = FlatStyle.Flat;
        btnExit.ForeColor = Color.FromArgb(38, 50, 56);
        btnExit.Location = new Point(396, 294);
        btnExit.Name = "btnExit";
        btnExit.Size = new Size(90, 32);
        btnExit.TabIndex = 5;
        btnExit.Text = "Exit";
        btnExit.UseVisualStyleBackColor = false;
        btnExit.FlatAppearance.MouseOverBackColor = Color.FromArgb(244, 246, 248);
        btnExit.Cursor = Cursors.Hand;
        // 
        // LoginForm
        // 
        AcceptButton = btnLogin;
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Controls.Add(pnlBrand);
        Controls.Add(lblTitle);
        Controls.Add(lblSubtitle);
        Controls.Add(lblUsername);
        Controls.Add(txtUsername);
        Controls.Add(lblPassword);
        Controls.Add(txtPassword);
        Controls.Add(lblError);
        Controls.Add(btnLogin);
        Controls.Add(btnSignup);
        Controls.Add(btnExit);
        BackColor = Color.White;
        CancelButton = btnExit;
        ClientSize = new Size(570, 370);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        Name = "LoginForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "HostelDesk";
        pnlBrand.ResumeLayout(false);
        pnlBrand.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Panel pnlBrand;
    private Label lblBrand;
    private Label lblTagline;
    private Label lblTitle;
    private Label lblSubtitle;
    private Label lblUsername;
    private TextBox txtUsername;
    private Label lblPassword;
    private TextBox txtPassword;
    private Label lblError;
    private Button btnLogin;
    private Button btnSignup;
    private Button btnExit;
}
