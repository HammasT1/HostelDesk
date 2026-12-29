namespace HostelDesk.WinForms;

partial class ReportsScreen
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
        lblSummary = new Label();
        pnlTop = new Panel();
        lblTitle = new Label();
        pnlTools = new FlowLayoutPanel();
        lblReport = new Label();
        cboReport = new ComboBox();
        lblStudent = new Label();
        cboStudent = new ComboBox();
        lblFrom = new Label();
        dtpFrom = new DateTimePicker();
        lblTo = new Label();
        dtpTo = new DateTimePicker();
        lblDays = new Label();
        numDays = new NumericUpDown();
        lblMethod = new Label();
        cboMethod = new ComboBox();
        btnShow = new Button();
        btnPdf = new Button();
        btnPrint = new Button();
        ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numDays).BeginInit();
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
        // lblSummary
        // 
        lblSummary.AutoSize = false;
        lblSummary.Dock = DockStyle.Top;
        lblSummary.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
        lblSummary.ForeColor = Color.FromArgb(38, 50, 56);
        lblSummary.Name = "lblSummary";
        lblSummary.Padding = new Padding(16, 0, 0, 0);
        lblSummary.Size = new Size(1000, 32);
        lblSummary.Text = "";
        lblSummary.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // pnlTop
        // 
        pnlTop.Controls.Add(lblTitle);
        pnlTop.Controls.Add(pnlTools);
        pnlTop.BackColor = Color.White;
        pnlTop.Dock = DockStyle.Top;
        pnlTop.Name = "pnlTop";
        pnlTop.Size = new Size(1000, 134);
        pnlTop.TabIndex = 1;
        // 
        // lblTitle
        // 
        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI Semibold", 15F, FontStyle.Bold);
        lblTitle.ForeColor = Color.FromArgb(38, 50, 56);
        lblTitle.Location = new Point(20, 12);
        lblTitle.Name = "lblTitle";
        lblTitle.Text = "Reports";
        // 
        // pnlTools
        // 
        pnlTools.Controls.Add(lblReport);
        pnlTools.Controls.Add(cboReport);
        pnlTools.Controls.Add(lblStudent);
        pnlTools.Controls.Add(cboStudent);
        pnlTools.Controls.Add(lblFrom);
        pnlTools.Controls.Add(dtpFrom);
        pnlTools.Controls.Add(lblTo);
        pnlTools.Controls.Add(dtpTo);
        pnlTools.Controls.Add(lblDays);
        pnlTools.Controls.Add(numDays);
        pnlTools.Controls.Add(lblMethod);
        pnlTools.Controls.Add(cboMethod);
        pnlTools.Controls.Add(btnShow);
        pnlTools.Controls.Add(btnPdf);
        pnlTools.Controls.Add(btnPrint);
        pnlTools.Dock = DockStyle.Bottom;
        pnlTools.Name = "pnlTools";
        pnlTools.Padding = new Padding(16, 2, 16, 2);
        pnlTools.Size = new Size(1000, 84);
        pnlTools.TabIndex = 2;
        // 
        // lblReport
        // 
        lblReport.AutoSize = true;
        lblReport.Margin = new Padding(6, 9, 0, 0);
        lblReport.Name = "lblReport";
        lblReport.Text = "Report";
        // 
        // cboReport
        // 
        cboReport.DropDownStyle = ComboBoxStyle.DropDownList;
        cboReport.Margin = new Padding(4, 5, 8, 0);
        cboReport.Name = "cboReport";
        cboReport.Size = new Size(190, 27);
        cboReport.TabIndex = 3;
        cboReport.SelectedIndexChanged += cboReport_SelectedIndexChanged;
        // 
        // lblStudent
        // 
        lblStudent.AutoSize = true;
        lblStudent.Margin = new Padding(6, 9, 0, 0);
        lblStudent.Name = "lblStudent";
        lblStudent.Text = "Student";
        // 
        // cboStudent
        // 
        cboStudent.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
        cboStudent.AutoCompleteSource = AutoCompleteSource.ListItems;
        cboStudent.Margin = new Padding(4, 5, 8, 0);
        cboStudent.Name = "cboStudent";
        cboStudent.Size = new Size(230, 27);
        cboStudent.TabIndex = 4;
        // 
        // lblFrom
        // 
        lblFrom.AutoSize = true;
        lblFrom.Margin = new Padding(6, 9, 0, 0);
        lblFrom.Name = "lblFrom";
        lblFrom.Text = "From";
        // 
        // dtpFrom
        // 
        dtpFrom.CustomFormat = "dd MMM yyyy";
        dtpFrom.Format = DateTimePickerFormat.Custom;
        dtpFrom.Margin = new Padding(4, 5, 8, 0);
        dtpFrom.Name = "dtpFrom";
        dtpFrom.Size = new Size(130, 27);
        dtpFrom.TabIndex = 5;
        // 
        // lblTo
        // 
        lblTo.AutoSize = true;
        lblTo.Margin = new Padding(6, 9, 0, 0);
        lblTo.Name = "lblTo";
        lblTo.Text = "To";
        // 
        // dtpTo
        // 
        dtpTo.CustomFormat = "dd MMM yyyy";
        dtpTo.Format = DateTimePickerFormat.Custom;
        dtpTo.Margin = new Padding(4, 5, 8, 0);
        dtpTo.Name = "dtpTo";
        dtpTo.Size = new Size(130, 27);
        dtpTo.TabIndex = 6;
        // 
        // lblDays
        // 
        lblDays.AutoSize = true;
        lblDays.Margin = new Padding(6, 9, 0, 0);
        lblDays.Name = "lblDays";
        lblDays.Text = "Older than (days)";
        // 
        // numDays
        // 
        numDays.Margin = new Padding(4, 5, 8, 0);
        numDays.Maximum = new decimal(new int[] { 3650, 0, 0, 0 });
        numDays.Name = "numDays";
        numDays.Size = new Size(80, 27);
        numDays.TabIndex = 7;
        numDays.TextAlign = HorizontalAlignment.Right;
        numDays.Value = new decimal(new int[] { 30, 0, 0, 0 });
        // 
        // lblMethod
        // 
        lblMethod.AutoSize = true;
        lblMethod.Margin = new Padding(6, 9, 0, 0);
        lblMethod.Name = "lblMethod";
        lblMethod.Text = "Method";
        // 
        // cboMethod
        // 
        cboMethod.DropDownStyle = ComboBoxStyle.DropDownList;
        cboMethod.Margin = new Padding(4, 5, 8, 0);
        cboMethod.Name = "cboMethod";
        cboMethod.Size = new Size(140, 27);
        cboMethod.TabIndex = 8;
        // 
        // btnShow
        // 
        btnShow.FlatAppearance.BorderColor = Color.FromArgb(0, 121, 107);
        btnShow.BackColor = Color.FromArgb(0, 121, 107);
        btnShow.FlatStyle = FlatStyle.Flat;
        btnShow.ForeColor = Color.White;
        btnShow.Margin = new Padding(4, 3, 4, 3);
        btnShow.Name = "btnShow";
        btnShow.Size = new Size(90, 32);
        btnShow.TabIndex = 9;
        btnShow.Text = "Show";
        btnShow.UseVisualStyleBackColor = false;
        btnShow.Click += btnShow_Click;
        // 
        // btnPdf
        // 
        btnPdf.FlatAppearance.BorderColor = Color.FromArgb(200, 208, 212);
        btnPdf.BackColor = Color.White;
        btnPdf.Enabled = false;
        btnPdf.FlatStyle = FlatStyle.Flat;
        btnPdf.ForeColor = Color.FromArgb(38, 50, 56);
        btnPdf.Margin = new Padding(4, 3, 4, 3);
        btnPdf.Name = "btnPdf";
        btnPdf.Size = new Size(130, 32);
        btnPdf.TabIndex = 10;
        btnPdf.Text = "Export to PDF";
        btnPdf.UseVisualStyleBackColor = false;
        btnPdf.Click += btnPdf_Click;
        // 
        // btnPrint
        // 
        btnPrint.FlatAppearance.BorderColor = Color.FromArgb(200, 208, 212);
        btnPrint.BackColor = Color.White;
        btnPrint.Enabled = false;
        btnPrint.FlatStyle = FlatStyle.Flat;
        btnPrint.ForeColor = Color.FromArgb(38, 50, 56);
        btnPrint.Margin = new Padding(4, 3, 4, 3);
        btnPrint.Name = "btnPrint";
        btnPrint.Size = new Size(90, 32);
        btnPrint.TabIndex = 11;
        btnPrint.Text = "Print";
        btnPrint.UseVisualStyleBackColor = false;
        btnPrint.Click += btnPrint_Click;
        // 
        // ReportsScreen
        // 
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Controls.Add(grid);
        Controls.Add(lblSummary);
        Controls.Add(pnlTop);
        BackColor = Color.FromArgb(244, 246, 248);
        Name = "ReportsScreen";
        Size = new Size(1000, 640);
        ((System.ComponentModel.ISupportInitialize)grid).EndInit();
        ((System.ComponentModel.ISupportInitialize)numDays).EndInit();
        pnlTools.ResumeLayout(false);
        pnlTools.PerformLayout();
        pnlTop.ResumeLayout(false);
        pnlTop.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private DataGridView grid;
    private Label lblSummary;
    private Panel pnlTop;
    private Label lblTitle;
    private FlowLayoutPanel pnlTools;
    private Label lblReport;
    private ComboBox cboReport;
    private Label lblStudent;
    private ComboBox cboStudent;
    private Label lblFrom;
    private DateTimePicker dtpFrom;
    private Label lblTo;
    private DateTimePicker dtpTo;
    private Label lblDays;
    private NumericUpDown numDays;
    private Label lblMethod;
    private ComboBox cboMethod;
    private Button btnShow;
    private Button btnPdf;
    private Button btnPrint;
}
