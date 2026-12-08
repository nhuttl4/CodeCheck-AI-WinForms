#nullable enable
namespace KiemTraCodeAI.Forms;

partial class FrmLogin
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
        lblBar = new Label();
        pnlLogin = new Panel();
        lblTitle = new Label();
        lblLoginNote = new Label();
        lblUsername = new Label();
        pnlBoxUsername = new Panel();
        txtUsername = new TextBox();
        lblPassword = new Label();
        pnlBoxPassword = new Panel();
        txtPassword = new TextBox();
        btnShow = new Button();
        btnLogin = new Button();
        lblQuestion = new Label();
        lnkRegister = new LinkLabel();
        pnlRegister = new Panel();
        lblCreate = new Label();
        lblRegNote = new Label();
        lblNewUsername = new Label();
        pnlBoxNewUsername = new Panel();
        txtNewUsername = new TextBox();
        lblEmail = new Label();
        pnlBoxEmail = new Panel();
        txtEmail = new TextBox();
        lblPhone = new Label();
        pnlBoxPhone = new Panel();
        txtPhone = new TextBox();
        lblNewPassword = new Label();
        pnlBoxNewPassword = new Panel();
        txtNewPassword = new TextBox();
        lblConfirm = new Label();
        pnlBoxConfirm = new Panel();
        txtConfirm = new TextBox();
        btnRegister = new Button();
        lnkLogin = new LinkLabel();
        pnlLogin.SuspendLayout();
        pnlBoxUsername.SuspendLayout();
        pnlBoxPassword.SuspendLayout();
        pnlRegister.SuspendLayout();
        pnlBoxNewUsername.SuspendLayout();
        pnlBoxEmail.SuspendLayout();
        pnlBoxPhone.SuspendLayout();
        pnlBoxNewPassword.SuspendLayout();
        pnlBoxConfirm.SuspendLayout();
        SuspendLayout();
        //
        // lblBar
        //
        lblBar.Name = "lblBar";
        lblBar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblBar.Location = new Point(0, 0);
        lblBar.Size = new Size(1120, 41);
        lblBar.TabIndex = 0;
        lblBar.AutoEllipsis = true;
        lblBar.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
        lblBar.ForeColor = Color.FromArgb(255, 255, 255);
        lblBar.Text = "FrmLogin – Đăng nhập";
        lblBar.TextAlign = ContentAlignment.MiddleLeft;
        lblBar.UseMnemonic = false;
        lblBar.BackColor = Color.FromArgb(30, 61, 135);
        lblBar.Padding = new Padding(14, 0, 0, 0);
        //
        // pnlLogin
        //
        pnlLogin.Name = "pnlLogin";
        pnlLogin.Anchor = AnchorStyles.None;
        pnlLogin.Location = new Point(326, 180);
        pnlLogin.Size = new Size(468, 380);
        pnlLogin.TabIndex = 1;
        pnlLogin.BackColor = Color.FromArgb(255, 255, 255);
        pnlLogin.BorderStyle = BorderStyle.FixedSingle;
        pnlLogin.Controls.Add(lblTitle);
        pnlLogin.Controls.Add(lblLoginNote);
        pnlLogin.Controls.Add(lblUsername);
        pnlLogin.Controls.Add(pnlBoxUsername);
        pnlLogin.Controls.Add(lblPassword);
        pnlLogin.Controls.Add(pnlBoxPassword);
        pnlLogin.Controls.Add(btnShow);
        pnlLogin.Controls.Add(btnLogin);
        pnlLogin.Controls.Add(lblQuestion);
        pnlLogin.Controls.Add(lnkRegister);
        //
        // lblTitle
        //
        lblTitle.Name = "lblTitle";
        lblTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblTitle.Location = new Point(18, 16);
        lblTitle.Size = new Size(430, 39);
        lblTitle.TabIndex = 0;
        lblTitle.AutoEllipsis = true;
        lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point);
        lblTitle.ForeColor = Color.FromArgb(19, 25, 33);
        lblTitle.Text = "Kiểm tra mã nguồn";
        lblTitle.TextAlign = ContentAlignment.MiddleLeft;
        lblTitle.UseMnemonic = false;
        //
        // lblLoginNote
        //
        lblLoginNote.Name = "lblLoginNote";
        lblLoginNote.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblLoginNote.Location = new Point(19, 67);
        lblLoginNote.Size = new Size(430, 26);
        lblLoginNote.TabIndex = 1;
        lblLoginNote.AutoEllipsis = true;
        lblLoginNote.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point);
        lblLoginNote.ForeColor = Color.FromArgb(70, 76, 84);
        lblLoginNote.Text = "Đăng nhập để tiếp tục";
        lblLoginNote.TextAlign = ContentAlignment.MiddleLeft;
        lblLoginNote.UseMnemonic = false;
        //
        // lblUsername
        //
        lblUsername.Name = "lblUsername";
        lblUsername.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblUsername.Location = new Point(19, 104);
        lblUsername.Size = new Size(430, 25);
        lblUsername.TabIndex = 2;
        lblUsername.AutoEllipsis = true;
        lblUsername.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
        lblUsername.ForeColor = Color.FromArgb(23, 36, 61);
        lblUsername.Text = "Tên đăng nhập, email hoặc số điện thoại";
        lblUsername.TextAlign = ContentAlignment.MiddleLeft;
        lblUsername.UseMnemonic = false;
        //
        // pnlBoxUsername
        //
        pnlBoxUsername.Name = "pnlBoxUsername";
        pnlBoxUsername.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        pnlBoxUsername.Location = new Point(19, 132);
        pnlBoxUsername.Size = new Size(428, 42);
        pnlBoxUsername.TabIndex = 3;
        pnlBoxUsername.BackColor = Color.FromArgb(255, 255, 255);
        pnlBoxUsername.BorderStyle = BorderStyle.FixedSingle;
        pnlBoxUsername.Controls.Add(txtUsername);
        //
        // txtUsername
        //
        txtUsername.Name = "txtUsername";
        txtUsername.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtUsername.Location = new Point(10, 9);
        txtUsername.Size = new Size(406, 21);
        txtUsername.TabIndex = 0;
        txtUsername.BorderStyle = BorderStyle.None;
        txtUsername.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point);
        txtUsername.MaxLength = 100;
        txtUsername.PlaceholderText = "Tên đăng nhập, email hoặc SĐT";
        txtUsername.UseSystemPasswordChar = false;
        //
        // lblPassword
        //
        lblPassword.Name = "lblPassword";
        lblPassword.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblPassword.Location = new Point(19, 188);
        lblPassword.Size = new Size(430, 25);
        lblPassword.TabIndex = 4;
        lblPassword.AutoEllipsis = true;
        lblPassword.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
        lblPassword.ForeColor = Color.FromArgb(23, 36, 61);
        lblPassword.Text = "Mật khẩu";
        lblPassword.TextAlign = ContentAlignment.MiddleLeft;
        lblPassword.UseMnemonic = false;
        //
        // pnlBoxPassword
        //
        pnlBoxPassword.Name = "pnlBoxPassword";
        pnlBoxPassword.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        pnlBoxPassword.Location = new Point(19, 215);
        pnlBoxPassword.Size = new Size(344, 42);
        pnlBoxPassword.TabIndex = 5;
        pnlBoxPassword.BackColor = Color.FromArgb(255, 255, 255);
        pnlBoxPassword.BorderStyle = BorderStyle.FixedSingle;
        pnlBoxPassword.Controls.Add(txtPassword);
        //
        // txtPassword
        //
        txtPassword.Name = "txtPassword";
        txtPassword.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtPassword.Location = new Point(10, 9);
        txtPassword.Size = new Size(322, 21);
        txtPassword.TabIndex = 0;
        txtPassword.BorderStyle = BorderStyle.None;
        txtPassword.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point);
        txtPassword.MaxLength = 256;
        txtPassword.PlaceholderText = "Nhập mật khẩu";
        txtPassword.UseSystemPasswordChar = true;
        //
        // btnShow
        //
        btnShow.Name = "btnShow";
        btnShow.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        btnShow.Location = new Point(370, 215);
        btnShow.Size = new Size(77, 42);
        btnShow.TabIndex = 6;
        btnShow.BackColor = Color.FromArgb(255, 255, 255);
        btnShow.ForeColor = Color.FromArgb(23, 36, 61);
        btnShow.FlatStyle = FlatStyle.Flat;
        btnShow.FlatAppearance.BorderSize = 1;
        btnShow.FlatAppearance.BorderColor = Color.FromArgb(201, 211, 227);
        btnShow.FlatAppearance.MouseOverBackColor = Color.FromArgb(241, 245, 251);
        btnShow.FlatAppearance.MouseDownBackColor = Color.FromArgb(241, 245, 251);
        btnShow.Cursor = Cursors.Hand;
        btnShow.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point);
        btnShow.Text = "Hiện";
        btnShow.UseVisualStyleBackColor = false;
        btnShow.Click += TogglePassword;
        //
        // btnLogin
        //
        btnLogin.Name = "btnLogin";
        btnLogin.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        btnLogin.Location = new Point(19, 274);
        btnLogin.Size = new Size(428, 47);
        btnLogin.TabIndex = 7;
        btnLogin.BackColor = Color.FromArgb(39, 95, 223);
        btnLogin.ForeColor = Color.FromArgb(255, 255, 255);
        btnLogin.FlatStyle = FlatStyle.Flat;
        btnLogin.FlatAppearance.BorderSize = 0;
        btnLogin.FlatAppearance.BorderColor = Color.FromArgb(39, 95, 223);
        btnLogin.FlatAppearance.MouseOverBackColor = Color.FromArgb(33, 85, 206);
        btnLogin.FlatAppearance.MouseDownBackColor = Color.FromArgb(33, 85, 206);
        btnLogin.Cursor = Cursors.Hand;
        btnLogin.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point);
        btnLogin.Text = "Đăng nhập";
        btnLogin.UseVisualStyleBackColor = false;
        btnLogin.Click += SubmitLogin;
        //
        // lblQuestion
        //
        lblQuestion.Name = "lblQuestion";
        lblQuestion.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblQuestion.Location = new Point(68, 332);
        lblQuestion.Size = new Size(184, 34);
        lblQuestion.TabIndex = 8;
        lblQuestion.AutoEllipsis = true;
        lblQuestion.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
        lblQuestion.ForeColor = Color.FromArgb(23, 36, 61);
        lblQuestion.Text = "Chưa có tài khoản?";
        lblQuestion.TextAlign = ContentAlignment.MiddleRight;
        lblQuestion.UseMnemonic = false;
        //
        // lnkRegister
        //
        lnkRegister.Name = "lnkRegister";
        lnkRegister.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lnkRegister.Location = new Point(254, 332);
        lnkRegister.Size = new Size(98, 34);
        lnkRegister.TabIndex = 9;
        lnkRegister.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
        lnkRegister.Text = "Đăng ký";
        lnkRegister.LinkColor = Color.FromArgb(50, 89, 151);
        lnkRegister.TextAlign = ContentAlignment.MiddleLeft;
        lnkRegister.Cursor = Cursors.Hand;
        lnkRegister.TabStop = true;
        lnkRegister.Click += OpenRegister;
        //
        // pnlRegister
        //
        pnlRegister.Name = "pnlRegister";
        pnlRegister.Anchor = AnchorStyles.None;
        pnlRegister.Location = new Point(284, 126);
        pnlRegister.Size = new Size(552, 488);
        pnlRegister.TabIndex = 2;
        pnlRegister.BackColor = Color.FromArgb(255, 255, 255);
        pnlRegister.BorderStyle = BorderStyle.FixedSingle;
        pnlRegister.Visible = false;
        pnlRegister.Controls.Add(lblCreate);
        pnlRegister.Controls.Add(lblRegNote);
        pnlRegister.Controls.Add(lblNewUsername);
        pnlRegister.Controls.Add(pnlBoxNewUsername);
        pnlRegister.Controls.Add(lblEmail);
        pnlRegister.Controls.Add(pnlBoxEmail);
        pnlRegister.Controls.Add(lblPhone);
        pnlRegister.Controls.Add(pnlBoxPhone);
        pnlRegister.Controls.Add(lblNewPassword);
        pnlRegister.Controls.Add(pnlBoxNewPassword);
        pnlRegister.Controls.Add(lblConfirm);
        pnlRegister.Controls.Add(pnlBoxConfirm);
        pnlRegister.Controls.Add(btnRegister);
        pnlRegister.Controls.Add(lnkLogin);
        //
        // lblCreate
        //
        lblCreate.Name = "lblCreate";
        lblCreate.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblCreate.Location = new Point(23, 13);
        lblCreate.Size = new Size(504, 36);
        lblCreate.TabIndex = 0;
        lblCreate.AutoEllipsis = true;
        lblCreate.Font = new Font("Segoe UI", 17F, FontStyle.Bold, GraphicsUnit.Point);
        lblCreate.ForeColor = Color.FromArgb(23, 36, 61);
        lblCreate.Text = "Tạo tài khoản";
        lblCreate.TextAlign = ContentAlignment.MiddleLeft;
        lblCreate.UseMnemonic = false;
        //
        // lblRegNote
        //
        lblRegNote.Name = "lblRegNote";
        lblRegNote.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblRegNote.Location = new Point(23, 50);
        lblRegNote.Size = new Size(504, 24);
        lblRegNote.TabIndex = 1;
        lblRegNote.AutoEllipsis = true;
        lblRegNote.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
        lblRegNote.ForeColor = Color.FromArgb(82, 101, 126);
        lblRegNote.Text = "Bạn có thể đăng nhập bằng một trong ba thông tin dưới đây.";
        lblRegNote.TextAlign = ContentAlignment.MiddleLeft;
        lblRegNote.UseMnemonic = false;
        //
        // lblNewUsername
        //
        lblNewUsername.Name = "lblNewUsername";
        lblNewUsername.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblNewUsername.Location = new Point(23, 82);
        lblNewUsername.Size = new Size(504, 23);
        lblNewUsername.TabIndex = 2;
        lblNewUsername.AutoEllipsis = true;
        lblNewUsername.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
        lblNewUsername.ForeColor = Color.FromArgb(23, 36, 61);
        lblNewUsername.Text = "Tên đăng nhập";
        lblNewUsername.TextAlign = ContentAlignment.MiddleLeft;
        lblNewUsername.UseMnemonic = false;
        //
        // pnlBoxNewUsername
        //
        pnlBoxNewUsername.Name = "pnlBoxNewUsername";
        pnlBoxNewUsername.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        pnlBoxNewUsername.Location = new Point(23, 108);
        pnlBoxNewUsername.Size = new Size(504, 36);
        pnlBoxNewUsername.TabIndex = 3;
        pnlBoxNewUsername.BackColor = Color.FromArgb(255, 255, 255);
        pnlBoxNewUsername.BorderStyle = BorderStyle.FixedSingle;
        pnlBoxNewUsername.Controls.Add(txtNewUsername);
        //
        // txtNewUsername
        //
        txtNewUsername.Name = "txtNewUsername";
        txtNewUsername.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtNewUsername.Location = new Point(10, 6);
        txtNewUsername.Size = new Size(482, 21);
        txtNewUsername.TabIndex = 0;
        txtNewUsername.BorderStyle = BorderStyle.None;
        txtNewUsername.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point);
        txtNewUsername.MaxLength = 100;
        txtNewUsername.PlaceholderText = "6–20 ký tự, có chữ hoa và số";
        txtNewUsername.UseSystemPasswordChar = false;
        //
        // lblEmail
        //
        lblEmail.Name = "lblEmail";
        lblEmail.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblEmail.Location = new Point(23, 151);
        lblEmail.Size = new Size(270, 23);
        lblEmail.TabIndex = 4;
        lblEmail.AutoEllipsis = true;
        lblEmail.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
        lblEmail.ForeColor = Color.FromArgb(23, 36, 61);
        lblEmail.Text = "Email";
        lblEmail.TextAlign = ContentAlignment.MiddleLeft;
        lblEmail.UseMnemonic = false;
        //
        // pnlBoxEmail
        //
        pnlBoxEmail.Name = "pnlBoxEmail";
        pnlBoxEmail.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        pnlBoxEmail.Location = new Point(23, 177);
        pnlBoxEmail.Size = new Size(277, 36);
        pnlBoxEmail.TabIndex = 5;
        pnlBoxEmail.BackColor = Color.FromArgb(255, 255, 255);
        pnlBoxEmail.BorderStyle = BorderStyle.FixedSingle;
        pnlBoxEmail.Controls.Add(txtEmail);
        //
        // txtEmail
        //
        txtEmail.Name = "txtEmail";
        txtEmail.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtEmail.Location = new Point(10, 6);
        txtEmail.Size = new Size(255, 21);
        txtEmail.TabIndex = 0;
        txtEmail.BorderStyle = BorderStyle.None;
        txtEmail.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point);
        txtEmail.MaxLength = 140;
        txtEmail.PlaceholderText = "tenban@example.com";
        txtEmail.UseSystemPasswordChar = false;
        //
        // lblPhone
        //
        lblPhone.Name = "lblPhone";
        lblPhone.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblPhone.Location = new Point(313, 151);
        lblPhone.Size = new Size(214, 23);
        lblPhone.TabIndex = 6;
        lblPhone.AutoEllipsis = true;
        lblPhone.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
        lblPhone.ForeColor = Color.FromArgb(23, 36, 61);
        lblPhone.Text = "Số điện thoại";
        lblPhone.TextAlign = ContentAlignment.MiddleLeft;
        lblPhone.UseMnemonic = false;
        //
        // pnlBoxPhone
        //
        pnlBoxPhone.Name = "pnlBoxPhone";
        pnlBoxPhone.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        pnlBoxPhone.Location = new Point(313, 177);
        pnlBoxPhone.Size = new Size(214, 36);
        pnlBoxPhone.TabIndex = 7;
        pnlBoxPhone.BackColor = Color.FromArgb(255, 255, 255);
        pnlBoxPhone.BorderStyle = BorderStyle.FixedSingle;
        pnlBoxPhone.Controls.Add(txtPhone);
        //
        // txtPhone
        //
        txtPhone.Name = "txtPhone";
        txtPhone.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtPhone.Location = new Point(10, 6);
        txtPhone.Size = new Size(192, 21);
        txtPhone.TabIndex = 0;
        txtPhone.BorderStyle = BorderStyle.None;
        txtPhone.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point);
        txtPhone.MaxLength = 24;
        txtPhone.PlaceholderText = "10 chữ số";
        txtPhone.UseSystemPasswordChar = false;
        //
        // lblNewPassword
        //
        lblNewPassword.Name = "lblNewPassword";
        lblNewPassword.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblNewPassword.Location = new Point(23, 221);
        lblNewPassword.Size = new Size(504, 23);
        lblNewPassword.TabIndex = 8;
        lblNewPassword.AutoEllipsis = true;
        lblNewPassword.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
        lblNewPassword.ForeColor = Color.FromArgb(23, 36, 61);
        lblNewPassword.Text = "Mật khẩu";
        lblNewPassword.TextAlign = ContentAlignment.MiddleLeft;
        lblNewPassword.UseMnemonic = false;
        //
        // pnlBoxNewPassword
        //
        pnlBoxNewPassword.Name = "pnlBoxNewPassword";
        pnlBoxNewPassword.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        pnlBoxNewPassword.Location = new Point(23, 247);
        pnlBoxNewPassword.Size = new Size(504, 36);
        pnlBoxNewPassword.TabIndex = 9;
        pnlBoxNewPassword.BackColor = Color.FromArgb(255, 255, 255);
        pnlBoxNewPassword.BorderStyle = BorderStyle.FixedSingle;
        pnlBoxNewPassword.Controls.Add(txtNewPassword);
        //
        // txtNewPassword
        //
        txtNewPassword.Name = "txtNewPassword";
        txtNewPassword.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtNewPassword.Location = new Point(10, 6);
        txtNewPassword.Size = new Size(482, 21);
        txtNewPassword.TabIndex = 0;
        txtNewPassword.BorderStyle = BorderStyle.None;
        txtNewPassword.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point);
        txtNewPassword.MaxLength = 256;
        txtNewPassword.PlaceholderText = "8–128 ký tự, có chữ, số và ký tự đặc biệt";
        txtNewPassword.UseSystemPasswordChar = true;
        //
        // lblConfirm
        //
        lblConfirm.Name = "lblConfirm";
        lblConfirm.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblConfirm.Location = new Point(23, 291);
        lblConfirm.Size = new Size(504, 23);
        lblConfirm.TabIndex = 10;
        lblConfirm.AutoEllipsis = true;
        lblConfirm.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
        lblConfirm.ForeColor = Color.FromArgb(23, 36, 61);
        lblConfirm.Text = "Xác nhận mật khẩu";
        lblConfirm.TextAlign = ContentAlignment.MiddleLeft;
        lblConfirm.UseMnemonic = false;
        //
        // pnlBoxConfirm
        //
        pnlBoxConfirm.Name = "pnlBoxConfirm";
        pnlBoxConfirm.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        pnlBoxConfirm.Location = new Point(23, 317);
        pnlBoxConfirm.Size = new Size(504, 36);
        pnlBoxConfirm.TabIndex = 11;
        pnlBoxConfirm.BackColor = Color.FromArgb(255, 255, 255);
        pnlBoxConfirm.BorderStyle = BorderStyle.FixedSingle;
        pnlBoxConfirm.Controls.Add(txtConfirm);
        //
        // txtConfirm
        //
        txtConfirm.Name = "txtConfirm";
        txtConfirm.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtConfirm.Location = new Point(10, 6);
        txtConfirm.Size = new Size(482, 21);
        txtConfirm.TabIndex = 0;
        txtConfirm.BorderStyle = BorderStyle.None;
        txtConfirm.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point);
        txtConfirm.MaxLength = 256;
        txtConfirm.PlaceholderText = "Nhập lại mật khẩu";
        txtConfirm.UseSystemPasswordChar = true;
        //
        // btnRegister
        //
        btnRegister.Name = "btnRegister";
        btnRegister.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        btnRegister.Location = new Point(23, 372);
        btnRegister.Size = new Size(504, 44);
        btnRegister.TabIndex = 12;
        btnRegister.BackColor = Color.FromArgb(39, 95, 223);
        btnRegister.ForeColor = Color.FromArgb(255, 255, 255);
        btnRegister.FlatStyle = FlatStyle.Flat;
        btnRegister.FlatAppearance.BorderSize = 0;
        btnRegister.FlatAppearance.BorderColor = Color.FromArgb(39, 95, 223);
        btnRegister.FlatAppearance.MouseOverBackColor = Color.FromArgb(33, 85, 206);
        btnRegister.FlatAppearance.MouseDownBackColor = Color.FromArgb(33, 85, 206);
        btnRegister.Cursor = Cursors.Hand;
        btnRegister.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point);
        btnRegister.Text = "Đăng ký";
        btnRegister.UseVisualStyleBackColor = false;
        btnRegister.Click += SubmitRegistration;
        //
        // lnkLogin
        //
        lnkLogin.Name = "lnkLogin";
        lnkLogin.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lnkLogin.Location = new Point(202, 425);
        lnkLogin.Size = new Size(180, 35);
        lnkLogin.TabIndex = 13;
        lnkLogin.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
        lnkLogin.Text = "Quay lại đăng nhập";
        lnkLogin.LinkColor = Color.FromArgb(50, 89, 151);
        lnkLogin.TextAlign = ContentAlignment.MiddleLeft;
        lnkLogin.Cursor = Cursors.Hand;
        lnkLogin.TabStop = true;
        lnkLogin.Click += BackToLogin;
        //
        // FrmLogin
        //
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(1120, 700);
        BackColor = Color.FromArgb(245, 245, 250);
        Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
        ForeColor = Color.FromArgb(23, 36, 61);
        Name = "FrmLogin";
        Text = "Kiểm tra mã nguồn";
        ShowIcon = false;
        MinimumSize = new Size(604, 575);
        StartPosition = FormStartPosition.CenterScreen;
        AcceptButton = btnLogin;
        Controls.Add(lblBar);
        Controls.Add(pnlLogin);
        Controls.Add(pnlRegister);
        pnlBoxConfirm.ResumeLayout(false);
        pnlBoxConfirm.PerformLayout();
        pnlBoxNewPassword.ResumeLayout(false);
        pnlBoxNewPassword.PerformLayout();
        pnlBoxPhone.ResumeLayout(false);
        pnlBoxPhone.PerformLayout();
        pnlBoxEmail.ResumeLayout(false);
        pnlBoxEmail.PerformLayout();
        pnlBoxNewUsername.ResumeLayout(false);
        pnlBoxNewUsername.PerformLayout();
        pnlRegister.ResumeLayout(false);
        pnlRegister.PerformLayout();
        pnlBoxPassword.ResumeLayout(false);
        pnlBoxPassword.PerformLayout();
        pnlBoxUsername.ResumeLayout(false);
        pnlBoxUsername.PerformLayout();
        pnlLogin.ResumeLayout(false);
        pnlLogin.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label lblBar = null!;
    private Panel pnlLogin = null!;
    private Label lblTitle = null!;
    private Label lblLoginNote = null!;
    private Label lblUsername = null!;
    private Panel pnlBoxUsername = null!;
    private TextBox txtUsername = null!;
    private Label lblPassword = null!;
    private Panel pnlBoxPassword = null!;
    private TextBox txtPassword = null!;
    private Button btnShow = null!;
    private Button btnLogin = null!;
    private Label lblQuestion = null!;
    private LinkLabel lnkRegister = null!;
    private Panel pnlRegister = null!;
    private Label lblCreate = null!;
    private Label lblRegNote = null!;
    private Label lblNewUsername = null!;
    private Panel pnlBoxNewUsername = null!;
    private TextBox txtNewUsername = null!;
    private Label lblEmail = null!;
    private Panel pnlBoxEmail = null!;
    private TextBox txtEmail = null!;
    private Label lblPhone = null!;
    private Panel pnlBoxPhone = null!;
    private TextBox txtPhone = null!;
    private Label lblNewPassword = null!;
    private Panel pnlBoxNewPassword = null!;
    private TextBox txtNewPassword = null!;
    private Label lblConfirm = null!;
    private Panel pnlBoxConfirm = null!;
    private TextBox txtConfirm = null!;
    private Button btnRegister = null!;
    private LinkLabel lnkLogin = null!;
}
