namespace HostelDesk.WinForms;

partial class MessBillingScreen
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
        lblRates = new Label();
        pnlTop = new Panel();
        lblTitle = new Label();
        pnlTools = new FlowLayoutPanel();
        lblMonth = new Label();
        dtpMonth = new DateTimePicker();
        btnGenerate = new Button();
        btnRate = new Button();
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
        // lblRates
        // 
        lblRates.AutoSize = false;
        lblRates.Dock = DockStyle.Top;
        lblRates.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
        lblRates.ForeColor = Color.FromArgb(38, 50, 56);
        lblRates.Name = "lblRates";
        lblRates.Padding = new Padding(16, 0, 0, 0);
        lblRates.Size = new Size(1000, 32);
        lblRates.Text = "Meal rates";
        lblRates.TextAlign = ContentAlignment.MiddleLeft;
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
        lblTitle.Text = "Mess billing";
        // 
        // pnlTools
        // 
        pnlTools.Controls.Add(lblMonth);
        pnlTools.Controls.Add(dtpMonth);
        pnlTools.Controls.Add(btnGenerate);
        pnlTools.Controls.Add(btnRate);
        pnlTools.Dock = DockStyle.Bottom;
        pnlTools.Name = "pnlTools";
        pnlTools.Padding = new Padding(16, 2, 16, 2);
        pnlTools.Size = new Size(1000, 44);
        pnlTools.TabIndex = 2;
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
        dtpMonth.Size = new Size(160, 27);
        dtpMonth.TabIndex = 3;
        // 
        // btnGenerate
        // 
        btnGenerate.FlatAppearance.BorderColor = Color.FromArgb(0, 121, 107);
        btnGenerate.BackColor = Color.FromArgb(0, 121, 107);
        btnGenerate.FlatStyle = FlatStyle.Flat;
        btnGenerate.ForeColor = Color.White;
        btnGenerate.Margin = new Padding(4, 3, 4, 3);
        btnGenerate.Name = "btnGenerate";
        btnGenerate.Size = new Size(178, 32);
        btnGenerate.TabIndex = 4;
        btnGenerate.Text = "Generate mess bills";
        btnGenerate.UseVisualStyleBackColor = false;
        btnGenerate.Click += btnGenerate_Click;
        // 
        // btnRate
        // 
        btnRate.FlatAppearance.BorderColor = Color.FromArgb(200, 208, 212);
        btnRate.BackColor = Color.White;
        btnRate.FlatStyle = FlatStyle.Flat;
        btnRate.ForeColor = Color.FromArgb(38, 50, 56);
        btnRate.Margin = new Padding(4, 3, 4, 3);
        btnRate.Name = "btnRate";
        btnRate.Size = new Size(194, 32);
        btnRate.TabIndex = 5;
        btnRate.Text = "Request a rate change";
        btnRate.UseVisualStyleBackColor = false;
        btnRate.Click += btnRate_Click;
        // 
        // MessBillingScreen
        // 
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Controls.Add(grid);
        Controls.Add(lblRates);
        Controls.Add(pnlTop);
        BackColor = Color.FromArgb(244, 246, 248);
        Name = "MessBillingScreen";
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
    private Label lblRates;
    private Panel pnlTop;
    private Label lblTitle;
    private FlowLayoutPanel pnlTools;
    private Label lblMonth;
    private DateTimePicker dtpMonth;
    private Button btnGenerate;
    private Button btnRate;
}
