namespace HostelDesk.WinForms;

partial class StudentsScreen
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
        btnAllocate = new Button();
        btnTransfer = new Button();
        btnVacate = new Button();
        btnHistory = new Button();
        btnProfile = new Button();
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
        lblTitle.Text = "Students";
        // 
        // pnlTools
        // 
        pnlTools.Controls.Add(txtSearch);
        pnlTools.Controls.Add(btnAdd);
        pnlTools.Controls.Add(btnEdit);
        pnlTools.Controls.Add(btnAllocate);
        pnlTools.Controls.Add(btnTransfer);
        pnlTools.Controls.Add(btnVacate);
        pnlTools.Controls.Add(btnHistory);
        pnlTools.Controls.Add(btnProfile);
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
        btnAdd.Size = new Size(114, 32);
        btnAdd.TabIndex = 4;
        btnAdd.Text = "Add student";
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
        // btnAllocate
        // 
        btnAllocate.FlatAppearance.BorderColor = Color.FromArgb(200, 208, 212);
        btnAllocate.BackColor = Color.White;
        btnAllocate.FlatStyle = FlatStyle.Flat;
        btnAllocate.ForeColor = Color.FromArgb(38, 50, 56);
        btnAllocate.Margin = new Padding(4, 3, 4, 3);
        btnAllocate.Name = "btnAllocate";
        btnAllocate.Size = new Size(130, 32);
        btnAllocate.TabIndex = 6;
        btnAllocate.Text = "Allocate room";
        btnAllocate.UseVisualStyleBackColor = false;
        btnAllocate.Click += btnAllocate_Click;
        // 
        // btnTransfer
        // 
        btnTransfer.FlatAppearance.BorderColor = Color.FromArgb(200, 208, 212);
        btnTransfer.BackColor = Color.White;
        btnTransfer.FlatStyle = FlatStyle.Flat;
        btnTransfer.ForeColor = Color.FromArgb(38, 50, 56);
        btnTransfer.Margin = new Padding(4, 3, 4, 3);
        btnTransfer.Name = "btnTransfer";
        btnTransfer.Size = new Size(90, 32);
        btnTransfer.TabIndex = 7;
        btnTransfer.Text = "Transfer";
        btnTransfer.UseVisualStyleBackColor = false;
        btnTransfer.Click += btnTransfer_Click;
        // 
        // btnVacate
        // 
        btnVacate.FlatAppearance.BorderColor = Color.FromArgb(200, 208, 212);
        btnVacate.BackColor = Color.White;
        btnVacate.FlatStyle = FlatStyle.Flat;
        btnVacate.ForeColor = Color.FromArgb(38, 50, 56);
        btnVacate.Margin = new Padding(4, 3, 4, 3);
        btnVacate.Name = "btnVacate";
        btnVacate.Size = new Size(90, 32);
        btnVacate.TabIndex = 8;
        btnVacate.Text = "Vacate";
        btnVacate.UseVisualStyleBackColor = false;
        btnVacate.Click += btnVacate_Click;
        // 
        // btnHistory
        // 
        btnHistory.FlatAppearance.BorderColor = Color.FromArgb(200, 208, 212);
        btnHistory.BackColor = Color.White;
        btnHistory.FlatStyle = FlatStyle.Flat;
        btnHistory.ForeColor = Color.FromArgb(38, 50, 56);
        btnHistory.Margin = new Padding(4, 3, 4, 3);
        btnHistory.Name = "btnHistory";
        btnHistory.Size = new Size(122, 32);
        btnHistory.TabIndex = 9;
        btnHistory.Text = "Room history";
        btnHistory.UseVisualStyleBackColor = false;
        btnHistory.Click += btnHistory_Click;
        // 
        // btnProfile
        // 
        btnProfile.FlatAppearance.BorderColor = Color.FromArgb(200, 208, 212);
        btnProfile.BackColor = Color.White;
        btnProfile.FlatStyle = FlatStyle.Flat;
        btnProfile.ForeColor = Color.FromArgb(38, 50, 56);
        btnProfile.Margin = new Padding(4, 3, 4, 3);
        btnProfile.Name = "btnProfile";
        btnProfile.Size = new Size(90, 32);
        btnProfile.TabIndex = 10;
        btnProfile.Text = "Profile";
        btnProfile.UseVisualStyleBackColor = false;
        btnProfile.Click += btnProfile_Click;
        // 
        // StudentsScreen
        // 
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Controls.Add(grid);
        Controls.Add(pnlTop);
        BackColor = Color.FromArgb(244, 246, 248);
        Name = "StudentsScreen";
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
    private Button btnAllocate;
    private Button btnTransfer;
    private Button btnVacate;
    private Button btnHistory;
    private Button btnProfile;
}
