#nullable enable
namespace KiemTraCodeAI.Forms;

partial class FrmHistory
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
        pnlList = new Panel();
        lblTitle = new Label();
        lblCount = new Label();
        pnlTable = new Panel();
        pnlBoxSearch = new Panel();
        txtSearch = new TextBox();
        btnDetail = new Button();
        btnDelete = new Button();
        gridHistory = new DataGridView();
        colFile = new DataGridViewTextBoxColumn();
        colTime = new DataGridViewTextBoxColumn();
        colStatus = new DataGridViewTextBoxColumn();
        colNumber = new DataGridViewTextBoxColumn();
        lblEmpty = new Label();
        lblHint = new Label();
        pnlDetail = new Panel();
        btnBack = new Button();
        lblWhen = new Label();
        lblFile = new Label();
        pnlDetailInput = new Panel();
        lblDetailInput = new Label();
        lblOriginal = new Label();
        lnDetailInput = new Panel();
        txtOld = new RichTextBox();
        pnlDetailOutput = new Panel();
        lblDetailOutput = new Label();
        btnCopyDetail = new Button();
        lnDetailOutput = new Panel();
        txtNew = new RichTextBox();
        pnlErrors = new Panel();
        lblErrors = new Label();
        gridErrors = new DataGridView();
        colLine = new DataGridViewTextBoxColumn();
        colProblem = new DataGridViewTextBoxColumn();
        colCause = new DataGridViewTextBoxColumn();
        colFix = new DataGridViewTextBoxColumn();
        pnlList.SuspendLayout();
        pnlTable.SuspendLayout();
        pnlBoxSearch.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)gridHistory).BeginInit();
        pnlDetail.SuspendLayout();
        pnlDetailInput.SuspendLayout();
        pnlDetailOutput.SuspendLayout();
        pnlErrors.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)gridErrors).BeginInit();
        SuspendLayout();
        //
        // pnlList
        //
        pnlList.Name = "pnlList";
        pnlList.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
        pnlList.Location = new Point(0, 0);
        pnlList.Size = new Size(980, 720);
        pnlList.TabIndex = 0;
        pnlList.BackColor = Color.FromArgb(243, 246, 251);
        pnlList.Controls.Add(lblTitle);
        pnlList.Controls.Add(lblCount);
        pnlList.Controls.Add(pnlTable);
        //
        // lblTitle
        //
        lblTitle.Name = "lblTitle";
        lblTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblTitle.Location = new Point(32, 22);
        lblTitle.Size = new Size(910, 44);
        lblTitle.TabIndex = 0;
        lblTitle.AutoEllipsis = true;
        lblTitle.Font = new Font("Segoe UI", 21F, FontStyle.Bold, GraphicsUnit.Point);
        lblTitle.ForeColor = Color.FromArgb(23, 36, 61);
        lblTitle.Text = "Lịch sử kiểm tra";
        lblTitle.TextAlign = ContentAlignment.MiddleLeft;
        lblTitle.UseMnemonic = false;
        //
        // lblCount
        //
        lblCount.Name = "lblCount";
        lblCount.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblCount.Location = new Point(33, 68);
        lblCount.Size = new Size(914, 28);
        lblCount.TabIndex = 1;
        lblCount.AutoEllipsis = true;
        lblCount.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
        lblCount.ForeColor = Color.FromArgb(82, 101, 126);
        lblCount.Text = "Các lần kiểm tra của bạn trong phiên chạy này.";
        lblCount.TextAlign = ContentAlignment.MiddleLeft;
        lblCount.UseMnemonic = false;
        //
        // pnlTable
        //
        pnlTable.Name = "pnlTable";
        pnlTable.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
        pnlTable.Location = new Point(32, 119);
        pnlTable.Size = new Size(916, 568);
        pnlTable.TabIndex = 2;
        pnlTable.BackColor = Color.FromArgb(255, 255, 255);
        pnlTable.Controls.Add(pnlBoxSearch);
        pnlTable.Controls.Add(btnDetail);
        pnlTable.Controls.Add(btnDelete);
        pnlTable.Controls.Add(gridHistory);
        pnlTable.Controls.Add(lblEmpty);
        pnlTable.Controls.Add(lblHint);
        //
        // pnlBoxSearch
        //
        pnlBoxSearch.Name = "pnlBoxSearch";
        pnlBoxSearch.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        pnlBoxSearch.Location = new Point(19, 19);
        pnlBoxSearch.Size = new Size(472, 40);
        pnlBoxSearch.TabIndex = 0;
        pnlBoxSearch.BackColor = Color.FromArgb(255, 255, 255);
        pnlBoxSearch.BorderStyle = BorderStyle.FixedSingle;
        pnlBoxSearch.Controls.Add(txtSearch);
        //
        // txtSearch
        //
        txtSearch.Name = "txtSearch";
        txtSearch.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtSearch.Location = new Point(10, 9);
        txtSearch.Size = new Size(450, 20);
        txtSearch.TabIndex = 0;
        txtSearch.BorderStyle = BorderStyle.None;
        txtSearch.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
        txtSearch.MaxLength = 120;
        txtSearch.PlaceholderText = "Tìm theo tên tệp hoặc nội dung mã…";
        txtSearch.UseSystemPasswordChar = false;
        txtSearch.TextChanged += Search;
        //
        // btnDetail
        //
        btnDetail.Name = "btnDetail";
        btnDetail.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnDetail.Location = new Point(598, 19);
        btnDetail.Size = new Size(158, 40);
        btnDetail.TabIndex = 1;
        btnDetail.BackColor = Color.FromArgb(39, 95, 223);
        btnDetail.ForeColor = Color.FromArgb(255, 255, 255);
        btnDetail.FlatStyle = FlatStyle.Flat;
        btnDetail.FlatAppearance.BorderSize = 0;
        btnDetail.FlatAppearance.BorderColor = Color.FromArgb(39, 95, 223);
        btnDetail.FlatAppearance.MouseOverBackColor = Color.FromArgb(33, 85, 206);
        btnDetail.FlatAppearance.MouseDownBackColor = Color.FromArgb(33, 85, 206);
        btnDetail.Cursor = Cursors.Hand;
        btnDetail.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
        btnDetail.Text = "Xem chi tiết";
        btnDetail.UseVisualStyleBackColor = false;
        btnDetail.Click += OpenSelected;
        //
        // btnDelete
        //
        btnDelete.Name = "btnDelete";
        btnDelete.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnDelete.Location = new Point(766, 19);
        btnDelete.Size = new Size(130, 40);
        btnDelete.TabIndex = 2;
        btnDelete.BackColor = Color.FromArgb(253, 236, 236);
        btnDelete.ForeColor = Color.FromArgb(164, 44, 58);
        btnDelete.FlatStyle = FlatStyle.Flat;
        btnDelete.FlatAppearance.BorderSize = 0;
        btnDelete.FlatAppearance.BorderColor = Color.FromArgb(253, 236, 236);
        btnDelete.FlatAppearance.MouseOverBackColor = Color.FromArgb(252, 221, 221);
        btnDelete.FlatAppearance.MouseDownBackColor = Color.FromArgb(252, 221, 221);
        btnDelete.Cursor = Cursors.Hand;
        btnDelete.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
        btnDelete.Text = "Xóa đã chọn";
        btnDelete.UseVisualStyleBackColor = false;
        btnDelete.Click += DeleteSelected;
        //
        // gridHistory
        //
        colFile.Name = "colFile";
        colFile.HeaderText = "Tên tệp";
        colFile.FillWeight = 34F;
        colFile.SortMode = DataGridViewColumnSortMode.NotSortable;
        colTime.Name = "colTime";
        colTime.HeaderText = "Thời gian";
        colTime.FillWeight = 29F;
        colTime.SortMode = DataGridViewColumnSortMode.NotSortable;
        colStatus.Name = "colStatus";
        colStatus.HeaderText = "Kết quả";
        colStatus.FillWeight = 21F;
        colStatus.SortMode = DataGridViewColumnSortMode.NotSortable;
        colNumber.Name = "colNumber";
        colNumber.HeaderText = "Mã kiểm tra";
        colNumber.FillWeight = 16F;
        colNumber.SortMode = DataGridViewColumnSortMode.NotSortable;
        gridHistory.Name = "gridHistory";
        gridHistory.Columns.AddRange(new DataGridViewColumn[] { colFile, colTime, colStatus, colNumber });
        gridHistory.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
        gridHistory.Location = new Point(19, 82);
        gridHistory.Size = new Size(877, 423);
        gridHistory.TabIndex = 3;
        gridHistory.AllowUserToAddRows = false;
        gridHistory.AllowUserToDeleteRows = false;
        gridHistory.AllowUserToResizeRows = false;
        gridHistory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        gridHistory.BackgroundColor = Color.FromArgb(255, 255, 255);
        gridHistory.BorderStyle = BorderStyle.None;
        gridHistory.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        gridHistory.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        gridHistory.ColumnHeadersHeight = 36;
        gridHistory.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        gridHistory.EnableHeadersVisualStyles = false;
        gridHistory.GridColor = Color.FromArgb(231, 236, 245);
        gridHistory.MultiSelect = false;
        gridHistory.ReadOnly = true;
        gridHistory.RowHeadersVisible = false;
        gridHistory.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        gridHistory.CellDoubleClick += HistoryDoubleClick;
        gridHistory.SelectionChanged += SelectionChanged;
        //
        // lblEmpty
        //
        lblEmpty.Name = "lblEmpty";
        lblEmpty.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblEmpty.Location = new Point(20, 140);
        lblEmpty.Size = new Size(876, 50);
        lblEmpty.TabIndex = 4;
        lblEmpty.AutoEllipsis = true;
        lblEmpty.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point);
        lblEmpty.ForeColor = Color.FromArgb(82, 101, 126);
        lblEmpty.Text = "Không tìm thấy kết quả.";
        lblEmpty.TextAlign = ContentAlignment.MiddleCenter;
        lblEmpty.UseMnemonic = false;
        lblEmpty.Visible = false;
        //
        // lblHint
        //
        lblHint.Name = "lblHint";
        lblHint.Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
        lblHint.Location = new Point(19, 519);
        lblHint.Size = new Size(877, 32);
        lblHint.TabIndex = 5;
        lblHint.AutoEllipsis = true;
        lblHint.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
        lblHint.ForeColor = Color.FromArgb(82, 101, 126);
        lblHint.Text = "Nhấp đúp vào một dòng để mở chi tiết.";
        lblHint.TextAlign = ContentAlignment.MiddleLeft;
        lblHint.UseMnemonic = false;
        //
        // pnlDetail
        //
        pnlDetail.Name = "pnlDetail";
        pnlDetail.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
        pnlDetail.Location = new Point(0, 0);
        pnlDetail.Size = new Size(980, 720);
        pnlDetail.TabIndex = 1;
        pnlDetail.BackColor = Color.FromArgb(243, 246, 251);
        pnlDetail.Visible = false;
        pnlDetail.Controls.Add(btnBack);
        pnlDetail.Controls.Add(lblWhen);
        pnlDetail.Controls.Add(lblFile);
        pnlDetail.Controls.Add(pnlDetailInput);
        pnlDetail.Controls.Add(pnlDetailOutput);
        pnlDetail.Controls.Add(pnlErrors);
        //
        // btnBack
        //
        btnBack.Name = "btnBack";
        btnBack.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        btnBack.Location = new Point(32, 23);
        btnBack.Size = new Size(152, 38);
        btnBack.TabIndex = 0;
        btnBack.BackColor = Color.FromArgb(255, 255, 255);
        btnBack.ForeColor = Color.FromArgb(23, 36, 61);
        btnBack.FlatStyle = FlatStyle.Flat;
        btnBack.FlatAppearance.BorderSize = 1;
        btnBack.FlatAppearance.BorderColor = Color.FromArgb(201, 211, 227);
        btnBack.FlatAppearance.MouseOverBackColor = Color.FromArgb(241, 245, 251);
        btnBack.FlatAppearance.MouseDownBackColor = Color.FromArgb(241, 245, 251);
        btnBack.Cursor = Cursors.Hand;
        btnBack.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
        btnBack.Text = "←  Lịch sử";
        btnBack.UseVisualStyleBackColor = false;
        btnBack.Click += BackToList;
        //
        // lblWhen
        //
        lblWhen.Name = "lblWhen";
        lblWhen.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblWhen.Location = new Point(218, 26);
        lblWhen.Size = new Size(728, 33);
        lblWhen.TabIndex = 1;
        lblWhen.AutoEllipsis = true;
        lblWhen.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
        lblWhen.ForeColor = Color.FromArgb(82, 101, 126);
        lblWhen.Text = "";
        lblWhen.TextAlign = ContentAlignment.MiddleRight;
        lblWhen.UseMnemonic = false;
        //
        // lblFile
        //
        lblFile.Name = "lblFile";
        lblFile.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblFile.Location = new Point(32, 77);
        lblFile.Size = new Size(916, 44);
        lblFile.TabIndex = 2;
        lblFile.AutoEllipsis = true;
        lblFile.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point);
        lblFile.ForeColor = Color.FromArgb(23, 36, 61);
        lblFile.Text = "Chi tiết lần kiểm tra";
        lblFile.TextAlign = ContentAlignment.MiddleLeft;
        lblFile.UseMnemonic = false;
        //
        // pnlDetailInput
        //
        pnlDetailInput.Name = "pnlDetailInput";
        pnlDetailInput.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
        pnlDetailInput.Location = new Point(32, 139);
        pnlDetailInput.Size = new Size(449, 315);
        pnlDetailInput.TabIndex = 3;
        pnlDetailInput.BackColor = Color.FromArgb(255, 255, 255);
        pnlDetailInput.Controls.Add(lblDetailInput);
        pnlDetailInput.Controls.Add(lblOriginal);
        pnlDetailInput.Controls.Add(lnDetailInput);
        pnlDetailInput.Controls.Add(txtOld);
        //
        // lblDetailInput
        //
        lblDetailInput.Name = "lblDetailInput";
        lblDetailInput.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblDetailInput.Location = new Point(16, 9);
        lblDetailInput.Size = new Size(214, 34);
        lblDetailInput.TabIndex = 0;
        lblDetailInput.AutoEllipsis = true;
        lblDetailInput.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
        lblDetailInput.ForeColor = Color.FromArgb(23, 36, 61);
        lblDetailInput.Text = "Mã nguồn gốc";
        lblDetailInput.TextAlign = ContentAlignment.MiddleLeft;
        lblDetailInput.UseMnemonic = false;
        //
        // lblOriginal
        //
        lblOriginal.Name = "lblOriginal";
        lblOriginal.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblOriginal.Location = new Point(253, 10);
        lblOriginal.Size = new Size(177, 30);
        lblOriginal.TabIndex = 1;
        lblOriginal.AutoEllipsis = true;
        lblOriginal.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
        lblOriginal.ForeColor = Color.FromArgb(82, 101, 126);
        lblOriginal.Text = "Chỉ đọc";
        lblOriginal.TextAlign = ContentAlignment.MiddleRight;
        lblOriginal.UseMnemonic = false;
        //
        // lnDetailInput
        //
        lnDetailInput.Name = "lnDetailInput";
        lnDetailInput.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lnDetailInput.Location = new Point(0, 51);
        lnDetailInput.Size = new Size(449, 1);
        lnDetailInput.TabIndex = 2;
        lnDetailInput.BackColor = Color.FromArgb(223, 230, 241);
        //
        // txtOld
        //
        txtOld.Name = "txtOld";
        txtOld.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
        txtOld.Location = new Point(15, 63);
        txtOld.Size = new Size(419, 239);
        txtOld.TabIndex = 3;
        txtOld.BackColor = Color.FromArgb(247, 249, 253);
        txtOld.BorderStyle = BorderStyle.None;
        txtOld.DetectUrls = false;
        txtOld.Font = new Font("Consolas", 11F, FontStyle.Regular, GraphicsUnit.Point);
        txtOld.ForeColor = Color.FromArgb(23, 54, 91);
        txtOld.ReadOnly = true;
        txtOld.WordWrap = false;
        txtOld.MaxLength = 0;
        txtOld.AcceptsTab = false;
        txtOld.ScrollBars = RichTextBoxScrollBars.Both;
        //
        // pnlDetailOutput
        //
        pnlDetailOutput.Name = "pnlDetailOutput";
        pnlDetailOutput.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
        pnlDetailOutput.Location = new Point(499, 139);
        pnlDetailOutput.Size = new Size(449, 315);
        pnlDetailOutput.TabIndex = 4;
        pnlDetailOutput.BackColor = Color.FromArgb(255, 255, 255);
        pnlDetailOutput.Controls.Add(lblDetailOutput);
        pnlDetailOutput.Controls.Add(btnCopyDetail);
        pnlDetailOutput.Controls.Add(lnDetailOutput);
        pnlDetailOutput.Controls.Add(txtNew);
        //
        // lblDetailOutput
        //
        lblDetailOutput.Name = "lblDetailOutput";
        lblDetailOutput.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblDetailOutput.Location = new Point(16, 9);
        lblDetailOutput.Size = new Size(214, 34);
        lblDetailOutput.TabIndex = 0;
        lblDetailOutput.AutoEllipsis = true;
        lblDetailOutput.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
        lblDetailOutput.ForeColor = Color.FromArgb(23, 36, 61);
        lblDetailOutput.Text = "Mã đề xuất";
        lblDetailOutput.TextAlign = ContentAlignment.MiddleLeft;
        lblDetailOutput.UseMnemonic = false;
        //
        // btnCopyDetail
        //
        btnCopyDetail.Name = "btnCopyDetail";
        btnCopyDetail.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnCopyDetail.Location = new Point(317, 8);
        btnCopyDetail.Size = new Size(116, 35);
        btnCopyDetail.TabIndex = 1;
        btnCopyDetail.BackColor = Color.FromArgb(232, 239, 255);
        btnCopyDetail.ForeColor = Color.FromArgb(33, 85, 206);
        btnCopyDetail.FlatStyle = FlatStyle.Flat;
        btnCopyDetail.FlatAppearance.BorderSize = 0;
        btnCopyDetail.FlatAppearance.BorderColor = Color.FromArgb(232, 239, 255);
        btnCopyDetail.FlatAppearance.MouseOverBackColor = Color.FromArgb(220, 231, 255);
        btnCopyDetail.FlatAppearance.MouseDownBackColor = Color.FromArgb(220, 231, 255);
        btnCopyDetail.Cursor = Cursors.Hand;
        btnCopyDetail.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
        btnCopyDetail.Text = "Sao chép";
        btnCopyDetail.UseVisualStyleBackColor = false;
        btnCopyDetail.Click += CopyFixed;
        //
        // lnDetailOutput
        //
        lnDetailOutput.Name = "lnDetailOutput";
        lnDetailOutput.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lnDetailOutput.Location = new Point(0, 51);
        lnDetailOutput.Size = new Size(449, 1);
        lnDetailOutput.TabIndex = 2;
        lnDetailOutput.BackColor = Color.FromArgb(223, 230, 241);
        //
        // txtNew
        //
        txtNew.Name = "txtNew";
        txtNew.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
        txtNew.Location = new Point(15, 63);
        txtNew.Size = new Size(419, 239);
        txtNew.TabIndex = 3;
        txtNew.BackColor = Color.FromArgb(247, 249, 253);
        txtNew.BorderStyle = BorderStyle.None;
        txtNew.DetectUrls = false;
        txtNew.Font = new Font("Consolas", 11F, FontStyle.Regular, GraphicsUnit.Point);
        txtNew.ForeColor = Color.FromArgb(23, 54, 91);
        txtNew.ReadOnly = true;
        txtNew.WordWrap = false;
        txtNew.MaxLength = 0;
        txtNew.AcceptsTab = false;
        txtNew.ScrollBars = RichTextBoxScrollBars.Both;
        //
        // pnlErrors
        //
        pnlErrors.Name = "pnlErrors";
        pnlErrors.Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
        pnlErrors.Location = new Point(32, 472);
        pnlErrors.Size = new Size(916, 220);
        pnlErrors.TabIndex = 5;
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
        // FrmHistory
        //
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(980, 720);
        BackColor = Color.FromArgb(243, 246, 251);
        Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
        ForeColor = Color.FromArgb(23, 36, 61);
        Name = "FrmHistory";
        Text = "Lịch sử kiểm tra";
        ShowIcon = false;
        FormBorderStyle = FormBorderStyle.None;
        ShowInTaskbar = false;
        Controls.Add(pnlList);
        Controls.Add(pnlDetail);
        ((System.ComponentModel.ISupportInitialize)gridErrors).EndInit();
        pnlErrors.ResumeLayout(false);
        pnlErrors.PerformLayout();
        pnlDetailOutput.ResumeLayout(false);
        pnlDetailOutput.PerformLayout();
        pnlDetailInput.ResumeLayout(false);
        pnlDetailInput.PerformLayout();
        pnlDetail.ResumeLayout(false);
        pnlDetail.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)gridHistory).EndInit();
        pnlBoxSearch.ResumeLayout(false);
        pnlBoxSearch.PerformLayout();
        pnlTable.ResumeLayout(false);
        pnlTable.PerformLayout();
        pnlList.ResumeLayout(false);
        pnlList.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Panel pnlList = null!;
    private Label lblTitle = null!;
    private Label lblCount = null!;
    private Panel pnlTable = null!;
    private Panel pnlBoxSearch = null!;
    private TextBox txtSearch = null!;
    private Button btnDetail = null!;
    private Button btnDelete = null!;
    private DataGridView gridHistory = null!;
    private DataGridViewTextBoxColumn colFile = null!;
    private DataGridViewTextBoxColumn colTime = null!;
    private DataGridViewTextBoxColumn colStatus = null!;
    private DataGridViewTextBoxColumn colNumber = null!;
    private Label lblEmpty = null!;
    private Label lblHint = null!;
    private Panel pnlDetail = null!;
    private Button btnBack = null!;
    private Label lblWhen = null!;
    private Label lblFile = null!;
    private Panel pnlDetailInput = null!;
    private Label lblDetailInput = null!;
    private Label lblOriginal = null!;
    private Panel lnDetailInput = null!;
    private RichTextBox txtOld = null!;
    private Panel pnlDetailOutput = null!;
    private Label lblDetailOutput = null!;
    private Button btnCopyDetail = null!;
    private Panel lnDetailOutput = null!;
    private RichTextBox txtNew = null!;
    private Panel pnlErrors = null!;
    private Label lblErrors = null!;
    private DataGridView gridErrors = null!;
    private DataGridViewTextBoxColumn colLine = null!;
    private DataGridViewTextBoxColumn colProblem = null!;
    private DataGridViewTextBoxColumn colCause = null!;
    private DataGridViewTextBoxColumn colFix = null!;
}
