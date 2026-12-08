using System.Text.Json;
using KiemTraCodeAI.Models;

namespace KiemTraCodeAI.Services;

internal sealed class AccountStorageException(string message, Exception? inner = null) : Exception(message, inner) { }

// Mỗi tài khoản Windows có một kho riêng. Không ghi khóa API, mã nguồn hoặc phiên đăng nhập.
internal sealed class AccountStore : IAccountRepository
{
    private readonly string folder;
    private readonly string file;
    public AccountStore(string? directory = null)
    {
        folder = directory ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "CodeCheck");
        file = Path.Combine(folder, "accounts.json");
    }

    public int Count() => Read().Count;

    public User? Find(string key) => Read().FirstOrDefault(u => UserKeys.Matches(u, key));

    public string Create(string username, string email, string phone, byte[] salt, byte[] hash) =>
        Update(users =>
        {
            bool Used(string key) => users.Any(user => UserKeys.Matches(user, key));
            if (Used(username)) return "Tên đăng nhập đã được sử dụng.";
            if (Used(email)) return "Email đã được sử dụng.";
            if (Used(phone)) return "Số điện thoại đã được sử dụng.";
            int id = users.Count == 0 ? 1 : checked(users.Max(u => u.Id) + 1);
            users.Add(new User(id, username, email, phone, salt, hash));
            return "";
        });

    public List<User> Read()
    {
        try
        {
            using var stream = new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.Read | FileShare.Delete);
            var users = JsonSerializer.Deserialize<List<User>>(stream);
            if (users == null || users.Count == 0) throw new JsonException();
            var ids = new HashSet<int>();
            var keys = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var u in users)
            {
                if (u is null || u.Id < 1 || !ids.Add(u.Id) || string.IsNullOrWhiteSpace(u.Username) ||
                    string.IsNullOrWhiteSpace(u.Email) || string.IsNullOrWhiteSpace(u.Phone) ||
                    !keys.Add(u.Username) || !keys.Add(u.Email) || !keys.Add(u.Phone) ||
                    u.Salt?.Length != 16 || u.PasswordHash?.Length != 32)
                    throw new JsonException();
            }
            return users;
        }
        catch (FileNotFoundException) { return []; }
        catch (DirectoryNotFoundException) { return []; }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
        {
            throw new AccountStorageException($"Không đọc được dữ liệu tài khoản. Tệp hiện tại được giữ nguyên.\n{file}", ex);
        }
    }

    public string Update(Func<List<User>, string> action)
    {
        try
        {
            Directory.CreateDirectory(folder);
            using var guard = new FileStream(file + ".lock", FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None);
            var users = Read();
            string error = action(users);
            if (error.Length != 0) return error;
            string temp = file + "." + Guid.NewGuid().ToString("N") + ".tmp";
            try
            {
                using (var stream = new FileStream(temp, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                {
                    JsonSerializer.Serialize(stream, users);
                    stream.Flush(flushToDisk: true);
                }
                File.Move(temp, file, overwrite: true);
                return "";
            }
            finally
            {
                try { File.Delete(temp); }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or OverflowException)
        {
            throw new AccountStorageException("Chưa lưu được tài khoản. Hãy kiểm tra quyền ghi hoặc thử lại khi ứng dụng khác đã đóng.", ex);
        }
    }
}
