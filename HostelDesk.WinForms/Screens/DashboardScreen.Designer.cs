namespace HostelDesk.WinForms;

partial class DashboardScreen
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
        lblMine = new Label();
        pnlCards = new TableLayoutPanel();
        crdOccupancy = new Panel();
        lblOccupancyCaption = new Label();
        lblOccupancy = new Label();
        lblOccupancyNote = new Label();
        pnlOccupancyBar = new Panel();
        crdDues = new Panel();
        lblDuesCaption = new Label();
        lblDues = new Label();
        lblDuesNote = new Label();
        crdApprovals = new Panel();
        lblApprovalsCaption = new Label();
        lblApprovals = new Label();
        lblApprovalsNote = new Label();
        crdOutside = new Panel();
        lblOutsideCaption = new Label();
        lblOutside = new Label();
        lblOutsideNote = new Label();
        pnlTop = new Panel();
        lblTitle = new Label();
        lblSubtitle = new Label();
        pnlTools = new FlowLayoutPanel();
        btnRefresh = new Button();
        btnCancelRequest = new Button();
        ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
        pnlCards.SuspendLayout();
        crdOccupancy.SuspendLayout();
        crdDues.SuspendLayout();
        crdApprovals.SuspendLayout();
        crdOutside.SuspendLayout();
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
        // lblMine
        // 
        lblMine.AutoSize = false;
        lblMine.Dock = DockStyle.Top;
        lblMine.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
        lblMine.ForeColor = Color.FromArgb(38, 50, 56);
        lblMine.Name = "lblMine";
        lblMine.Padding = new Padding(16, 0, 0, 0);
        lblMine.Size = new Size(1000, 32);
        lblMine.Text = "My requests";
        lblMine.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // pnlCards
        // 
        pnlCards.Controls.Add(crdOccupancy, 0, 0);
        pnlCards.Controls.Add(crdDues, 1, 0);
        pnlCards.Controls.Add(crdApprovals, 2, 0);
        pnlCards.Controls.Add(crdOutside, 3, 0);
        pnlCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        pnlCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        pnlCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        pnlCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        pnlCards.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        pnlCards.ColumnCount = 4;
        pnlCards.Dock = DockStyle.Top;
        pnlCards.Name = "pnlCards";
        pnlCards.Padding = new Padding(12);
        pnlCards.RowCount = 1;
        pnlCards.Size = new Size(1000, 136);
        pnlCards.TabIndex = 1;
        // 
        // crdOccupancy
        // 
        crdOccupancy.Controls.Add(lblOccupancyCaption);
        crdOccupancy.Controls.Add(lblOccupancy);
        crdOccupancy.Controls.Add(lblOccupancyNote);
        crdOccupancy.Controls.Add(pnlOccupancyBar);
        crdOccupancy.BackColor = Color.White;
        crdOccupancy.Dock = DockStyle.Fill;
        crdOccupancy.Margin = new Padding(6);
        crdOccupancy.Name = "crdOccupancy";
        crdOccupancy.TabIndex = 2;
        // 
        // lblOccupancyCaption
        // 
        lblOccupancyCaption.AutoSize = true;
        lblOccupancyCaption.ForeColor = Color.FromArgb(96, 110, 118);
        lblOccupancyCaption.Location = new Point(14, 10);
        lblOccupancyCaption.Name = "lblOccupancyCaption";
        lblOccupancyCaption.Text = "Beds occupied";
        // 
        // lblOccupancy
        // 
        lblOccupancy.AutoSize = true;
        lblOccupancy.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold);
        lblOccupancy.ForeColor = Color.FromArgb(0, 121, 107);
        lblOccupancy.Location = new Point(12, 32);
        lblOccupancy.Name = "lblOccupancy";
        lblOccupancy.Text = "-";
        // 
        // lblOccupancyNote
        // 
        lblOccupancyNote.AutoSize = true;
        lblOccupancyNote.ForeColor = Color.FromArgb(96, 110, 118);
        lblOccupancyNote.Location = new Point(14, 72);
        lblOccupancyNote.Name = "lblOccupancyNote";
        lblOccupancyNote.Text = "";
        // 
        // pnlOccupancyBar
        // 
        pnlOccupancyBar.BackColor = Color.Transparent;
        pnlOccupancyBar.Location = new Point(14, 98);
        pnlOccupancyBar.Name = "pnlOccupancyBar";
        pnlOccupancyBar.Size = new Size(210, 10);
        pnlOccupancyBar.TabIndex = 5;
        // 
        // crdDues
        // 
        crdDues.Controls.Add(lblDuesCaption);
        crdDues.Controls.Add(lblDues);
        crdDues.Controls.Add(lblDuesNote);
        crdDues.BackColor = Color.White;
        crdDues.Dock = DockStyle.Fill;
        crdDues.Margin = new Padding(6);
        crdDues.Name = "crdDues";
        crdDues.TabIndex = 3;
        // 
        // lblDuesCaption
        // 
        lblDuesCaption.AutoSize = true;
        lblDuesCaption.ForeColor = Color.FromArgb(96, 110, 118);
        lblDuesCaption.Location = new Point(14, 10);
        lblDuesCaption.Name = "lblDuesCaption";
        lblDuesCaption.Text = "Total dues";
        // 
        // lblDues
        // 
        lblDues.AutoSize = true;
        lblDues.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold);
        lblDues.ForeColor = Color.FromArgb(0, 121, 107);
        lblDues.Location = new Point(12, 32);
        lblDues.Name = "lblDues";
        lblDues.Text = "-";
        // 
        // lblDuesNote
        // 
        lblDuesNote.AutoSize = true;
        lblDuesNote.ForeColor = Color.FromArgb(96, 110, 118);
        lblDuesNote.Location = new Point(14, 72);
        lblDuesNote.Name = "lblDuesNote";
        lblDuesNote.Text = "";
        // 
        // crdApprovals
        // 
        crdApprovals.Controls.Add(lblApprovalsCaption);
        crdApprovals.Controls.Add(lblApprovals);
        crdApprovals.Controls.Add(lblApprovalsNote);
        crdApprovals.BackColor = Color.White;
        crdApprovals.Dock = DockStyle.Fill;
        crdApprovals.Margin = new Padding(6);
        crdApprovals.Name = "crdApprovals";
        crdApprovals.TabIndex = 4;
        // 
        // lblApprovalsCaption
        // 
        lblApprovalsCaption.AutoSize = true;
        lblApprovalsCaption.ForeColor = Color.FromArgb(96, 110, 118);
        lblApprovalsCaption.Location = new Point(14, 10);
        lblApprovalsCaption.Name = "lblApprovalsCaption";
        lblApprovalsCaption.Text = "Waiting for approval";
        // 
        // lblApprovals
        // 
        lblApprovals.AutoSize = true;
        lblApprovals.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold);
        lblApprovals.ForeColor = Color.FromArgb(0, 121, 107);
        lblApprovals.Location = new Point(12, 32);
        lblApprovals.Name = "lblApprovals";
        lblApprovals.Text = "-";
        // 
        // lblApprovalsNote
        // 
        lblApprovalsNote.AutoSize = true;
        lblApprovalsNote.ForeColor = Color.FromArgb(96, 110, 118);
        lblApprovalsNote.Location = new Point(14, 72);
        lblApprovalsNote.Name = "lblApprovalsNote";
        lblApprovalsNote.Text = "";
        // 
        // crdOutside
        // 
        crdOutside.Controls.Add(lblOutsideCaption);
        crdOutside.Controls.Add(lblOutside);
        crdOutside.Controls.Add(lblOutsideNote);
        crdOutside.BackColor = Color.White;
        crdOutside.Dock = DockStyle.Fill;
        crdOutside.Margin = new Padding(6);
        crdOutside.Name = "crdOutside";
        crdOutside.TabIndex = 5;
        // 
        // lblOutsideCaption
        // 
        lblOutsideCaption.AutoSize = true;
        lblOutsideCaption.ForeColor = Color.FromArgb(96, 110, 118);
        lblOutsideCaption.Location = new Point(14, 10);
        lblOutsideCaption.Name = "lblOutsideCaption";
        lblOutsideCaption.Text = "Students outside";
        // 
        // lblOutside
        // 
        lblOutside.AutoSize = true;
        lblOutside.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold);
        lblOutside.ForeColor = Color.FromArgb(0, 121, 107);
        lblOutside.Location = new Point(12, 32);
        lblOutside.Name = "lblOutside";
        lblOutside.Text = "-";
        // 
        // lblOutsideNote
        // 
        lblOutsideNote.AutoSize = true;
        lblOutsideNote.ForeColor = Color.FromArgb(96, 110, 118);
        lblOutsideNote.Location = new Point(14, 72);
        lblOutsideNote.Name = "lblOutsideNote";
        lblOutsideNote.Text = "";
        // 
        // pnlTop
        // 
        pnlTop.Controls.Add(lblTitle);
        pnlTop.Controls.Add(lblSubtitle);
        pnlTop.Controls.Add(pnlTools);
        pnlTop.BackColor = Color.White;
        pnlTop.Dock = DockStyle.Top;
        pnlTop.Name = "pnlTop";
        pnlTop.Size = new Size(1000, 94);
        pnlTop.TabIndex = 6;
        // 
        // lblTitle
        // 
        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI Semibold", 15F, FontStyle.Bold);
        lblTitle.ForeColor = Color.FromArgb(38, 50, 56);
        lblTitle.Location = new Point(20, 12);
        lblTitle.Name = "lblTitle";
        lblTitle.Text = "Dashboard";
        // 
        // lblSubtitle
        // 
        lblSubtitle.AutoSize = true;
        lblSubtitle.ForeColor = Color.FromArgb(96, 110, 118);
        lblSubtitle.Location = new Point(22, 42);
        lblSubtitle.Name = "lblSubtitle";
        lblSubtitle.Text = "Your hostel overview";
        // 
        // pnlTools
        // 
        pnlTools.Controls.Add(btnRefresh);
        pnlTools.Controls.Add(btnCancelRequest);
        pnlTools.Dock = DockStyle.Bottom;
        pnlTools.Name = "pnlTools";
        pnlTools.Padding = new Padding(16, 2, 16, 2);
        pnlTools.Size = new Size(1000, 44);
        pnlTools.TabIndex = 7;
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
        // btnCancelRequest
        // 
        btnCancelRequest.FlatAppearance.BorderColor = Color.FromArgb(200, 208, 212);
        btnCancelRequest.BackColor = Color.White;
        btnCancelRequest.FlatStyle = FlatStyle.Flat;
        btnCancelRequest.ForeColor = Color.FromArgb(38, 50, 56);
        btnCancelRequest.Margin = new Padding(4, 3, 4, 3);
        btnCancelRequest.Name = "btnCancelRequest";
        btnCancelRequest.Size = new Size(210, 32);
        btnCancelRequest.TabIndex = 9;
        btnCancelRequest.Text = "Cancel selected request";
        btnCancelRequest.UseVisualStyleBackColor = false;
        btnCancelRequest.Click += btnCancelRequest_Click;
        // 
        // DashboardScreen
        // 
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Controls.Add(grid);
        Controls.Add(lblMine);
        Controls.Add(pnlCards);
        Controls.Add(pnlTop);
        BackColor = Color.FromArgb(247, 249, 250);
        Name = "DashboardScreen";
        Size = new Size(1000, 640);
        ((System.ComponentModel.ISupportInitialize)grid).EndInit();
        pnlTools.ResumeLayout(false);
        pnlTools.PerformLayout();
        pnlTop.ResumeLayout(false);
        pnlTop.PerformLayout();
        crdOutside.ResumeLayout(false);
        crdOutside.PerformLayout();
        crdApprovals.ResumeLayout(false);
        crdApprovals.PerformLayout();
        crdDues.ResumeLayout(false);
        crdDues.PerformLayout();
        crdOccupancy.ResumeLayout(false);
        crdOccupancy.PerformLayout();
        pnlCards.ResumeLayout(false);
        pnlCards.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private DataGridView grid;
    private Label lblMine;
    private TableLayoutPanel pnlCards;
    private Panel crdOccupancy;
    private Label lblOccupancyCaption;
    private Label lblOccupancy;
    private Label lblOccupancyNote;
    private Panel pnlOccupancyBar;
    private Panel crdDues;
    private Label lblDuesCaption;
    private Label lblDues;
    private Label lblDuesNote;
    private Panel crdApprovals;
    private Label lblApprovalsCaption;
    private Label lblApprovals;
    private Label lblApprovalsNote;
    private Panel crdOutside;
    private Label lblOutsideCaption;
    private Label lblOutside;
    private Label lblOutsideNote;
    private Panel pnlTop;
    private Label lblTitle;
    private Label lblSubtitle;
    private FlowLayoutPanel pnlTools;
    private Button btnRefresh;
    private Button btnCancelRequest;
}
