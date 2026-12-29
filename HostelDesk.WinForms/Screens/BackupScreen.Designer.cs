namespace HostelDesk.WinForms;

partial class BackupScreen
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
        lblInfo = new Label();
        pnlTop = new Panel();
        lblTitle = new Label();
        pnlTools = new FlowLayoutPanel();
        btnBackup = new Button();
        btnRestore = new Button();
        pnlTop.SuspendLayout();
        pnlTools.SuspendLayout();
        SuspendLayout();
        // 
        // lblInfo
        // 
        lblInfo.AutoSize = false;
        lblInfo.Dock = DockStyle.Fill;
        lblInfo.Name = "lblInfo";
        lblInfo.Padding = new Padding(20, 16, 20, 0);
        lblInfo.Text = "A backup is one .bak file with all data. Make one every week and keep a copy on a USB drive.\r\n\r\nRestoring replaces everything in the database with the contents of the file.\r\n\r\nThe file must be in a folder that SQL Server can read and write. In a multi-PC setup this is a folder on the server.";
        // 
        // pnlTop
        // 
        pnlTop.Controls.Add(lblTitle);
        pnlTop.Controls.Add(pnlTools);
        pnlTop.BackColor = Color.White;
        pnlTop.Dock = DockStyle.Top;
        pnlTop.Name = "pnlTop";
        pnlTop.Size = new Size(1000, 94);
        pnlTop.TabIndex = 0;
        // 
        // lblTitle
        // 
        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI Semibold", 15F, FontStyle.Bold);
        lblTitle.ForeColor = Color.FromArgb(38, 50, 56);
        lblTitle.Location = new Point(20, 12);
        lblTitle.Name = "lblTitle";
        lblTitle.Text = "Backup and restore";
        // 
        // pnlTools
        // 
        pnlTools.Controls.Add(btnBackup);
        pnlTools.Controls.Add(btnRestore);
        pnlTools.Dock = DockStyle.Bottom;
        pnlTools.Name = "pnlTools";
        pnlTools.Padding = new Padding(16, 2, 16, 2);
        pnlTools.Size = new Size(1000, 44);
        pnlTools.TabIndex = 1;
        // 
        // btnBackup
        // 
        btnBackup.FlatAppearance.BorderColor = Color.FromArgb(0, 121, 107);
        btnBackup.BackColor = Color.FromArgb(0, 121, 107);
        btnBackup.FlatStyle = FlatStyle.Flat;
        btnBackup.ForeColor = Color.White;
        btnBackup.Margin = new Padding(4, 3, 4, 3);
        btnBackup.Name = "btnBackup";
        btnBackup.Size = new Size(114, 32);
        btnBackup.TabIndex = 2;
        btnBackup.Text = "Back up now";
        btnBackup.UseVisualStyleBackColor = false;
        btnBackup.Click += btnBackup_Click;
        // 
        // btnRestore
        // 
        btnRestore.FlatAppearance.BorderColor = Color.FromArgb(198, 40, 40);
        btnRestore.BackColor = Color.FromArgb(198, 40, 40);
        btnRestore.FlatStyle = FlatStyle.Flat;
        btnRestore.ForeColor = Color.White;
        btnRestore.Margin = new Padding(4, 3, 4, 3);
        btnRestore.Name = "btnRestore";
        btnRestore.Size = new Size(194, 32);
        btnRestore.TabIndex = 3;
        btnRestore.Text = "Restore from a backup";
        btnRestore.UseVisualStyleBackColor = false;
        btnRestore.Click += btnRestore_Click;
        // 
        // BackupScreen
        // 
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Controls.Add(lblInfo);
        Controls.Add(pnlTop);
        BackColor = Color.FromArgb(244, 246, 248);
        Name = "BackupScreen";
        Size = new Size(1000, 640);
        pnlTools.ResumeLayout(false);
        pnlTools.PerformLayout();
        pnlTop.ResumeLayout(false);
        pnlTop.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label lblInfo;
    private Panel pnlTop;
    private Label lblTitle;
    private FlowLayoutPanel pnlTools;
    private Button btnBackup;
    private Button btnRestore;
}
