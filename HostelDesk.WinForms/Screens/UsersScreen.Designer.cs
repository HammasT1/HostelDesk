namespace HostelDesk.WinForms;

partial class UsersScreen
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
        grid = new DataGridView();
        pnlTop = new Panel();
        lblTitle = new Label();
        pnlTools = new FlowLayoutPanel();
        txtSearch = new TextBox();
        btnAdd = new Button();
        btnEdit = new Button();
        btnUnlock = new Button();
        btnResetPassword = new Button();
        ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
        pnlTop.SuspendLayout();
        pnlTools.SuspendLayout();
        SuspendLayout();
        // 
        // grid
        // 
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.AllowUserToResizeRows = false;
        grid.BackgroundColor = Color.White;
        grid.BorderStyle = BorderStyle.None;
        grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        grid.Dock = DockStyle.Fill;
        grid.MultiSelect = false;
        grid.Name = "grid";
        grid.ReadOnly = true;
        grid.RowHeadersVisible = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.TabIndex = 0;
        // 
        // pnlTop
        // 
        pnlTop.Controls.Add(lblTitle);
        pnlTop.Controls.Add(pnlTools);
        pnlTop.BackColor = Color.White;
        pnlTop.Dock = DockStyle.Top;
        pnlTop.Name = "pnlTop";
        pnlTop.Size = new Size(1000, 94);
        pnlTop.TabIndex = 1;
        // 
        // lblTitle
        // 
        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI Semibold", 15F, FontStyle.Bold);
        lblTitle.ForeColor = Color.FromArgb(38, 50, 56);
        lblTitle.Location = new Point(20, 12);
        lblTitle.Name = "lblTitle";
        lblTitle.Text = "User accounts";
        // 
        // pnlTools
        // 
        pnlTools.Controls.Add(txtSearch);
        pnlTools.Controls.Add(btnAdd);
        pnlTools.Controls.Add(btnEdit);
        pnlTools.Controls.Add(btnUnlock);
        pnlTools.Controls.Add(btnResetPassword);
        pnlTools.Dock = DockStyle.Bottom;
        pnlTools.Name = "pnlTools";
        pnlTools.Padding = new Padding(16, 2, 16, 2);
        pnlTools.Size = new Size(1000, 44);
        pnlTools.TabIndex = 2;
        // 
        // txtSearch
        // 
        txtSearch.Margin = new Padding(4, 5, 8, 0);
        txtSearch.Name = "txtSearch";
        txtSearch.PlaceholderText = "Search";
        txtSearch.Size = new Size(200, 27);
        txtSearch.TabIndex = 3;
        txtSearch.TextChanged += txtSearch_TextChanged;
        // 
        // btnAdd
        // 
        btnAdd.FlatAppearance.BorderColor = Color.FromArgb(0, 121, 107);
        btnAdd.BackColor = Color.FromArgb(0, 121, 107);
        btnAdd.FlatStyle = FlatStyle.Flat;
        btnAdd.ForeColor = Color.White;
        btnAdd.Margin = new Padding(4, 3, 4, 3);
        btnAdd.Name = "btnAdd";
        btnAdd.Size = new Size(90, 32);
        btnAdd.TabIndex = 4;
        btnAdd.Text = "Add user";
        btnAdd.UseVisualStyleBackColor = false;
        btnAdd.Click += btnAdd_Click;
        // 
        // btnEdit
        // 
        btnEdit.FlatAppearance.BorderColor = Color.FromArgb(200, 208, 212);
        btnEdit.BackColor = Color.White;
        btnEdit.FlatStyle = FlatStyle.Flat;
        btnEdit.ForeColor = Color.FromArgb(38, 50, 56);
        btnEdit.Margin = new Padding(4, 3, 4, 3);
        btnEdit.Name = "btnEdit";
        btnEdit.Size = new Size(90, 32);
        btnEdit.TabIndex = 5;
        btnEdit.Text = "Edit";
        btnEdit.UseVisualStyleBackColor = false;
        btnEdit.Click += btnEdit_Click;
        // 
        // btnUnlock
        // 
        btnUnlock.FlatAppearance.BorderColor = Color.FromArgb(200, 208, 212);
        btnUnlock.BackColor = Color.White;
        btnUnlock.FlatStyle = FlatStyle.Flat;
        btnUnlock.ForeColor = Color.FromArgb(38, 50, 56);
        btnUnlock.Margin = new Padding(4, 3, 4, 3);
        btnUnlock.Name = "btnUnlock";
        btnUnlock.Size = new Size(90, 32);
        btnUnlock.TabIndex = 6;
        btnUnlock.Text = "Unlock";
        btnUnlock.UseVisualStyleBackColor = false;
        btnUnlock.Click += btnUnlock_Click;
        // 
        // btnResetPassword
        // 
        btnResetPassword.FlatAppearance.BorderColor = Color.FromArgb(200, 208, 212);
        btnResetPassword.BackColor = Color.White;
        btnResetPassword.FlatStyle = FlatStyle.Flat;
        btnResetPassword.ForeColor = Color.FromArgb(38, 50, 56);
        btnResetPassword.Margin = new Padding(4, 3, 4, 3);
        btnResetPassword.Name = "btnResetPassword";
        btnResetPassword.Size = new Size(120, 32);
        btnResetPassword.TabIndex = 7;
        btnResetPassword.Text = "Reset password";
        btnResetPassword.UseVisualStyleBackColor = false;
        btnResetPassword.Click += btnResetPassword_Click;
        // 
        // UsersScreen
        // 
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Controls.Add(grid);
        Controls.Add(pnlTop);
        BackColor = Color.FromArgb(244, 246, 248);
        Name = "UsersScreen";
        Size = new Size(1000, 640);
        ((System.ComponentModel.ISupportInitialize)grid).EndInit();
        pnlTools.ResumeLayout(false);
        pnlTools.PerformLayout();
        pnlTop.ResumeLayout(false);
        pnlTop.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private DataGridView grid;
    private Panel pnlTop;
    private Label lblTitle;
    private FlowLayoutPanel pnlTools;
    private TextBox txtSearch;
    private Button btnAdd;
    private Button btnEdit;
    private Button btnUnlock;
    private Button btnResetPassword;
}
