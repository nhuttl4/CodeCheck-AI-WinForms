using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using KiemTraCodeAI.Models;
using Microsoft.Data.SqlClient;

namespace KiemTraCodeAI.Data;

// Mã hóa bí mật bằng DPAPI. Chỉ đúng tài khoản Windows trên máy này giải mã được.
internal static class SecretBox
{
    private static readonly byte[] Entropy = Encoding.UTF8.GetBytes("CodeCheck.V3.Secret");

    public static string Protect(string text)
    {
        if (string.IsNullOrEmpty(text)) return "";
        byte[] data = ProtectedData.Protect(Encoding.UTF8.GetBytes(text), Entropy, DataProtectionScope.CurrentUser);
        return Convert.ToBase64String(data);
    }

    public static string Unprotect(string cipher)
    {
        if (string.IsNullOrEmpty(cipher)) return "";
        try
        {
            byte[] data = ProtectedData.Unprotect(Convert.FromBase64String(cipher), Entropy, DataProtectionScope.CurrentUser);
            return Encoding.UTF8.GetString(data);
        }
        catch (Exception ex) when (ex is CryptographicException or FormatException) { return ""; }
    }
}

internal sealed class DbSettings
{
    public string Server { get; set; } = @"(localdb)\MSSQLLocalDB";
    public string Database { get; set; } = "CodeCheckDB";
    public bool WindowsAuth { get; set; } = true;
    public string User { get; set; } = "";
    public string PasswordProtected { get; set; } = "";

    [JsonIgnore]
    public string Password
    {
        get => SecretBox.Unprotect(PasswordProtected);
        set => PasswordProtected = SecretBox.Protect(value);
    }

    // Biến môi trường CODECHECK_SQL (chuỗi kết nối đầy đủ) được ưu tiên hơn cấu hình trên giao diện.
    [JsonIgnore]
    public static string? EnvironmentConnection
    {
        get
        {
            string? text = Environment.GetEnvironmentVariable("CODECHECK_SQL");
            return string.IsNullOrWhiteSpace(text) ? null : text;
        }
    }

    public SqlConnectionStringBuilder Builder(bool master = false)
    {
        SqlConnectionStringBuilder b;
        if (EnvironmentConnection is { } env) b = new SqlConnectionStringBuilder(env);
        else
        {
            b = new SqlConnectionStringBuilder
            {
                DataSource = Server.Trim(),
                InitialCatalog = Database.Trim(),
                IntegratedSecurity = WindowsAuth
            };
            if (!WindowsAuth)
            {
                b.UserID = User.Trim();
                b.Password = Password;
            }
        }
        b.ConnectTimeout = 8;
        b.TrustServerCertificate = true;
        b.Encrypt = SqlConnectionEncryptOption.Optional;
        b.ApplicationName = "CodeCheck V3";
        if (master) b.InitialCatalog = "master";
        return b;
    }

    public string ConnectionString(bool master = false) => Builder(master).ConnectionString;
    [JsonIgnore]
    public string TargetDatabase => Builder().InitialCatalog;
    public string Describe()
    {
        var b = Builder();
        return $"SQL Server • {b.DataSource} • {b.InitialCatalog}";
    }

    public string? Validate()
    {
        if (EnvironmentConnection != null) return null;
        if (string.IsNullOrWhiteSpace(Server)) return "Nhập tên máy chủ SQL Server.";
        if (string.IsNullOrWhiteSpace(Database) || Database.Trim().Length > 100 ||
            Database.Any(c => char.IsControl(c) || c is '[' or ']' or ';' or '\''))
            return "Tên cơ sở dữ liệu chưa hợp lệ.";
        if (!WindowsAuth && string.IsNullOrWhiteSpace(User)) return "Nhập tên đăng nhập SQL Server.";
        return null;
    }
}

internal sealed class UserSettings
{
    public DbSettings Db { get; set; } = new();
    public string OllamaModel { get; set; } = AiConfig.DefaultModel;

    // Giữ các trường cấu hình của bản trước mà không dùng hoặc giải mã khóa AI cũ.
    [JsonExtensionData]
    public Dictionary<string, JsonElement>? Other { get; set; }
}

internal static class SettingsStore
{
    private static string Folder => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "CodeCheck");
    private static string FilePath => Path.Combine(Folder, "settings.json");

    public static UserSettings Load()
    {
        try
        {
            if (!File.Exists(FilePath)) return new();
            using var stream = new FileStream(FilePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            return JsonSerializer.Deserialize<UserSettings>(stream) ?? new();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
        { return new(); }
    }

    public static void Save(UserSettings settings)
    {
        Directory.CreateDirectory(Folder);
        string temp = FilePath + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            using (var stream = new FileStream(temp, FileMode.CreateNew, FileAccess.Write, FileShare.None))
            {
                JsonSerializer.Serialize(stream, settings, new JsonSerializerOptions { WriteIndented = true });
                stream.Flush(flushToDisk: true);
            }
            File.Move(temp, FilePath, overwrite: true);
        }
        finally
        {
            try { File.Delete(temp); }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
        }
    }
}
