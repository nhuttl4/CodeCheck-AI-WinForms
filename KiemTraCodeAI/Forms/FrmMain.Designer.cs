#nullable enable
namespace KiemTraCodeAI.Forms;

partial class FrmMain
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
        pnlMenu = new Panel();
        lblMark = new Label();
        lblBrand = new Label();
        lblProduct = new Label();
        lnMenu = new Panel();
        lblNav = new Label();
        btnHome = new Button();
        btnAnalysis = new Button();
        btnHistory = new Button();
        btnConfig = new Button();
        lnUser = new Panel();
        lblAccount = new Label();
        lblUsername = new Label();
        btnLogout = new Button();
        pnlViewport = new Panel();
        pnlWorkspace = new Panel();
        pnlHome = new Panel();
        lblHomeTitle = new Label();
        lblHello = new Label();
        lblMode = new Label();
        pnlWelcome = new Panel();
        lblHeroTitle = new Label();
        lblHeroDesc = new Label();
        btnStart = new Button();
        btnSettings = new Button();
        pnlPreview = new Panel();
        lblHow = new Label();
        lnPreview = new Panel();
        lblLocal = new Label();
        lblAI = new Label();
        pnlRecent = new Panel();
        lblRecent = new Label();
        btnSeeAll = new Button();
        lblCount = new Label();
        gridRecent = new DataGridView();
        colFile = new DataGridViewTextBoxColumn();
        colTime = new DataGridViewTextBoxColumn();
        colStatus = new DataGridViewTextBoxColumn();
        colNumber = new DataGridViewTextBoxColumn();
        lblNoRecent = new Label();
        pnlConfig = new Panel();
        lblConfigTitle = new Label();
        lblConfigNote = new Label();
        pnlConfigBox = new Panel();
        lblConfigBox = new Label();
        lblCommand = new Label();
        pnlBoxCommand = new Panel();
        txtCommand = new TextBox();
        btnCopyCommand = new Button();
        btnDefault = new Button();
        lblModel = new Label();
        pnlBoxModel = new Panel();
        txtModel = new TextBox();
        lblEndpoint = new Label();
        lblEndpointValue = new Label();
        lnConfig = new Panel();
        btnTest = new Button();
        btnRefresh = new Button();
        btnSave = new Button();
        lblTest = new Label();
        pnlMenu.SuspendLayout();
        pnlViewport.SuspendLayout();
        pnlWorkspace.SuspendLayout();
        pnlHome.SuspendLayout();
        pnlWelcome.SuspendLayout();
        pnlPreview.SuspendLayout();
        pnlRecent.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)gridRecent).BeginInit();
        pnlConfig.SuspendLayout();
        pnlConfigBox.SuspendLayout();
        pnlBoxCommand.SuspendLayout();
        pnlBoxModel.SuspendLayout();
        SuspendLayout();
        //
        // pnlMenu
        //
        pnlMenu.Name = "pnlMenu";
        pnlMenu.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Bottom;
        pnlMenu.Location = new Point(0, 0);
        pnlMenu.Size = new Size(220, 720);
        pnlMenu.TabIndex = 0;
        pnlMenu.BackColor = Color.FromArgb(19, 36, 71);
        pnlMenu.Controls.Add(lblMark);
        pnlMenu.Controls.Add(lblBrand);
        pnlMenu.Controls.Add(lblProduct);
        pnlMenu.Controls.Add(lnMenu);
        pnlMenu.Controls.Add(lblNav);
        pnlMenu.Controls.Add(btnHome);
        pnlMenu.Controls.Add(btnAnalysis);
        pnlMenu.Controls.Add(btnHistory);
        pnlMenu.Controls.Add(btnConfig);
        pnlMenu.Controls.Add(lnUser);
        pnlMenu.Controls.Add(lblAccount);
        pnlMenu.Controls.Add(lblUsername);
        pnlMenu.Controls.Add(btnLogout);
        //
        // lblMark
        //
        lblMark.Name = "lblMark";
        lblMark.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblMark.Location = new Point(22, 26);
        lblMark.Size = new Size(49, 46);
        lblMark.TabIndex = 0;
        lblMark.AutoEllipsis = true;
        lblMark.Font = new Font("Segoe UI", 13F, FontStyle.Bold, GraphicsUnit.Point);
        lblMark.ForeColor = Color.FromArgb(255, 255, 255);
        lblMark.Text = "</>";
        lblMark.TextAlign = ContentAlignment.MiddleCenter;
        lblMark.UseMnemonic = false;
        lblMark.BackColor = Color.FromArgb(39, 95, 223);
        //
        // lblBrand
        //
        lblBrand.Name = "lblBrand";
        lblBrand.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblBrand.Location = new Point(82, 23);
        lblBrand.Size = new Size(136, 30);
        lblBrand.TabIndex = 1;
        lblBrand.AutoEllipsis = true;
        lblBrand.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point);
        lblBrand.ForeColor = Color.FromArgb(255, 255, 255);
        lblBrand.Text = "CodeCheck";
        lblBrand.TextAlign = ContentAlignment.MiddleLeft;
        lblBrand.UseMnemonic = false;
        //
        // lblProduct
        //
        lblProduct.Name = "lblProduct";
        lblProduct.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblProduct.Location = new Point(83, 54);
        lblProduct.Size = new Size(134, 24);
        lblProduct.TabIndex = 2;
        lblProduct.AutoEllipsis = true;
        lblProduct.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold, GraphicsUnit.Point);
        lblProduct.ForeColor = Color.FromArgb(159, 184, 227);
        lblProduct.Text = "ĐA NGÔN NGỮ";
        lblProduct.TextAlign = ContentAlignment.MiddleLeft;
        lblProduct.UseMnemonic = false;
        //
        // lnMenu
        //
        lnMenu.Name = "lnMenu";
        lnMenu.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lnMenu.Location = new Point(20, 96);
        lnMenu.Size = new Size(180, 1);
        lnMenu.TabIndex = 3;
        lnMenu.BackColor = Color.FromArgb(48, 69, 101);
        //
        // lblNav
        //
        lblNav.Name = "lblNav";
        lblNav.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblNav.Location = new Point(24, 114);
        lblNav.Size = new Size(175, 22);
        lblNav.TabIndex = 4;
        lblNav.AutoEllipsis = true;
        lblNav.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold, GraphicsUnit.Point);
        lblNav.ForeColor = Color.FromArgb(153, 177, 214);
        lblNav.Text = "KHÔNG GIAN LÀM VIỆC";
        lblNav.TextAlign = ContentAlignment.MiddleLeft;
        lblNav.UseMnemonic = false;
        //
        // btnHome
        //
        btnHome.Name = "btnHome";
        btnHome.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        btnHome.Location = new Point(13, 151);
        btnHome.Size = new Size(194, 47);
        btnHome.TabIndex = 5;
        btnHome.BackColor = Color.FromArgb(19, 36, 71);
        btnHome.ForeColor = Color.FromArgb(212, 222, 243);
        btnHome.FlatStyle = FlatStyle.Flat;
        btnHome.FlatAppearance.BorderSize = 0;
        btnHome.FlatAppearance.BorderColor = Color.FromArgb(19, 36, 71);
        btnHome.FlatAppearance.MouseOverBackColor = Color.FromArgb(33, 57, 99);
        btnHome.FlatAppearance.MouseDownBackColor = Color.FromArgb(33, 57, 99);
        btnHome.Cursor = Cursors.Hand;
        btnHome.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold, GraphicsUnit.Point);
        btnHome.Text = "Trang chủ";
        btnHome.UseVisualStyleBackColor = false;
        btnHome.TextAlign = ContentAlignment.MiddleLeft;
        btnHome.Padding = new Padding(44, 0, 0, 0);
        btnHome.Click += OpenHome;
        //
        // btnAnalysis
        //
        btnAnalysis.Name = "btnAnalysis";
        btnAnalysis.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        btnAnalysis.Location = new Point(13, 206);
        btnAnalysis.Size = new Size(194, 47);
        btnAnalysis.TabIndex = 6;
        btnAnalysis.BackColor = Color.FromArgb(19, 36, 71);
        btnAnalysis.ForeColor = Color.FromArgb(212, 222, 243);
        btnAnalysis.FlatStyle = FlatStyle.Flat;
        btnAnalysis.FlatAppearance.BorderSize = 0;
        btnAnalysis.FlatAppearance.BorderColor = Color.FromArgb(19, 36, 71);
        btnAnalysis.FlatAppearance.MouseOverBackColor = Color.FromArgb(33, 57, 99);
        btnAnalysis.FlatAppearance.MouseDownBackColor = Color.FromArgb(33, 57, 99);
        btnAnalysis.Cursor = Cursors.Hand;
        btnAnalysis.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold, GraphicsUnit.Point);
        btnAnalysis.Text = "Kiểm tra mã";
        btnAnalysis.UseVisualStyleBackColor = false;
        btnAnalysis.TextAlign = ContentAlignment.MiddleLeft;
        btnAnalysis.Padding = new Padding(44, 0, 0, 0);
        btnAnalysis.Click += OpenAnalysis;
        //
        // btnHistory
        //
        btnHistory.Name = "btnHistory";
        btnHistory.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        btnHistory.Location = new Point(13, 261);
        btnHistory.Size = new Size(194, 47);
        btnHistory.TabIndex = 7;
        btnHistory.BackColor = Color.FromArgb(19, 36, 71);
        btnHistory.ForeColor = Color.FromArgb(212, 222, 243);
        btnHistory.FlatStyle = FlatStyle.Flat;
        btnHistory.FlatAppearance.BorderSize = 0;
        btnHistory.FlatAppearance.BorderColor = Color.FromArgb(19, 36, 71);
        btnHistory.FlatAppearance.MouseOverBackColor = Color.FromArgb(33, 57, 99);
        btnHistory.FlatAppearance.MouseDownBackColor = Color.FromArgb(33, 57, 99);
        btnHistory.Cursor = Cursors.Hand;
        btnHistory.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold, GraphicsUnit.Point);
        btnHistory.Text = "Lịch sử";
        btnHistory.UseVisualStyleBackColor = false;
        btnHistory.TextAlign = ContentAlignment.MiddleLeft;
        btnHistory.Padding = new Padding(44, 0, 0, 0);
        btnHistory.Click += OpenHistory;
        //
        // btnConfig
        //
        btnConfig.Name = "btnConfig";
        btnConfig.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        btnConfig.Location = new Point(13, 316);
        btnConfig.Size = new Size(194, 47);
        btnConfig.TabIndex = 8;
        btnConfig.BackColor = Color.FromArgb(19, 36, 71);
        btnConfig.ForeColor = Color.FromArgb(212, 222, 243);
        btnConfig.FlatStyle = FlatStyle.Flat;
        btnConfig.FlatAppearance.BorderSize = 0;
        btnConfig.FlatAppearance.BorderColor = Color.FromArgb(19, 36, 71);
        btnConfig.FlatAppearance.MouseOverBackColor = Color.FromArgb(33, 57, 99);
        btnConfig.FlatAppearance.MouseDownBackColor = Color.FromArgb(33, 57, 99);
        btnConfig.Cursor = Cursors.Hand;
        btnConfig.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold, GraphicsUnit.Point);
        btnConfig.Text = "Cấu hình AI";
        btnConfig.UseVisualStyleBackColor = false;
        btnConfig.TextAlign = ContentAlignment.MiddleLeft;
        btnConfig.Padding = new Padding(44, 0, 0, 0);
        btnConfig.Click += OpenConfig;
        //
        // lnUser
        //
        lnUser.Name = "lnUser";
        lnUser.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
        lnUser.Location = new Point(20, 564);
        lnUser.Size = new Size(180, 1);
        lnUser.TabIndex = 9;
        lnUser.BackColor = Color.FromArgb(48, 69, 101);
        //
        // lblAccount
        //
        lblAccount.Name = "lblAccount";
        lblAccount.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
        lblAccount.Location = new Point(24, 581);
        lblAccount.Size = new Size(174, 24);
        lblAccount.TabIndex = 10;
        lblAccount.AutoEllipsis = true;
        lblAccount.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold, GraphicsUnit.Point);
        lblAccount.ForeColor = Color.FromArgb(153, 177, 214);
        lblAccount.Text = "ĐANG ĐĂNG NHẬP";
        lblAccount.TextAlign = ContentAlignment.MiddleLeft;
        lblAccount.UseMnemonic = false;
        //
        // lblUsername
        //
        lblUsername.Name = "lblUsername";
        lblUsername.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
        lblUsername.Location = new Point(23, 606);
        lblUsername.Size = new Size(178, 31);
        lblUsername.TabIndex = 11;
        lblUsername.AutoEllipsis = true;
        lblUsername.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point);
        lblUsername.ForeColor = Color.FromArgb(255, 255, 255);
        lblUsername.Text = "CodeCheck1";
        lblUsername.TextAlign = ContentAlignment.MiddleLeft;
        lblUsername.UseMnemonic = false;
        //
        // btnLogout
        //
        btnLogout.Name = "btnLogout";
        btnLogout.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
        btnLogout.Location = new Point(13, 650);
        btnLogout.Size = new Size(194, 46);
        btnLogout.TabIndex = 12;
        btnLogout.BackColor = Color.FromArgb(19, 36, 71);
        btnLogout.ForeColor = Color.FromArgb(212, 222, 243);
        btnLogout.FlatStyle = FlatStyle.Flat;
        btnLogout.FlatAppearance.BorderSize = 0;
        btnLogout.FlatAppearance.BorderColor = Color.FromArgb(19, 36, 71);
        btnLogout.FlatAppearance.MouseOverBackColor = Color.FromArgb(33, 57, 99);
        btnLogout.FlatAppearance.MouseDownBackColor = Color.FromArgb(33, 57, 99);
        btnLogout.Cursor = Cursors.Hand;
        btnLogout.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold, GraphicsUnit.Point);
        btnLogout.Text = "Đăng xuất";
        btnLogout.UseVisualStyleBackColor = false;
        btnLogout.TextAlign = ContentAlignment.MiddleLeft;
        btnLogout.Padding = new Padding(44, 0, 0, 0);
        btnLogout.Click += Logout;
        //
        // pnlViewport
        //
        pnlViewport.Name = "pnlViewport";
        pnlViewport.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
        pnlViewport.Location = new Point(220, 0);
        pnlViewport.Size = new Size(980, 720);
        pnlViewport.TabIndex = 1;
        pnlViewport.BackColor = Color.FromArgb(243, 246, 251);
        pnlViewport.AutoScroll = true;
        pnlViewport.AutoScrollMinSize = new Size(824, 580);
        pnlViewport.Controls.Add(pnlWorkspace);
        //
        // pnlWorkspace
        //
        pnlWorkspace.Name = "pnlWorkspace";
        pnlWorkspace.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        pnlWorkspace.Location = new Point(0, 0);
        pnlWorkspace.Size = new Size(980, 720);
        pnlWorkspace.TabIndex = 0;
        pnlWorkspace.BackColor = Color.FromArgb(243, 246, 251);
        pnlWorkspace.MinimumSize = new Size(824, 580);
        pnlWorkspace.Controls.Add(pnlHome);
        pnlWorkspace.Controls.Add(pnlConfig);
        //
        // pnlHome
        //
        pnlHome.Name = "pnlHome";
        pnlHome.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
        pnlHome.Location = new Point(0, 0);
        pnlHome.Size = new Size(980, 720);
        pnlHome.TabIndex = 0;
        pnlHome.BackColor = Color.FromArgb(243, 246, 251);
        pnlHome.Controls.Add(lblHomeTitle);
        pnlHome.Controls.Add(lblHello);
        pnlHome.Controls.Add(lblMode);
        pnlHome.Controls.Add(pnlWelcome);
        pnlHome.Controls.Add(pnlRecent);
        //
        // lblHomeTitle
        //
        lblHomeTitle.Name = "lblHomeTitle";
        lblHomeTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblHomeTitle.Location = new Point(32, 23);
        lblHomeTitle.Size = new Size(644, 43);
        lblHomeTitle.TabIndex = 0;
        lblHomeTitle.AutoEllipsis = true;
        lblHomeTitle.Font = new Font("Segoe UI", 21F, FontStyle.Bold, GraphicsUnit.Point);
        lblHomeTitle.ForeColor = Color.FromArgb(23, 36, 61);
        lblHomeTitle.Text = "Trang chủ";
        lblHomeTitle.TextAlign = ContentAlignment.MiddleLeft;
        lblHomeTitle.UseMnemonic = false;
        //
        // lblHello
        //
        lblHello.Name = "lblHello";
        lblHello.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblHello.Location = new Point(33, 66);
        lblHello.Size = new Size(680, 28);
        lblHello.TabIndex = 1;
        lblHello.AutoEllipsis = true;
        lblHello.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point);
        lblHello.ForeColor = Color.FromArgb(82, 101, 126);
        lblHello.Text = "Xin chào, CodeCheck1";
        lblHello.TextAlign = ContentAlignment.MiddleLeft;
        lblHello.UseMnemonic = false;
        //
        // lblMode
        //
        lblMode.Name = "lblMode";
        lblMode.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblMode.Location = new Point(788, 34);
        lblMode.Size = new Size(160, 33);
        lblMode.TabIndex = 2;
        lblMode.AutoEllipsis = true;
        lblMode.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
        lblMode.ForeColor = Color.FromArgb(20, 106, 89);
        lblMode.Text = "ĐA NGÔN NGỮ";
        lblMode.TextAlign = ContentAlignment.MiddleCenter;
        lblMode.UseMnemonic = false;
        lblMode.BackColor = Color.FromArgb(221, 243, 236);
        //
        // pnlWelcome
        //
        pnlWelcome.Name = "pnlWelcome";
        pnlWelcome.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        pnlWelcome.Location = new Point(32, 113);
        pnlWelcome.Size = new Size(916, 187);
        pnlWelcome.TabIndex = 3;
        pnlWelcome.BackColor = Color.FromArgb(32, 74, 179);
        pnlWelcome.Controls.Add(lblHeroTitle);
        pnlWelcome.Controls.Add(lblHeroDesc);
        pnlWelcome.Controls.Add(btnStart);
        pnlWelcome.Controls.Add(btnSettings);
        pnlWelcome.Controls.Add(pnlPreview);
        //
        // lblHeroTitle
        //
        lblHeroTitle.Name = "lblHeroTitle";
        lblHeroTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblHeroTitle.Location = new Point(25, 19);
        lblHeroTitle.Size = new Size(560, 41);
        lblHeroTitle.TabIndex = 0;
        lblHeroTitle.AutoEllipsis = true;
        lblHeroTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point);
        lblHeroTitle.ForeColor = Color.FromArgb(255, 255, 255);
        lblHeroTitle.Text = "Kiểm tra mã nguồn";
        lblHeroTitle.TextAlign = ContentAlignment.MiddleLeft;
        lblHeroTitle.UseMnemonic = false;
        //
        // lblHeroDesc
        //
        lblHeroDesc.Name = "lblHeroDesc";
        lblHeroDesc.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblHeroDesc.Location = new Point(26, 62);
        lblHeroDesc.Size = new Size(559, 33);
        lblHeroDesc.TabIndex = 1;
        lblHeroDesc.AutoEllipsis = true;
        lblHeroDesc.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
        lblHeroDesc.ForeColor = Color.FromArgb(228, 238, 255);
        lblHeroDesc.Text = "Dán mã hoặc mở tệp để kiểm tra cú pháp.";
        lblHeroDesc.TextAlign = ContentAlignment.MiddleLeft;
        lblHeroDesc.UseMnemonic = false;
        //
        // btnStart
        //
        btnStart.Name = "btnStart";
        btnStart.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        btnStart.Location = new Point(27, 116);
        btnStart.Size = new Size(150, 44);
        btnStart.TabIndex = 2;
        btnStart.BackColor = Color.FromArgb(255, 255, 255);
        btnStart.ForeColor = Color.FromArgb(33, 85, 206);
        btnStart.FlatStyle = FlatStyle.Flat;
        btnStart.FlatAppearance.BorderSize = 0;
        btnStart.FlatAppearance.BorderColor = Color.FromArgb(255, 255, 255);
        btnStart.FlatAppearance.MouseOverBackColor = Color.FromArgb(232, 239, 255);
        btnStart.FlatAppearance.MouseDownBackColor = Color.FromArgb(232, 239, 255);
        btnStart.Cursor = Cursors.Hand;
        btnStart.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
        btnStart.Text = "Kiểm tra mã";
        btnStart.UseVisualStyleBackColor = false;
        btnStart.Click += OpenAnalysis;
        //
        // btnSettings
        //
        btnSettings.Name = "btnSettings";
        btnSettings.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        btnSettings.Location = new Point(189, 116);
        btnSettings.Size = new Size(150, 44);
        btnSettings.TabIndex = 3;
        btnSettings.BackColor = Color.FromArgb(232, 239, 255);
        btnSettings.ForeColor = Color.FromArgb(33, 85, 206);
        btnSettings.FlatStyle = FlatStyle.Flat;
        btnSettings.FlatAppearance.BorderSize = 0;
        btnSettings.FlatAppearance.BorderColor = Color.FromArgb(232, 239, 255);
        btnSettings.FlatAppearance.MouseOverBackColor = Color.FromArgb(220, 231, 255);
        btnSettings.FlatAppearance.MouseDownBackColor = Color.FromArgb(220, 231, 255);
        btnSettings.Cursor = Cursors.Hand;
        btnSettings.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
        btnSettings.Text = "Cấu hình AI";
        btnSettings.UseVisualStyleBackColor = false;
        btnSettings.Click += OpenConfig;
        //
        // pnlPreview
        //
        pnlPreview.Name = "pnlPreview";
        pnlPreview.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        pnlPreview.Location = new Point(608, 21);
        pnlPreview.Size = new Size(284, 145);
        pnlPreview.TabIndex = 4;
        pnlPreview.BackColor = Color.FromArgb(22, 55, 137);
        pnlPreview.Controls.Add(lblHow);
        pnlPreview.Controls.Add(lnPreview);
        pnlPreview.Controls.Add(lblLocal);
        pnlPreview.Controls.Add(lblAI);
        //
        // lblHow
        //
        lblHow.Name = "lblHow";
        lblHow.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblHow.Location = new Point(17, 9);
        lblHow.Size = new Size(250, 26);
        lblHow.TabIndex = 0;
        lblHow.AutoEllipsis = true;
        lblHow.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
        lblHow.ForeColor = Color.FromArgb(187, 212, 255);
        lblHow.Text = "CÁCH KIỂM TRA";
        lblHow.TextAlign = ContentAlignment.MiddleLeft;
        lblHow.UseMnemonic = false;
        //
        // lnPreview
        //
        lnPreview.Name = "lnPreview";
        lnPreview.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lnPreview.Location = new Point(17, 40);
        lnPreview.Size = new Size(248, 1);
        lnPreview.TabIndex = 1;
        lnPreview.BackColor = Color.FromArgb(52, 86, 167);
        //
        // lblLocal
        //
        lblLocal.Name = "lblLocal";
        lblLocal.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblLocal.Location = new Point(16, 52);
        lblLocal.Size = new Size(251, 30);
        lblLocal.TabIndex = 2;
        lblLocal.AutoEllipsis = true;
        lblLocal.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
        lblLocal.ForeColor = Color.FromArgb(255, 255, 255);
        lblLocal.Text = "Cục bộ  •  Kiểm tra cú pháp";
        lblLocal.TextAlign = ContentAlignment.MiddleLeft;
        lblLocal.UseMnemonic = false;
        //
        // lblAI
        //
        lblAI.Name = "lblAI";
        lblAI.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblAI.Location = new Point(16, 86);
        lblAI.Size = new Size(251, 44);
        lblAI.TabIndex = 3;
        lblAI.AutoEllipsis = true;
        lblAI.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
        lblAI.ForeColor = Color.FromArgb(219, 231, 255);
        lblAI.Text = "Ollama  •  AI chạy trên máy, không cần khóa.";
        lblAI.TextAlign = ContentAlignment.MiddleLeft;
        lblAI.UseMnemonic = false;
        //
        // pnlRecent
        //
        pnlRecent.Name = "pnlRecent";
        pnlRecent.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
        pnlRecent.Location = new Point(32, 322);
        pnlRecent.Size = new Size(916, 368);
        pnlRecent.TabIndex = 4;
        pnlRecent.BackColor = Color.FromArgb(255, 255, 255);
        pnlRecent.Controls.Add(lblRecent);
        pnlRecent.Controls.Add(btnSeeAll);
        pnlRecent.Controls.Add(lblCount);
        pnlRecent.Controls.Add(gridRecent);
        pnlRecent.Controls.Add(lblNoRecent);
        //
        // lblRecent
        //
        lblRecent.Name = "lblRecent";
        lblRecent.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblRecent.Location = new Point(20, 12);
        lblRecent.Size = new Size(446, 37);
        lblRecent.TabIndex = 0;
        lblRecent.AutoEllipsis = true;
        lblRecent.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point);
        lblRecent.ForeColor = Color.FromArgb(23, 36, 61);
        lblRecent.Text = "Lần kiểm tra gần đây";
        lblRecent.TextAlign = ContentAlignment.MiddleLeft;
        lblRecent.UseMnemonic = false;
        //
        // btnSeeAll
        //
        btnSeeAll.Name = "btnSeeAll";
        btnSeeAll.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnSeeAll.Location = new Point(744, 11);
        btnSeeAll.Size = new Size(151, 38);
        btnSeeAll.TabIndex = 1;
        btnSeeAll.BackColor = Color.FromArgb(255, 255, 255);
        btnSeeAll.ForeColor = Color.FromArgb(33, 85, 206);
        btnSeeAll.FlatStyle = FlatStyle.Flat;
        btnSeeAll.FlatAppearance.BorderSize = 0;
        btnSeeAll.FlatAppearance.BorderColor = Color.FromArgb(255, 255, 255);
        btnSeeAll.FlatAppearance.MouseOverBackColor = Color.FromArgb(241, 245, 255);
        btnSeeAll.FlatAppearance.MouseDownBackColor = Color.FromArgb(241, 245, 255);
        btnSeeAll.Cursor = Cursors.Hand;
        btnSeeAll.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
        btnSeeAll.Text = "Xem tất cả  →";
        btnSeeAll.UseVisualStyleBackColor = false;
        btnSeeAll.Click += OpenHistory;
        //
        // lblCount
        //
        lblCount.Name = "lblCount";
        lblCount.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblCount.Location = new Point(21, 50);
        lblCount.Size = new Size(750, 27);
        lblCount.TabIndex = 2;
        lblCount.AutoEllipsis = true;
        lblCount.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
        lblCount.ForeColor = Color.FromArgb(82, 101, 126);
        lblCount.Text = "Lịch sử của tài khoản hiện tại";
        lblCount.TextAlign = ContentAlignment.MiddleLeft;
        lblCount.UseMnemonic = false;
        //
        // gridRecent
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
        gridRecent.Name = "gridRecent";
        gridRecent.Columns.AddRange(new DataGridViewColumn[] { colFile, colTime, colStatus, colNumber });
        gridRecent.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
        gridRecent.Location = new Point(20, 91);
        gridRecent.Size = new Size(876, 252);
        gridRecent.TabIndex = 3;
        gridRecent.AllowUserToAddRows = false;
        gridRecent.AllowUserToDeleteRows = false;
        gridRecent.AllowUserToResizeRows = false;
        gridRecent.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        gridRecent.BackgroundColor = Color.FromArgb(255, 255, 255);
        gridRecent.BorderStyle = BorderStyle.None;
        gridRecent.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        gridRecent.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        gridRecent.ColumnHeadersHeight = 36;
        gridRecent.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        gridRecent.EnableHeadersVisualStyles = false;
        gridRecent.GridColor = Color.FromArgb(231, 236, 245);
        gridRecent.MultiSelect = false;
        gridRecent.ReadOnly = true;
        gridRecent.RowHeadersVisible = false;
        gridRecent.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        gridRecent.CellDoubleClick += RecentDoubleClick;
        //
        // lblNoRecent
        //
        lblNoRecent.Name = "lblNoRecent";
        lblNoRecent.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblNoRecent.Location = new Point(20, 133);
        lblNoRecent.Size = new Size(876, 50);
        lblNoRecent.TabIndex = 4;
        lblNoRecent.AutoEllipsis = true;
        lblNoRecent.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point);
        lblNoRecent.ForeColor = Color.FromArgb(82, 101, 126);
        lblNoRecent.Text = "Bạn chưa kiểm tra đoạn mã nào.";
        lblNoRecent.TextAlign = ContentAlignment.MiddleCenter;
        lblNoRecent.UseMnemonic = false;
        lblNoRecent.Visible = false;
        //
        // pnlConfig
        //
        pnlConfig.Name = "pnlConfig";
        pnlConfig.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
        pnlConfig.Location = new Point(0, 0);
        pnlConfig.Size = new Size(980, 720);
        pnlConfig.TabIndex = 1;
        pnlConfig.BackColor = Color.FromArgb(243, 246, 251);
        pnlConfig.Visible = false;
        pnlConfig.Controls.Add(lblConfigTitle);
        pnlConfig.Controls.Add(lblConfigNote);
        pnlConfig.Controls.Add(pnlConfigBox);
        //
        // lblConfigTitle
        //
        lblConfigTitle.Name = "lblConfigTitle";
        lblConfigTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblConfigTitle.Location = new Point(32, 23);
        lblConfigTitle.Size = new Size(900, 44);
        lblConfigTitle.TabIndex = 0;
        lblConfigTitle.AutoEllipsis = true;
        lblConfigTitle.Font = new Font("Segoe UI", 21F, FontStyle.Bold, GraphicsUnit.Point);
        lblConfigTitle.ForeColor = Color.FromArgb(23, 36, 61);
        lblConfigTitle.Text = "Cấu hình AI";
        lblConfigTitle.TextAlign = ContentAlignment.MiddleLeft;
        lblConfigTitle.UseMnemonic = false;
        //
        // lblConfigNote
        //
        lblConfigNote.Name = "lblConfigNote";
        lblConfigNote.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblConfigNote.Location = new Point(33, 69);
        lblConfigNote.Size = new Size(914, 32);
        lblConfigNote.TabIndex = 1;
        lblConfigNote.AutoEllipsis = true;
        lblConfigNote.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
        lblConfigNote.ForeColor = Color.FromArgb(82, 101, 126);
        lblConfigNote.Text = "AI chạy trên máy này. Lần đầu hãy cài Ollama và tải mô hình bằng PowerShell.";
        lblConfigNote.TextAlign = ContentAlignment.MiddleLeft;
        lblConfigNote.UseMnemonic = false;
        //
        // pnlConfigBox
        //
        pnlConfigBox.Name = "pnlConfigBox";
        pnlConfigBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        pnlConfigBox.Location = new Point(32, 119);
        pnlConfigBox.Size = new Size(916, 429);
        pnlConfigBox.TabIndex = 2;
        pnlConfigBox.BackColor = Color.FromArgb(255, 255, 255);
        pnlConfigBox.Controls.Add(lblConfigBox);
        pnlConfigBox.Controls.Add(lblCommand);
        pnlConfigBox.Controls.Add(pnlBoxCommand);
        pnlConfigBox.Controls.Add(btnCopyCommand);
        pnlConfigBox.Controls.Add(btnDefault);
        pnlConfigBox.Controls.Add(lblModel);
        pnlConfigBox.Controls.Add(pnlBoxModel);
        pnlConfigBox.Controls.Add(lblEndpoint);
        pnlConfigBox.Controls.Add(lblEndpointValue);
        pnlConfigBox.Controls.Add(lnConfig);
        pnlConfigBox.Controls.Add(btnTest);
        pnlConfigBox.Controls.Add(btnRefresh);
        pnlConfigBox.Controls.Add(btnSave);
        pnlConfigBox.Controls.Add(lblTest);
        //
        // lblConfigBox
        //
        lblConfigBox.Name = "lblConfigBox";
        lblConfigBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblConfigBox.Location = new Point(25, 18);
        lblConfigBox.Size = new Size(856, 37);
        lblConfigBox.TabIndex = 0;
        lblConfigBox.AutoEllipsis = true;
        lblConfigBox.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point);
        lblConfigBox.ForeColor = Color.FromArgb(23, 36, 61);
        lblConfigBox.Text = "Ollama trên máy tính";
        lblConfigBox.TextAlign = ContentAlignment.MiddleLeft;
        lblConfigBox.UseMnemonic = false;
        //
        // lblCommand
        //
        lblCommand.Name = "lblCommand";
        lblCommand.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblCommand.Location = new Point(26, 69);
        lblCommand.Size = new Size(845, 26);
        lblCommand.TabIndex = 1;
        lblCommand.AutoEllipsis = true;
        lblCommand.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
        lblCommand.ForeColor = Color.FromArgb(23, 36, 61);
        lblCommand.Text = "Lệnh tải mô hình trong PowerShell";
        lblCommand.TextAlign = ContentAlignment.MiddleLeft;
        lblCommand.UseMnemonic = false;
        //
        // pnlBoxCommand
        //
        pnlBoxCommand.Name = "pnlBoxCommand";
        pnlBoxCommand.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        pnlBoxCommand.Location = new Point(26, 101);
        pnlBoxCommand.Size = new Size(612, 40);
        pnlBoxCommand.TabIndex = 2;
        pnlBoxCommand.BackColor = Color.FromArgb(255, 255, 255);
        pnlBoxCommand.BorderStyle = BorderStyle.FixedSingle;
        pnlBoxCommand.Controls.Add(txtCommand);
        //
        // txtCommand
        //
        txtCommand.Name = "txtCommand";
        txtCommand.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtCommand.Location = new Point(10, 8);
        txtCommand.Size = new Size(590, 21);
        txtCommand.TabIndex = 0;
        txtCommand.BorderStyle = BorderStyle.None;
        txtCommand.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point);
        txtCommand.MaxLength = 512;
        txtCommand.Text = "ollama pull qwen2.5-coder:3b";
        txtCommand.ReadOnly = true;
        txtCommand.BackColor = Color.White;
        txtCommand.TabStop = false;
        //
        // btnCopyCommand
        //
        btnCopyCommand.Name = "btnCopyCommand";
        btnCopyCommand.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnCopyCommand.Location = new Point(648, 101);
        btnCopyCommand.Size = new Size(105, 40);
        btnCopyCommand.TabIndex = 3;
        btnCopyCommand.BackColor = Color.FromArgb(255, 255, 255);
        btnCopyCommand.ForeColor = Color.FromArgb(23, 36, 61);
        btnCopyCommand.FlatStyle = FlatStyle.Flat;
        btnCopyCommand.FlatAppearance.BorderSize = 1;
        btnCopyCommand.FlatAppearance.BorderColor = Color.FromArgb(201, 211, 227);
        btnCopyCommand.FlatAppearance.MouseOverBackColor = Color.FromArgb(241, 245, 251);
        btnCopyCommand.FlatAppearance.MouseDownBackColor = Color.FromArgb(241, 245, 251);
        btnCopyCommand.Cursor = Cursors.Hand;
        btnCopyCommand.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
        btnCopyCommand.Text = "Sao chép";
        btnCopyCommand.UseVisualStyleBackColor = false;
        btnCopyCommand.Click += CopyCommand;
        //
        // btnDefault
        //
        btnDefault.Name = "btnDefault";
        btnDefault.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnDefault.Location = new Point(763, 101);
        btnDefault.Size = new Size(125, 40);
        btnDefault.TabIndex = 4;
        btnDefault.BackColor = Color.FromArgb(232, 239, 255);
        btnDefault.ForeColor = Color.FromArgb(33, 85, 206);
        btnDefault.FlatStyle = FlatStyle.Flat;
        btnDefault.FlatAppearance.BorderSize = 0;
        btnDefault.FlatAppearance.BorderColor = Color.FromArgb(232, 239, 255);
        btnDefault.FlatAppearance.MouseOverBackColor = Color.FromArgb(220, 231, 255);
        btnDefault.FlatAppearance.MouseDownBackColor = Color.FromArgb(220, 231, 255);
        btnDefault.Cursor = Cursors.Hand;
        btnDefault.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
        btnDefault.Text = "Mặc định";
        btnDefault.UseVisualStyleBackColor = false;
        btnDefault.Click += DefaultModel;
        //
        // lblModel
        //
        lblModel.Name = "lblModel";
        lblModel.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblModel.Location = new Point(27, 162);
        lblModel.Size = new Size(300, 26);
        lblModel.TabIndex = 5;
        lblModel.AutoEllipsis = true;
        lblModel.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
        lblModel.ForeColor = Color.FromArgb(23, 36, 61);
        lblModel.Text = "Mô hình";
        lblModel.TextAlign = ContentAlignment.MiddleLeft;
        lblModel.UseMnemonic = false;
        //
        // pnlBoxModel
        //
        pnlBoxModel.Name = "pnlBoxModel";
        pnlBoxModel.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        pnlBoxModel.Location = new Point(27, 193);
        pnlBoxModel.Size = new Size(315, 41);
        pnlBoxModel.TabIndex = 6;
        pnlBoxModel.BackColor = Color.FromArgb(255, 255, 255);
        pnlBoxModel.BorderStyle = BorderStyle.FixedSingle;
        pnlBoxModel.Controls.Add(txtModel);
        //
        // txtModel
        //
        txtModel.Name = "txtModel";
        txtModel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtModel.Location = new Point(10, 9);
        txtModel.Size = new Size(293, 21);
        txtModel.TabIndex = 0;
        txtModel.BorderStyle = BorderStyle.None;
        txtModel.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point);
        txtModel.MaxLength = 100;
        txtModel.PlaceholderText = "qwen2.5-coder:3b";
        txtModel.UseSystemPasswordChar = false;
        //
        // lblEndpoint
        //
        lblEndpoint.Name = "lblEndpoint";
        lblEndpoint.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblEndpoint.Location = new Point(363, 162);
        lblEndpoint.Size = new Size(310, 26);
        lblEndpoint.TabIndex = 7;
        lblEndpoint.AutoEllipsis = true;
        lblEndpoint.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
        lblEndpoint.ForeColor = Color.FromArgb(23, 36, 61);
        lblEndpoint.Text = "Địa chỉ cố định trên máy";
        lblEndpoint.TextAlign = ContentAlignment.MiddleLeft;
        lblEndpoint.UseMnemonic = false;
        //
        // lblEndpointValue
        //
        lblEndpointValue.Name = "lblEndpointValue";
        lblEndpointValue.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblEndpointValue.Location = new Point(363, 193);
        lblEndpointValue.Size = new Size(525, 41);
        lblEndpointValue.TabIndex = 8;
        lblEndpointValue.AutoEllipsis = true;
        lblEndpointValue.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
        lblEndpointValue.ForeColor = Color.FromArgb(82, 101, 126);
        lblEndpointValue.Text = "   http://127.0.0.1:11434/api/chat";
        lblEndpointValue.TextAlign = ContentAlignment.MiddleLeft;
        lblEndpointValue.UseMnemonic = false;
        lblEndpointValue.BackColor = Color.FromArgb(243, 246, 251);
        //
        // lnConfig
        //
        lnConfig.Name = "lnConfig";
        lnConfig.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lnConfig.Location = new Point(26, 261);
        lnConfig.Size = new Size(862, 1);
        lnConfig.TabIndex = 9;
        lnConfig.BackColor = Color.FromArgb(223, 230, 241);
        //
        // btnTest
        //
        btnTest.Name = "btnTest";
        btnTest.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        btnTest.Location = new Point(26, 285);
        btnTest.Size = new Size(188, 44);
        btnTest.TabIndex = 10;
        btnTest.BackColor = Color.FromArgb(255, 255, 255);
        btnTest.ForeColor = Color.FromArgb(23, 36, 61);
        btnTest.FlatStyle = FlatStyle.Flat;
        btnTest.FlatAppearance.BorderSize = 1;
        btnTest.FlatAppearance.BorderColor = Color.FromArgb(201, 211, 227);
        btnTest.FlatAppearance.MouseOverBackColor = Color.FromArgb(241, 245, 251);
        btnTest.FlatAppearance.MouseDownBackColor = Color.FromArgb(241, 245, 251);
        btnTest.Cursor = Cursors.Hand;
        btnTest.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
        btnTest.Text = "Kiểm tra kết nối";
        btnTest.UseVisualStyleBackColor = false;
        btnTest.Click += TestModel;
        //
        // btnRefresh
        //
        btnRefresh.Name = "btnRefresh";
        btnRefresh.Location = new Point(411, 285);
        btnRefresh.Size = new Size(205, 44);
        btnRefresh.TabIndex = 12;
        btnRefresh.BackColor = Color.FromArgb(232, 239, 255);
        btnRefresh.ForeColor = Color.FromArgb(33, 85, 206);
        btnRefresh.FlatStyle = FlatStyle.Flat;
        btnRefresh.FlatAppearance.BorderSize = 0;
        btnRefresh.Cursor = Cursors.Hand;
        btnRefresh.Font = new Font("Segoe UI", 10F);
        btnRefresh.Text = "Mô hình đã cài";
        btnRefresh.UseVisualStyleBackColor = false;
        btnRefresh.Click += RefreshModels;
        //
        // btnSave
        //
        btnSave.Name = "btnSave";
        btnSave.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        btnSave.Location = new Point(228, 285);
        btnSave.Size = new Size(169, 44);
        btnSave.TabIndex = 11;
        btnSave.BackColor = Color.FromArgb(39, 95, 223);
        btnSave.ForeColor = Color.FromArgb(255, 255, 255);
        btnSave.FlatStyle = FlatStyle.Flat;
        btnSave.FlatAppearance.BorderSize = 0;
        btnSave.FlatAppearance.BorderColor = Color.FromArgb(39, 95, 223);
        btnSave.FlatAppearance.MouseOverBackColor = Color.FromArgb(33, 85, 206);
        btnSave.FlatAppearance.MouseDownBackColor = Color.FromArgb(33, 85, 206);
        btnSave.Cursor = Cursors.Hand;
        btnSave.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
        btnSave.Text = "Lưu cấu hình";
        btnSave.UseVisualStyleBackColor = false;
        btnSave.Click += SaveModel;
        //
        // lblTest
        //
        lblTest.Name = "lblTest";
        lblTest.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblTest.Location = new Point(26, 348);
        lblTest.Size = new Size(861, 57);
        lblTest.TabIndex = 12;
        lblTest.AutoEllipsis = true;
        lblTest.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
        lblTest.ForeColor = Color.FromArgb(20, 106, 89);
        lblTest.Text = "Chọn mô hình đã tải rồi bấm Kiểm tra kết nối.";
        lblTest.TextAlign = ContentAlignment.MiddleLeft;
        lblTest.UseMnemonic = false;
        //
        // FrmMain
        //
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(1200, 720);
        BackColor = Color.FromArgb(243, 246, 251);
        Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
        ForeColor = Color.FromArgb(23, 36, 61);
        Name = "FrmMain";
        Text = "Kiểm tra mã nguồn";
        ShowIcon = false;
        MinimumSize = new Size(850, 600);
        StartPosition = FormStartPosition.CenterScreen;
        Controls.Add(pnlMenu);
        Controls.Add(pnlViewport);
        pnlBoxModel.ResumeLayout(false);
        pnlBoxModel.PerformLayout();
        pnlBoxCommand.ResumeLayout(false);
        pnlBoxCommand.PerformLayout();
        pnlConfigBox.ResumeLayout(false);
        pnlConfigBox.PerformLayout();
        pnlConfig.ResumeLayout(false);
        pnlConfig.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)gridRecent).EndInit();
        pnlRecent.ResumeLayout(false);
        pnlRecent.PerformLayout();
        pnlPreview.ResumeLayout(false);
        pnlPreview.PerformLayout();
        pnlWelcome.ResumeLayout(false);
        pnlWelcome.PerformLayout();
        pnlHome.ResumeLayout(false);
        pnlHome.PerformLayout();
        pnlWorkspace.ResumeLayout(false);
        pnlWorkspace.PerformLayout();
        pnlViewport.ResumeLayout(false);
        pnlViewport.PerformLayout();
        pnlMenu.ResumeLayout(false);
        pnlMenu.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Panel pnlMenu = null!;
    private Label lblMark = null!;
    private Label lblBrand = null!;
    private Label lblProduct = null!;
    private Panel lnMenu = null!;
    private Label lblNav = null!;
    private Button btnHome = null!;
    private Button btnAnalysis = null!;
    private Button btnHistory = null!;
    private Button btnConfig = null!;
    private Panel lnUser = null!;
    private Label lblAccount = null!;
    private Label lblUsername = null!;
    private Button btnLogout = null!;
    private Panel pnlViewport = null!;
    private Panel pnlWorkspace = null!;
    private Panel pnlHome = null!;
    private Label lblHomeTitle = null!;
    private Label lblHello = null!;
    private Label lblMode = null!;
    private Panel pnlWelcome = null!;
    private Label lblHeroTitle = null!;
    private Label lblHeroDesc = null!;
    private Button btnStart = null!;
    private Button btnSettings = null!;
    private Panel pnlPreview = null!;
    private Label lblHow = null!;
    private Panel lnPreview = null!;
    private Label lblLocal = null!;
    private Label lblAI = null!;
    private Panel pnlRecent = null!;
    private Label lblRecent = null!;
    private Button btnSeeAll = null!;
    private Label lblCount = null!;
    private DataGridView gridRecent = null!;
    private DataGridViewTextBoxColumn colFile = null!;
    private DataGridViewTextBoxColumn colTime = null!;
    private DataGridViewTextBoxColumn colStatus = null!;
    private DataGridViewTextBoxColumn colNumber = null!;
    private Label lblNoRecent = null!;
    private Panel pnlConfig = null!;
    private Label lblConfigTitle = null!;
    private Label lblConfigNote = null!;
    private Panel pnlConfigBox = null!;
    private Label lblConfigBox = null!;
    private Label lblCommand = null!;
    private Panel pnlBoxCommand = null!;
    private TextBox txtCommand = null!;
    private Button btnCopyCommand = null!;
    private Button btnDefault = null!;
    private Label lblModel = null!;
    private Panel pnlBoxModel = null!;
    private TextBox txtModel = null!;
    private Label lblEndpoint = null!;
    private Label lblEndpointValue = null!;
    private Panel lnConfig = null!;
    private Button btnTest = null!;
    private Button btnRefresh = null!;
    private Button btnSave = null!;
    private Label lblTest = null!;
}
