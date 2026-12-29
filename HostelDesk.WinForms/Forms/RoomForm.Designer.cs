namespace HostelDesk.WinForms;

partial class RoomForm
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
        components = new System.ComponentModel.Container();
        lblTitle = new Label();
        capTxtRoomNo = new Label();
        txtRoomNo = new TextBox();
        capTxtBlock = new Label();
        txtBlock = new TextBox();
        capNumCapacity = new Label();
        numCapacity = new NumericUpDown();
        capNumRent = new Label();
        numRent = new NumericUpDown();
        btnSave = new Button();
        btnCancel = new Button();
        errors = new ErrorProvider(components);
        ((System.ComponentModel.ISupportInitialize)numCapacity).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numRent).BeginInit();
        ((System.ComponentModel.ISupportInitialize)errors).BeginInit();
        SuspendLayout();
        // 
        // lblTitle
        // 
        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI Semibold", 15F, FontStyle.Bold);
        lblTitle.ForeColor = Color.FromArgb(38, 50, 56);
        lblTitle.Location = new Point(24, 16);
        lblTitle.Name = "lblTitle";
        lblTitle.Text = "Room";
        // 
        // capTxtRoomNo
        // 
        capTxtRoomNo.AutoSize = true;
        capTxtRoomNo.Location = new Point(26, 66);
        capTxtRoomNo.Name = "capTxtRoomNo";
        capTxtRoomNo.Text = "Room number";
        // 
        // txtRoomNo
        // 
        txtRoomNo.Location = new Point(186, 62);
        txtRoomNo.MaxLength = 20;
        txtRoomNo.Name = "txtRoomNo";
        txtRoomNo.Size = new Size(290, 27);
        txtRoomNo.TabIndex = 0;
        // 
        // capTxtBlock
        // 
        capTxtBlock.AutoSize = true;
        capTxtBlock.Location = new Point(26, 108);
        capTxtBlock.Name = "capTxtBlock";
        capTxtBlock.Text = "Block";
        // 
        // txtBlock
        // 
        txtBlock.Location = new Point(186, 104);
        txtBlock.MaxLength = 20;
        txtBlock.Name = "txtBlock";
        txtBlock.Size = new Size(290, 27);
        txtBlock.TabIndex = 1;
        // 
        // capNumCapacity
        // 
        capNumCapacity.AutoSize = true;
        capNumCapacity.Location = new Point(26, 150);
        capNumCapacity.Name = "capNumCapacity";
        capNumCapacity.Text = "Beds";
        // 
        // numCapacity
        // 
        numCapacity.Location = new Point(186, 146);
        numCapacity.Maximum = new decimal(new int[] { 20, 0, 0, 0 });
        numCapacity.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        numCapacity.Name = "numCapacity";
        numCapacity.Size = new Size(290, 27);
        numCapacity.TabIndex = 2;
        numCapacity.TextAlign = HorizontalAlignment.Right;
        numCapacity.Value = new decimal(new int[] { 2, 0, 0, 0 });
        // 
        // capNumRent
        // 
        capNumRent.AutoSize = true;
        capNumRent.Location = new Point(26, 192);
        capNumRent.Name = "capNumRent";
        capNumRent.Text = "Monthly rent per bed";
        // 
        // numRent
        // 
        numRent.Location = new Point(186, 188);
        numRent.Maximum = new decimal(new int[] { 9999999, 0, 0, 0 });
        numRent.Name = "numRent";
        numRent.Size = new Size(290, 27);
        numRent.TabIndex = 3;
        numRent.TextAlign = HorizontalAlignment.Right;
        numRent.ThousandsSeparator = true;
        // 
        // btnSave
        // 
        btnSave.FlatAppearance.BorderColor = Color.FromArgb(0, 121, 107);
        btnSave.BackColor = Color.FromArgb(0, 121, 107);
        btnSave.FlatStyle = FlatStyle.Flat;
        btnSave.ForeColor = Color.White;
        btnSave.Location = new Point(266, 238);
        btnSave.Name = "btnSave";
        btnSave.Size = new Size(110, 32);
        btnSave.TabIndex = 4;
        btnSave.Text = "Save";
        btnSave.UseVisualStyleBackColor = false;
        btnSave.Click += btnSave_Click;
        // 
        // btnCancel
        // 
        btnCancel.FlatAppearance.BorderColor = Color.FromArgb(200, 208, 212);
        btnCancel.BackColor = Color.White;
        btnCancel.DialogResult = DialogResult.Cancel;
        btnCancel.FlatStyle = FlatStyle.Flat;
        btnCancel.ForeColor = Color.FromArgb(38, 50, 56);
        btnCancel.Location = new Point(386, 238);
        btnCancel.Name = "btnCancel";
        btnCancel.Size = new Size(90, 32);
        btnCancel.TabIndex = 5;
        btnCancel.Text = "Cancel";
        btnCancel.UseVisualStyleBackColor = false;
        // 
        // errors
        // 
        errors.BlinkStyle = ErrorBlinkStyle.NeverBlink;
        errors.ContainerControl = this;
        // 
        // RoomForm
        // 
        AcceptButton = btnSave;
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Controls.Add(lblTitle);
        Controls.Add(capTxtRoomNo);
        Controls.Add(txtRoomNo);
        Controls.Add(capTxtBlock);
        Controls.Add(txtBlock);
        Controls.Add(capNumCapacity);
        Controls.Add(numCapacity);
        Controls.Add(capNumRent);
        Controls.Add(numRent);
        Controls.Add(btnSave);
        Controls.Add(btnCancel);
        BackColor = Color.White;
        CancelButton = btnCancel;
        ClientSize = new Size(520, 288);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "RoomForm";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Room";
        ((System.ComponentModel.ISupportInitialize)numCapacity).EndInit();
        ((System.ComponentModel.ISupportInitialize)numRent).EndInit();
        ((System.ComponentModel.ISupportInitialize)errors).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label lblTitle;
    private Label capTxtRoomNo;
    private TextBox txtRoomNo;
    private Label capTxtBlock;
    private TextBox txtBlock;
    private Label capNumCapacity;
    private NumericUpDown numCapacity;
    private Label capNumRent;
    private NumericUpDown numRent;
    private Button btnSave;
    private Button btnCancel;
    private ErrorProvider errors;
}
