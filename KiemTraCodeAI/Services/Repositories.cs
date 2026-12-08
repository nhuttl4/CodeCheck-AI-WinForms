using KiemTraCodeAI.Models;

namespace KiemTraCodeAI.Services;

internal sealed record UserStats(int Total, int Ai, int Local, DateTime? Last);

// Tầng lưu trữ tài khoản. Có hai bản cài đặt: SQL Server (chạy thật) và tệp JSON (kiểm thử độc lập).
internal interface IAccountRepository
{
    int Count();
    User? Find(string key);
    // Trả về chuỗi rỗng khi tạo thành công, ngược lại là thông báo lỗi tiếng Việt.
    string Create(string username, string email, string phone, byte[] salt, byte[] hash);
}

internal interface IHistoryRepository
{
    CodeAnalysis Add(int userId, string file, string source, Review result);
    List<CodeAnalysis> List(int userId);
    CodeAnalysis? Get(int userId, int id);
    bool Delete(int userId, int id);
    UserStats Stats(int userId);
}

// Nhật ký gọi Ollama, chỉ ghi thông tin thống kê.
internal interface IUsageLog
{
    void Record(int userId, string model, string language, int chars, string outcome, int durationMs);
}

internal sealed class NullUsageLog : IUsageLog
{
    public void Record(int userId, string model, string language, int chars, string outcome, int durationMs) { }
}

internal static class UserKeys
{
    public static bool Matches(User user, string key) =>
        string.Equals(user.Username, key, StringComparison.OrdinalIgnoreCase) ||
        string.Equals(user.Email, key, StringComparison.OrdinalIgnoreCase) || user.Phone == key;
}

internal sealed class MemoryHistoryRepository : IHistoryRepository
{
    private readonly List<CodeAnalysis> items = [];
    private int nextId = 1;

    public CodeAnalysis Add(int userId, string file, string source, Review result)
    {
        var item = new CodeAnalysis(nextId++, userId, file, source, DateTime.Now, result);
        items.Add(item);
        return item;
    }

    public List<CodeAnalysis> List(int userId) =>
        items.Where(i => i.UserId == userId).OrderByDescending(i => i.Id).ToList();

    public CodeAnalysis? Get(int userId, int id) => items.Find(i => i.UserId == userId && i.Id == id);

    public bool Delete(int userId, int id) => Get(userId, id) is { } item && items.Remove(item);

    public UserStats Stats(int userId)
    {
        var mine = List(userId);
        int ai = mine.Count(i => i.Result.Engine.StartsWith("Ollama", StringComparison.OrdinalIgnoreCase) ||
            i.Result.Engine.StartsWith("OpenAI", StringComparison.OrdinalIgnoreCase));
        return new(mine.Count, ai, mine.Count - ai, mine.Count == 0 ? null : mine.Max(i => i.CheckedAt));
    }
}
