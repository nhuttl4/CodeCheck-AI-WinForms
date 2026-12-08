#nullable enable
namespace KiemTraCodeAI.Forms;

partial class FrmAnalysis
{
    private System.ComponentModel.IContainer? components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            components?.Dispose();
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        lblTitle = new Label();
        lblMode = new Label();
        lblLang = new Label();
        cboLanguage = new ComboBox();
        lblFile = new Label();
        btnOpen = new Button();
        btnCheck = new Button();
        btnOllama = new Button();
        pnlInput = new Panel();
        lblInput = new Label();
        btnPaste = new Button();
        lnInput = new Panel();
        txtSource = new RichTextBox();
        pnlOutput = new Panel();
        lblOutput = new Label();
        btnCopy = new Button();
        lnOutput = new Panel();
        txtFixed = new RichTextBox();
        pnlErrors = new Panel();
        lblErrors = new Label();
        gridErrors = new DataGridView();
        colLine = new DataGridViewTextBoxColumn();
        colProblem = new DataGridViewTextBoxColumn();
        colCause = new DataGridViewTextBoxColumn();
        colFix = new DataGridViewTextBoxColumn();
        pnlInput.SuspendLayout();
        pnlOutput.SuspendLayout();
        pnlErrors.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)gridErrors).BeginInit();
        SuspendLayout();
        //
        // lblTitle
        //
        lblTitle.Name = "lblTitle";
        lblTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblTitle.Location = new Point(32, 15);
        lblTitle.Size = new Size(565, 43);
        lblTitle.TabIndex = 0;
        lblTitle.AutoEllipsis = true;
        lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point);
        lblTitle.ForeColor = Color.FromArgb(23, 36, 61);
        lblTitle.Text = "Kiểm tra và sửa lỗi";
        lblTitle.TextAlign = ContentAlignment.MiddleLeft;
        lblTitle.UseMnemonic = false;
        //
        // lblMode
        //
        lblMode.Name = "lblMode";
        lblMode.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblMode.Location = new Point(632, 22);
        lblMode.Size = new Size(316, 30);
        lblMode.TabIndex = 1;
        lblMode.AutoEllipsis = true;
        lblMode.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
        lblMode.ForeColor = Color.FromArgb(20, 106, 89);
        lblMode.Text = "Cục bộ mặc định";
        lblMode.TextAlign = ContentAlignment.MiddleRight;
        lblMode.UseMnemonic = false;
        //
        // lblLang
        //
        lblLang.Name = "lblLang";
        lblLang.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblLang.Location = new Point(33, 64);
        lblLang.Size = new Size(209, 23);
        lblLang.TabIndex = 2;
        lblLang.AutoEllipsis = true;
        lblLang.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
        lblLang.ForeColor = Color.FromArgb(82, 101, 126);
        lblLang.Text = "Ngôn ngữ";
        lblLang.TextAlign = ContentAlignment.MiddleLeft;
        lblLang.UseMnemonic = false;
        //
        // cboLanguage
        //
        cboLanguage.Name = "cboLanguage";
        cboLanguage.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        cboLanguage.Location = new Point(32, 91);
        cboLanguage.Size = new Size(204, 33);
        cboLanguage.TabIndex = 3;
        cboLanguage.DropDownStyle = ComboBoxStyle.DropDown;
        cboLanguage.MaxLength = 60;
        cboLanguage.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point);
        cboLanguage.MaxDropDownItems = 12;
        cboLanguage.IntegralHeight = false;
        cboLanguage.DropDownHeight = 270;
        cboLanguage.Text = "Tự nhận diện";
        //
        // lblFile
        //
        lblFile.Name = "lblFile";
        lblFile.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblFile.Location = new Point(250, 88);
        lblFile.Size = new Size(221, 37);
        lblFile.TabIndex = 4;
        lblFile.AutoEllipsis = true;
        lblFile.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
        lblFile.ForeColor = Color.FromArgb(82, 101, 126);
        lblFile.Text = "Chưa chọn tệp";
        lblFile.TextAlign = ContentAlignment.MiddleLeft;
        lblFile.UseMnemonic = false;
        //
        // btnOpen
        //
        btnOpen.Name = "btnOpen";
        btnOpen.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnOpen.Location = new Point(485, 83);
        btnOpen.Size = new Size(110, 42);
        btnOpen.TabIndex = 5;
        btnOpen.BackColor = Color.FromArgb(255, 255, 255);
        btnOpen.ForeColor = Color.FromArgb(23, 36, 61);
        btnOpen.FlatStyle = FlatStyle.Flat;
        btnOpen.FlatAppearance.BorderSize = 1;
        btnOpen.FlatAppearance.BorderColor = Color.FromArgb(201, 211, 227);
        btnOpen.FlatAppearance.MouseOverBackColor = Color.FromArgb(241, 245, 251);
        btnOpen.FlatAppearance.MouseDownBackColor = Color.FromArgb(241, 245, 251);
        btnOpen.Cursor = Cursors.Hand;
        btnOpen.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
        btnOpen.Text = "Mở tệp";
        btnOpen.UseVisualStyleBackColor = false;
        btnOpen.Click += OpenSourceFile;
        //
        // btnCheck
        //
        btnCheck.Name = "btnCheck";
        btnCheck.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnCheck.Location = new Point(606, 83);
        btnCheck.Size = new Size(160, 42);
        btnCheck.TabIndex = 6;
        btnCheck.BackColor = Color.FromArgb(39, 95, 223);
        btnCheck.ForeColor = Color.FromArgb(255, 255, 255);
        btnCheck.FlatStyle = FlatStyle.Flat;
        btnCheck.FlatAppearance.BorderSize = 0;
        btnCheck.FlatAppearance.BorderColor = Color.FromArgb(39, 95, 223);
        btnCheck.FlatAppearance.MouseOverBackColor = Color.FromArgb(33, 85, 206);
        btnCheck.FlatAppearance.MouseDownBackColor = Color.FromArgb(33, 85, 206);
        btnCheck.Cursor = Cursors.Hand;
        btnCheck.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
        btnCheck.Text = "Kiểm tra cục bộ";
        btnCheck.UseVisualStyleBackColor = false;
        btnCheck.Click += CheckAndFix;
        //
        // btnOllama
        //
        btnOllama.Name = "btnOllama";
        btnOllama.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnOllama.Location = new Point(777, 83);
        btnOllama.Size = new Size(171, 42);
        btnOllama.TabIndex = 7;
        btnOllama.BackColor = Color.FromArgb(232, 239, 255);
        btnOllama.ForeColor = Color.FromArgb(33, 85, 206);
        btnOllama.FlatStyle = FlatStyle.Flat;
        btnOllama.FlatAppearance.BorderSize = 0;
        btnOllama.FlatAppearance.BorderColor = Color.FromArgb(232, 239, 255);
        btnOllama.FlatAppearance.MouseOverBackColor = Color.FromArgb(220, 231, 255);
        btnOllama.FlatAppearance.MouseDownBackColor = Color.FromArgb(220, 231, 255);
        btnOllama.Cursor = Cursors.Hand;
        btnOllama.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
        btnOllama.Text = "Kiểm tra với AI";
        btnOllama.UseVisualStyleBackColor = false;
        btnOllama.Click += CheckWithAI;
        //
        // pnlInput
        //
        pnlInput.Name = "pnlInput";
        pnlInput.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
        pnlInput.Location = new Point(32, 142);
        pnlInput.Size = new Size(449, 312);
        pnlInput.TabIndex = 8;
        pnlInput.BackColor = Color.FromArgb(255, 255, 255);
        pnlInput.Controls.Add(lblInput);
        pnlInput.Controls.Add(btnPaste);
        pnlInput.Controls.Add(lnInput);
        pnlInput.Controls.Add(txtSource);
        //
        // lblInput
        //
        lblInput.Name = "lblInput";
        lblInput.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblInput.Location = new Point(16, 9);
        lblInput.Size = new Size(214, 34);
        lblInput.TabIndex = 0;
        lblInput.AutoEllipsis = true;
        lblInput.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
        lblInput.ForeColor = Color.FromArgb(23, 36, 61);
        lblInput.Text = "Mã nguồn gốc";
        lblInput.TextAlign = ContentAlignment.MiddleLeft;
        lblInput.UseMnemonic = false;
        //
        // btnPaste
        //
        btnPaste.Name = "btnPaste";
        btnPaste.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnPaste.Location = new Point(328, 8);
        btnPaste.Size = new Size(105, 35);
        btnPaste.TabIndex = 1;
        btnPaste.BackColor = Color.FromArgb(232, 239, 255);
        btnPaste.ForeColor = Color.FromArgb(33, 85, 206);
        btnPaste.FlatStyle = FlatStyle.Flat;
        btnPaste.FlatAppearance.BorderSize = 0;
        btnPaste.FlatAppearance.BorderColor = Color.FromArgb(232, 239, 255);
        btnPaste.FlatAppearance.MouseOverBackColor = Color.FromArgb(220, 231, 255);
        btnPaste.FlatAppearance.MouseDownBackColor = Color.FromArgb(220, 231, 255);
        btnPaste.Cursor = Cursors.Hand;
        btnPaste.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
        btnPaste.Text = "Dán mã";
        btnPaste.UseVisualStyleBackColor = false;
        btnPaste.Click += PasteCode;
        //
        // lnInput
        //
        lnInput.Name = "lnInput";
        lnInput.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lnInput.Location = new Point(0, 51);
        lnInput.Size = new Size(449, 1);
        lnInput.TabIndex = 2;
        lnInput.BackColor = Color.FromArgb(223, 230, 241);
        //
        // txtSource
        //
        txtSource.Name = "txtSource";
        txtSource.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
        txtSource.Location = new Point(15, 63);
        txtSource.Size = new Size(419, 236);
        txtSource.TabIndex = 3;
        txtSource.BackColor = Color.FromArgb(255, 255, 255);
        txtSource.BorderStyle = BorderStyle.None;
        txtSource.DetectUrls = false;
        txtSource.Font = new Font("Consolas", 11F, FontStyle.Regular, GraphicsUnit.Point);
        txtSource.ForeColor = Color.FromArgb(23, 54, 91);
        txtSource.ReadOnly = false;
        txtSource.WordWrap = false;
        txtSource.MaxLength = 500000;
        txtSource.AcceptsTab = true;
        txtSource.ScrollBars = RichTextBoxScrollBars.Both;
        txtSource.TextChanged += SourceChanged;
        //
        // pnlOutput
        //
        pnlOutput.Name = "pnlOutput";
        pnlOutput.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
        pnlOutput.Location = new Point(499, 142);
        pnlOutput.Size = new Size(449, 312);
        pnlOutput.TabIndex = 9;
        pnlOutput.BackColor = Color.FromArgb(255, 255, 255);
        pnlOutput.Controls.Add(lblOutput);
        pnlOutput.Controls.Add(btnCopy);
        pnlOutput.Controls.Add(lnOutput);
        pnlOutput.Controls.Add(txtFixed);
        //
        // lblOutput
        //
        lblOutput.Name = "lblOutput";
        lblOutput.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblOutput.Location = new Point(16, 9);
        lblOutput.Size = new Size(214, 34);
        lblOutput.TabIndex = 0;
        lblOutput.AutoEllipsis = true;
        lblOutput.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
        lblOutput.ForeColor = Color.FromArgb(23, 36, 61);
        lblOutput.Text = "Mã đề xuất";
        lblOutput.TextAlign = ContentAlignment.MiddleLeft;
        lblOutput.UseMnemonic = false;
        //
        // btnCopy
        //
        btnCopy.Name = "btnCopy";
        btnCopy.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnCopy.Location = new Point(317, 8);
        btnCopy.Size = new Size(116, 35);
        btnCopy.TabIndex = 1;
        btnCopy.BackColor = Color.FromArgb(232, 239, 255);
        btnCopy.ForeColor = Color.FromArgb(33, 85, 206);
        btnCopy.FlatStyle = FlatStyle.Flat;
        btnCopy.FlatAppearance.BorderSize = 0;
        btnCopy.FlatAppearance.BorderColor = Color.FromArgb(232, 239, 255);
        btnCopy.FlatAppearance.MouseOverBackColor = Color.FromArgb(220, 231, 255);
        btnCopy.FlatAppearance.MouseDownBackColor = Color.FromArgb(220, 231, 255);
        btnCopy.Cursor = Cursors.Hand;
        btnCopy.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
        btnCopy.Text = "Sao chép";
        btnCopy.UseVisualStyleBackColor = false;
        btnCopy.Click += CopyFixed;
        //
        // lnOutput
        //
        lnOutput.Name = "lnOutput";
        lnOutput.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lnOutput.Location = new Point(0, 51);
        lnOutput.Size = new Size(449, 1);
        lnOutput.TabIndex = 2;
        lnOutput.BackColor = Color.FromArgb(223, 230, 241);
        //
        // txtFixed
        //
        txtFixed.Name = "txtFixed";
        txtFixed.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
        txtFixed.Location = new Point(15, 63);
        txtFixed.Size = new Size(419, 236);
        txtFixed.TabIndex = 3;
        txtFixed.BackColor = Color.FromArgb(247, 249, 253);
        txtFixed.BorderStyle = BorderStyle.None;
        txtFixed.DetectUrls = false;
        txtFixed.Font = new Font("Consolas", 11F, FontStyle.Regular, GraphicsUnit.Point);
        txtFixed.ForeColor = Color.FromArgb(23, 54, 91);
        txtFixed.ReadOnly = true;
        txtFixed.WordWrap = false;
        txtFixed.MaxLength = 0;
        txtFixed.AcceptsTab = false;
        txtFixed.ScrollBars = RichTextBoxScrollBars.Both;
        //
        // pnlErrors
        //
        pnlErrors.Name = "pnlErrors";
        pnlErrors.Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
        pnlErrors.Location = new Point(32, 472);
        pnlErrors.Size = new Size(916, 220);
        pnlErrors.TabIndex = 10;
        pnlErrors.BackColor = Color.FromArgb(255, 255, 255);
        pnlErrors.Controls.Add(lblErrors);
        pnlErrors.Controls.Add(gridErrors);
        //
        // lblErrors
        //
        lblErrors.Name = "lblErrors";
        lblErrors.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblErrors.Location = new Point(17, 7);
        lblErrors.Size = new Size(881, 34);
        lblErrors.TabIndex = 0;
        lblErrors.AutoEllipsis = true;
        lblErrors.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point);
        lblErrors.ForeColor = Color.FromArgb(23, 36, 61);
        lblErrors.Text = "Chi tiết lỗi";
        lblErrors.TextAlign = ContentAlignment.MiddleLeft;
        lblErrors.UseMnemonic = false;
        //
        // gridErrors
        //
        colLine.Name = "colLine";
        colLine.HeaderText = "Dòng";
        colLine.FillWeight = 10F;
        colLine.SortMode = DataGridViewColumnSortMode.NotSortable;
        colProblem.Name = "colProblem";
        colProblem.HeaderText = "Vấn đề";
        colProblem.FillWeight = 20F;
        colProblem.SortMode = DataGridViewColumnSortMode.NotSortable;
        colCause.Name = "colCause";
        colCause.HeaderText = "Nguyên nhân";
        colCause.FillWeight = 34F;
        colCause.SortMode = DataGridViewColumnSortMode.NotSortable;
        colFix.Name = "colFix";
        colFix.HeaderText = "Đề xuất sửa";
        colFix.FillWeight = 36F;
        colFix.SortMode = DataGridViewColumnSortMode.NotSortable;
        gridErrors.Name = "gridErrors";
        gridErrors.Columns.AddRange(new DataGridViewColumn[] { colLine, colProblem, colCause, colFix });
        gridErrors.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
        gridErrors.Location = new Point(16, 48);
        gridErrors.Size = new Size(884, 159);
        gridErrors.TabIndex = 1;
        gridErrors.AllowUserToAddRows = false;
        gridErrors.AllowUserToDeleteRows = false;
        gridErrors.AllowUserToResizeRows = false;
        gridErrors.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        gridErrors.BackgroundColor = Color.FromArgb(255, 255, 255);
        gridErrors.BorderStyle = BorderStyle.None;
        gridErrors.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        gridErrors.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        gridErrors.ColumnHeadersHeight = 36;
        gridErrors.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        gridErrors.EnableHeadersVisualStyles = false;
        gridErrors.GridColor = Color.FromArgb(231, 236, 245);
        gridErrors.MultiSelect = false;
        gridErrors.ReadOnly = true;
        gridErrors.RowHeadersVisible = false;
        gridErrors.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        //
        // FrmAnalysis
        //
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(980, 720);
        BackColor = Color.FromArgb(243, 246, 251);
        Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
        ForeColor = Color.FromArgb(23, 36, 61);
        Name = "FrmAnalysis";
        Text = "Kiểm tra và sửa lỗi mã nguồn";
        ShowIcon = false;
        FormBorderStyle = FormBorderStyle.None;
        ShowInTaskbar = false;
        Controls.Add(lblTitle);
        Controls.Add(lblMode);
        Controls.Add(lblLang);
        Controls.Add(cboLanguage);
        Controls.Add(lblFile);
        Controls.Add(btnOpen);
        Controls.Add(btnCheck);
        Controls.Add(btnOllama);
        Controls.Add(pnlInput);
        Controls.Add(pnlOutput);
        Controls.Add(pnlErrors);
        ((System.ComponentModel.ISupportInitialize)gridErrors).EndInit();
        pnlErrors.ResumeLayout(false);
        pnlErrors.PerformLayout();
        pnlOutput.ResumeLayout(false);
        pnlOutput.PerformLayout();
        pnlInput.ResumeLayout(false);
        pnlInput.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label lblTitle = null!;
    private Label lblMode = null!;
    private Label lblLang = null!;
    private ComboBox cboLanguage = null!;
    private Label lblFile = null!;
    private Button btnOpen = null!;
    private Button btnCheck = null!;
    private Button btnOllama = null!;
    private Panel pnlInput = null!;
    private Label lblInput = null!;
    private Button btnPaste = null!;
    private Panel lnInput = null!;
    private RichTextBox txtSource = null!;
    private Panel pnlOutput = null!;
    private Label lblOutput = null!;
    private Button btnCopy = null!;
    private Panel lnOutput = null!;
    private RichTextBox txtFixed = null!;
    private Panel pnlErrors = null!;
    private Label lblErrors = null!;
    private DataGridView gridErrors = null!;
    private DataGridViewTextBoxColumn colLine = null!;
    private DataGridViewTextBoxColumn colProblem = null!;
    private DataGridViewTextBoxColumn colCause = null!;
    private DataGridViewTextBoxColumn colFix = null!;
}
