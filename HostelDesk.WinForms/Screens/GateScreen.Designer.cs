namespace HostelDesk.WinForms;

partial class GateScreen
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
        lblReady = new Label();
        pnlOutside = new Panel();
        gridOutside = new DataGridView();
        lblOutside = new Label();
        pnlTop = new Panel();
        lblTitle = new Label();
        pnlTools = new FlowLayoutPanel();
        txtSearch = new TextBox();
        btnExit = new Button();
        btnReturn = new Button();
        btnRefresh = new Button();
        ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
        ((System.ComponentModel.ISupportInitialize)gridOutside).BeginInit();
        pnlOutside.SuspendLayout();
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
        // lblReady
        // 
        lblReady.AutoSize = false;
        lblReady.Dock = DockStyle.Top;
        lblReady.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
        lblReady.ForeColor = Color.FromArgb(38, 50, 56);
        lblReady.Name = "lblReady";
        lblReady.Padding = new Padding(16, 0, 0, 0);
        lblReady.Size = new Size(1000, 32);
        lblReady.Text = "Ready to leave (valid passes)";
        lblReady.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // pnlOutside
        // 
        pnlOutside.Controls.Add(gridOutside);
        pnlOutside.Controls.Add(lblOutside);
        pnlOutside.Dock = DockStyle.Bottom;
        pnlOutside.Name = "pnlOutside";
        pnlOutside.Size = new Size(1000, 270);
        pnlOutside.TabIndex = 1;
        // 
        // gridOutside
        // 
        gridOutside.AllowUserToAddRows = false;
        gridOutside.AllowUserToDeleteRows = false;
        gridOutside.AllowUserToResizeRows = false;
        gridOutside.BackgroundColor = Color.White;
        gridOutside.BorderStyle = BorderStyle.None;
        gridOutside.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        gridOutside.Dock = DockStyle.Fill;
        gridOutside.MultiSelect = false;
        gridOutside.Name = "gridOutside";
        gridOutside.ReadOnly = true;
        gridOutside.RowHeadersVisible = false;
        gridOutside.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        gridOutside.TabIndex = 2;
        // 
        // lblOutside
        // 
        lblOutside.AutoSize = false;
        lblOutside.Dock = DockStyle.Top;
        lblOutside.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
        lblOutside.ForeColor = Color.FromArgb(38, 50, 56);
        lblOutside.Name = "lblOutside";
        lblOutside.Padding = new Padding(16, 0, 0, 0);
        lblOutside.Size = new Size(1000, 32);
        lblOutside.Text = "Outside now";
        lblOutside.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // pnlTop
        // 
        pnlTop.Controls.Add(lblTitle);
        pnlTop.Controls.Add(pnlTools);
        pnlTop.BackColor = Color.White;
        pnlTop.Dock = DockStyle.Top;
        pnlTop.Name = "pnlTop";
        pnlTop.Size = new Size(1000, 94);
        pnlTop.TabIndex = 3;
        // 
        // lblTitle
        // 
        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI Semibold", 15F, FontStyle.Bold);
        lblTitle.ForeColor = Color.FromArgb(38, 50, 56);
        lblTitle.Location = new Point(20, 12);
        lblTitle.Name = "lblTitle";
        lblTitle.Text = "Gate";
        // 
        // pnlTools
        // 
        pnlTools.Controls.Add(txtSearch);
        pnlTools.Controls.Add(btnExit);
        pnlTools.Controls.Add(btnReturn);
        pnlTools.Controls.Add(btnRefresh);
        pnlTools.Dock = DockStyle.Bottom;
        pnlTools.Name = "pnlTools";
        pnlTools.Padding = new Padding(16, 2, 16, 2);
        pnlTools.Size = new Size(1000, 44);
        pnlTools.TabIndex = 4;
        // 
        // txtSearch
        // 
        txtSearch.Margin = new Padding(4, 5, 8, 0);
        txtSearch.Name = "txtSearch";
        txtSearch.PlaceholderText = "Search";
        txtSearch.Size = new Size(200, 27);
        txtSearch.TabIndex = 5;
        txtSearch.TextChanged += txtSearch_TextChanged;
        // 
        // btnExit
        // 
        btnExit.FlatAppearance.BorderColor = Color.FromArgb(0, 121, 107);
        btnExit.BackColor = Color.FromArgb(0, 121, 107);
        btnExit.FlatStyle = FlatStyle.Flat;
        btnExit.ForeColor = Color.White;
        btnExit.Margin = new Padding(4, 3, 4, 3);
        btnExit.Name = "btnExit";
        btnExit.Size = new Size(110, 32);
        btnExit.TabIndex = 6;
        btnExit.Text = "Log exit";
        btnExit.UseVisualStyleBackColor = false;
        btnExit.Click += btnExit_Click;
        // 
        // btnReturn
        // 
        btnReturn.FlatAppearance.BorderColor = Color.FromArgb(0, 121, 107);
        btnReturn.BackColor = Color.FromArgb(0, 121, 107);
        btnReturn.FlatStyle = FlatStyle.Flat;
        btnReturn.ForeColor = Color.White;
        btnReturn.Margin = new Padding(4, 3, 4, 3);
        btnReturn.Name = "btnReturn";
        btnReturn.Size = new Size(110, 32);
        btnReturn.TabIndex = 7;
        btnReturn.Text = "Log return";
        btnReturn.UseVisualStyleBackColor = false;
        btnReturn.Click += btnReturn_Click;
        // 
        // btnRefresh
        // 
        btnRefresh.FlatAppearance.BorderColor = Color.FromArgb(200, 208, 212);
        btnRefresh.BackColor = Color.White;
        btnRefresh.FlatStyle = FlatStyle.Flat;
        btnRefresh.ForeColor = Color.FromArgb(38, 50, 56);
        btnRefresh.Margin = new Padding(4, 3, 4, 3);
        btnRefresh.Name = "btnRefresh";
        btnRefresh.Size = new Size(90, 32);
        btnRefresh.TabIndex = 8;
        btnRefresh.Text = "Refresh";
        btnRefresh.UseVisualStyleBackColor = false;
        btnRefresh.Click += btnRefresh_Click;
        // 
        // GateScreen
        // 
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Controls.Add(grid);
        Controls.Add(lblReady);
        Controls.Add(pnlOutside);
        Controls.Add(pnlTop);
        BackColor = Color.FromArgb(244, 246, 248);
        Name = "GateScreen";
        Size = new Size(1000, 640);
        ((System.ComponentModel.ISupportInitialize)grid).EndInit();
        ((System.ComponentModel.ISupportInitialize)gridOutside).EndInit();
        pnlTools.ResumeLayout(false);
        pnlTools.PerformLayout();
        pnlTop.ResumeLayout(false);
        pnlTop.PerformLayout();
        pnlOutside.ResumeLayout(false);
        pnlOutside.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private DataGridView grid;
    private Label lblReady;
    private Panel pnlOutside;
    private DataGridView gridOutside;
    private Label lblOutside;
    private Panel pnlTop;
    private Label lblTitle;
    private FlowLayoutPanel pnlTools;
    private TextBox txtSearch;
    private Button btnExit;
    private Button btnReturn;
    private Button btnRefresh;
}
