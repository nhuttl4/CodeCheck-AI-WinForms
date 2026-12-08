using KiemTraCodeAI.Data;
using KiemTraCodeAI.Services;

namespace KiemTraCodeAI.Forms;

public partial class FrmLogin : Form
{
    private DemoApp? app;
    private Task<bool>? connecting;
    private readonly Panel pnlStatus = new();
    private readonly Label lblDb = new();
    private readonly LinkLabel lnkDb = new();

    public FrmLogin()
    {
        InitializeComponent();
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (DesignMode) return;
        BuildStatusBar();
        Ui.FitScreen(this);
        ActiveControl = txtUsername;
        _ = EnsureAppAsync();
    }

    // Thanh trạng thái cuối cửa sổ: cho biết đã kết nối SQL Server chưa và cho phép đổi cấu hình.
    private void BuildStatusBar()
    {
        pnlStatus.Dock = DockStyle.Bottom;
        pnlStatus.Height = Ui.Px(this, 38);
        pnlStatus.BackColor = Color.FromArgb(236, 241, 250);
        lblDb.Dock = DockStyle.Fill;
        lblDb.AutoEllipsis = true;
        lblDb.UseMnemonic = false;
        lblDb.TextAlign = ContentAlignment.MiddleLeft;
        lblDb.Padding = new Padding(Ui.Px(this, 14), 0, 0, 0);
        lblDb.Font = new Font("Segoe UI", 9.5F);
        lnkDb.Dock = DockStyle.Right;
        lnkDb.Width = Ui.Px(this, 150);
        lnkDb.Text = "Cấu hình CSDL";
        lnkDb.TextAlign = ContentAlignment.MiddleCenter;
        lnkDb.LinkColor = Color.FromArgb(50, 89, 151);
        lnkDb.Cursor = Cursors.Hand;
        lnkDb.LinkClicked += OpenDatabaseSettings;
        pnlStatus.Controls.Add(lblDb);
        pnlStatus.Controls.Add(lnkDb);
        Controls.Add(pnlStatus);
    }

    private void ShowStatus(string text, Color color)
    {
        if (IsDisposed) return;
        lblDb.ForeColor = color;
        lblDb.Text = text;
    }

    private Task<bool> EnsureAppAsync()
    {
        if (app != null) return Task.FromResult(true);
        return connecting ??= ConnectAsync();
    }

    private async Task<bool> ConnectAsync()
    {
        var settings = SettingsStore.Load().Db;
        ShowStatus("Đang kết nối SQL Server…", Ui.Muted);
        try
        {
            var created = await Task.Run(() => AppFactory.Create(settings));
            app = created;
            ShowStatus("Đã kết nối  •  " + created.StorageName, Ui.Green);
            return true;
        }
        catch (AccountStorageException ex)
        {
            ShowStatus("Chưa kết nối được SQL Server. " + ex.Message, Ui.Red);
            return false;
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            ShowStatus("Chưa kết nối được SQL Server. Mở “Cấu hình CSDL” để kiểm tra.", Ui.Red);
            return false;
        }
        finally { connecting = null; }
    }

    private async void OpenDatabaseSettings(object? sender, LinkLabelLinkClickedEventArgs e)
    {
        using var dialog = new FrmDatabase(SettingsStore.Load().Db);
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        app = null;
        connecting = null;
        await EnsureAppAsync();
    }

    private void TogglePassword(object? sender, EventArgs e) => Ui.Toggle(txtPassword, btnShow);

    private void OpenRegister(object? sender, EventArgs e)
    {
        txtNewUsername.Clear();
        txtEmail.Clear();
        txtPhone.Clear();
        txtNewPassword.Clear();
        txtConfirm.Clear();
        txtPassword.Clear();
        pnlLogin.Hide();
        pnlRegister.Show();
        pnlRegister.BringToFront();
        lblBar.Text = "FrmLogin – Đăng ký";
        AcceptButton = btnRegister;
        txtNewUsername.Focus();
    }

    private void BackToLogin(object? sender, EventArgs e)
    {
        txtNewPassword.Clear();
        txtConfirm.Clear();
        txtPassword.UseSystemPasswordChar = true;
        btnShow.Text = "Hiện";
        pnlRegister.Hide();
        pnlLogin.Show();
        pnlLogin.BringToFront();
        AcceptButton = btnLogin;
        lblBar.Text = "FrmLogin – Đăng nhập";
        lblLoginNote.Text = "Đăng nhập để tiếp tục";
        lblLoginNote.ForeColor = Ui.Muted;
        txtPassword.Focus();
    }

    private async void SubmitRegistration(object? sender, EventArgs e)
    {
        if (!await EnsureAppAsync())
        {
            Ui.Warn(this, "Chưa kết nối được SQL Server. Bấm “Cấu hình CSDL” ở cuối cửa sổ để kiểm tra kết nối.");
            return;
        }
        string message = app!.Auth.Register(txtNewUsername.Text, txtEmail.Text, txtPhone.Text, txtNewPassword.Text, txtConfirm.Text);
        if (message.Length > 0)
        {
            Ui.Warn(this, message);
            return;
        }
        txtUsername.Text = txtNewUsername.Text.Trim();
        BackToLogin(sender, e);
        lblLoginNote.Text = "Đăng ký thành công. Hãy nhập mật khẩu.";
        lblLoginNote.ForeColor = Ui.Green;
    }

    private async void SubmitLogin(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
        {
            Ui.Warn(this, "Nhập tên đăng nhập, email hoặc số điện thoại cùng mật khẩu.");
            return;
        }
        if (!await EnsureAppAsync())
        {
            Ui.Warn(this, "Chưa kết nối được SQL Server. Bấm “Cấu hình CSDL” ở cuối cửa sổ để kiểm tra kết nối.");
            return;
        }
        bool signedIn;
        try { signedIn = app!.Auth.Login(txtUsername.Text, txtPassword.Text); }
        catch (AccountStorageException ex) { Ui.Warn(this, ex.Message); return; }
        if (!signedIn)
        {
            Ui.Warn(this, "Thông tin đăng nhập hoặc mật khẩu chưa đúng.");
            txtPassword.SelectAll();
            txtPassword.Focus();
            return;
        }

        txtPassword.Clear();
        Hide();
        using var main = new FrmMain(app);
        main.ShowDialog();
        app.Logout();
        if (main.DatabaseChanged)
        {
            app = null;
            connecting = null;
            _ = EnsureAppAsync();
        }
        if (!main.LoggedOut)
        {
            Close();
            return;
        }
        Show();
        BackToLogin(sender, e);
    }
}
