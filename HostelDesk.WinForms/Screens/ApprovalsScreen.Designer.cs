namespace HostelDesk.WinForms;

partial class ApprovalsScreen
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
        pnlDetails = new Panel();
        lblDetails = new Label();
        lblOwn = new Label();
        btnApprove = new Button();
        btnReject = new Button();
        pnlTop = new Panel();
        lblTitle = new Label();
        pnlTools = new FlowLayoutPanel();
        txtSearch = new TextBox();
        btnRefresh = new Button();
        ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
        pnlDetails.SuspendLayout();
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
        grid.SelectionChanged += grid_SelectionChanged;
        // 
        // pnlDetails
        // 
        pnlDetails.Controls.Add(lblDetails);
        pnlDetails.Controls.Add(lblOwn);
        pnlDetails.Controls.Add(btnApprove);
        pnlDetails.Controls.Add(btnReject);
        pnlDetails.BackColor = Color.White;
        pnlDetails.Dock = DockStyle.Bottom;
        pnlDetails.Name = "pnlDetails";
        pnlDetails.Size = new Size(1000, 230);
        pnlDetails.TabIndex = 1;
        // 
        // lblDetails
        // 
        lblDetails.AutoSize = false;
        lblDetails.Location = new Point(20, 14);
        lblDetails.Name = "lblDetails";
        lblDetails.Size = new Size(760, 150);
        lblDetails.Text = "Select a request to see its details.";
        // 
        // lblOwn
        // 
        lblOwn.AutoSize = true;
        lblOwn.ForeColor = Color.FromArgb(198, 40, 40);
        lblOwn.Location = new Point(20, 190);
        lblOwn.Name = "lblOwn";
        lblOwn.Text = "This is your own request. Another user has to decide it.";
        lblOwn.Visible = false;
        // 
        // btnApprove
        // 
        btnApprove.FlatAppearance.BorderColor = Color.FromArgb(0, 121, 107);
        btnApprove.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnApprove.BackColor = Color.FromArgb(0, 121, 107);
        btnApprove.Enabled = false;
        btnApprove.FlatStyle = FlatStyle.Flat;
        btnApprove.ForeColor = Color.White;
        btnApprove.Location = new Point(800, 14);
        btnApprove.Name = "btnApprove";
        btnApprove.Size = new Size(120, 32);
        btnApprove.TabIndex = 2;
        btnApprove.Text = "Approve";
        btnApprove.UseVisualStyleBackColor = false;
        btnApprove.Click += btnApprove_Click;
        // 
        // btnReject
        // 
        btnReject.FlatAppearance.BorderColor = Color.FromArgb(198, 40, 40);
        btnReject.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnReject.BackColor = Color.FromArgb(198, 40, 40);
        btnReject.Enabled = false;
        btnReject.FlatStyle = FlatStyle.Flat;
        btnReject.ForeColor = Color.White;
        btnReject.Location = new Point(800, 54);
        btnReject.Name = "btnReject";
        btnReject.Size = new Size(120, 32);
        btnReject.TabIndex = 3;
        btnReject.Text = "Reject";
        btnReject.UseVisualStyleBackColor = false;
        btnReject.Click += btnReject_Click;
        // 
        // pnlTop
        // 
        pnlTop.Controls.Add(lblTitle);
        pnlTop.Controls.Add(pnlTools);
        pnlTop.BackColor = Color.White;
        pnlTop.Dock = DockStyle.Top;
        pnlTop.Name = "pnlTop";
        pnlTop.Size = new Size(1000, 94);
        pnlTop.TabIndex = 4;
        // 
        // lblTitle
        // 
        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI Semibold", 15F, FontStyle.Bold);
        lblTitle.ForeColor = Color.FromArgb(38, 50, 56);
        lblTitle.Location = new Point(20, 12);
        lblTitle.Name = "lblTitle";
        lblTitle.Text = "Approval centre";
        // 
        // pnlTools
        // 
        pnlTools.Controls.Add(txtSearch);
        pnlTools.Controls.Add(btnRefresh);
        pnlTools.Dock = DockStyle.Bottom;
        pnlTools.Name = "pnlTools";
        pnlTools.Padding = new Padding(16, 2, 16, 2);
        pnlTools.Size = new Size(1000, 44);
        pnlTools.TabIndex = 5;
        // 
        // txtSearch
        // 
        txtSearch.Margin = new Padding(4, 5, 8, 0);
        txtSearch.Name = "txtSearch";
        txtSearch.PlaceholderText = "Search";
        txtSearch.Size = new Size(200, 27);
        txtSearch.TabIndex = 6;
        txtSearch.TextChanged += txtSearch_TextChanged;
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
        btnRefresh.TabIndex = 7;
        btnRefresh.Text = "Refresh";
        btnRefresh.UseVisualStyleBackColor = false;
        btnRefresh.Click += btnRefresh_Click;
        // 
        // ApprovalsScreen
        // 
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Controls.Add(grid);
        Controls.Add(pnlDetails);
        Controls.Add(pnlTop);
        BackColor = Color.FromArgb(244, 246, 248);
        Name = "ApprovalsScreen";
        Size = new Size(1000, 640);
        ((System.ComponentModel.ISupportInitialize)grid).EndInit();
        pnlTools.ResumeLayout(false);
        pnlTools.PerformLayout();
        pnlTop.ResumeLayout(false);
        pnlTop.PerformLayout();
        pnlDetails.ResumeLayout(false);
        pnlDetails.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private DataGridView grid;
    private Panel pnlDetails;
    private Label lblDetails;
    private Label lblOwn;
    private Button btnApprove;
    private Button btnReject;
    private Panel pnlTop;
    private Label lblTitle;
    private FlowLayoutPanel pnlTools;
    private TextBox txtSearch;
    private Button btnRefresh;
}
