namespace HostelDesk.WinForms;

partial class AttendanceScreen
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
        lblDate = new Label();
        dtpDate = new DateTimePicker();
        btnAll = new Button();
        btnSave = new Button();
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
        grid.ReadOnly = false;
        grid.RowHeadersVisible = false;
        grid.SelectionMode = DataGridViewSelectionMode.CellSelect;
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
        lblTitle.Text = "Meal attendance";
        // 
        // pnlTools
        // 
        pnlTools.Controls.Add(lblDate);
        pnlTools.Controls.Add(dtpDate);
        pnlTools.Controls.Add(btnAll);
        pnlTools.Controls.Add(btnSave);
        pnlTools.Dock = DockStyle.Bottom;
        pnlTools.Name = "pnlTools";
        pnlTools.Padding = new Padding(16, 2, 16, 2);
        pnlTools.Size = new Size(1000, 44);
        pnlTools.TabIndex = 2;
        // 
        // lblDate
        // 
        lblDate.AutoSize = true;
        lblDate.Margin = new Padding(6, 9, 0, 0);
        lblDate.Name = "lblDate";
        lblDate.Text = "Date";
        // 
        // dtpDate
        // 
        dtpDate.CustomFormat = "dd MMM yyyy";
        dtpDate.Format = DateTimePickerFormat.Custom;
        dtpDate.Margin = new Padding(4, 5, 8, 0);
        dtpDate.Name = "dtpDate";
        dtpDate.Size = new Size(150, 27);
        dtpDate.TabIndex = 3;
        dtpDate.ValueChanged += dtpDate_ValueChanged;
        // 
        // btnAll
        // 
        btnAll.FlatAppearance.BorderColor = Color.FromArgb(200, 208, 212);
        btnAll.BackColor = Color.White;
        btnAll.FlatStyle = FlatStyle.Flat;
        btnAll.ForeColor = Color.FromArgb(38, 50, 56);
        btnAll.Margin = new Padding(4, 3, 4, 3);
        btnAll.Name = "btnAll";
        btnAll.Size = new Size(194, 32);
        btnAll.TabIndex = 4;
        btnAll.Text = "Mark everyone present";
        btnAll.UseVisualStyleBackColor = false;
        btnAll.Click += btnAll_Click;
        // 
        // btnSave
        // 
        btnSave.FlatAppearance.BorderColor = Color.FromArgb(0, 121, 107);
        btnSave.BackColor = Color.FromArgb(0, 121, 107);
        btnSave.FlatStyle = FlatStyle.Flat;
        btnSave.ForeColor = Color.White;
        btnSave.Margin = new Padding(4, 3, 4, 3);
        btnSave.Name = "btnSave";
        btnSave.Size = new Size(146, 32);
        btnSave.TabIndex = 5;
        btnSave.Text = "Save attendance";
        btnSave.UseVisualStyleBackColor = false;
        btnSave.Click += btnSave_Click;
        // 
        // AttendanceScreen
        // 
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Controls.Add(grid);
        Controls.Add(pnlTop);
        BackColor = Color.FromArgb(244, 246, 248);
        Name = "AttendanceScreen";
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
    private Label lblDate;
    private DateTimePicker dtpDate;
    private Button btnAll;
    private Button btnSave;
}
