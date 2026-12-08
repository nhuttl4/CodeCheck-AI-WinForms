using System.Reflection;
using System.Text.RegularExpressions;
using KiemTraCodeAI.Services;
using Microsoft.Data.SqlClient;

namespace KiemTraCodeAI.Data;

internal static class SqlFailure
{
    public static AccountStorageException Wrap(SqlException ex, string action)
    {
        string why = ex.Number switch
        {
            -1 or 2 or 53 or 258 or 1231 or 10060 or 10061 or 11001 =>
                "Không kết nối được máy chủ SQL Server. Kiểm tra tên máy chủ, dịch vụ SQL Server và tường lửa.",
            4060 => "Không mở được cơ sở dữ liệu. Kiểm tra tên CSDL và quyền truy cập.",
            18456 => "SQL Server từ chối đăng nhập. Kiểm tra tên đăng nhập và mật khẩu.",
            229 or 262 => "Tài khoản SQL chưa đủ quyền trên cơ sở dữ liệu.",
            _ => $"SQL Server báo lỗi số {ex.Number}."
        };
        return new AccountStorageException($"{action}. {why}", ex);
    }
}

// Tạo CSDL và nạp script khi chưa có. Script nằm trong Database\CodeCheckDB.sql và được nhúng vào ứng dụng.
internal static class DatabaseInitializer
{
    private const string ResourceName = "CodeCheckDB.sql";

    public static void EnsureReady(DbSettings settings)
    {
        string? invalid = settings.Validate();
        if (invalid != null) throw new AccountStorageException(invalid);
        try
        {
            bool exists = true;
            try
            {
                using var probe = new SqlConnection(settings.ConnectionString());
                probe.Open();
            }
            catch (SqlException ex) when (ex.Number == 4060) { exists = false; }

            if (!exists) CreateDatabase(settings);

            using var connection = new SqlConnection(settings.ConnectionString());
            connection.Open();
            if (!SchemaReady(connection)) RunScript(connection);
        }
        catch (SqlException ex)
        {
            throw SqlFailure.Wrap(ex, "Không chuẩn bị được cơ sở dữ liệu");
        }
        catch (Exception ex) when (ex is ArgumentException or FormatException)
        {
            throw new AccountStorageException("Chuỗi kết nối SQL Server chưa hợp lệ.", ex);
        }
    }

    private static void CreateDatabase(DbSettings settings)
    {
        using var connection = new SqlConnection(settings.ConnectionString(master: true));
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandTimeout = 120;
        command.CommandText =
            "DECLARE @sql NVARCHAR(400) = N'CREATE DATABASE ' + QUOTENAME(@name) + N' COLLATE Vietnamese_CI_AS'; EXEC (@sql);";
        command.Parameters.AddWithValue("@name", settings.TargetDatabase);
        command.ExecuteNonQuery();
    }

    private static bool SchemaReady(SqlConnection connection)
    {
        using var command = new SqlCommand(
            "SELECT CASE WHEN OBJECT_ID(N'dbo.Users', N'U') IS NOT NULL AND OBJECT_ID(N'dbo.CodeAnalyses', N'U') IS NOT NULL " +
            "AND OBJECT_ID(N'dbo.AnalysisErrors', N'U') IS NOT NULL AND OBJECT_ID(N'dbo.AiRequests', N'U') IS NOT NULL " +
            "AND OBJECT_ID(N'dbo.AppMeta', N'U') IS NOT NULL AND OBJECT_ID(N'dbo.vw_UserStats', N'V') IS NOT NULL " +
            "THEN 1 ELSE 0 END", connection);
        return Convert.ToInt32(command.ExecuteScalar()) == 1;
    }

    internal static string ReadScript()
    {
        using var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(ResourceName)
            ?? throw new AccountStorageException("Thiếu script CodeCheckDB.sql trong ứng dụng.");
        using var reader = new StreamReader(stream, System.Text.Encoding.UTF8);
        return reader.ReadToEnd();
    }

    private static void RunScript(SqlConnection connection)
    {
        string script = ReadScript();
        var batches = Regex.Split(script, @"^[ \t]*GO[ \t]*\r?$", RegexOptions.Multiline | RegexOptions.IgnoreCase);
        foreach (string batch in batches)
        {
            string text = batch.Trim();
            if (text.Length == 0 || text.Contains("@standalone-only", StringComparison.Ordinal)) continue;
            using var command = new SqlCommand(text, connection) { CommandTimeout = 120 };
            command.ExecuteNonQuery();
        }
    }
}
