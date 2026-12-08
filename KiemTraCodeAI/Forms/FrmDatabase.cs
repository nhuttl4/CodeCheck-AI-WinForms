using KiemTraCodeAI.Data;
using Microsoft.Data.SqlClient;

namespace KiemTraCodeAI.Forms;

// Hộp thoại cấu hình kết nối SQL Server. Dựng bằng mã để không phụ thuộc Designer.
internal sealed class FrmDatabase : Form
{
    private readonly TextBox txtServer = new(), txtDatabase = new(), txtUser = new(), txtPassword = new();
    private readonly ComboBox cboAuth = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly Button btnTest = new(), btnSave = new(), btnCancel = new();
    private readonly Label lblResult = new();
    private readonly CancellationTokenSource lifetime = new();

    internal DbSettings Result { get; private set; }

    internal FrmDatabase(DbSettings current)
    {
        Result = current;
        Text = "Cấu hình SQL Server";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterParent;
        MaximizeBox = MinimizeBox = false;
        ShowInTaskbar = false;
        AutoScaleMode = AutoScaleMode.Dpi;
        AutoScaleDimensions = new SizeF(96F, 96F);
        ClientSize = new Size(520, 550);
        BackColor = Color.White;
        Font = new Font("Segoe UI", 10F);

        var title = new Label
        {
            Text = "Kết nối SQL Server", Font = new Font("Segoe UI", 15F, FontStyle.Bold),
            ForeColor = Color.FromArgb(23, 36, 61), Location = new Point(24, 16), Size = new Size(470, 34)
        };
        var note = new Label
        {
            Text = "Ví dụ: (localdb)\\MSSQLLocalDB, .\\SQLEXPRESS hoặc tên máy chủ. CSDL sẽ được tạo và nạp dữ liệu mẫu nếu chưa có.",
            ForeColor = Ui.Muted, Location = new Point(24, 52), Size = new Size(472, 44)
        };
        Controls.AddRange([title, note]);

        int y = 104;
        AddRow("Máy chủ", txtServer, ref y);
        AddRow("Cơ sở dữ liệu", txtDatabase, ref y);
        cboAuth.Items.AddRange(["Windows (khuyên dùng)", "SQL Server (tên đăng nhập và mật khẩu)"]);
        cboAuth.Location = new Point(24, y + 24);
        cboAuth.Size = new Size(472, 30);
        Controls.Add(new Label { Text = "Xác thực", Location = new Point(24, y), Size = new Size(300, 22), Font = new Font("Segoe UI", 10F, FontStyle.Bold) });
        Controls.Add(cboAuth);
        y += 62;
        AddRow("Tên đăng nhập SQL", txtUser, ref y);
        AddRow("Mật khẩu SQL", txtPassword, ref y);
        txtPassword.UseSystemPasswordChar = true;

        lblResult.Location = new Point(24, y + 2);
        lblResult.Size = new Size(472, 52);
        lblResult.ForeColor = Ui.Muted;
        Controls.Add(lblResult);

        StyleButton(btnTest, "Kiểm tra kết nối", new Point(24, 484), 150, false);
        StyleButton(btnSave, "Lưu và kết nối", new Point(184, 484), 150, true);
        StyleButton(btnCancel, "Đóng", new Point(396, 484), 100, false);
        btnTest.Click += async (_, _) => await TestAsync();
        btnSave.Click += Save;
        btnCancel.Click += (_, _) => DialogResult = DialogResult.Cancel;
        Controls.AddRange([btnTest, btnSave, btnCancel]);
        AcceptButton = btnSave;
        CancelButton = btnCancel;

        txtServer.Text = current.Server;
        txtDatabase.Text = current.Database;
        txtUser.Text = current.User;
        txtPassword.Text = current.Password;
        cboAuth.SelectedIndex = current.WindowsAuth ? 0 : 1;
        cboAuth.SelectedIndexChanged += (_, _) => UpdateAuth();
        UpdateAuth();

        if (DbSettings.EnvironmentConnection != null)
        {
            foreach (Control c in new Control[] { txtServer, txtDatabase, cboAuth, txtUser, txtPassword, btnSave }) c.Enabled = false;
            lblResult.Text = "Đang dùng biến môi trường CODECHECK_SQL. Xóa biến này để cấu hình tại đây.";
        }
    }

    private void AddRow(string label, TextBox box, ref int y)
    {
        Controls.Add(new Label { Text = label, Location = new Point(24, y), Size = new Size(300, 22), Font = new Font("Segoe UI", 10F, FontStyle.Bold) });
        box.Location = new Point(24, y + 24);
        box.Size = new Size(472, 30);
        box.MaxLength = 200;
        Controls.Add(box);
        y += 62;
    }

    private static void StyleButton(Button b, string text, Point location, int width, bool primary)
    {
        b.Text = text;
        b.Location = location;
        b.Size = new Size(width, 40);
        b.FlatStyle = FlatStyle.Flat;
        b.Cursor = Cursors.Hand;
        b.Font = new Font("Segoe UI", 10F, primary ? FontStyle.Bold : FontStyle.Regular);
        b.BackColor = primary ? Ui.Accent : Color.White;
        b.ForeColor = primary ? Color.White : Color.FromArgb(23, 36, 61);
        b.FlatAppearance.BorderColor = primary ? Ui.Accent : Color.FromArgb(201, 211, 227);
        b.UseVisualStyleBackColor = false;
    }

    private void UpdateAuth() => txtUser.Enabled = txtPassword.Enabled = cboAuth.SelectedIndex == 1 && DbSettings.EnvironmentConnection == null;

    private DbSettings Read() => new()
    {
        Server = txtServer.Text.Trim(), Database = txtDatabase.Text.Trim(),
        WindowsAuth = cboAuth.SelectedIndex != 1, User = txtUser.Text.Trim(), Password = txtPassword.Text
    };

    private async Task TestAsync()
    {
        var settings = Read();
        string? invalid = settings.Validate();
        if (invalid != null) { Show(invalid, Ui.Red); return; }
        btnTest.Enabled = btnSave.Enabled = false;
        Show("Đang kiểm tra kết nối…", Ui.Muted);
        try
        {
            string message = await Task.Run(() => Probe(settings), lifetime.Token);
            if (IsDisposed) return;
            Show(message, Ui.Green);
        }
        catch (Exception ex) when (ex is SqlException or ArgumentException or FormatException or InvalidOperationException)
        {
            if (IsDisposed) return;
            Show(ex is SqlException sql ? SqlMessage(sql) : "Chuỗi kết nối chưa hợp lệ.", Ui.Red);
        }
        catch (OperationCanceledException) { }
        finally { if (!IsDisposed) { btnTest.Enabled = true; btnSave.Enabled = DbSettings.EnvironmentConnection == null; } }
    }

    private static string Probe(DbSettings settings)
    {
        try
        {
            using var c = new SqlConnection(settings.ConnectionString());
            c.Open();
            return $"Kết nối thành công tới {c.DataSource} / {c.Database}.";
        }
        catch (SqlException ex) when (ex.Number == 4060)
        {
            using var c = new SqlConnection(settings.ConnectionString(master: true));
            c.Open();
            return "Kết nối được máy chủ. Cơ sở dữ liệu chưa có, sẽ được tạo khi bấm Lưu và kết nối.";
        }
    }

    private static string SqlMessage(SqlException ex) => ex.Number switch
    {
        -1 or 2 or 53 or 258 or 1231 or 10060 or 10061 or 11001 => "Không kết nối được máy chủ. Kiểm tra tên máy chủ và dịch vụ SQL Server.",
        18456 => "SQL Server từ chối đăng nhập. Kiểm tra tên đăng nhập và mật khẩu.",
        4060 => "Không mở được cơ sở dữ liệu. Kiểm tra tên CSDL và quyền.",
        _ => $"SQL Server báo lỗi số {ex.Number}."
    };

    private void Save(object? sender, EventArgs e)
    {
        var settings = Read();
        string? invalid = settings.Validate();
        if (invalid != null) { Show(invalid, Ui.Red); return; }
        try
        {
            var all = SettingsStore.Load();
            all.Db = settings;
            SettingsStore.Save(all);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            Show("Chưa lưu được cấu hình. Kiểm tra quyền ghi vào %LOCALAPPDATA%\\CodeCheck.", Ui.Red);
            return;
        }
        Result = settings;
        DialogResult = DialogResult.OK;
    }

    private void Show(string text, Color color)
    {
        lblResult.ForeColor = color;
        lblResult.Text = text;
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        lifetime.Cancel();
        base.OnFormClosed(e);
    }
}
