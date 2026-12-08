using KiemTraCodeAI.Data;
using KiemTraCodeAI.Models;
using KiemTraCodeAI.Services;

namespace KiemTraCodeAI.Forms;

public partial class FrmMain : Form
{
    private readonly DemoApp? app;
    private FrmAnalysis? analysis;
    private FrmHistory? history;
    internal bool LoggedOut { get; private set; }
    // Đặt khi người dùng đổi cấu hình SQL Server. Cửa sổ đăng nhập sẽ kết nối lại bằng cấu hình mới.
    internal bool DatabaseChanged { get; private set; }
    private bool extrasReady;
    private readonly OllamaReviewer ollama = new();
    private CancellationTokenSource? checking;
    private Panel pnlDbBox = new();
    private Label lblDbStatus = new();

    // Constructor không tham số để Visual Studio mở được Designer.
    public FrmMain() => InitializeComponent();
    internal FrmMain(DemoApp app) : this() => this.app = app;

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (app is null) return;
        Ui.FitScreen(this);
        lblUsername.Text = app.Session.CurrentUser!.Username;
        lblHello.Text = $"Xin chào, {lblUsername.Text}  •  {app.StorageName}";
        string model = SettingsStore.Load().OllamaModel;
        app.Config.Model = OllamaReviewer.IsModelName(model) ? model : AiConfig.DefaultModel;
        txtModel.TextChanged += ModelChanged;
        txtModel.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
        txtModel.AutoCompleteSource = AutoCompleteSource.CustomSource;
        txtModel.AutoCompleteCustomSource = new AutoCompleteStringCollection { AiConfig.DefaultModel, "qwen2.5-coder:1.5b", "qwen2.5-coder:7b" };
        Ui.PrepareGrid(gridRecent);
        AddIcon(btnHome, "\uE80F");
        AddIcon(btnAnalysis, "\uE943");
        AddIcon(btnHistory, "\uE81C");
        AddIcon(btnConfig, "\uE713");
        AddIcon(btnLogout, "\uE8AC");
        pnlViewport.ClientSizeChanged += (_, _) => FitWorkspace();
        DpiChanged += (_, _) => FitWorkspace();
        FitWorkspace();
        OpenHome(this, EventArgs.Empty);
    }

    private void FitWorkspace()
    {
        Size min = new(Ui.Px(this, 824), Ui.Px(this, 580));
        pnlViewport.AutoScrollMinSize = min;
        pnlWorkspace.MinimumSize = min;
        pnlWorkspace.Size = new Size(Math.Max(min.Width, pnlViewport.ClientSize.Width),
                                     Math.Max(min.Height, pnlViewport.ClientSize.Height));
    }

    private static void AddIcon(Button button, string glyph)
    {
        button.Paint += (_, e) =>
        {
            using var font = new Font("Segoe MDL2 Assets", 12f);
            TextRenderer.DrawText(e.Graphics, glyph, font,
                new Rectangle(Ui.Px(button, 13), 0, Ui.Px(button, 24), button.Height),
                button.ForeColor, TextFormatFlags.VerticalCenter | TextFormatFlags.HorizontalCenter);
        };
    }

    // Hai Form nghiệp vụ hiển thị bên phải menu và giữ trạng thái khi chuyển trang.
    private T Embed<T>(T form) where T : Form
    {
        form.TopLevel = false;
        form.Dock = DockStyle.Fill;
        pnlWorkspace.Controls.Add(form);
        return form;
    }

    private void Navigate(Control page, Button current)
    {
        pnlViewport.AutoScrollPosition = Point.Empty;
        foreach (Control child in pnlWorkspace.Controls)
            if (child != page) child.Hide();
        page.Show();
        page.BringToFront();
        foreach (Button button in new[] { btnHome, btnAnalysis, btnHistory, btnConfig })
        {
            bool active = button == current;
            button.BackColor = active ? Ui.Accent : Ui.Navy;
            button.ForeColor = active ? Color.White : Color.FromArgb(212, 222, 243);
            button.FlatAppearance.MouseOverBackColor = active ? Ui.Accent : Color.FromArgb(33, 57, 99);
        }
    }

    private void OpenHome(object? sender, EventArgs e)
    {
        Navigate(pnlHome, btnHome);
        try
        {
            var items = app!.History.ListMine();
            var stats = app.History.StatsMine();
            lblCount.Text = stats.Total == 0 ? "Chưa có lần kiểm tra nào"
                : $"{stats.Total} lần kiểm tra  •  {stats.Local} cục bộ  •  {stats.Ai} bằng AI  •  gần nhất {stats.Last:dd/MM/yyyy HH:mm}";
            Ui.FillHistory(gridRecent, items.Take(3), lblNoRecent);
            gridRecent.ClearSelection();
        }
        catch (AccountStorageException ex)
        {
            lblCount.Text = ex.Message;
            Ui.FillHistory(gridRecent, Array.Empty<CodeAnalysis>(), lblNoRecent);
        }
    }

    private void OpenAnalysis(object? sender, EventArgs e)
    {
        analysis ??= Embed(new FrmAnalysis(app!));
        Navigate(analysis, btnAnalysis);
        WarmUpModel();
    }

    // Nạp sẵn mô hình vào RAM trong lúc người dùng dán mã, để lần "Kiểm tra với AI" đầu tiên không phải chờ nạp.
    // Chạy nền và bỏ qua mọi lỗi: nếu Ollama chưa chạy, người dùng sẽ thấy thông báo khi thật sự bấm kiểm tra.
    private async void WarmUpModel()
    {
        string model = app!.Config.Model;
        if (!OllamaReviewer.IsModelName(model)) return;
        try { await ollama.WarmUpAsync(model, lifetime.Token); }
        catch (Exception) { }
    }

    private void OpenHistory(object? sender, EventArgs e)
    {
        history ??= Embed(new FrmHistory(app!));
        Navigate(history, btnHistory);
        history.LoadHistory();
    }

    private void RecentDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || gridRecent.Rows[e.RowIndex].Tag is not int id) return;
        OpenHistory(sender, e);
        history!.OpenDetail(id);
    }

    private readonly CancellationTokenSource lifetime = new();

    private void OpenConfig(object? sender, EventArgs e)
    {
        BuildExtras();
        if (checking == null)
        {
            txtModel.Text = app!.Config.Model;
            ModelChanged(sender, e);
            lblTest.Text = "Nếu đã tải mô hình, bấm Kiểm tra kết nối. Nút Mô hình đã cài hiển thị danh sách trên máy.";
            lblTest.ForeColor = Ui.Muted;
        }
        lblDbStatus.Text = app!.StorageName + "\nSQL Server lưu tài khoản, lịch sử kiểm tra và nhật ký Ollama.";
        Navigate(pnlConfig, btnConfig);
    }

    // Các điều khiển bổ sung được dựng bằng mã, đặt theo vị trí thật của các điều khiển đã có.
    private void BuildExtras()
    {
        if (extrasReady) return;
        extrasReady = true;
        pnlDbBox.BackColor = Color.White;
        pnlDbBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        pnlDbBox.Location = new Point(pnlConfigBox.Left, pnlConfigBox.Bottom + Ui.Px(this, 18));
        pnlDbBox.Size = new Size(pnlConfigBox.Width, Ui.Px(this, 140));
        var title = new Label
        {
            Text = "Cơ sở dữ liệu SQL Server", Font = new Font("Segoe UI", 14F, FontStyle.Bold),
            ForeColor = lblConfigBox.ForeColor, AutoSize = false, UseMnemonic = false,
            Location = new Point(Ui.Px(this, 25), Ui.Px(this, 16)), Size = new Size(Ui.Px(this, 500), Ui.Px(this, 34))
        };
        lblDbStatus.Font = new Font("Segoe UI", 10F);
        lblDbStatus.ForeColor = Ui.Muted;
        lblDbStatus.AutoSize = false;
        lblDbStatus.UseMnemonic = false;
        lblDbStatus.Location = new Point(Ui.Px(this, 26), Ui.Px(this, 58));
        lblDbStatus.Size = new Size(pnlDbBox.Width - Ui.Px(this, 230), Ui.Px(this, 64));
        lblDbStatus.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        var change = new Button
        {
            Text = "Đổi kết nối…", FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand, UseVisualStyleBackColor = false,
            BackColor = Color.White, ForeColor = Color.FromArgb(23, 36, 61), Font = new Font("Segoe UI", 10F),
            Size = new Size(Ui.Px(this, 170), Ui.Px(this, 44)), Anchor = AnchorStyles.Top | AnchorStyles.Right
        };
        change.Location = new Point(pnlDbBox.Width - change.Width - Ui.Px(this, 26), Ui.Px(this, 62));
        change.FlatAppearance.BorderColor = Color.FromArgb(201, 211, 227);
        change.Click += ChangeDatabase;
        pnlDbBox.Controls.AddRange([title, lblDbStatus, change]);
        pnlConfig.Controls.Add(pnlDbBox);
        pnlConfig.AutoScroll = true;
        pnlConfig.AutoScrollMinSize = new Size(0, pnlDbBox.Bottom + Ui.Px(this, 24));
    }

    private void ChangeDatabase(object? sender, EventArgs e)
    {
        using var dialog = new FrmDatabase(SettingsStore.Load().Db);
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        DatabaseChanged = true;
        lblDbStatus.ForeColor = Ui.Green;
        lblDbStatus.Text = "Đã lưu cấu hình mới: " + dialog.Result.Describe() +
            "\nBấm Đăng xuất rồi đăng nhập lại để dùng kết nối này.";
    }

    private void ModelChanged(object? sender, EventArgs e)
    {
        string model = txtModel.Text.Trim();
        txtCommand.Text = OllamaReviewer.IsModelName(model) ? "ollama pull " + model : "";
        btnCopyCommand.Enabled = txtCommand.TextLength > 0;
        lblTest.ForeColor = Ui.Muted;
        lblTest.Text = "Chọn Kiểm tra kết nối để thử mô hình. Bấm Lưu cấu hình để áp dụng.";
    }

    private void CopyCommand(object? sender, EventArgs e)
    {
        if (Ui.Copy(this, txtCommand.Text))
        {
            lblTest.ForeColor = Ui.Green;
            lblTest.Text = "Đã sao chép. Mở PowerShell, dán lệnh, nhấn Enter và chờ tải xong.";
        }
    }

    private void DefaultModel(object? sender, EventArgs e) => txtModel.Text = AiConfig.DefaultModel;

    private async void RefreshModels(object? sender, EventArgs e) => await CheckOllamaAsync(true);
    private async void TestModel(object? sender, EventArgs e) => await CheckOllamaAsync(false);

    private async Task CheckOllamaAsync(bool listOnly)
    {
        if (checking != null) { checking.Cancel(); return; }
        using var cts = CancellationTokenSource.CreateLinkedTokenSource(lifetime.Token);
        checking = cts;
        string model = txtModel.Text.Trim();
        txtModel.Enabled = btnDefault.Enabled = btnRefresh.Enabled = btnSave.Enabled = false;
        btnCopyCommand.Enabled = false;
        btnTest.Text = "Hủy";
        lblTest.ForeColor = Ui.Muted;
        lblTest.Text = listOnly ? "Đang đọc danh sách mô hình…" : "Đang thử mô hình trên máy. Lần đầu có thể mất vài phút…";
        try
        {
            if (listOnly)
            {
                string[] names = await ollama.ListModelsAsync(cts.Token);
                cts.Token.ThrowIfCancellationRequested();
                if (names.Length == 0)
                {
                    lblTest.Text = "Chưa thấy mô hình GGUF trên máy. Hãy chạy lệnh tải ở trên.";
                    return;
                }
                var source = new AutoCompleteStringCollection();
                source.AddRange(names);
                txtModel.AutoCompleteCustomSource = source;
                lblTest.Text = $"Đã tìm thấy {names.Length} mô hình. Chọn một tên rồi lưu cấu hình.";
                if (!pnlConfig.Visible) return;
                // Giữ menu đến khi người dùng chọn xong.
                var popup = new ContextMenuStrip();
                foreach (string name in names)
                    popup.Items.Add(name, null, (_, _) => txtModel.Text = name);
                popup.Closed += (_, _) => { if (!IsDisposed && IsHandleCreated) BeginInvoke(new Action(popup.Dispose)); };
                popup.Show(btnRefresh, new Point(0, btnRefresh.Height));
                return;
            }
            await ollama.TestAsync(model, cts.Token);
            cts.Token.ThrowIfCancellationRequested();
            lblTest.ForeColor = Ui.Green;
            lblTest.Text = $"Ollama đã trả lời bằng {model}. Bấm Lưu cấu hình rồi mở Kiểm tra mã.";
        }
        catch (Exception ex)
        {
            if (IsDisposed || lifetime.IsCancellationRequested) return;
            lblTest.ForeColor = Ui.Red;
            lblTest.Text = cts.IsCancellationRequested ? "Đã hủy kiểm tra." : OllamaReviewer.Explain(ex);
        }
        finally
        {
            checking = null;
            if (!IsDisposed && !Disposing)
            {
                txtModel.Enabled = btnDefault.Enabled = btnRefresh.Enabled = btnSave.Enabled = true;
                btnCopyCommand.Enabled = txtCommand.TextLength != 0;
                btnTest.Text = "Kiểm tra kết nối";
            }
        }
    }

    private void SaveModel(object? sender, EventArgs e)
    {
        string model = txtModel.Text.Trim();
        try
        {
            OllamaReviewer.ValidateModel(model);
            app!.Config.Model = model;
            var settings = SettingsStore.Load();
            settings.OllamaModel = model;
            SettingsStore.Save(settings);
            lblTest.ForeColor = Ui.Green;
            lblTest.Text = $"Đã chọn {model}. Vào Kiểm tra mã rồi bấm Kiểm tra với AI.";
        }
        catch (ArgumentException ex) { lblTest.ForeColor = Ui.Red; lblTest.Text = ex.Message; }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            lblTest.ForeColor = Ui.Red;
            lblTest.Text = "Đã chọn mô hình cho phiên này nhưng chưa lưu được vào máy.";
        }
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        lifetime.Cancel();
        analysis?.StopAnalysis();
        base.OnFormClosed(e);
        lifetime.Dispose();
    }

    private void Logout(object? sender, EventArgs e)
    {
        LoggedOut = true;
        Close();
    }
}
