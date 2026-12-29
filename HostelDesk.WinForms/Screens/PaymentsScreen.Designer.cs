namespace HostelDesk.WinForms;

partial class PaymentsScreen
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
        btnReceipt = new Button();
        btnReverse = new Button();
        btnRefund = new Button();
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
        lblTitle.Text = "Payments";
        // 
        // pnlTools
        // 
        pnlTools.Controls.Add(txtSearch);
        pnlTools.Controls.Add(btnAdd);
        pnlTools.Controls.Add(btnReceipt);
        pnlTools.Controls.Add(btnReverse);
        pnlTools.Controls.Add(btnRefund);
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
        btnAdd.Size = new Size(138, 32);
        btnAdd.TabIndex = 4;
        btnAdd.Text = "Record payment";
        btnAdd.UseVisualStyleBackColor = false;
        btnAdd.Click += btnAdd_Click;
        // 
        // btnReceipt
        // 
        btnReceipt.FlatAppearance.BorderColor = Color.FromArgb(200, 208, 212);
        btnReceipt.BackColor = Color.White;
        btnReceipt.FlatStyle = FlatStyle.Flat;
        btnReceipt.ForeColor = Color.FromArgb(38, 50, 56);
        btnReceipt.Margin = new Padding(4, 3, 4, 3);
        btnReceipt.Name = "btnReceipt";
        btnReceipt.Size = new Size(90, 32);
        btnReceipt.TabIndex = 5;
        btnReceipt.Text = "Receipt";
        btnReceipt.UseVisualStyleBackColor = false;
        btnReceipt.Click += btnReceipt_Click;
        // 
        // btnReverse
        // 
        btnReverse.FlatAppearance.BorderColor = Color.FromArgb(200, 208, 212);
        btnReverse.BackColor = Color.White;
        btnReverse.FlatStyle = FlatStyle.Flat;
        btnReverse.ForeColor = Color.FromArgb(38, 50, 56);
        btnReverse.Margin = new Padding(4, 3, 4, 3);
        btnReverse.Name = "btnReverse";
        btnReverse.Size = new Size(154, 32);
        btnReverse.TabIndex = 6;
        btnReverse.Text = "Request reversal";
        btnReverse.UseVisualStyleBackColor = false;
        btnReverse.Click += btnReverse_Click;
        // 
        // btnRefund
        // 
        btnRefund.FlatAppearance.BorderColor = Color.FromArgb(200, 208, 212);
        btnRefund.BackColor = Color.White;
        btnRefund.FlatStyle = FlatStyle.Flat;
        btnRefund.ForeColor = Color.FromArgb(38, 50, 56);
        btnRefund.Margin = new Padding(4, 3, 4, 3);
        btnRefund.Name = "btnRefund";
        btnRefund.Size = new Size(138, 32);
        btnRefund.TabIndex = 7;
        btnRefund.Text = "Request refund";
        btnRefund.UseVisualStyleBackColor = false;
        btnRefund.Click += btnRefund_Click;
        // 
        // PaymentsScreen
        // 
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Controls.Add(grid);
        Controls.Add(pnlTop);
        BackColor = Color.FromArgb(244, 246, 248);
        Name = "PaymentsScreen";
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
    private Button btnReceipt;
    private Button btnReverse;
    private Button btnRefund;
}
