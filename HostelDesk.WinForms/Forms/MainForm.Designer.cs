namespace HostelDesk.WinForms;

partial class MainForm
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
        pnlContent = new Panel();
        pnlSide = new Panel();
        pnlMenu = new FlowLayoutPanel();
        pnlUser = new Panel();
        lblUser = new Label();
        btnPassword = new Button();
        btnLogout = new Button();
        lblBrand = new Label();
        tmrIdle = new System.Windows.Forms.Timer(components);
        pnlSide.SuspendLayout();
        pnlUser.SuspendLayout();
        SuspendLayout();
        // 
        // pnlContent
        // 
        pnlContent.BackColor = Color.FromArgb(244, 246, 248);
        pnlContent.Dock = DockStyle.Fill;
        pnlContent.Name = "pnlContent";
        pnlContent.TabIndex = 0;
        // 
        // pnlSide
        // 
        pnlSide.Controls.Add(pnlMenu);
        pnlSide.Controls.Add(pnlUser);
        pnlSide.Controls.Add(lblBrand);
        pnlSide.BackColor = Color.FromArgb(38, 50, 56);
        pnlSide.Dock = DockStyle.Left;
        pnlSide.Name = "pnlSide";
        pnlSide.Size = new Size(210, 700);
        pnlSide.TabIndex = 1;
        // 
        // pnlMenu
        // 
        pnlMenu.AutoScroll = true;
        pnlMenu.Dock = DockStyle.Fill;
        pnlMenu.FlowDirection = FlowDirection.TopDown;
        pnlMenu.Name = "pnlMenu";
        pnlMenu.TabIndex = 2;
        pnlMenu.WrapContents = false;
        // 
        // pnlUser
        // 
        pnlUser.Controls.Add(lblUser);
        pnlUser.Controls.Add(btnPassword);
        pnlUser.Controls.Add(btnLogout);
        pnlUser.Dock = DockStyle.Bottom;
        pnlUser.Name = "pnlUser";
        pnlUser.Size = new Size(210, 132);
        pnlUser.TabIndex = 3;
        // 
        // lblUser
        // 
        lblUser.AutoSize = false;
        lblUser.ForeColor = Color.White;
        lblUser.Location = new Point(16, 8);
        lblUser.Name = "lblUser";
        lblUser.Size = new Size(188, 42);
        lblUser.Text = "User";
        // 
        // btnPassword
        // 
        btnPassword.FlatStyle = FlatStyle.Flat;
        btnPassword.ForeColor = Color.White;
        btnPassword.Location = new Point(12, 54);
        btnPassword.Name = "btnPassword";
        btnPassword.Size = new Size(186, 32);
        btnPassword.TabIndex = 4;
        btnPassword.Text = "Change password";
        btnPassword.Click += btnPassword_Click;
        // 
        // btnLogout
        // 
        btnLogout.FlatStyle = FlatStyle.Flat;
        btnLogout.ForeColor = Color.White;
        btnLogout.Location = new Point(12, 92);
        btnLogout.Name = "btnLogout";
        btnLogout.Size = new Size(186, 32);
        btnLogout.TabIndex = 5;
        btnLogout.Text = "Log out";
        btnLogout.Click += btnLogout_Click;
        // 
        // lblBrand
        // 
        lblBrand.Dock = DockStyle.Top;
        lblBrand.Font = new Font("Segoe UI Semibold", 15F, FontStyle.Bold);
        lblBrand.ForeColor = Color.White;
        lblBrand.Name = "lblBrand";
        lblBrand.Padding = new Padding(12, 0, 0, 0);
        lblBrand.Size = new Size(210, 58);
        lblBrand.Text = "HostelDesk";
        lblBrand.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // tmrIdle
        // 
        // 
        // MainForm
        // 
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Controls.Add(pnlContent);
        Controls.Add(pnlSide);
        ClientSize = new Size(1240, 700);
        MinimumSize = new Size(1100, 640);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "HostelDesk";
        WindowState = FormWindowState.Maximized;
        FormClosing += MainForm_FormClosing;
        pnlUser.ResumeLayout(false);
        pnlUser.PerformLayout();
        pnlSide.ResumeLayout(false);
        pnlSide.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Panel pnlContent;
    private Panel pnlSide;
    private FlowLayoutPanel pnlMenu;
    private Panel pnlUser;
    private Label lblUser;
    private Button btnPassword;
    private Button btnLogout;
    private Label lblBrand;
    private System.Windows.Forms.Timer tmrIdle;
}
