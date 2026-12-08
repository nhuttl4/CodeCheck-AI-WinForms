using System.Data;
using KiemTraCodeAI.Models;
using KiemTraCodeAI.Services;
using Microsoft.Data.SqlClient;

namespace KiemTraCodeAI.Data;

internal abstract class SqlRepositoryBase(string connectionString)
{
    protected SqlConnection Open()
    {
        var connection = new SqlConnection(connectionString);
        try { connection.Open(); }
        catch { connection.Dispose(); throw; }
        return connection;
    }

    protected static string Cut(string text, int max) => text.Length <= max ? text : text[..max];
}

internal sealed class SqlAccountRepository(string connectionString) : SqlRepositoryBase(connectionString), IAccountRepository
{
    public int Count()
    {
        try
        {
            using var connection = Open();
            using var command = new SqlCommand("SELECT COUNT(*) FROM dbo.Users", connection);
            return Convert.ToInt32(command.ExecuteScalar());
        }
        catch (SqlException ex) { throw SqlFailure.Wrap(ex, "Không đọc được danh sách tài khoản"); }
    }

    public User? Find(string key)
    {
        if (key.Length == 0 || key.Length > 100) return null;
        try
        {
            using var connection = Open();
            using var command = new SqlCommand(
                "SELECT TOP (1) Id, Username, Email, Phone, Salt, PasswordHash FROM dbo.Users " +
                "WHERE Username = @key OR Email = @key OR Phone = @phone", connection);
            command.Parameters.Add("@key", SqlDbType.NVarChar, 100).Value = key;
            command.Parameters.Add("@phone", SqlDbType.VarChar, 10).Value =
                key.Length == 10 && key.All(char.IsAsciiDigit) ? key : DBNull.Value;
            using var reader = command.ExecuteReader();
            if (!reader.Read()) return null;
            return new User(reader.GetInt32(0), reader.GetString(1), reader.GetString(2), reader.GetString(3),
                (byte[])reader[4], (byte[])reader[5]);
        }
        catch (SqlException ex) { throw SqlFailure.Wrap(ex, "Không đọc được tài khoản"); }
    }

    public string Create(string username, string email, string phone, byte[] salt, byte[] hash)
    {
        try
        {
            using var connection = Open();
            using var command = new SqlCommand(@"
DECLARE @r INT = 0;
IF EXISTS (SELECT 1 FROM dbo.Users WHERE Username = @u) BEGIN SET @r = 1; END
ELSE IF EXISTS (SELECT 1 FROM dbo.Users WHERE Email = @e) BEGIN SET @r = 2; END
ELSE IF EXISTS (SELECT 1 FROM dbo.Users WHERE Phone = @p) BEGIN SET @r = 3; END
ELSE BEGIN
    INSERT dbo.Users (Username, Email, Phone, Salt, PasswordHash) VALUES (@u, @e, @p, @s, @h);
END
SELECT @r;", connection);
            command.Parameters.Add("@u", SqlDbType.NVarChar, 20).Value = username;
            command.Parameters.Add("@e", SqlDbType.NVarChar, 100).Value = email;
            command.Parameters.Add("@p", SqlDbType.VarChar, 10).Value = phone;
            command.Parameters.Add("@s", SqlDbType.Binary, 16).Value = salt;
            command.Parameters.Add("@h", SqlDbType.Binary, 32).Value = hash;
            return Convert.ToInt32(command.ExecuteScalar()) switch
            {
                1 => "Tên đăng nhập đã được sử dụng.",
                2 => "Email đã được sử dụng.",
                3 => "Số điện thoại đã được sử dụng.",
                _ => ""
            };
        }
        catch (SqlException ex) when (ex.Number is 2627 or 2601)
        {
            // Hai người đăng ký cùng lúc: ràng buộc UNIQUE của SQL Server là chốt chặn cuối.
            if (ex.Message.Contains("UQ_Users_Email", StringComparison.Ordinal)) return "Email đã được sử dụng.";
            if (ex.Message.Contains("UQ_Users_Phone", StringComparison.Ordinal)) return "Số điện thoại đã được sử dụng.";
            return "Tên đăng nhập đã được sử dụng.";
        }
        catch (SqlException ex) { throw SqlFailure.Wrap(ex, "Chưa lưu được tài khoản"); }
    }
}

internal sealed class SqlHistoryRepository(string connectionString) : SqlRepositoryBase(connectionString), IHistoryRepository
{
    private const int MaxRows = 500;

    public CodeAnalysis Add(int userId, string file, string source, Review result)
    {
        try
        {
            using var connection = Open();
            using var tx = connection.BeginTransaction();
            DateTime at = DateTime.Now;
            int id;
            using (var command = new SqlCommand(
                "INSERT dbo.CodeAnalyses (UserId, FileName, Language, Engine, SourceCode, FixedCode, IsPartial, CheckedAt) " +
                "OUTPUT INSERTED.Id VALUES (@u, @f, @l, @e, @s, @x, @p, @t)", connection, tx))
            {
                command.Parameters.Add("@u", SqlDbType.Int).Value = userId;
                command.Parameters.Add("@f", SqlDbType.NVarChar, 260).Value = Cut(file, 260);
                command.Parameters.Add("@l", SqlDbType.NVarChar, 60).Value = Cut(result.Language, 60);
                command.Parameters.Add("@e", SqlDbType.NVarChar, 40).Value = Cut(result.Engine, 40);
                command.Parameters.Add("@s", SqlDbType.NVarChar, -1).Value = source;
                command.Parameters.Add("@x", SqlDbType.NVarChar, -1).Value = result.FixedCode;
                command.Parameters.Add("@p", SqlDbType.Bit).Value = result.Partial;
                command.Parameters.Add("@t", SqlDbType.DateTime2).Value = at;
                id = Convert.ToInt32(command.ExecuteScalar());
            }
            int order = 0;
            foreach (var error in result.Errors)
            {
                using var command = new SqlCommand(
                    "INSERT dbo.AnalysisErrors (AnalysisId, SortOrder, LineNumber, Message, Explanation, Suggestion) " +
                    "VALUES (@a, @o, @n, @m, @x, @s)", connection, tx);
                command.Parameters.Add("@a", SqlDbType.Int).Value = id;
                command.Parameters.Add("@o", SqlDbType.Int).Value = order++;
                command.Parameters.Add("@n", SqlDbType.Int).Value = Math.Max(0, error.LineNumber);
                command.Parameters.Add("@m", SqlDbType.NVarChar, 400).Value = Cut(error.Message, 400);
                command.Parameters.Add("@x", SqlDbType.NVarChar, -1).Value = error.Explanation;
                command.Parameters.Add("@s", SqlDbType.NVarChar, -1).Value = error.Suggestion;
                command.ExecuteNonQuery();
            }
            tx.Commit();
            return new CodeAnalysis(id, userId, file, source, at, result);
        }
        catch (SqlException ex) { throw SqlFailure.Wrap(ex, "Chưa lưu được lịch sử kiểm tra"); }
    }

    public List<CodeAnalysis> List(int userId) => Load(userId, null);

    public CodeAnalysis? Get(int userId, int id) => Load(userId, id).FirstOrDefault();

    private List<CodeAnalysis> Load(int userId, int? id)
    {
        try
        {
            using var connection = Open();
            var rows = new List<(int Id, string File, string Language, string Engine, string Source, string Fixed, bool Partial, DateTime At)>();
            using (var command = new SqlCommand(
                "SELECT TOP (" + MaxRows + ") Id, FileName, Language, Engine, SourceCode, FixedCode, IsPartial, CheckedAt " +
                "FROM dbo.CodeAnalyses WHERE UserId = @u AND (@id IS NULL OR Id = @id) ORDER BY Id DESC", connection))
            {
                command.Parameters.Add("@u", SqlDbType.Int).Value = userId;
                command.Parameters.Add("@id", SqlDbType.Int).Value = id.HasValue ? id.Value : DBNull.Value;
                using var reader = command.ExecuteReader();
                while (reader.Read())
                    rows.Add((reader.GetInt32(0), reader.GetString(1), reader.GetString(2), reader.GetString(3),
                        reader.GetString(4), reader.GetString(5), reader.GetBoolean(6), reader.GetDateTime(7)));
            }
            var errors = new Dictionary<int, List<CodeError>>();
            if (rows.Count > 0)
            {
                using var command = new SqlCommand(
                    "SELECT e.AnalysisId, e.LineNumber, e.Message, e.Explanation, e.Suggestion " +
                    "FROM dbo.AnalysisErrors e INNER JOIN dbo.CodeAnalyses a ON a.Id = e.AnalysisId " +
                    "WHERE a.UserId = @u AND (@id IS NULL OR a.Id = @id) AND a.Id >= @min " +
                    "ORDER BY e.AnalysisId, e.SortOrder", connection);
                command.Parameters.Add("@u", SqlDbType.Int).Value = userId;
                command.Parameters.Add("@id", SqlDbType.Int).Value = id.HasValue ? id.Value : DBNull.Value;
                command.Parameters.Add("@min", SqlDbType.Int).Value = rows.Min(r => r.Id);
                using var reader = command.ExecuteReader();
                while (reader.Read())
                {
                    int owner = reader.GetInt32(0);
                    if (!errors.TryGetValue(owner, out var list)) errors[owner] = list = [];
                    list.Add(new CodeError(reader.GetInt32(1), reader.GetString(2), reader.GetString(3), reader.GetString(4)));
                }
            }
            return rows.Select(r => new CodeAnalysis(r.Id, userId, r.File, r.Source, r.At,
                new Review(r.Language, r.Engine, r.Fixed,
                    errors.TryGetValue(r.Id, out var found) ? found : new List<CodeError>(), true, r.Partial))).ToList();
        }
        catch (SqlException ex) { throw SqlFailure.Wrap(ex, "Không đọc được lịch sử kiểm tra"); }
    }

    public bool Delete(int userId, int id)
    {
        try
        {
            using var connection = Open();
            using var command = new SqlCommand("DELETE FROM dbo.CodeAnalyses WHERE Id = @id AND UserId = @u", connection);
            command.Parameters.Add("@id", SqlDbType.Int).Value = id;
            command.Parameters.Add("@u", SqlDbType.Int).Value = userId;
            return command.ExecuteNonQuery() > 0;
        }
        catch (SqlException ex) { throw SqlFailure.Wrap(ex, "Chưa xóa được lần kiểm tra"); }
    }

    public UserStats Stats(int userId)
    {
        try
        {
            using var connection = Open();
            // Truy vấn trực tiếp để đếm đúng cả với CSDL cũ chưa cập nhật view.
            using var command = new SqlCommand("""
                SELECT COUNT(*),
                       COUNT(CASE WHEN Engine LIKE N'Ollama%' OR Engine LIKE N'OpenAI%' THEN 1 END),
                       COUNT(CASE WHEN Engine NOT LIKE N'Ollama%' AND Engine NOT LIKE N'OpenAI%' THEN 1 END),
                       MAX(CheckedAt)
                FROM dbo.CodeAnalyses WHERE UserId = @u
                """, connection);
            command.Parameters.Add("@u", SqlDbType.Int).Value = userId;
            using var reader = command.ExecuteReader();
            if (!reader.Read()) return new(0, 0, 0, null);
            return new(reader.IsDBNull(0) ? 0 : reader.GetInt32(0), reader.IsDBNull(1) ? 0 : reader.GetInt32(1),
                reader.IsDBNull(2) ? 0 : reader.GetInt32(2), reader.IsDBNull(3) ? null : reader.GetDateTime(3));
        }
        catch (SqlException ex) { throw SqlFailure.Wrap(ex, "Không đọc được thống kê"); }
    }
}

internal sealed class SqlUsageLog(string connectionString) : SqlRepositoryBase(connectionString), IUsageLog
{
    // Nhật ký chỉ phục vụ thống kê. Lỗi ghi nhật ký không được làm hỏng kết quả kiểm tra.
    public void Record(int userId, string model, string language, int chars, string outcome, int durationMs)
    {
        try
        {
            using var connection = Open();
            using var command = new SqlCommand(
                "INSERT dbo.AiRequests (UserId, Model, Language, CharCount, Outcome, DurationMs) VALUES (@u, @m, @l, @c, @o, @d)",
                connection);
            command.Parameters.Add("@u", SqlDbType.Int).Value = userId;
            command.Parameters.Add("@m", SqlDbType.NVarChar, 100).Value = Cut(model, 100);
            command.Parameters.Add("@l", SqlDbType.NVarChar, 60).Value = Cut(language, 60);
            command.Parameters.Add("@c", SqlDbType.Int).Value = chars;
            command.Parameters.Add("@o", SqlDbType.NVarChar, 40).Value = Cut(outcome, 40);
            command.Parameters.Add("@d", SqlDbType.Int).Value = Math.Max(0, durationMs);
            command.ExecuteNonQuery();
        }
        catch (SqlException) { }
    }
}

internal static class AppFactory
{
    public static DemoApp Create(DbSettings settings)
    {
        DatabaseInitializer.EnsureReady(settings);
        string connection = settings.ConnectionString();
        return new DemoApp(new SqlAccountRepository(connection), new SqlHistoryRepository(connection),
            new SqlUsageLog(connection), settings.Describe());
    }
}
