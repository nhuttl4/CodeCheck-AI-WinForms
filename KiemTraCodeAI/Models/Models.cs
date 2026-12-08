namespace KiemTraCodeAI.Models;

internal sealed record User(int Id, string Username, string Email, string Phone, byte[] Salt, byte[] PasswordHash);
internal sealed record CodeError(int LineNumber, string Message, string Explanation, string Suggestion);

internal sealed record Review(string Language, string Engine, string FixedCode,
    IReadOnlyList<CodeError> Errors, bool Supported = true, bool Partial = false)
{
    public string Status => !Supported ? "Chưa kiểm tra" : Errors.Count > 0 ? $"{Errors.Count} vấn đề" : "Chưa thấy lỗi";
    public string Summary => !Supported ? $"{Language} • Chưa có bộ phân tích cục bộ. Chọn ngôn ngữ khác hoặc dùng AI."
        : Errors.Count == 0 ? $"{Language} • {Engine} • Chưa thấy lỗi trong phạm vi kiểm tra."
        : $"{Language} • {Engine} • {Errors.Count} vấn đề" + (FixedCode.Length == 0 ? " • Xem gợi ý bên dưới" : Partial ? " • Đã sửa một phần" : " • Có mã đề xuất");
}

internal sealed record CodeAnalysis(int Id, int UserId, string FileName, string SourceCode,
    DateTime CheckedAt, Review Result)
{
    public string FixedCode => Result.FixedCode;
    public IReadOnlyList<CodeError> Errors => Result.Errors;
    public string Status => Result.Status;
}

internal sealed class AiConfig
{
    internal const string DefaultModel = "qwen2.5-coder:3b";
    public string Model { get; set; } = DefaultModel;
}
