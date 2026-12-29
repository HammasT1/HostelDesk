namespace HostelDesk.WinForms;

partial class InvoicesScreen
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
        pnlShares = new Panel();
        gridShares = new DataGridView();
        lblShares = new Label();
        pnlTop = new Panel();
        lblTitle = new Label();
        pnlTools = new FlowLayoutPanel();
        txtSearch = new TextBox();
        btnRoomBill = new Button();
        btnStudentBill = new Button();
        lblMonth = new Label();
        dtpMonth = new DateTimePicker();
        btnRent = new Button();
        btnDiscount = new Button();
        ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
        ((System.ComponentModel.ISupportInitialize)gridShares).BeginInit();
        pnlShares.SuspendLayout();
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
        // pnlShares
        // 
        pnlShares.Controls.Add(gridShares);
        pnlShares.Controls.Add(lblShares);
        pnlShares.Dock = DockStyle.Bottom;
        pnlShares.Name = "pnlShares";
        pnlShares.Size = new Size(1000, 220);
        pnlShares.TabIndex = 1;
        // 
        // gridShares
        // 
        gridShares.AllowUserToAddRows = false;
        gridShares.AllowUserToDeleteRows = false;
        gridShares.AllowUserToResizeRows = false;
        gridShares.BackgroundColor = Color.White;
        gridShares.BorderStyle = BorderStyle.None;
        gridShares.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        gridShares.Dock = DockStyle.Fill;
        gridShares.MultiSelect = false;
        gridShares.Name = "gridShares";
        gridShares.ReadOnly = true;
        gridShares.RowHeadersVisible = false;
        gridShares.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        gridShares.TabIndex = 2;
        // 
        // lblShares
        // 
        lblShares.AutoSize = false;
        lblShares.Dock = DockStyle.Top;
        lblShares.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
        lblShares.ForeColor = Color.FromArgb(38, 50, 56);
        lblShares.Name = "lblShares";
        lblShares.Padding = new Padding(16, 0, 0, 0);
        lblShares.Size = new Size(1000, 32);
        lblShares.Text = "Shares of the selected bill";
        lblShares.TextAlign = ContentAlignment.MiddleLeft;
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
        lblTitle.Text = "Bills";
        // 
        // pnlTools
        // 
        pnlTools.Controls.Add(txtSearch);
        pnlTools.Controls.Add(btnRoomBill);
        pnlTools.Controls.Add(btnStudentBill);
        pnlTools.Controls.Add(lblMonth);
        pnlTools.Controls.Add(dtpMonth);
        pnlTools.Controls.Add(btnRent);
        pnlTools.Controls.Add(btnDiscount);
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
        // btnRoomBill
        // 
        btnRoomBill.FlatAppearance.BorderColor = Color.FromArgb(0, 121, 107);
        btnRoomBill.BackColor = Color.FromArgb(0, 121, 107);
        btnRoomBill.FlatStyle = FlatStyle.Flat;
        btnRoomBill.ForeColor = Color.White;
        btnRoomBill.Margin = new Padding(4, 3, 4, 3);
        btnRoomBill.Name = "btnRoomBill";
        btnRoomBill.Size = new Size(146, 32);
        btnRoomBill.TabIndex = 6;
        btnRoomBill.Text = "Split room bill";
        btnRoomBill.UseVisualStyleBackColor = false;
        btnRoomBill.Click += btnRoomBill_Click;
        // 
        // btnStudentBill
        // 
        btnStudentBill.FlatAppearance.BorderColor = Color.FromArgb(200, 208, 212);
        btnStudentBill.BackColor = Color.White;
        btnStudentBill.FlatStyle = FlatStyle.Flat;
        btnStudentBill.ForeColor = Color.FromArgb(38, 50, 56);
        btnStudentBill.Margin = new Padding(4, 3, 4, 3);
        btnStudentBill.Name = "btnStudentBill";
        btnStudentBill.Size = new Size(122, 32);
        btnStudentBill.TabIndex = 7;
        btnStudentBill.Text = "Student bill";
        btnStudentBill.UseVisualStyleBackColor = false;
        btnStudentBill.Click += btnStudentBill_Click;
        // 
        // lblMonth
        // 
        lblMonth.AutoSize = true;
        lblMonth.Margin = new Padding(6, 9, 0, 0);
        lblMonth.Name = "lblMonth";
        lblMonth.Text = "Month";
        // 
        // dtpMonth
        // 
        dtpMonth.CustomFormat = "MMMM yyyy";
        dtpMonth.Format = DateTimePickerFormat.Custom;
        dtpMonth.Margin = new Padding(4, 5, 8, 0);
        dtpMonth.Name = "dtpMonth";
        dtpMonth.ShowUpDown = true;
        dtpMonth.Size = new Size(150, 27);
        dtpMonth.TabIndex = 8;
        // 
        // btnRent
        // 
        btnRent.FlatAppearance.BorderColor = Color.FromArgb(200, 208, 212);
        btnRent.BackColor = Color.White;
        btnRent.FlatStyle = FlatStyle.Flat;
        btnRent.ForeColor = Color.FromArgb(38, 50, 56);
        btnRent.Margin = new Padding(4, 3, 4, 3);
        btnRent.Name = "btnRent";
        btnRent.Size = new Size(130, 32);
        btnRent.TabIndex = 9;
        btnRent.Text = "Generate rent";
        btnRent.UseVisualStyleBackColor = false;
        btnRent.Click += btnRent_Click;
        // 
        // btnDiscount
        // 
        btnDiscount.FlatAppearance.BorderColor = Color.FromArgb(200, 208, 212);
        btnDiscount.BackColor = Color.White;
        btnDiscount.FlatStyle = FlatStyle.Flat;
        btnDiscount.ForeColor = Color.FromArgb(38, 50, 56);
        btnDiscount.Margin = new Padding(4, 3, 4, 3);
        btnDiscount.Name = "btnDiscount";
        btnDiscount.Size = new Size(154, 32);
        btnDiscount.TabIndex = 10;
        btnDiscount.Text = "Request discount";
        btnDiscount.UseVisualStyleBackColor = false;
        btnDiscount.Click += btnDiscount_Click;
        // 
        // InvoicesScreen
        // 
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Controls.Add(grid);
        Controls.Add(pnlShares);
        Controls.Add(pnlTop);
        BackColor = Color.FromArgb(244, 246, 248);
        Name = "InvoicesScreen";
        Size = new Size(1000, 640);
        ((System.ComponentModel.ISupportInitialize)grid).EndInit();
        ((System.ComponentModel.ISupportInitialize)gridShares).EndInit();
        pnlTools.ResumeLayout(false);
        pnlTools.PerformLayout();
        pnlTop.ResumeLayout(false);
        pnlTop.PerformLayout();
        pnlShares.ResumeLayout(false);
        pnlShares.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private DataGridView grid;
    private Panel pnlShares;
    private DataGridView gridShares;
    private Label lblShares;
    private Panel pnlTop;
    private Label lblTitle;
    private FlowLayoutPanel pnlTools;
    private TextBox txtSearch;
    private Button btnRoomBill;
    private Button btnStudentBill;
    private Label lblMonth;
    private DateTimePicker dtpMonth;
    private Button btnRent;
    private Button btnDiscount;
}
