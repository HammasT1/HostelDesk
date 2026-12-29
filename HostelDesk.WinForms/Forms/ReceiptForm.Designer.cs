namespace HostelDesk.WinForms;

partial class ReceiptForm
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
        lblTitle = new Label();
        lblDetails = new Label();
        gridLines = new DataGridView();
        btnPdf = new Button();
        btnPrint = new Button();
        btnClose = new Button();
        ((System.ComponentModel.ISupportInitialize)gridLines).BeginInit();
        SuspendLayout();
        // 
        // lblTitle
        // 
        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI Semibold", 15F, FontStyle.Bold);
        lblTitle.ForeColor = Color.FromArgb(38, 50, 56);
        lblTitle.Location = new Point(24, 16);
        lblTitle.Name = "lblTitle";
        lblTitle.Text = "Receipt";
        // 
        // lblDetails
        // 
        lblDetails.AutoSize = false;
        lblDetails.Location = new Point(26, 58);
        lblDetails.Name = "lblDetails";
        lblDetails.Size = new Size(450, 150);
        lblDetails.Text = "";
        // 
        // gridLines
        // 
        gridLines.AllowUserToAddRows = false;
        gridLines.AllowUserToDeleteRows = false;
        gridLines.AllowUserToResizeRows = false;
        gridLines.BackgroundColor = Color.White;
        gridLines.BorderStyle = BorderStyle.FixedSingle;
        gridLines.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        gridLines.Location = new Point(26, 214);
        gridLines.MultiSelect = false;
        gridLines.Name = "gridLines";
        gridLines.ReadOnly = true;
        gridLines.RowHeadersVisible = false;
        gridLines.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        gridLines.Size = new Size(450, 130);
        gridLines.TabIndex = 0;
        // 
        // btnPdf
        // 
        btnPdf.FlatAppearance.BorderColor = Color.FromArgb(0, 121, 107);
        btnPdf.BackColor = Color.FromArgb(0, 121, 107);
        btnPdf.FlatStyle = FlatStyle.Flat;
        btnPdf.ForeColor = Color.White;
        btnPdf.Location = new Point(26, 360);
        btnPdf.Name = "btnPdf";
        btnPdf.Size = new Size(130, 32);
        btnPdf.TabIndex = 1;
        btnPdf.Text = "Save as PDF";
        btnPdf.UseVisualStyleBackColor = false;
        btnPdf.Click += btnPdf_Click;
        // 
        // btnPrint
        // 
        btnPrint.FlatAppearance.BorderColor = Color.FromArgb(200, 208, 212);
        btnPrint.BackColor = Color.White;
        btnPrint.FlatStyle = FlatStyle.Flat;
        btnPrint.ForeColor = Color.FromArgb(38, 50, 56);
        btnPrint.Location = new Point(166, 360);
        btnPrint.Name = "btnPrint";
        btnPrint.Size = new Size(90, 32);
        btnPrint.TabIndex = 2;
        btnPrint.Text = "Print";
        btnPrint.UseVisualStyleBackColor = false;
        btnPrint.Click += btnPrint_Click;
        // 
        // btnClose
        // 
        btnClose.FlatAppearance.BorderColor = Color.FromArgb(200, 208, 212);
        btnClose.BackColor = Color.White;
        btnClose.DialogResult = DialogResult.Cancel;
        btnClose.FlatStyle = FlatStyle.Flat;
        btnClose.ForeColor = Color.FromArgb(38, 50, 56);
        btnClose.Location = new Point(386, 360);
        btnClose.Name = "btnClose";
        btnClose.Size = new Size(90, 32);
        btnClose.TabIndex = 3;
        btnClose.Text = "Close";
        btnClose.UseVisualStyleBackColor = false;
        // 
        // ReceiptForm
        // 
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Controls.Add(lblTitle);
        Controls.Add(lblDetails);
        Controls.Add(gridLines);
        Controls.Add(btnPdf);
        Controls.Add(btnPrint);
        Controls.Add(btnClose);
        BackColor = Color.White;
        CancelButton = btnClose;
        ClientSize = new Size(504, 410);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "ReceiptForm";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Receipt";
        ((System.ComponentModel.ISupportInitialize)gridLines).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label lblTitle;
    private Label lblDetails;
    private DataGridView gridLines;
    private Button btnPdf;
    private Button btnPrint;
    private Button btnClose;
}
