using System.Security.Cryptography;
using System.Text.RegularExpressions;
using System.Net.Mail;
using KiemTraCodeAI.Models;

namespace KiemTraCodeAI.Services;

internal sealed class SessionManager
{
    public User? CurrentUser { get; private set; }
    public int RequireUserId() => CurrentUser?.Id ?? throw new InvalidOperationException("Bạn cần đăng nhập.");
    public void Start(User user) => CurrentUser = user;
    public void End() => CurrentUser = null;
}

internal sealed class AuthService(SessionManager session, IAccountRepository store)
{
    private static byte[] Hash(string password, byte[] salt) =>
        Rfc2898DeriveBytes.Pbkdf2(password, salt, 120_000, HashAlgorithmName.SHA256, 32);

    private static string NormalizePhone(string phone)
    {
        phone = phone.Trim().Replace(" ", "").Replace("-", "");
        return phone.StartsWith("+84", StringComparison.Ordinal) ? "0" + phone[3..] : phone;
    }

    public string Register(string name, string email, string phone, string password, string confirm)
    {
        name = name.Trim().Normalize();
        email = email.Trim();
        phone = NormalizePhone(phone);
        if (name.Length is < 6 or > 20 || !name.All(char.IsLetterOrDigit) ||
            !name.Any(char.IsUpper) || !name.Any(char.IsDigit))
            return "Tên đăng nhập phải dài 6–20 ký tự, chỉ gồm chữ và số, có ít nhất một chữ hoa và một chữ số.";
        if (email.Length > 100 || !MailAddress.TryCreate(email, out var address) ||
            address.Address != email || !address.Host.Contains('.') || address.Host.EndsWith('.') ||
            email.Any(char.IsWhiteSpace) || email.Contains(".."))
            return "Email chưa hợp lệ. Ví dụ tenban@example.com.";
        if (!Regex.IsMatch(phone, @"\A0[0-9]{9}\z"))
            return "Số điện thoại phải có 10 chữ số, bắt đầu bằng 0. Cũng có thể dùng đầu số +84.";
        if (password.Length is < 8 or > 128 || !password.Any(char.IsLetter) ||
            !password.Any(char.IsDigit) || !password.Any(c => char.IsPunctuation(c) || char.IsSymbol(c)))
            return "Mật khẩu phải dài 8–128 ký tự, có chữ cái, chữ số và ký tự đặc biệt như !, @ hoặc #.";
        if (password != confirm) return "Mật khẩu xác nhận chưa khớp.";
        try
        {
            byte[] salt = RandomNumberGenerator.GetBytes(16);
            return store.Create(name, email, phone, salt, Hash(password, salt));
        }
        catch (AccountStorageException ex) { return ex.Message; }
    }

    public bool Login(string identity, string password)
    {
        string id = identity.Trim().Normalize();
        if (!id.Contains('@') && id.StartsWith("+84", StringComparison.Ordinal)) id = NormalizePhone(id);
        else if (!id.Contains('@') && id.All(c => char.IsDigit(c) || c == ' ' || c == '-')) id = NormalizePhone(id);
        var user = store.Find(id);
        if (user is null ||
            !CryptographicOperations.FixedTimeEquals(user.PasswordHash, Hash(password, user.Salt))) return false;
        session.Start(user);
        return true;
    }
    public void Logout() => session.End();
}

internal sealed class HistoryService(SessionManager session, IHistoryRepository repo)
{
    public CodeAnalysis Save(string file, string source, Review result)
    {
        int userId = session.RequireUserId();
        if (!result.Supported) throw new InvalidOperationException("Không lưu lần kiểm tra chưa hoàn thành.");
        return repo.Add(userId, file, source, result);
    }

    public List<CodeAnalysis> ListMine() => repo.List(session.RequireUserId());
    public CodeAnalysis? GetMine(int id) => repo.Get(session.RequireUserId(), id);
    public bool DeleteMine(int id) => repo.Delete(session.RequireUserId(), id);
    public UserStats StatsMine() => repo.Stats(session.RequireUserId());
}

internal sealed class DemoApp
{
    public SessionManager Session { get; } = new();
    public AuthService Auth { get; }
    public HistoryService History { get; }
    public AiConfig Config { get; } = new();
    public IUsageLog Usage { get; }
    // Mô tả nơi lưu dữ liệu, hiển thị trên giao diện.
    public string StorageName { get; }

    // Bản tệp JSON và bộ nhớ: dùng cho bộ kiểm thử độc lập, không cần SQL Server.
    public DemoApp(string? accountDirectory = null)
        : this(new AccountStore(accountDirectory), new MemoryHistoryRepository(), new NullUsageLog(), "Tệp JSON cục bộ") { }

    // Bản SQL Server: truyền vào các kho dữ liệu đã kết nối.
    internal DemoApp(IAccountRepository accounts, IHistoryRepository history, IUsageLog usage, string storageName)
    {
        Usage = usage;
        StorageName = storageName;
        Auth = new AuthService(Session, accounts);
        History = new HistoryService(Session, history);
        if (accounts.Count() == 0)
        {
            string error = Auth.Register("CodeCheck1", "demo@example.com", "0900000001", "Demo@123", "Demo@123");
            if (error.Length != 0 && accounts.Count() == 0) throw new AccountStorageException(error);
        }
    }

    public void Logout()
    {
        Config.Model = AiConfig.DefaultModel;
        Auth.Logout();
    }
}
